using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Security.Cryptography;
using System.Windows.Forms;
using System.Diagnostics;
using Ole=System.Runtime.InteropServices.ComTypes;
using System.Runtime.InteropServices;
using System.Drawing;
using System.Collections.Generic;
namespace N30N {
sealed class Peer:IWire {
    readonly Queue<byte[]> replies=new Queue<byte[]>();
    readonly string root;
    byte[] pending,acc=new byte[0];uint local;bool sync;
    string dest;FileStream output;
    public bool Corrupt,Deny,WrongDevice,BadHeader,ExistingDuring,RejectWrite;
    public int Blocks,Logins;
    internal uint LastChannel {get{return local;}}
    internal Peer(string folder){root=folder;}
    void Reply(string cmd,uint a,uint b,byte[] buf=null){
        buf=buf??new byte[0];uint id=Bytes.Tag(cmd);
        replies.Enqueue(Bytes.Words(id,a,b,(uint)buf.Length,(uint)buf.Sum(x=>(int)x),BadHeader?0:~id));
        if(buf.Length!=0)replies.Enqueue(buf);
    }
    void Data(byte[] bytes){Reply("WRTE",35,local,bytes);}
    public byte[] Read(int n){
        if(replies.Count==0)throw new Exception("Test peer: unexpected read");
        var b=replies.Dequeue();if(b.Length!=n)throw new Exception("Incorrect packet length");return b;
    }
    public void Write(byte[] data){
        if(pending==null){
            if(data.Length!=24)throw new Exception("Test peer: invalid header");
            pending=data;if(BitConverter.ToUInt32(pending,12)!=0)return;
            data=new byte[0];
        }
        byte[] h=pending;pending=null;
        if(BitConverter.ToUInt32(h,12)!=data.Length||BitConverter.ToUInt32(h,16)!=data.Sum(b=>(int)b)||BitConverter.ToUInt32(h,0)!=~BitConverter.ToUInt32(h,20))throw new Exception("Invalid outbound message");
        string op=Encoding.ASCII.GetString(h,0,4);
        switch(op){
            case "CNXN":Logins++;Reply("CNXN",0x01000000,4096,Bytes.Text("device::\0"));break;
            case "OPEN":
                local=BitConverter.ToUInt32(h,4);
                string name=Bytes.Utf.GetString(data).TrimEnd('\0');
                sync=name=="sync:";
                Reply("OKAY",35,local);
                if(!sync){
                    if(!name.StartsWith("shell:"))throw new Exception("Unknown service");
                    string s=Shell(name.Substring(6));if(s.Length>0)Data(Bytes.Text(s));
                    Reply("CLSE",35,local);
                }
                break;
            case "WRTE":
                if(!sync||data.Length>4096)throw new Exception("Invalid sync chunk");
                Reply("OKAY",35,local);
                acc=Bytes.Join(acc,data);
                while(acc.Length>=8){
                    string type=Encoding.ASCII.GetString(acc,0,4);
                    int n=type=="DONE"||type=="QUIT"?0:BitConverter.ToInt32(acc,4);
                    if(n>65536)throw new Exception("Too large");
                    if(acc.Length<n+8)break;
                    if(type=="RECV"){
                        string userPath=Bytes.Utf.GetString(acc,8,n);
                        if(!userPath.StartsWith(Frame.Home+"/"))throw new Exception("Test path outside Home");
                        dest=Path.GetFullPath(Path.Combine(root,userPath.Substring(Frame.Home.Length+1)));
                        if(!dest.StartsWith(root+"\\"))throw new Exception("Outside simulated home");
                        byte[] file=File.ReadAllBytes(dest);
                        if(Corrupt&&file.Length>0)file[0]^=1;
                        using(var memory=new MemoryStream()){
                            using(var writer=new BinaryWriter(memory)){
                                for(int j=0;j<file.Length;j+=65536){
                                    int count=Math.Min(file.Length-j,65536);
                                    writer.Write(Bytes.Text("DATA"));writer.Write(count);writer.Write(file,j,count);
                                }
                                writer.Write(Bytes.Text("DONE"));writer.Write(0);
                                var body=memory.ToArray();
                                Data(body.Take(3).ToArray());
                                for(int x=3;x<body.Length;x+=1937)Data(body.Skip(x).Take(1937).ToArray());
                            }
                        }
                    }else if(type=="SEND"){
                        var spec=Bytes.Utf.GetString(acc,8,n);
                        if(!spec.EndsWith(",33188")||!spec.StartsWith(Frame.Home+"/"))throw new Exception("Bad file specification");
                        dest=Path.GetFullPath(Path.Combine(root,spec.Substring(Frame.Home.Length+1,spec.Length-6-Frame.Home.Length-1)));
                        if(!dest.StartsWith(root+"\\")||!dest.EndsWith("\\upload"))throw new Exception("Unexpected destination");
                        output=File.Open(dest,FileMode.CreateNew);
                    }else if(type=="DATA"){Blocks++;output.Write(acc,8,n);}
                    else if(type=="DONE"){
                        output.Close();output=null;
                        if(Corrupt)File.AppendAllText(dest,"!");
                        if(ExistingDuring)File.WriteAllText(Path.Combine(Directory.GetParent(dest).Parent.FullName,"race.txt"),"mine");
                        Data(Bytes.Text(RejectWrite?"FA":"OK"));Data(Bytes.Join(Bytes.Text(RejectWrite?"IL":"AY"),Bytes.Words(0)));
                    }else if(type!="QUIT")throw new Exception("Invalid sync operation "+type);
                    acc=acc.Skip(n+8).ToArray();
                }
                break;
            case "OKAY":break;
            case "CLSE":if(sync){if(output!=null){output.Close();output=null;}Reply("CLSE",35,local);sync=false;acc=new byte[0];}break;
            default:throw new Exception("Unknown command "+op);
        }
    }
    string Shell(string cmd){
        if(cmd.StartsWith("test \"$(id"))return WrongDevice?"":"FRAME_OK";
        if(!cmd.StartsWith("umask 077; cd /home/steamos || exit 1; "))throw new Exception("Outside home");
        if(Deny)return "";
        cmd=cmd.Replace("umask 077; cd /home/steamos || exit 1; ","");
        string hex="";
        if(cmd.Contains("sha256sum <")){
            using(var h=SHA256.Create())hex=BitConverter.ToString(h.ComputeHash(File.ReadAllBytes(dest))).Replace("-","").ToLowerInvariant();
        }
        var sh=Environment.GetEnvironmentVariable("N30N_TEST_SHELL");
        var psi=new ProcessStartInfo(sh,"-s"){WorkingDirectory=root,RedirectStandardInput=true,RedirectStandardOutput=true,RedirectStandardError=true,
            UseShellExecute=false,CreateNoWindow=true,StandardOutputEncoding=Bytes.Utf};
        psi.EnvironmentVariables["LC_ALL"]="en_US.UTF-8";
        using(var proc=Process.Start(psi)){
            string line="PATH=/usr/bin:$PATH\nsha256sum(){ printf '"+hex+"  -\\n'; }\nln(){ test \"$1\" = -T && (set -C; cat < \"$2\" > \"$3\"); }\n"+cmd+"\n";
            var bytes=Bytes.Text(line);proc.StandardInput.BaseStream.Write(bytes,0,bytes.Length);proc.StandardInput.Close();
            var stdout=proc.StandardOutput.ReadToEnd();var err=proc.StandardError.ReadToEnd();proc.WaitForExit();
            if(err.Length>0)throw new Exception(cmd+" -> "+err);
            return stdout;
        }
    }
    public void Dispose(){if(output!=null)output.Dispose();}
}
static class Test {
    [ComImport,Guid("00000122-0000-0000-C000-000000000046"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IDropTarget {
        void DragEnter(System.Runtime.InteropServices.ComTypes.IDataObject source,int state,long point,ref int effect);
        void DragOver(int state,long point,ref int effect);
        void DragLeave();
        void Drop(System.Runtime.InteropServices.ComTypes.IDataObject source,int state,long point,ref int effect);
    }
    static void ShellCopy(ExplorerDrag data,string path){
        Guid iid=typeof(WindowsShell.IShellItem).GUID;
        WindowsShell.IShellItem folder;WindowsShell.SHCreateItemFromParsingName(path,IntPtr.Zero,ref iid,out folder);
        IntPtr raw=IntPtr.Zero;IDropTarget target=null;
        try{
            var handler=new Guid("3981E225-F559-11D3-8E3A-00C04F6837D5");
            var type=typeof(IDropTarget).GUID;
            folder.BindToHandler(IntPtr.Zero,ref handler,ref type,out raw);
            target=(IDropTarget)Marshal.GetObjectForIUnknown(raw);
            int effect=1;
            target.DragEnter(data,1,0,ref effect);
            if(effect!=1)target.DragLeave();
            Check(effect==1,"native Windows folder accepts copy");
            effect=1;target.Drop(data,0,0,ref effect);
            Console.WriteLine("Shell effect "+effect+" streams "+data.Streams+" error "+data.Error);
            Check(effect==1&&data.Error==null,"native shell processes drop");
        }finally{
            if(target!=null)Marshal.ReleaseComObject(target);
            if(raw!=IntPtr.Zero)Marshal.Release(raw);
            Marshal.ReleaseComObject(folder);
        }
    }
    static int checks;
    static void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;Console.WriteLine("OK "+name);}
    static void Fails(Action work,string name){
        try{work();}catch(IOException){Check(true,name);return;}throw new Exception("Expected failure: "+name);
    }
    static async System.Threading.Tasks.Task Spin(Window w){
        var watch=Stopwatch.StartNew();
        while(w.Running){await System.Threading.Tasks.Task.Delay(10);if(watch.ElapsedMilliseconds>30000)throw new Exception("UI timeout");}
        
    }
    [System.Runtime.InteropServices.DllImport("dwmapi.dll")]
    static extern int DwmGetWindowAttribute(IntPtr handle,int attr,out int value,int size);
    internal static void CheckLayout(Window w){
        Check(new[]{w.LeftPane,w.RightPane}.All(p=>!p.Visible||p.ClientSize.Height==p.Height),"no horizontal scrolling");
        var controls=w.Controls.Cast<Control>().Where(c=>c.Visible).ToArray();
        Check(controls.All(c=>w.ClientRectangle.Contains(c.Bounds)&&!controls.Any(d=>c!=d&&c.Bounds.IntersectsWith(d.Bounds))),"no overlap and full window containment");
    }
    internal static void Shot(Window w,string file){
        Console.WriteLine(file+" list widths "+string.Join(" | ",new[]{w.LeftPane,w.RightPane}.Select(x=>x.Width+" client "+x.ClientSize+" cols "+x.Columns[0].Width+"+"+x.Columns[1].Width)));
        var saved=w.Controls.OfType<Label>().ToDictionary(l=>l,l=>l.Text);
        foreach(var label in saved.Keys){
            if(label.Text.StartsWith(Path.GetTempPath(),StringComparison.OrdinalIgnoreCase))label.Text=@"C:\N30N\USB-Test";
            if(label.Text.StartsWith("●   Frame verbunden"))label.Text="●   Simulation";
            if(label.Text.StartsWith("USB direkt"))label.Text="Beispielordner   ·   Keine Brille angeschlossen";
        }
        Console.WriteLine(file+" UI "+string.Join(" | ",w.Controls.OfType<Button>().Where(c=>c.Visible).Select(c=>c.Text))); w.Refresh();using(var b=new Bitmap(w.Width,w.Height)){w.DrawToBitmap(b,new Rectangle(0,0,b.Width,b.Height));var loc=w.PointToScreen(Point.Empty);
        using(var contents=b.Clone(new Rectangle(loc.X-w.Left,loc.Y-w.Top,w.ClientSize.Width,w.ClientSize.Height),b.PixelFormat))
            contents.Save("qa/"+file+".png",System.Drawing.Imaging.ImageFormat.Png);}
        foreach(var pair in saved)pair.Key.Text=pair.Value;
    }
    static void MainCore(string dir){
        Language.FileName=Path.Combine(dir,"Preferences","language.txt");
        Check(Language.Resolve("","ja")=="en"&&Language.Resolve("ru","zh")=="ru","unsupported locale and explicit override");
        Check(Language.Codes.All(code=>Language.Resolve("",code)==code),"automatic Windows language selection");
        string home=Directory.CreateDirectory(Path.Combine(dir,"home")).FullName;
        string folder=Directory.CreateDirectory(Path.Combine(dir,"Bilder ' Sommer")).FullName;
        var sub=Directory.CreateDirectory(Path.Combine(folder,"Grüße & Meer")).FullName;
        var file=Path.Combine(sub,"Datei $HOME (1).bin");var data=new byte[150123];new Random(20).NextBytes(data);File.WriteAllBytes(file,data);
        var zero=Path.Combine(dir,"leer.txt");File.WriteAllBytes(zero,new byte[0]);
        var token=CancellationToken.None;
        Check(FrameUsb.Matches(@"\\?\USB#VID_28DE&PID_2460&MI_02#frame")&&!FrameUsb.Matches(@"\\?\USB#VID_1234&PID_2460&MI_02#frame"),"USB device selection");
        Check(Local.Select("frame device usb:1 transport_id:5")=="host:transport-id:5","select only named transport");
        Fails(()=>Local.Select("emulator-5554 device transport_id:1"),"ignore emulator");
        Fails(()=>Local.Select("frame device transport_id:4\nframe device transport_id:2"),"ambiguous transport");
        Fails(()=>new Direct(new Peer(home){BadHeader=true},s=>{}),"bad header");
        Fails(()=>new Frame(new Direct(new Peer(home){WrongDevice=true},s=>{})),"reject non-Frame");
        foreach(var n in new[]{"","a/../etc","/root","./file","a//b","a\\b","foo\nbar"})Fails(()=>Frame.Validate(n),"invalid path");
        using(var rsa=new RSACryptoServiceProvider(2048)){
            rsa.PersistKeyInCsp=false;
            var blob=DeviceKey.Encode(rsa.ExportParameters(false));
            Check(Convert.FromBase64String(Encoding.ASCII.GetString(blob).Split(' ')[0]).Length==524,"ADB public key serialization");
        }
        string cache=Path.Combine(dir,"session");
        var first=new UsbSession(cache,"frame",100);
        Check(!first.Resume,"new attachment uses normal login");
        Fails(()=>new UsbSession(cache,"frame",100),"exclude concurrent direct access");
        var peer=new Peer(home);
        var normal=new Direct(peer,s=>{},first);
        using(var f=new Frame(normal)){normal.Verified();}
        Check(peer.Logins==1&&peer.LastChannel==1,"first session verified");
        var same=new UsbSession(cache,"frame",100);
        Check(same.Resume&&same.MaxPayload==4096&&same.ChannelId==1,"same Windows arrival resumes negotiated channel");
        var next=new Direct(peer,s=>{},same);
        using(var f=new Frame(next)){next.Verified();}
        Check(peer.Logins==1&&peer.LastChannel==2,"reopened Frame validated without new handshake");
        var newer=new UsbSession(cache,"frame",101);
        Check(!newer.Resume,"physical replug needs full login");
        newer.Finish(true,2,4096);
        var other=new UsbSession(cache,"other",101);
        Check(!other.Resume,"different device cannot resume");
        other.Finish(true,3,4096);
        var unknown=new UsbSession(cache,"other",0);
        Check(!unknown.Resume,"unknown arrival never resumes");
        unknown.Finish(true,4,4096);
        var unverified=new UsbSession(cache,"frame",100);
        Fails(()=>new Frame(new Direct(new Peer(home){WrongDevice=true},s=>{},unverified)),"invalid Frame rejected on session open");
        using(var rejected=new UsbSession(cache,"frame",100))Check(!rejected.Resume,"failed identification does not produce session");
        File.WriteAllText(Path.Combine(cache,"connection-v1.txt"),"invalid");
        using(var corrupt=new UsbSession(cache,"frame",100))Check(!corrupt.Resume,"corrupt state discarded");
        var p=new Peer(home);
        using(var f=new Frame(new Direct(p,s=>{}))){
            var items=Plan.Build(new[]{folder,zero},token);var rep=new Report();
            Action<Item,long,bool> noop=(i,n,c)=>{};
            f.Transfer("Downloads",items,rep,noop,token);
            var dst=Path.Combine(home,"Downloads");
            Check(File.ReadAllBytes(Path.Combine(dst,"Bilder ' Sommer","Grüße & Meer",Path.GetFileName(file))).SequenceEqual(data),"nested folders, Unicode, spaces, apostrophes, multi-block transfer");
            Check(File.ReadAllBytes(Path.Combine(dst,"leer.txt")).Length==0&&rep.Good==2&&p.Blocks==3,"zero-length file and report");
            Check(f.Folders("Downloads").Contains("Bilder ' Sommer"),"folder browser");
            var injection=Path.Combine(dir,"$(touch UNEXPECTED).txt"); File.WriteAllText(injection,"nur Text");
            f.Transfer("Downloads",Plan.Build(new[]{injection},token),new Report(),noop,token);
            Check(File.Exists(Path.Combine(dst,Path.GetFileName(injection)))&&!File.Exists(Path.Combine(dst,"UNEXPECTED")),"special characters treated literally");
            var empty=Directory.CreateDirectory(Path.Combine(dir,"Leerer Ordner")).FullName;
            f.Transfer("Downloads",Plan.Build(new[]{empty},token),new Report(),noop,token);
            Check(Directory.Exists(Path.Combine(dst,"Leerer Ordner")),"empty folder");
            Check(!f.Folders("").Any(x=>x.StartsWith(".")),"hide dot folders");
            File.WriteAllText(zero,"changed");var dup=new Report();
            f.Transfer("Downloads",Plan.Build(new[]{zero},token),dup,noop,token);
            Check(dup.Skipped==1&&new FileInfo(Path.Combine(dst,"leer.txt")).Length==0,"skip existing");
            p.Corrupt=true;
            Fails(()=>f.Transfer("Bad",Plan.Build(new[]{zero},token),new Report(),noop,token),"bad hash rejected");
            Check(!Directory.EnumerateFileSystemEntries(Path.Combine(home,"Bad")).Any(),"corrupt staging removed");
            p.Corrupt=false;p.RejectWrite=true;
            Fails(()=>f.Transfer("Bad",Plan.Build(new[]{zero},token),new Report(),noop,token),"device refuses upload");
            p.RejectWrite=false;p.ExistingDuring=true;
            var race=Path.Combine(dir,"race.txt");File.WriteAllText(race,"incoming");var clash=new Report();
            f.Transfer("Downloads",Plan.Build(new[]{race},token),clash,noop,token);p.ExistingDuring=false;
            Check(clash.Skipped==1&&File.ReadAllText(Path.Combine(dst,"race.txt"))=="mine","racing writer preserved");
            using(var cancel=new CancellationTokenSource()){
                try {f.Transfer("Cancel",Plan.Build(new[]{file},token),new Report(),(i,n,c)=>{if(n>0)cancel.Cancel();},cancel.Token);throw new Exception("missing cancellation");}
                catch(OperationCanceledException){Check(!Directory.EnumerateFileSystemEntries(Path.Combine(home,"Cancel")).Any(),"cancel cleans up");}
            }
            var local=Directory.CreateDirectory(Path.Combine(dir,"PC-Test")).FullName;
            var rows=f.Browse("Downloads");
            var marked=rows.Where(x=>x.Relative=="leer.txt"||x.Relative=="Bilder ' Sommer").ToArray();
            var download=f.DownloadPlan(marked,token);var saved=new Report();
            f.Receive(local,download,saved,noop,token);
            Check(saved.Good==2&&File.ReadAllBytes(Path.Combine(local,"Bilder ' Sommer","Grüße & Meer",Path.GetFileName(file))).SequenceEqual(data),"Frame to PC recursive, fragmented RECV, Unicode and zero bytes");
            var second=new Report();
            File.WriteAllText(Path.Combine(local,"leer.txt"),"original");
            f.Receive(local,download,second,noop,token);
            Check(second.Skipped==2&&File.ReadAllText(Path.Combine(local,"leer.txt"))=="original","preserve existing PC files");
            foreach(string x in new[]{"CON.txt","nul","../evil","x:y","aux","test.","a\\b","x ","COM1.zip"})Fails(()=>Frame.WindowsName(x),"reject unsafe Windows name");
            var bad=Directory.CreateDirectory(Path.Combine(dir,"BadPC")).FullName;
            var single=new[]{rows.Single(x=>x.Relative=="race.txt")};
            p.Corrupt=true;Fails(()=>f.Receive(bad,f.DownloadPlan(single,token),new Report(),noop,token),"bad reverse hash");
            Check(!Directory.EnumerateFileSystemEntries(bad).Any(),"reject corrupt download and clean up");
            var fmt=new Ole.FORMATETC{cfFormat=unchecked((short)DataFormats.GetFormat("FileContents").Id),dwAspect=Ole.DVASPECT.DVASPECT_CONTENT,tymed=Ole.TYMED.TYMED_ISTREAM,lindex=0};
            string tmpExplorer=null;
            foreach(bool corrupt in new[]{true,false}){
                p.Corrupt=corrupt;tmpExplorer=null;
                using(var cancelled=new CancellationTokenSource())
                using(var bundle=new ExplorerDrag("N30N.Simulation",()=>single,(it,tmp,created)=>{
                    tmpExplorer=tmp;
                    f.Pull(it,tmp,(entry,count,verify)=>{if(!corrupt&&count>0)cancelled.Cancel();},cancelled.Token,created);
                })){
                    var formats=bundle.EnumFormatEtc(Ole.DATADIR.DATADIR_GET);
                    var itemsOut=new Ole.FORMATETC[4];var n=new int[1];
                    Check(formats.Next(4,itemsOut,n)==0&&n[0]==4&&itemsOut[1].cfFormat==fmt.cfFormat,"enumerate virtual shell formats");
                    Marshal.ReleaseComObject(formats);
                    Check(bundle.QueryGetData(ref fmt)==0&&tmpExplorer==null&&!bundle.Prepared,"format query reads no payload");
                    Ole.STGMEDIUM output;
                    try{bundle.GetData(ref fmt,out output);throw new Exception("incomplete stream accepted");}
                    catch(COMException){Check(bundle.Streams==0&&bundle.Error!=null&&tmpExplorer!=null,corrupt?"hash mismatch blocks Explorer":"cancellation blocks Explorer");}
                }
                Check(!File.Exists(tmpExplorer),"remove Explorer staging after failure");
            }
            p.Corrupt=false;
            using(var cancel=new CancellationTokenSource()){
                try {f.Receive(bad,f.DownloadPlan(single,token),new Report(),(i,n,c)=>{if(n>0)cancel.Cancel();},cancel.Token);throw new Exception("missing cancellation");}
                catch(OperationCanceledException){Check(!Directory.EnumerateFileSystemEntries(bad).Any(),"cancel cleans up PC");}
            }
            string pcFile=Path.Combine(bad,"race.txt"),onFrame=Path.Combine(dst,"race.txt");
            File.WriteAllText(pcFile,"PC original");
            var pcPlan=f.DownloadPlan(single,token);var upPlan=Plan.Build(new[]{race},token);
            var skip=new Report();int asks=0;
            f.Transfer("Downloads",upPlan,skip,noop,token,path=>{asks++;return false;});
            f.Receive(bad,pcPlan,skip,noop,token,path=>{asks++;return false;});
            Check(asks==2&&skip.Skipped==2&&File.ReadAllText(onFrame)=="mine"&&File.ReadAllText(pcFile)=="PC original","both directions ask and respect skip");
            p.Corrupt=true;
            Fails(()=>f.Transfer("Downloads",upPlan,new Report(),noop,token,path=>true),"bad upload never replaces");
            Fails(()=>f.Receive(bad,pcPlan,new Report(),noop,token,path=>true),"bad download never replaces");
            Check(File.ReadAllText(onFrame)=="mine"&&File.ReadAllText(pcFile)=="PC original","both originals survive broken transfer");
            p.Corrupt=false;
            var replaced=new Report();
            f.Receive(bad,pcPlan,replaced,noop,token,path=>path==pcFile);
            f.Transfer("Downloads",upPlan,replaced,noop,token,path=>path=="/home/steamos/Downloads/race.txt");
            Check(replaced.Replaced==2&&File.ReadAllText(onFrame)=="incoming"&&File.ReadAllText(pcFile)=="mine","both directions replace only after consent");
            var changed=f.DownloadPlan(f.Browse("Downloads").Where(x=>x.Relative=="race.txt").ToArray(),token);
            Fails(()=>f.Receive(bad,changed,new Report(),noop,token,path=>{File.WriteAllText(pcFile,"new pc content");return true;}),"changing PC target protected");
            Fails(()=>f.Transfer("Downloads",upPlan,new Report(),noop,token,path=>{File.WriteAllText(onFrame,"new remote content");return true;}),"changing Frame target protected");
            Check(File.ReadAllText(onFrame)=="new remote content"&&File.ReadAllText(pcFile)=="new pc content","retain changed destinations");
            foreach(string invalid in new[]{".","..","A/B","A\\B",".N30N-Papierkorb","con"," "})
                Fails(()=>Frame.NewFolder(f,"Downloads",invalid),"block invalid folder "+invalid);
            foreach(bool remote in new[]{false,true}){
                Frame dev=remote?f:null;string rootPath=remote?dst:bad,place=remote?"Downloads":bad;
                var entry=new[]{new Item{Relative="race.txt"}};
                Frame.Recycle(dev,place,entry,false);
                var latest=Frame.Latest(dev,place);
                var visible=Path.Combine(rootPath,"race.txt");
                Check(!File.Exists(visible)&&latest.Value.Length==1,"recycle a file "+remote);
                File.WriteAllText(visible,"unrelated");
                Fails(()=>Frame.Recycle(dev,place,latest.Value,true,latest.Key),"no restore overwrite "+remote);
                Check(File.ReadAllText(visible)=="unrelated","preserve restore conflict "+remote);
                File.Move(visible,Path.Combine(rootPath,"unrelated.txt"));
                Frame.Recycle(dev,place,latest.Value,true,latest.Key);
                Check(File.ReadAllText(visible).StartsWith("new "),"restore file "+remote);
                Frame.NewFolder(dev,place,"Grüße ' &");
                Fails(()=>Frame.NewFolder(dev,place,"Grüße ' &"),"duplicate folder "+remote);
            }
            Check(!Plan.Build(new[]{bad},token).Any(it=>it.Relative.Contains(Frame.Bin)),"exclude trash from uploads");
            p.Deny=true;Fails(()=>f.Transfer("No",Plan.Build(new[]{zero},token),new Report(),noop,token),"unwritable directory");
        }
        var localUI=Directory.CreateDirectory(Path.Combine(dir,"PC")).FullName;
        Directory.CreateDirectory(Path.Combine(localUI,"Mods"));
        File.WriteAllText(Path.Combine(localUI,"Notizen.txt"),"Quelle");
        File.WriteAllText(Path.Combine(localUI,"Anleitung.txt"),"Anleitung");
        var demo=Directory.CreateDirectory(Path.Combine(home,"Games","Heroic","AlienIsolation")).FullName;
        Directory.CreateDirectory(Path.Combine(demo,"DATA"));
        Directory.CreateDirectory(Path.Combine(demo,"Extras"));
        File.WriteAllText(Path.Combine(demo,"mothervr.json"),"Testdatei");
        File.WriteAllText(Path.Combine(demo,"Screenshot.txt"),"Demo");
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);Control.CheckForIllegalCrossThreadCalls=true;Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
        using(var w=new Window((x,h)=>new Frame(new Direct(new Peer(home),h)),false,localUI)){
            w.StartPosition=FormStartPosition.Manual;w.Location=new Point(-16000,-16000);w.ShowInTaskbar=false;
            Exception failure=null; w.Shown+=async (sender,ev)=>{try {await System.Threading.Tasks.Task.Delay(50);Shot(w,"Offline");
            var site=w.Controls.OfType<LinkLabel>().Single();
            Check(w.TestUrl==null&&site.Visible&&site.TabStop,"optional site link without automatic launch");
            Check(site.Text.Substring(site.LinkArea.Start,site.LinkArea.Length)=="n30n-gaming.de","only domain is clickable");
            ((IButtonControl)site).PerformClick();
            Check(w.TestUrl=="https://n30n-gaming.de/","site activation uses plain HTTPS URL");
            int dark;int hr=DwmGetWindowAttribute(w.Handle,20,out dark,4);
            Console.WriteLine("DWM readback="+hr+" dark="+dark+" Windows dark="+SystemWindow.DarkMode());
            if(hr==0)Check((dark==1)==SystemWindow.DarkMode(),"native title matches system app theme");
            Check(w.MaximizeBox&&w.MinimizeBox&&w.FormBorderStyle==FormBorderStyle.Sizable,"sizeable native window");
            Check(!w.RightPane.Visible&&w.Controls.OfType<Label>().Any(l=>l.Visible&&l.Bounds==w.RightPane.Bounds&&l.BackColor==Looks.Pane),"offline pane filled");
            Check(WindowsShell.Folder(IntPtr.Zero,localUI,"Ordner","OK")==localUI,"Windows folder picker configuration and shell path");
            var original=w.Size;var list=w.LeftPane.Size;
            w.Size=w.MinimumSize;Shot(w,"Klein");
            Check(w.LeftPane.Width<list.Width&&w.LeftPane.Height<list.Height&&w.LeftPane.Height>100,"shrink lists");
            CheckLayout(w);
            w.Size=new Size(original.Width+320,original.Height+230);Shot(w,"Gross");
            Check(w.LeftPane.Width>list.Width&&w.LeftPane.Height>list.Height,"grow lists");
            CheckLayout(w);
            w.Size=original;Check(w.LeftPane.Size==list,"restore size");w.Connect(false);await Spin(w);
            Check(w.IsConnected,"simulated UI connect");Shot(w,"Ready");
            var strings=typeof(W).GetProperties(System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static);
            var priorNames=w.RightPane.Items.Cast<ListViewItem>().Select(row=>row.Text).ToArray();
            w.LeftPane.Items[0].Selected=true;
            var selected=w.LeftPane.Items[0].Text;
            var languages=new HashSet<string>();
            foreach(string code in Language.Codes){
                w.SelectLanguage(code);
                Check(Language.Code==code&&Language.Read()==code&&languages.Add(w.Text),"language and saved preference "+code);
                Check(strings.Length>=190&&strings.All(prop=>!string.IsNullOrWhiteSpace((string)prop.GetValue(null,null)))&&
                      Window.HelpText.Contains("LIZENZ.txt")&&Window.HelpText.Contains("SHA-256")&&Window.HelpText.Contains(Frame.Bin),"translations and help "+code);
                Check(w.IsConnected&&w.LeftPane.SelectedItems.Count==1&&w.LeftPane.SelectedItems[0].Text==selected&&
                    priorNames.SequenceEqual(w.RightPane.Items.Cast<ListViewItem>().Select(row=>row.Text)),"preserve USB, selection and file names "+code);
                Check(w.Controls.OfType<Button>().Any(b=>b.Text==W.PickFiles)&&site.Text.Substring(site.LinkArea.Start,site.LinkArea.Length)=="n30n-gaming.de","translated picker and site link "+code);
                CheckLayout(w);
                w.Size=w.MinimumSize;CheckLayout(w);
                Shot(w,"Sprache-"+code);w.Size=original;
            }
            w.LeftPane.SelectedItems.Clear();w.SelectLanguage("");
            Check(Language.Read()==""&&Language.Code==Language.Resolve("",System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName),"restore automatic selection");
            w.SelectLanguage("de");
            foreach(string code in new[]{"zh","zh","ru","es","fr","de"}){
                w.SelectLanguage(code);
                w.Refresh();
                Check(Language.Code==code&&w.IsConnected,"repeated menu selection "+code);
            }
            var arg=new DragEventArgs(new DataObject(DataFormats.FileDrop,new[]{file}),1,100,100,DragDropEffects.Copy,DragDropEffects.None);
            w.DropForTest(arg);Check(!site.Visible,"transfer status takes priority");await Spin(w);
            Check(site.Visible,"site hint returns after transfer");Shot(w,"Result");
            Check(arg.Effect==DragDropEffects.Copy&&File.ReadAllBytes(Path.Combine(home,"Downloads",Path.GetFileName(file))).SequenceEqual(data),"Windows file drop through UI to simulated device");
            w.Controls.OfType<Button>().Single(b=>b.Text=="Home").PerformClick();await Spin(w);
            foreach(string part in new[]{"Games","Heroic","AlienIsolation"}){
                foreach(ListViewItem row in w.RightPane.Items)row.Selected=row.Text==part;
                w.TestFolder();await Spin(w);
            }
            Check(w.Controls.OfType<Label>().Any(l=>l.Text=="/home/steamos/Games/Heroic/AlienIsolation"),"actual destination in header");
            foreach(ListViewItem row in w.RightPane.Items)row.Selected=row.Text=="mothervr.json"||row.Text=="Screenshot.txt";
            foreach(ListViewItem row in w.LeftPane.Items)row.Selected=row.Text=="Notizen.txt";
            await System.Threading.Tasks.Task.Delay(100);Shot(w,"Ordner");CheckLayout(w);w.Size=w.MinimumSize;await System.Threading.Tasks.Task.Delay(100);Shot(w,"KleinVerbunden");CheckLayout(w);w.Size=original;w.CompactPreview();
            w.Controls.OfType<Button>().Single(b=>b.Text.Contains("Auf die Frame")).PerformClick();await Spin(w);
            Check(File.ReadAllText(Path.Combine(demo,"Notizen.txt"))=="Quelle","upload selection to opened Heroic folder");
            foreach(ListViewItem row in w.RightPane.Items)row.Selected=row.Text=="mothervr.json"||row.Text=="Screenshot.txt";
            var shellDir=Directory.CreateDirectory(Path.Combine(dir,"DropTarget")).FullName;
            w.TestExplorer(export=>{
                Check(!export.Prepared&&export.Streams==0,"drag can be cancelled before drop");
                return DragDropEffects.None;
            });
            w.TestExplorer(export=>{
                ShellCopy(export,shellDir);
                Check(File.ReadAllText(Path.Combine(shellDir,"mothervr.json"))=="Testdatei"&&File.ReadAllText(Path.Combine(shellDir,"Screenshot.txt"))=="Demo","Explorer receives both checked files");
                return DragDropEffects.Copy;
            });
            var workerDir=Directory.CreateDirectory(Path.Combine(dir,"ExplorerWorker")).FullName;
            w.TestExplorer(export=>{
                Exception problem=null;
                var worker=new Thread(()=>{
                    try{ShellCopy(export,workerDir);}catch(Exception exc){problem=exc;}
                }){IsBackground=true};
                worker.SetApartmentState(ApartmentState.STA);
                worker.Start();
                // DoDragDrop may be waiting in a synchronous COM call without pumping WinForms posts.
                var watch=Stopwatch.StartNew();
                while(worker.IsAlive&&watch.ElapsedMilliseconds<4000)Thread.Sleep(16);
                bool completed=!worker.IsAlive;
                if(!completed){
                    while(worker.IsAlive&&watch.ElapsedMilliseconds<8500){Application.DoEvents();Thread.Sleep(20);}
                }
                if(problem!=null)throw problem;
                Check(completed,"Explorer worker completes with UI blocked");
                Check(File.ReadAllText(Path.Combine(workerDir,"mothervr.json"))=="Testdatei"&&File.ReadAllText(Path.Combine(workerDir,"Screenshot.txt"))=="Demo","Explorer worker received files");
                return DragDropEffects.Copy;
            });
            w.TestRemoteDrag();await Spin(w);
            Check(File.ReadAllText(Path.Combine(localUI,"mothervr.json"))=="Testdatei"&&File.Exists(Path.Combine(localUI,"Screenshot.txt")),"reverse drag multi-selection");
            foreach(ListViewItem row in w.RightPane.Items)row.Selected=row.Text=="Extras";
            var deep="Extras\\Grüße & 1";
            Directory.CreateDirectory(Path.Combine(demo,deep,"Leer"));
            File.WriteAllBytes(Path.Combine(demo,deep,"Daten.bin"),data);
            File.WriteAllBytes(Path.Combine(demo,deep,"Null.txt"),new byte[0]);
            w.TestExplorer(export=>{
                ShellCopy(export,shellDir);
                Check(File.ReadAllBytes(Path.Combine(shellDir,deep,"Daten.bin")).SequenceEqual(data),"Explorer receives nested Unicode files");
                Check(Directory.Exists(Path.Combine(shellDir,deep,"Leer"))&&new FileInfo(Path.Combine(shellDir,deep,"Null.txt")).Length==0,"Explorer creates empty folder and empty file");
                return DragDropEffects.Copy;
            });
            w.Controls.OfType<Button>().Single(b=>b.Text.Contains("Auf den PC")).PerformClick();await Spin(w);
            Check(Directory.Exists(Path.Combine(localUI,"Extras")),"download folder button");
            Shot(w,"Beide");
            Check(w.RightPane.ContextMenuStrip.Items.Count>=7&&w.LeftPane.ContextMenuStrip.Items.Count>=7,"context menus on both panes");
            w.TestName=where=>"Neuer Test";
            w.TestConfirm=txt=>true;
            foreach(var pane in new[]{w.LeftPane,w.RightPane}){
                bool remote=pane==w.RightPane;
                string testpath=Path.Combine(remote?demo:localUI,"Neuer Test");
                var menu=pane.ContextMenuStrip;
                menu.Items[3].PerformClick();await Spin(w);
                Check(Directory.Exists(testpath),"create via context menu "+remote);
                File.WriteAllText(Path.Combine(testpath,"Original.txt"),"Test");
                foreach(ListViewItem row in pane.Items)row.Selected=row.Text=="Neuer Test";
                w.TestConfirm=txt=>false;menu.Items[4].PerformClick();await Spin(w);
                Check(Directory.Exists(testpath),"decline deletion "+remote);
                w.TestConfirm=txt=>true;menu.Items[4].PerformClick();await Spin(w);
                Check(!Directory.Exists(testpath),"recycle selected folder "+remote);
                menu.Items[5].PerformClick();await Spin(w);
                Check(File.ReadAllText(Path.Combine(testpath,"Original.txt"))=="Test","restore content "+remote);
            }
            w.Controls.OfType<Button>().Last(b=>b.Text=="Ebene hoch").PerformClick();await Spin(w);
            Check(w.Controls.OfType<Label>().Any(l=>l.Text=="/home/steamos/Games/Heroic"),"parent navigation");
            Check(w.Controls.OfType<Button>().Any(b=>b.Text=="Bericht"&&b.Visible)&&w.Controls.OfType<Button>().All(b=>b.Text!="Abbrechen"||!b.Visible),"transfer UI reset");}catch(Exception ex){failure=ex;}finally{w.Close();}};Application.Run(w);if(failure!=null)throw failure;
        }
        int opened=0;
        string cable="frame";
        bool alwaysFail=false;
        DateTime time=DateTime.UtcNow;
        using(var window=new Window((localMode,hint)=>{
            if(++opened==1||alwaysFail)throw new FrameUsb.Interrupted(31);
            return new Frame(new Direct(new Peer(home),hint));
        },false,localUI)){
            window.StartPosition=FormStartPosition.Manual;window.Location=new Point(-16000,-16000);window.ShowInTaskbar=false;
            Exception failed=null;
            window.Shown+=async (sender,ev)=>{
                try{
                    window.TestDetection(()=>cable,()=>time);await Spin(window);
                    Check(!window.IsConnected&&opened==1,"Windows 31 enters recovery");
                    window.TestTick();Check(opened==1,"no busy retry loop");
                    time=time.AddSeconds(3);window.TestTick();await Spin(window);
                    Check(window.IsConnected&&opened==2,"recover with same USB path");
                    cable=null;window.TestTick();window.TestTick();
                    Check(!window.IsConnected&&opened==2&&window.RightPane.Items.Count==0,"missing device clears stale listing and waits");
                    Check(window.Controls.OfType<Label>().Any(l=>l.Text.Contains("Windows erkennt die Frame nicht")),"explicit missing Windows device notice");
                    cable="frame";window.TestTick();await Spin(window);
                    Check(window.IsConnected&&opened==3,"automatic reattach");
                    cable="frame|2";window.TestTick();await Spin(window);
                    Check(window.IsConnected&&opened==4,"rapid replug between two polls opens the new attachment");
                    window.TestDisconnect();time=time.AddSeconds(90);window.TestTick();
                    Check(!window.IsConnected&&opened==4,"manual disconnect stays disconnected");
                    alwaysFail=true;window.TestDetection(()=>cable,()=>time);await Spin(window);
                    for(int i=0;i<6;i++){time=time.AddSeconds(10);window.TestTick();await Spin(window);}
                    Check(!window.IsConnected&&opened==8,"limit retries to three");
                }catch(Exception ex){failed=ex;}finally{window.Close();}
            };
            Application.Run(window);if(failed!=null)throw failed;
        }
        Console.WriteLine(checks+" passed");
    }
    [STAThread] static int Main(string[] args){
        Check(args.Length==1&&args[0]==(IntPtr.Size==8?"x64":"x86"),"process "+(IntPtr.Size*8)+" bit");
        var dir=Path.Combine(Path.GetTempPath(),"N30N-Test-"+Guid.NewGuid().ToString("N"));
        try {MainCore(dir);return 0;}catch(Exception ex){Console.WriteLine(ex.ToString());return 1;}
        finally {if(Directory.Exists(dir)&&Path.GetFullPath(dir).StartsWith(Path.GetFullPath(Path.GetTempPath())+"N30N-Test-"))Directory.Delete(dir,true);}
    }
}
}
