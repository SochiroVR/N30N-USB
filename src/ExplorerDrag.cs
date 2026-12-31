using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using OleData=System.Runtime.InteropServices.ComTypes.IDataObject;

namespace N30N {
// OLE requests a directory listing, then the stream for each requested index.
// Do not present Frame paths as local files or advertise a move operation.
[ComVisible(true),ClassInterface(ClassInterfaceType.None)]
sealed class ExplorerDrag:OleData,IDisposable {
    [DllImport("shell32.dll",ExactSpelling=true,PreserveSig=false)]
    static extern void SHCreateStdEnumFmtEtc(int count,[In] FORMATETC[] formats,out IEnumFORMATETC list);
    [DllImport("shlwapi.dll",ExactSpelling=true,CharSet=CharSet.Unicode,PreserveSig=false)]
    static extern void SHCreateStreamOnFileEx(string path,uint mode,uint attrs,bool create,IntPtr template,out IntPtr stream);
    [DllImport("kernel32.dll")] static extern IntPtr GlobalAlloc(uint flags,UIntPtr size);
    [DllImport("kernel32.dll")] static extern IntPtr GlobalLock(IntPtr memory);
    [DllImport("kernel32.dll")] static extern bool GlobalUnlock(IntPtr memory);
    [DllImport("kernel32.dll")] static extern IntPtr GlobalFree(IntPtr memory);
    static short Id(string name){return unchecked((short)System.Windows.Forms.DataFormats.GetFormat(name).Id);}
    static readonly short descriptor=Id("FileGroupDescriptorW"),contents=Id("FileContents"),preferred=Id("Preferred DropEffect");
    readonly short marker;
    readonly Func<Item[]> list;
    readonly Action<Item,string,Action> read;
    internal bool Prepared {get{return plan!=null;}}
    Item[] plan;
    volatile bool closed;int serving;
    string staged;
    int stagedIndex=-1;
    internal string Error {get;private set;}
    internal FrameUsb.Interrupted LinkError {get;private set;}
    internal int Streams {get;private set;}
    internal bool Requested {get;private set;}
    internal ExplorerDrag(string markerName,Func<Item[]> listing,Action<Item,string,Action> receive){
        marker=Id(markerName);list=listing;read=receive;
    }
    static FORMATETC Format(short id){
        return new FORMATETC{cfFormat=id,dwAspect=DVASPECT.DVASPECT_CONTENT,lindex=-1,
            tymed=id==contents?TYMED.TYMED_ISTREAM:TYMED.TYMED_HGLOBAL};
    }
    public IEnumFORMATETC EnumFormatEtc(DATADIR direction){
        if(direction!=DATADIR.DATADIR_GET)throw new COMException("DATADIR",unchecked((int)0x80004001));
        var formats=new[]{Format(descriptor),Format(contents),Format(preferred),Format(marker)};
        IEnumFORMATETC result;SHCreateStdEnumFmtEtc(formats.Length,formats,out result);return result;
    }
    public int QueryGetData(ref FORMATETC f){
        short id=f.cfFormat;
        if(closed||(id!=descriptor&&id!=contents&&id!=preferred&&id!=marker))return unchecked((int)0x80040064);
        if((f.tymed&Format(id).tymed)==0)return unchecked((int)0x80040069);
        if(f.dwAspect!=DVASPECT.DVASPECT_CONTENT)return unchecked((int)0x8004006B);
        if(id==contents&&(f.lindex < -1||(plan!=null&&f.lindex>=plan.Length)))return unchecked((int)0x80040068);
        return 0;
    }
    static STGMEDIUM Block(byte[] bytes){
        var h=GlobalAlloc(0x42,(UIntPtr)bytes.Length);
        if(h==IntPtr.Zero)throw new OutOfMemoryException();
        try{
            var p=GlobalLock(h);
            if(p==IntPtr.Zero)throw new OutOfMemoryException();
            try{Marshal.Copy(bytes,0,p,bytes.Length);}finally{GlobalUnlock(h);}
            return new STGMEDIUM{tymed=TYMED.TYMED_HGLOBAL,unionmember=h};
        }catch{GlobalFree(h);throw;}
    }
    void Prepare(){
        if(plan!=null)return;
        var entries=list();
        foreach(var item in entries){
            if(item.Relative.Length>=260)throw new IOException("Pfad für Explorer zu lang. Bitte in die linke Liste ziehen.");
            foreach(var part in item.Relative.Split('/'))Frame.WindowsName(part);
        }
        plan=entries;
    }
    byte[] Descriptors(){
        // FILEGROUPDESCRIPTORW header followed by FILEDESCRIPTORW (592 bytes, both x86 and x64).
        var data=new byte[checked(4+592*plan.Length)];
        using(var writer=new BinaryWriter(new MemoryStream(data),Encoding.Unicode)){
            writer.Write(plan.Length);
            for(int i=0;i<plan.Length;i++){
                var item=plan[i];int start=4+592*i;
                writer.BaseStream.Position=start;
                writer.Write(0x80004004u|(item.Folder?0u:0x40u)); // Unicode, progress, attributes, optional size
                writer.BaseStream.Position=start+36;
                writer.Write(item.Folder?16:128);
                writer.BaseStream.Position=start+64;
                writer.Write((uint)(item.Size>>32));writer.Write((uint)item.Size);
                writer.Write(Encoding.Unicode.GetBytes(item.Relative.Replace('/','\\')));
            }
        }
        return data;
    }
    void Clean(){
        if(staged==null)return;
        File.Delete(staged);staged=null;stagedIndex=-1;
    }
    STGMEDIUM Stream(int index){
        if(index<0||index>=plan.Length||plan[index].Folder)throw new COMException("Index",unchecked((int)0x80040068));
        if(index!=stagedIndex){
            Clean();
            string tmp=Path.Combine(Frame.SafeLocal(Path.GetTempPath()),"N30N-"+Guid.NewGuid().ToString("N")+".part");
            read(plan[index],tmp,()=>staged=tmp);
            stagedIndex=index;
        }
        IntPtr pointer;
        SHCreateStreamOnFileEx(staged,0x20,0,false,IntPtr.Zero,out pointer);
        Streams++;
        return new STGMEDIUM{tymed=TYMED.TYMED_ISTREAM,unionmember=pointer};
    }
    public void GetData(ref FORMATETC f,out STGMEDIUM result){
        result=default(STGMEDIUM);
        int check=QueryGetData(ref f);if(check<0)Marshal.ThrowExceptionForHR(check);
        if(f.cfFormat==preferred||f.cfFormat==marker){result=Block(BitConverter.GetBytes(1));return;}
        if(Error!=null||Interlocked.Exchange(ref serving,1)!=0)throw new COMException("Übertragung nicht verfügbar.",unchecked((int)0x80004005));
        try{
            Prepare();
            if(f.cfFormat==descriptor){result=Block(Descriptors());return;}
            Requested=true;result=Stream(f.lindex);
        }catch(COMException ex)when(ex.ErrorCode==unchecked((int)0x80040068)){throw;}
        catch(OperationCanceledException){Error="Übertragung abgebrochen.";throw new COMException(Error,unchecked((int)0x800704C7));}
        catch(Exception ex){LinkError=ex as FrameUsb.Interrupted;Error=ex.Message;throw new COMException(Error,unchecked((int)0x80004005));}
        finally{Interlocked.Exchange(ref serving,0);}
    }
    public void Dispose(){
        closed=true;
        try{Clean();}catch(IOException){Error="Temporäre Datei noch in Benutzung: "+staged;}
        catch(UnauthorizedAccessException){Error="Temporäre Datei konnte nicht entfernt werden: "+staged;}
    }
    public void GetDataHere(ref FORMATETC f,ref STGMEDIUM m){throw new COMException("GetDataHere",unchecked((int)0x80040069));}
    public int GetCanonicalFormatEtc(ref FORMATETC f,out FORMATETC output){output=f;output.ptd=IntPtr.Zero;return 0x40130;}
    public void SetData(ref FORMATETC f,ref STGMEDIUM m,bool release){throw new COMException("Read-only",unchecked((int)0x80004001));}
    public int DAdvise(ref FORMATETC f,ADVF flags,IAdviseSink sink,out int connection){connection=0;return unchecked((int)0x80040003);}
    public void DUnadvise(int connection){throw new COMException("DUnadvise",unchecked((int)0x80040003));}
    public int EnumDAdvise(out IEnumSTATDATA e){e=null;return unchecked((int)0x80040003);}
}
}
