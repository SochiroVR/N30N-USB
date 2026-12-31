using System;
using System.IO;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace N30N {
interface IWire : IDisposable {
    void Write(byte[] data);
    byte[] Read(int count);
}

// Only the Valve USB device and the ADB interface exposed by the tested Frame.
sealed class FrameUsb : IWire {
    const string Valve = @"usb#vid_28de&pid_2460&mi_02#";
    static Guid adb = new Guid("F72FE0D4-CBCB-407D-8814-9ED673D0DD6B");
    [StructLayout(LayoutKind.Sequential)] struct Interface { public int size; public Guid cls; public int flags; public IntPtr reserved; }
    [StructLayout(LayoutKind.Sequential, Pack=1)] struct Descriptor {
        public byte length,type,number,alternate,endpoints,cls,sub,protocol,index;
    }
    [StructLayout(LayoutKind.Sequential)] struct Pipe { public int type; public byte id; public ushort size; public byte interval; }
    [DllImport("setupapi.dll", CharSet=CharSet.Unicode,SetLastError=true)]
    static extern IntPtr SetupDiGetClassDevs(ref Guid guid,string enumerator,IntPtr parent,uint flags);
    [DllImport("setupapi.dll", SetLastError=true)]
    static extern bool SetupDiEnumDeviceInterfaces(IntPtr set,IntPtr dev,ref Guid guid,uint index,ref Interface data);
    [DllImport("setupapi.dll",CharSet=CharSet.Unicode,SetLastError=true)]
    static extern bool SetupDiGetDeviceInterfaceDetail(IntPtr set,ref Interface data,IntPtr buf,uint size,out uint required,IntPtr info);
    [DllImport("setupapi.dll",CharSet=CharSet.Unicode,SetLastError=true)]
    static extern bool SetupDiGetDeviceInterfaceDetail(IntPtr set,ref Interface data,IntPtr buf,uint size,out uint required,ref Interface info);
    [StructLayout(LayoutKind.Sequential)] struct Property { public Guid fmt; public uint id; }
    [DllImport("setupapi.dll",ExactSpelling=true)]
    static extern bool SetupDiGetDevicePropertyW(IntPtr set,ref Interface info,ref Property key,out uint type,out long value,uint length,out uint bytes,uint flags);
    [DllImport("setupapi.dll")] static extern bool SetupDiDestroyDeviceInfoList(IntPtr set);
    [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)]
    static extern SafeFileHandle CreateFile(string path,uint access,uint share,IntPtr security,uint mode,uint attrs,IntPtr template);
    [DllImport("winusb.dll",SetLastError=true)] static extern bool WinUsb_Initialize(SafeFileHandle h,out IntPtr u);
    [DllImport("winusb.dll")] static extern bool WinUsb_Free(IntPtr u);
    [DllImport("winusb.dll",SetLastError=true)] static extern bool WinUsb_QueryInterfaceSettings(IntPtr u,byte alt,out Descriptor d);
    [DllImport("winusb.dll",SetLastError=true)] static extern bool WinUsb_QueryPipe(IntPtr u,byte alt,byte idx,out Pipe p);
    [DllImport("winusb.dll",SetLastError=true)] static extern bool WinUsb_SetPipePolicy(IntPtr u,byte pipe,uint policy,uint length,ref uint val);
    [DllImport("winusb.dll",SetLastError=true)] static extern bool WinUsb_ReadPipe(IntPtr u,byte pipe,[Out]byte[] bytes,uint size,out uint n,IntPtr ov);
    [DllImport("winusb.dll",SetLastError=true)] static extern bool WinUsb_WritePipe(IntPtr u,byte pipe,byte[] bytes,uint size,out uint n,IntPtr ov);
    static readonly IntPtr Zero=IntPtr.Zero;

    internal static bool Matches(string path) {
        return path.StartsWith(@"\\?\"+Valve,StringComparison.OrdinalIgnoreCase);
    }
    internal static string Find() {long ignored;return Find(out ignored);}
    internal static string Find(out long arrival) {
        arrival=0;
        var set=SetupDiGetClassDevs(ref adb,null,Zero,0x12);
        if(set==new IntPtr(-1)) throw new IOException("USB-Geräte konnten nicht gelesen werden.");
        string match=null;
        try {
            Interface item=new Interface{size=Marshal.SizeOf(typeof(Interface))};
            for(uint i=0;SetupDiEnumDeviceInterfaces(set,Zero,ref adb,i,ref item);i++) {
                uint size; SetupDiGetDeviceInterfaceDetail(set,ref item,Zero,0,out size,Zero);
                if(size<8||size>65536)continue;
                IntPtr mem=Marshal.AllocHGlobal((int)size);
                try {
                    Marshal.WriteInt32(mem,IntPtr.Size==8?8:6);
                    var info=new Interface{size=Marshal.SizeOf(typeof(Interface))};
                    if(!SetupDiGetDeviceInterfaceDetail(set,ref item,mem,size,out size,ref info)) continue;
                    string path=Marshal.PtrToStringUni(IntPtr.Add(mem,4));
                    if(!Matches(path))continue;
                    if(match!=null)throw new IOException("Bitte nur eine Steam Frame anschließen.");
                    match=path;
                    var key=new Property{fmt=new Guid("83da6326-97a6-4088-9453-a1923f573b29"),id=102};
                    long value;uint type,bytes;
                    if(SetupDiGetDevicePropertyW(set,ref info,ref key,out type,out value,8,out bytes,0)&&type==16&&bytes==8&&value>0)arrival=value;
                } finally {Marshal.FreeHGlobal(mem);}
            }
        }finally {SetupDiDestroyDeviceInfoList(set);}
        return match;
    }
    byte input,output; SafeFileHandle handle; IntPtr usb;
    internal sealed class Busy : IOException {
        public Busy():base("USB belegt. SideQuest schließen oder „ADB nutzen“ wählen."){}
    }
    internal sealed class Interrupted:IOException {
        internal readonly int Code;
        internal Interrupted(int code):base("USB-Verbindung unterbrochen (Windows "+code+")."){Code=code;}
        internal Interrupted(string reason):base(reason){}
    }
    static void Check(bool good) {
        if(!good)throw new Interrupted(Marshal.GetLastWin32Error());
    }
    internal FrameUsb(string path) {
        if(!Matches(path))throw new IOException("Keine passende Frame.");
        try {
            handle=CreateFile(path,0xc0000000,3,Zero,3,0x40000080,Zero);
            if(handle.IsInvalid||!WinUsb_Initialize(handle,out usb)){
                int error=Marshal.GetLastWin32Error();
                if(error==5||error==32||error==170)throw new Busy();
                throw new Interrupted(error);
            }
            Descriptor d;Check(WinUsb_QueryInterfaceSettings(usb,0,out d));
            if(d.cls!=255||d.sub!=66||d.protocol!=1)throw new IOException("Unerwartete USB-Schnittstelle.");
            for(byte j=0;j<d.endpoints;j++){
                Pipe p; Check(WinUsb_QueryPipe(usb,0,j,out p));
                if(p.type==2){if((p.id&128)==0)output=p.id;else input=p.id;}
            }
            if(input==0||output==0)throw new IOException("USB-Datenkanal fehlt.");
            uint timeout=20000,yes=1;
            Check(WinUsb_SetPipePolicy(usb,input,3,4,ref timeout));
            Check(WinUsb_SetPipePolicy(usb,output,3,4,ref timeout));
            Check(WinUsb_SetPipePolicy(usb,output,1,1,ref yes));
        }catch {Dispose();throw;}
    }
    internal void ReadTimeout(uint ms){Check(WinUsb_SetPipePolicy(usb,input,3,4,ref ms));}
    public void Write(byte[] data) {
#if USB_TRACE
        Restart.Trace("Write "+data.Length);
#endif
        uint n;Check(WinUsb_WritePipe(usb,output,data,(uint)data.Length,out n,Zero));
        if(n!=data.Length)throw new Interrupted("USB-Schreibvorgang unvollständig.");
    }
    public byte[] Read(int count) {
#if USB_TRACE
        Restart.Trace("Read "+count);
#endif
        var result=new byte[count];int pos=0,zeros=0;
        while(pos<count){
            var b=pos==0?result:new byte[count-pos];
            uint n;Check(WinUsb_ReadPipe(usb,input,b,(uint)b.Length,out n,Zero));
            if(n==0&&++zeros>3)throw new Interrupted("Leere USB-Antwort.");
            if(pos!=0)Buffer.BlockCopy(b,0,result,pos,(int)n);pos+=(int)n;
        }
        return result;
    }
    public void Dispose(){if(usb!=Zero){WinUsb_Free(usb);usb=Zero;}if(handle!=null)handle.Dispose();}
}
}
