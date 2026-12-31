using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Security.Cryptography;

namespace N30N {
sealed partial class Frame {
    internal static string Join(string dir,string child) { return dir==""?child:dir+"/"+child; }
    internal Item[] Browse(string folder) {
        string raw=Run(Enter(folder,false)+@"printf 'DIRS\0'; find . -mindepth 1 -maxdepth 1 ! -name '.*' \( -type f -o -type d \) -printf '%y\0%s\0%f\0' && printf END");
        string[] fields=raw.Split('\0');
        if(fields.Length<2||fields[0]!="DIRS"||fields.Last()!="END"||(fields.Length-2)%3!=0)
            throw new IOException("Keine gültige Ordnerliste von der Frame erhalten.");
        var rows=new List<Item>();
        for(int i=1;i<fields.Length-1;i+=3){
            var name=fields[i+2];long length;
            if((fields[i]!="f"&&fields[i]!="d")||!long.TryParse(fields[i+1],out length)||length<0||name.Contains("/")||name.StartsWith(".",StringComparison.Ordinal))
                throw new IOException("Unerwarteter Dateieintrag auf der Frame.");
            Validate(name);
            bool dir=fields[i]=="d";
            rows.Add(new Item{Relative=name,Source=Join(folder,name),Size=dir?0:length,Folder=dir});
        }
        return rows.OrderByDescending(x=>x.Folder).ThenBy(x=>x.Relative,StringComparer.CurrentCultureIgnoreCase).ToArray();
    }
    internal static void WindowsName(string name){
        Validate(name);
        string stem=name.Split('.')[0].TrimEnd().ToUpperInvariant();
        if(name.Contains("/")||name.IndexOfAny(Path.GetInvalidFileNameChars())>=0||name.EndsWith(".")||name.EndsWith(" ")||
           new[]{"NUL","PRN","CON","AUX","CONIN$","CONOUT$","CLOCK$"}.Contains(stem)||
           (stem.Length==4&&(stem.StartsWith("COM")||stem.StartsWith("LPT"))&&"0123456789¹²³".Contains(stem[3])))
            throw new IOException("Windows kann diesen Namen nicht speichern: "+name);
    }
    internal List<Item> DownloadPlan(Item[] selected,CancellationToken cancel) {
        var plan=new List<Item>();var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach(var entry in selected)AddEntry(entry,"",plan,names,cancel);
        if(plan.Count==0)throw new IOException("Nichts ausgewählt.");
        return plan;
    }
    void AddEntry(Item entry,string parent,List<Item> result,HashSet<string> names,CancellationToken cancel){
        cancel.ThrowIfCancellationRequested();
        if(result.Count>=100000)throw new IOException("Bitte weniger als 100.000 Einträge wählen.");
        WindowsName(entry.Relative);Validate(entry.Source);
        string rel=Join(parent,entry.Relative);
        if(!names.Add(rel))throw new IOException("Windows kann diese Namen nicht unterscheiden: "+rel);
        result.Add(new Item{Relative=rel,Source=entry.Source,Size=entry.Size,Folder=entry.Folder});
        if(entry.Folder)foreach(var row in Browse(entry.Source))AddEntry(row,rel,result,names,cancel);
    }
    internal static string SafeLocal(string dir) {
        string full=Path.GetFullPath(dir);
        if(full.StartsWith(@"\\")||!Directory.Exists(full))throw new IOException("Einen vorhandenen lokalen PC-Ordner auswählen.");
        var here=new DirectoryInfo(full);
        while(here!=null){
            if((here.Attributes&FileAttributes.ReparsePoint)!=0)throw new IOException("Bitte einen lokalen Ordner ohne Umleitung auswählen.");
            here=here.Parent;
        }
        return full;
    }
    // SYNC records can span several USB packets or share the same packet.
    sealed class Reader {
        readonly Channel stream;byte[] current=new byte[0];int offset;
        public Reader(Channel c){stream=c;}
        public byte[] Take(int length) {
            var result=new byte[length];int pos=0;
            while(pos<length){
                if(current.Length==offset){
                    current=stream.Read();offset=0;
                    if(current==null||current.Length==0)throw new IOException("Die Frame hat die Übertragung unterbrochen.");
                }
                int n=Math.Min(length-pos,current.Length-offset);
                Buffer.BlockCopy(current,offset,result,pos,n);pos+=n;offset+=n;
            }
            return result;
        }
    }
    internal void Pull(Item item,string output,Action<Item,long,bool> update,CancellationToken stop,Action created) {
        int slash=item.Source.LastIndexOf('/');
        string parent=slash<0?"":item.Source.Substring(0,slash);
        var name=Q("./"+item.Source.Substring(slash+1));
        string gate=Enter(parent,false)+"test ! -L "+name+" && test -f "+name+" && ";
        string path=Home+"/"+item.Source;
        if(Bytes.Text(path).Length>1024)throw new IOException("Der USB-Pfad ist zu lang.");
        if(Run(gate+"printf FILE")!="FILE")throw new IOException("Datei nicht mehr verfügbar. Bitte aktualisieren.");
        string expected;
        using(var writer=new FileStream(output,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
            created();
        using(var hash=SHA256.Create())
        using(var sync=link.Open("sync:")){
            sync.Send(Block("RECV",Bytes.Text(path)));var reader=new Reader(sync);long total=0;
            while(true){
                stop.ThrowIfCancellationRequested();
                var header=reader.Take(8);
                uint kind=BitConverter.ToUInt32(header,0),n=BitConverter.ToUInt32(header,4);
                if(kind==Bytes.Tag("DONE"))break;
                if(kind!=Bytes.Tag("DATA")||n==0||n>65536||n>item.Size-total)
                    throw new IOException("Die Frame meldet andere oder fehlerhafte Daten. Bitte aktualisieren.");
                var data=reader.Take((int)n);writer.Write(data,0,data.Length);
                hash.TransformBlock(data,0,data.Length,null,0);total+=n;update(item,total,false);
            }
            sync.Send(Bytes.Join(Bytes.Text("QUIT"),Bytes.Words(0)));
            if(total!=item.Size)throw new IOException("Datei unvollständig. Bitte erneut übertragen.");
            hash.TransformFinalBlock(new byte[0],0,0);
            expected=BitConverter.ToString(hash.Hash).Replace("-","").ToLowerInvariant();
            writer.Flush(true);
            }
        }
        stop.ThrowIfCancellationRequested();update(item,item.Size,true);
        string actual=Run(gate+"sha256sum < "+name);
        if(!actual.StartsWith(expected+" ",StringComparison.Ordinal))throw new IOException("Prüfsumme abweichend. Datei wurde nicht übernommen.");
    }
    internal void Receive(string local,List<Item> plan,Report report,Action<Item,long,bool> update,CancellationToken stop,Func<string,bool> replace=null) {
        string root=SafeLocal(local);
        foreach(var item in plan){
            stop.ThrowIfCancellationRequested();
            string[] parts=item.Relative.Split('/');foreach(var part in parts)WindowsName(part);
            string dest=Path.Combine(root,item.Relative.Replace('/','\\'));
            string parent=SafeLocal(Path.GetDirectoryName(dest));
            if(item.Folder){
                Directory.CreateDirectory(dest);SafeLocal(dest);report.EmptyFolders++;continue;
            }
            update(item,0,false);
            bool exists=File.Exists(dest)||Directory.Exists(dest);
            var prior=new FileInfo(dest);
            bool overwrite=exists&&replace!=null&&prior.Exists&&
                (prior.Attributes&(FileAttributes.System|FileAttributes.ReparsePoint|FileAttributes.Hidden|FileAttributes.ReadOnly))==0&&replace(dest);
            stop.ThrowIfCancellationRequested();
            if(exists&&!overwrite){
                report.Skipped++;report.Omitted.Add(item.Relative);
            }else{
                string tmp=Path.Combine(parent,".n30n-"+Guid.NewGuid().ToString("N")+".part");
                bool owned=false;
                try{
                    Pull(item,tmp,update,stop,()=>owned=true);stop.ThrowIfCancellationRequested();
                    SafeLocal(parent);
                    if(overwrite){
                        var now=new FileInfo(dest);
                        if(!now.Exists||now.Attributes!=prior.Attributes||now.LastWriteTimeUtc!=prior.LastWriteTimeUtc||
                            now.CreationTimeUtc!=prior.CreationTimeUtc||now.Length!=prior.Length)
                            throw new IOException("Zieldatei wurde inzwischen geändert: "+item.Relative);
                        File.Replace(tmp,dest,null);report.Replaced++;
                    }else File.Move(tmp,dest);
                    owned=false;report.Good++;
                }finally{if(owned&&File.Exists(tmp))File.Delete(tmp);}
            }
            report.Bytes+=item.Size;
        }
    }
}
}
