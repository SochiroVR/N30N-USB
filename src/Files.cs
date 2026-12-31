using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace N30N {
sealed class Item {
    internal string Source,Relative;internal long Size;internal bool Folder;
}
static class Plan {
    internal static List<Item> Build(string[] files,CancellationToken cancel) {
        var items=new List<Item>();
        foreach(string value in files){
            var path=Path.GetFullPath(value).TrimEnd('\\');
            if(path.Length<3||path.StartsWith(@"\\",StringComparison.Ordinal))throw new IOException("Bitte lokale Dateien oder Ordner auswählen.");
            if(path.Split('\\').Any(Frame.IsBin))throw new IOException("Bitte zuerst aus dem N30N-Papierkorb zurückholen.");
            Add(path,Path.GetFileName(path),items,cancel);
        }
        if(items.Count==0)throw new IOException("Keine Dateien ausgewählt.");
        return items;
    }
    static void Add(string path,string relative,List<Item> items,CancellationToken cancel) {
        cancel.ThrowIfCancellationRequested();
        if(items.Count>=100000)throw new IOException("Bitte weniger als 100.000 Einträge pro Durchgang wählen.");
        Frame.Validate(relative);
        var attr=File.GetAttributes(path);
        if((attr&FileAttributes.ReparsePoint)!=0)throw new IOException("Verknüpfungen oder Cloud-Platzhalter bitte vorher lokal kopieren.");
        bool dir=(attr&FileAttributes.Directory)!=0;
        items.Add(new Item{Source=path,Relative=relative,Folder=dir,Size=dir?0:new FileInfo(path).Length});
        if(dir)foreach(string child in Directory.EnumerateFileSystemEntries(path))if(!Frame.IsBin(Path.GetFileName(child)))Add(child,relative+"/"+Path.GetFileName(child),items,cancel);
    }
}
sealed class Report {
    internal int Good,Skipped,EmptyFolders,Replaced;
    internal long Bytes;
    internal readonly List<string> Omitted=new List<string>();
}
sealed partial class Frame : IDisposable {
    internal const string Home="/home/steamos";
    readonly ILink link;
    internal Frame(ILink l) {
        link=l;
        try {
            string check=Run("test \"$(id -un)\" = steamos && grep -qx 'ID=steamos' /etc/os-release && "+
                "grep -Eq '^VARIANT_ID=\"?vr\"?$' /etc/os-release && test -d "+Home+" && printf FRAME_OK");
            if(check!="FRAME_OK")throw new IOException("Das Gerät meldet sich nicht als Steam Frame.");
        }catch{link.Dispose();throw;}
    }
    public void Dispose(){link.Dispose();}
    string Run(string command) {
        using(var c=link.Open("shell:"+command))
        using(var m=new MemoryStream()){
            for(byte[] b;(b=c.Read())!=null;){
                if(m.Length+b.Length>2097152)throw new IOException("Der Ordner enthält zu viele Einträge.");
                m.Write(b,0,b.Length);
            }
            return Bytes.Utf.GetString(m.ToArray()).TrimEnd('\r','\n');
        }
    }
    internal static void Validate(string name) {
        if(string.IsNullOrEmpty(name)||name.Length>3000||name.Contains("\\")||
            name.Any(c=>char.IsControl(c)||c=='\u202e'||c=='\u202d')||
            name.Split('/').Any(s=>s.Length==0||s=="."||s==".."||Bytes.Text(s).Length>255))
            throw new IOException("Ungültiger oder zu langer Name im gewählten Pfad.");
    }
    internal static string Q(string value){return "'"+value.Replace("'","'\\''")+"'";}
    static string Enter(string folder,bool create) {
        string cmd="umask 077; cd "+Home+" || exit 1; ";
        if(folder.Length>0){
            Validate(folder);
            foreach(string piece in folder.Split('/')){
                string q=Q("./"+piece);
                cmd+="test ! -L "+q+" || exit 1; ";
                if(create)cmd+="if test ! -d "+q+"; then mkdir "+q+" || exit 1; fi; ";
                cmd+="cd -P "+q+" || exit 1; ";
            }
        }
        if(Bytes.Text(cmd).Length>3000)throw new IOException("Ziel zu tief verschachtelt.");
        return cmd;
    }
    internal string[] Folders(string folder) {
        string list=Run(Enter(folder,false)+"printf 'DIRS\\0'; find . -mindepth 1 -maxdepth 1 -type d ! -name '.*' -printf '%f\\0' && printf 'END'");
        if(!list.StartsWith("DIRS\0",StringComparison.Ordinal)||!list.EndsWith("\0END",StringComparison.Ordinal))
            throw new IOException("Der Ordner konnte nicht geöffnet werden.");
        return list.Split('\0').Skip(1).Reverse().Skip(1).Where(x=>x.Length>0&&!x.Any(char.IsControl)&&!x.Contains("/")&&!x.StartsWith(".")).OrderBy(x=>x,StringComparer.CurrentCultureIgnoreCase).ToArray();
    }
    string Prepare(string target,string name,string staging) {
        string q=Q("./"+name);
        return Run(Enter(target,true)+"if test -e "+q+" || test -L "+q+"; then printf EXISTS; else mkdir "+staging+" && printf READY; fi");
    }
    static byte[] Block(string type,byte[] content) {
        return Bytes.Join(Bytes.Text(type),Bytes.Words((uint)content.Length),content);
    }
    string Upload(Item item,string file,Action<long> progress,CancellationToken stop) {
        var spec=Bytes.Text(file+",33188");
        if(spec.Length>1024)throw new IOException("Zielpfad für das USB-Protokoll zu lang.");
        using(var input=new FileStream(item.Source,FileMode.Open,FileAccess.Read,FileShare.Read,65536,FileOptions.SequentialScan))
        using(var hash=SHA256.Create())
        using(var sync=link.Open("sync:")){
            if(input.Length!=item.Size)throw new IOException("Dateigröße hat sich geändert. Bitte erneut versuchen.");
            sync.Send(Block("SEND",spec));
            var buffer=new byte[65536];int n;long sent=0;
            while((n=input.Read(buffer,0,buffer.Length))>0){
                stop.ThrowIfCancellationRequested();
                hash.TransformBlock(buffer,0,n,null,0);
                if(n!=buffer.Length)Array.Resize(ref buffer,n);
                sync.Send(Block("DATA",buffer));sent+=n;progress(sent);
            }
            hash.TransformFinalBlock(new byte[0],0,0);
            stop.ThrowIfCancellationRequested();
            long seconds=(long)(File.GetLastWriteTimeUtc(item.Source)-new DateTime(1970,1,1,0,0,0,DateTimeKind.Utc)).TotalSeconds;
            sync.Send(Bytes.Join(Bytes.Text("DONE"),Bytes.Words((uint)Math.Max(0,Math.Min(uint.MaxValue,seconds)))));
            byte[] answer=new byte[0];
            while(answer.Length<8){
                var data=sync.Read();
                if(data==null||data.Length==0||data.Length>65536)throw new IOException("Keine USB-Bestätigung.");
                answer=Bytes.Join(answer,data);
            }
            if(BitConverter.ToUInt32(answer,0)!=Bytes.Tag("OKAY"))throw new IOException("Schreiben fehlgeschlagen. Speicherplatz und Zugriffsrechte prüfen.");
            sync.Send(Bytes.Join(Bytes.Text("QUIT"),Bytes.Words(0)));
            return BitConverter.ToString(hash.Hash).Replace("-","").ToLowerInvariant();
        }
    }
    internal void Transfer(string folder,List<Item> plan,Report report,Action<Item,long,bool> update,CancellationToken stop,Func<string,bool> replace=null) {
        if(folder.Length>0)Validate(folder);
        foreach(var item in plan){
            stop.ThrowIfCancellationRequested();Validate(item.Relative);
            var rel=folder.Length==0?item.Relative:folder+"/"+item.Relative;
            if(item.Folder){
                if(Run(Enter(rel,true)+"printf OK")!="OK")throw new IOException("Ordner nicht beschreibbar oder bereits als Datei vorhanden.");
                report.EmptyFolders++;continue;
            }
            int split=rel.LastIndexOf('/');
            string dir=split<0?"":rel.Substring(0,split),name=rel.Substring(split+1);
            string staging=".n30n-"+Guid.NewGuid().ToString("N");
            string temp=staging+"/upload";
            string dest=Home+"/"+(dir.Length==0?"":dir+"/")+temp;
            update(item,0,false);
            string result=Prepare(dir,name,staging);
            string fingerprint=null;
            string quoted=Q("./"+name);
            string regular="test ! -L "+quoted+" && test -f "+quoted+" && ";
            string stat="find "+quoted+" -maxdepth 0 -type f -printf '%D:%i:%s:%T@:%C@'";
            if(result=="EXISTS"&&replace!=null){
                string current=Run(Enter(dir,false)+regular+"printf 'FILE:' && "+stat);
                if(current.StartsWith("FILE:")&&current.Length>5&&replace(Home+"/"+rel)){
                    stop.ThrowIfCancellationRequested();
                    fingerprint=current.Substring(5);
                    result=Run(Enter(dir,false)+"mkdir "+staging+" && printf READY");
                }
            }
            if(result=="READY"){
                try {
                    string digest=Upload(item,dest,sent=>update(item,sent,false),stop);
                    stop.ThrowIfCancellationRequested();update(item,item.Size,true);
                    string prefix=Enter(dir,false);
                    string actual=Run(prefix+"sha256sum < "+temp);
                    if(!actual.StartsWith(digest+" ",StringComparison.Ordinal))throw new IOException("Dateiprüfung fehlgeschlagen. Zieldatei wurde nicht angelegt.");
                    stop.ThrowIfCancellationRequested();
                    string q=Q("./"+name);
                    if(fingerprint!=null){
                        string test=regular+"test \"$("+stat+")\" = "+Q(fingerprint)+" && ";
                        result=Run(prefix+test+"mv -fT -- "+temp+" "+q+" && printf SAVED");
                        if(result!="SAVED")throw new IOException("Ziel hat sich geändert oder Ersetzen ist nicht möglich: "+rel);
                        report.Replaced++;
                    }else result=Run(prefix+"if ln -T "+temp+" "+q+" 2>/dev/null; then printf SAVED; elif test -e "+q+" || test -L "+q+"; then printf EXISTS; fi");
                } finally {
                    try {Run(Enter(dir,false)+"rm -f "+temp+" && rmdir "+staging);} catch(IOException){}
                }
            }
            if(result=="EXISTS"){
                report.Skipped++;report.Omitted.Add(item.Relative);
            }else if(result=="SAVED")report.Good++;
            else throw new IOException("Ziel nicht beschreibbar. Einen anderen Ordner auswählen.");
            report.Bytes+=item.Size;
        }
    }
}
}
