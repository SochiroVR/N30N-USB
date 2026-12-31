using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace N30N {
sealed partial class Frame {
    internal const string Bin=".N30N-Papierkorb";
    internal static bool IsBin(string name){return string.Equals(name,Bin,StringComparison.OrdinalIgnoreCase);}
    internal static void CheckLeaf(string name,bool windows){
        Validate(name);
        if(name.Contains("/")||IsBin(name)||name.StartsWith(".n30n-",StringComparison.OrdinalIgnoreCase))
            throw new IOException("Bitte einen einzelnen Namen ohne Pfad angeben.");
        if(windows)WindowsName(name);
    }
    internal static void NewFolder(Frame device,string parent,string name){
        CheckLeaf(name,true);
        if(name.StartsWith(".",StringComparison.Ordinal)||string.IsNullOrWhiteSpace(name))
            throw new IOException("Bitte einen sichtbaren Ordnernamen wählen.");
        if(device==null){
            string path=Path.Combine(SafeLocal(parent),name);
            if(Directory.Exists(path)||File.Exists(path))throw new IOException("Dieser Name ist bereits belegt.");
            Directory.CreateDirectory(path);SafeLocal(path);
        }else if(device.Run(Enter(parent,false)+"mkdir -- "+Q("./"+name)+" 2>/dev/null && printf CREATED")!="CREATED")
            throw new IOException("Ordner nicht angelegt. Name belegt oder keine Schreibrechte.");
    }
    static string NewBatch(){
        return DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fffffff",System.Globalization.CultureInfo.InvariantCulture)+"-"+Guid.NewGuid().ToString("N");
    }
    static bool IsBatch(string s){
        Guid id;DateTime dt;
        return s.Length==56&&s[23]=='-'&&Guid.TryParseExact(s.Substring(24),"N",out id)
            &&DateTime.TryParseExact(s.Substring(0,23),"yyyyMMdd-HHmmss-fffffff",System.Globalization.CultureInfo.InvariantCulture,System.Globalization.DateTimeStyles.None,out dt);
    }
    static void LocalMove(string from,string to,Item item){
        CheckLeaf(item.Relative,true);
        string src=Path.Combine(SafeLocal(from),item.Relative),dest=Path.Combine(SafeLocal(to),item.Relative);
        var attrs=File.GetAttributes(src);
        if((attrs&(FileAttributes.ReparsePoint|FileAttributes.System))!=0||
           item.Folder!=((attrs&FileAttributes.Directory)!=0))
            throw new IOException("Der Eintrag hat sich geändert. Bitte aktualisieren.");
        if(File.Exists(dest)||Directory.Exists(dest))throw new IOException("Ziel bereits belegt: "+item.Relative);
        if(item.Folder)Directory.Move(src,dest);else File.Move(src,dest);
    }
    void RemoteMove(string parent,string batch,Item item,bool restore){
        CheckLeaf(item.Relative,false);
        if(!IsBatch(batch)||item.Relative.StartsWith("."))throw new IOException("Ungültiger Eintrag.");
        string name=Q("./"+item.Relative),archived=Q("./"+Bin+"/"+batch+"/"+item.Relative);
        string src=restore?archived:name,dest=restore?name:archived;
        string gate=Enter(parent,false)+"test ! -L "+Bin+" && test -d "+Bin+" && test ! -L "+Bin+"/"+batch+
            " && test -d "+Bin+"/"+batch+" && test ! -L "+src+" && test "+(item.Folder?"-d ":"-f ")+src+
            " && test ! -e "+dest+" && test ! -L "+dest+" && ";
        if(Run(gate+"mv -nT -- "+src+" "+dest+" 2>/dev/null && test ! -e "+src+" && test -e "+dest+" && printf MOVED")!="MOVED")
            throw new IOException("Eintrag geändert, Ziel belegt oder nicht beschreibbar: "+item.Relative);
    }
    internal static void Recycle(Frame device,string parent,Item[] selection,bool restore,string batch=null){
        if(selection.Length==0)throw new IOException("Bitte zuerst etwas auswählen.");
        foreach(var entry in selection)CheckLeaf(entry.Relative,device==null);
        if(!restore)batch=NewBatch();
        if(batch==null||!IsBatch(batch))throw new IOException("Ungültige Ablage.");
        if(device==null){
            string bin=Path.Combine(SafeLocal(parent),Bin);
            if(!restore&&!Directory.Exists(bin)){
                Directory.CreateDirectory(bin);SafeLocal(bin);
                File.SetAttributes(bin,File.GetAttributes(bin)|FileAttributes.Hidden);
            }
            string group=Path.Combine(SafeLocal(bin),batch);
            if(!restore)Directory.CreateDirectory(group);
            SafeLocal(group);
            foreach(var entry in selection)LocalMove(restore?group:parent,restore?parent:group,entry);
            if(restore&&!Directory.EnumerateFileSystemEntries(group).Any())Directory.Delete(group,false);
        }else{
            if(!restore&&device.Run(Enter(Join(parent,Bin),true)+"mkdir "+batch+" && printf OK")!="OK")
                throw new IOException("Papierkorb kann nicht angelegt werden.");
            foreach(var entry in selection)device.RemoteMove(parent,batch,entry,restore);
            if(restore)device.Run(Enter(Join(parent,Bin),false)+"rmdir "+batch+" 2>/dev/null || true");
        }
    }
    internal static KeyValuePair<string,Item[]> Latest(Frame device,string parent){
        if(device==null){
            string bin=Path.Combine(SafeLocal(parent),Bin);
            if(Directory.Exists(bin)){
                foreach(var group in new DirectoryInfo(SafeLocal(bin)).GetDirectories().Where(g=>IsBatch(g.Name)).OrderByDescending(g=>g.Name,StringComparer.Ordinal)){
                    var items=new DirectoryInfo(SafeLocal(group.FullName)).GetFileSystemInfos().Select(f=>new Item{Relative=f.Name,Folder=f is DirectoryInfo}).ToArray();
                    if(items.Length>0)return new KeyValuePair<string,Item[]>(group.Name,items);
                }
            }
        }else{
            string bin=Join(parent,Bin);
            if(device.Run(Enter(parent,false)+"test ! -L "+Bin+" && test -d "+Bin+" && printf OK")=="OK"){
                foreach(string group in device.Folders(bin).Where(IsBatch).OrderByDescending(g=>g,StringComparer.Ordinal)){
                    var items=device.Browse(Join(bin,group));
                    if(items.Length>0)return new KeyValuePair<string,Item[]>(group,items);
                }
            }
        }
        throw new IOException("In diesem Ordner ist der N30N-Papierkorb leer.");
    }
}
}
