using System;
using System.IO;
using System.Security.Cryptography;

namespace N30N {
// The Frame keeps its transport alive when our WinUSB handle is closed.
// Only continue a verified, cleanly closed connection on the same USB arrival.
sealed class UsbSession : IDisposable {
    readonly string token;
    FileStream state;
    internal readonly bool Resume;
    internal readonly uint MaxPayload,ChannelId;

    internal UsbSession(string folder,string path,long arrival){
        Directory.CreateDirectory(folder);
        try{state=new FileStream(Path.Combine(folder,"connection-v1.txt"),FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);}
        catch(IOException e){
            if((e.HResult&65535)==32)throw new IOException("N30N USB ist bereits mit der Frame beschäftigt.",e);
            throw;
        }
        try {
            if(arrival>0){
                using(var hash=SHA256.Create())
                    token=Convert.ToBase64String(hash.ComputeHash(Bytes.Text(path+"|"+arrival+"|"+System.Diagnostics.Process.GetCurrentProcess().SessionId)));
                if(state.Length>0&&state.Length<=128){
                    var data=new byte[(int)state.Length];
                    if(state.Read(data,0,data.Length)==data.Length){
                        var fields=System.Text.Encoding.ASCII.GetString(data).Split(' ');
                        Resume=fields.Length==3&&fields[0]==token&&uint.TryParse(fields[1],out ChannelId)&&ChannelId>0&&ChannelId<0xff000000
                            &&uint.TryParse(fields[2],out MaxPayload)&&MaxPayload>=4096&&MaxPayload<=262144;
                    }
                }
            }
            state.SetLength(0);
        }catch{Dispose();throw;}
    }
    internal void Finish(bool verified,uint id,uint size){
        if(state==null)return;
        try{
            if(verified&&token!=null){
                var data=Bytes.Text(token+" "+id+" "+size);
                state.Position=0;state.Write(data,0,data.Length);state.Flush();
            }
        }catch(IOException){}finally{Dispose();}
    }
    public void Dispose(){if(state!=null){state.Dispose();state=null;}}

    internal static Frame Open(Action<string> hint){
        string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"N30N","USB");
        for(int attempt=0;;attempt++){
            long arrival;string path=FrameUsb.Find(out arrival);
            if(path==null)throw new FrameUsb.Interrupted("Windows meldet keine Frame am USB-Anschluss.");
            var session=new UsbSession(folder,path,arrival);
            FrameUsb usb=null;
            try{
                usb=new FrameUsb(path);
                long current;
                if(FrameUsb.Find(out current)!=path||current!=arrival)
                    throw new FrameUsb.Interrupted("USB-Verbindung hat sich geändert.");
#if USB_TRACE
                Restart.Trace("USB "+arrival+(session.Resume?" Fortsetzung ab "+session.ChannelId:" Anmeldung"));
#endif
                if(session.Resume)usb.ReadTimeout(3000);
                var direct=new Direct(usb,hint,session);
                var frame=new Frame(direct);
                if(session.Resume)usb.ReadTimeout(20000);
                direct.Verified();
                return frame;
            }catch(FrameUsb.Interrupted e) when(session.Resume&&attempt==0&&(e.Code==121||e.Code==1460)){
                // The device forgot its side of the session. Reconnect normally once.
                if(usb!=null)usb.Dispose();
                session.Dispose();
            }catch{
                if(usb!=null)usb.Dispose();
                session.Dispose();throw;
            }
        }
    }
}
}
