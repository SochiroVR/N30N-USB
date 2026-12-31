using System;
using System.IO;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace N30N {
static class Language {
    internal static readonly string[] Codes={"de","en","fr","es","nl","ru","zh"};
    internal static readonly string[] Names={"Deutsch","English","Français","Español","Nederlands","Русский","简体中文"};
    static readonly string system=CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
#if QA
    internal static string FileName;
    internal static string Choice="de";
#else
    static readonly string FileName=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"N30N","USB","language.txt");
    internal static string Choice=Read();
#endif
    internal static string Resolve(string choice,string windows){
        if(Array.IndexOf(Codes,choice)>=0)return choice;
        return Array.IndexOf(Codes,windows)>=0?windows:"en";
    }
    internal static string Code {get;private set;}=Resolve(Choice,system);
    internal static string Read(){
        try{
            if(File.Exists(FileName)&&new FileInfo(FileName).Length<=16){
                string choice=File.ReadAllText(FileName).Trim();
                if(Array.IndexOf(Codes,choice)>=0)return choice;
            }
        }catch(Exception e)when(e is IOException||e is UnauthorizedAccessException||e is System.Security.SecurityException){}
        return "";
    }
    internal static bool Set(string value){
        Choice=Array.IndexOf(Codes,value)>=0?value:"";
        Code=Resolve(Choice,system);
        try{
            if(!Path.IsPathRooted(FileName))return false;
            Directory.CreateDirectory(Path.GetDirectoryName(FileName));
            File.WriteAllText(FileName,Choice);
            return true;
        }catch(Exception e)when(e is IOException||e is UnauthorizedAccessException||e is System.Security.SecurityException){return false;}
    }
    static readonly Lazy<FontFamily> chinese=new Lazy<FontFamily>(()=>{
        try{return new FontFamily("Microsoft YaHei UI");}
        catch(ArgumentException){return SystemFonts.MessageBoxFont.FontFamily;}
    });
    internal static FontFamily Family {
        get{return Code=="zh"?chinese.Value:Code=="ru"?SystemFonts.MessageBoxFont.FontFamily:V15.Family;}
    }
}

sealed partial class Window {
    Button language;
    readonly ContextMenuStrip languageMenu=new ContextMenuStrip();
    string LanguageCaption(){return W.LanguageLabel+" · "+Language.Code.ToUpperInvariant();}
    void InstallLanguageMenu(){
        language=Looks.Btn(this,LanguageCaption(),802,556,126,32);
        FormClosed+=(s,e)=>languageMenu.Dispose();
        for(int i=-1;i<Language.Codes.Length;i++){
            string code=i<0?"":Language.Codes[i];
            string name=i<0?W.Automatic:Language.Names[i]+"   ·   "+code.ToUpperInvariant();
            var option=new ToolStripMenuItem(name){Tag=code};
            option.Click+=(o,args)=>ChangeLanguage(code);
            languageMenu.Items.Add(option);
            if(i<0)languageMenu.Items.Add(new ToolStripSeparator());
        }
        languageMenu.Opening+=(s,e)=>{
            if(busy||origin!=null){e.Cancel=true;return;}
            languageMenu.Items[0].Text=W.Automatic;
            foreach(ToolStripItem item in languageMenu.Items){
                var option=item as ToolStripMenuItem;
                if(option!=null)option.Checked=Language.Choice==(string)option.Tag;
            }
        };
        language.Click+=(s,e)=>languageMenu.Show(language,new Point(language.Width,0),ToolStripDropDownDirection.AboveLeft);
    }
    static void ApplyFont(Control c,int size,bool bold){
        Font previous=c.Font;
        if(previous.FontFamily.Equals(Language.Family))return;
        Font replacement=Looks.Font(size,bold);
        c.Font=replacement;
        // WinForms can keep the existing instance for an equivalent font.
        if(ReferenceEquals(c.Font,replacement))previous.Dispose();
        else replacement.Dispose();
    }
#if QA
    internal void SelectLanguage(string code){
        foreach(ToolStripItem item in languageMenu.Items)
            if((string)item.Tag==code){item.PerformClick();return;}
        throw new ArgumentOutOfRangeException(nameof(code));
    }
#endif
    void ChangeLanguage(string code){
        if(busy||origin!=null||closed)return;
        bool disconnected=state.Text=="●   "+W.Disconnected;
        bool missing=state.Text=="●   "+W.Missing;
        bool check=state.Text=="●   "+W.CheckConnection||state.Text=="●   "+W.CheckUSB;
        bool saved=Language.Set(code);
        SuspendLayout();
        try{
            foreach(Control c in Controls){
                var font=c.Tag as Tuple<int,bool>;
                if(font!=null)ApplyFont(c,font.Item1,font.Item2);
            }
            Text=W.Title;language.Text=LanguageCaption();
            leftTitle.Text=W.PC;blank.Text=W.Empty;
            local.Text=W.UseADB;upPC.Text=upFrame.Text=W.Up;other.Text=W.PCFolder;home.Text=W.Home;
            toFrame.Text=W.CopyFrame+"  →";toPC.Text="←  "+W.CopyPC;
            choose.Text=W.PickFiles;folders.Text=W.SendFolder;stop.Text=W.Cancel;
            refresh.Text=W.Refresh;details.Text=W.Report;help.Text=W.Help;
            foreach(var bar in new[]{leftOps,rightOps}){
                bar.create.Text=W.NewFolder;bar.remove.Text=W.DeletePrompt;bar.restore.Text=W.Restore;
                tip.SetToolTip(bar.restore,W.UndoHint);
            }
            pc.AccessibleName=W.FilesPC;headset.AccessibleName=W.FilesFrame;
            foreach(var pane in new[]{pc,headset}){
                pane.Columns[0].Text=W.Name;pane.Columns[1].Text=W.Size;
                foreach(ListViewItem row in pane.Items)
                    if(((Item)row.Tag).Folder)row.SubItems[1].Text=W.Folder;
                pane.Invalidate();
            }
            const string domain="n30n-gaming.de";
            site.Links.Clear();
            site.Text=W.Lead+domain;
            site.LinkArea=new LinkArea(W.Lead.Length,domain.Length);
            site.AccessibleName=W.SiteName;
            tip.SetToolTip(site,W.Open+SiteUrl);
            ApplyFont(site,13,false);
            if(frame!=null)Set(W.Connected,viaLocal?W.ViaADB:W.Direct,true);
            else if(local.Visible)Set(W.Busy,W.CloseSideQuest,false);
            else if(disconnected)Set(W.Disconnected,W.ReconnectHint,false);
            else if(missing)Set(W.Missing,W.Searching,false);
            else if(retryAt.HasValue)Set(W.Interrupted,W.Searching,false);
            else if(check)Set(W.CheckConnection,W.ReconnectHint,false);
            else Set(W.Waiting,W.Enable,false);
            info.Text=saved?W.Tip:W.SaveError;
            RefreshState();
        }finally{ResumeLayout(true);}
        Invalidate(true);
    }
}
}
