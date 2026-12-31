using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.Versioning;
using System.Runtime.InteropServices;
using Timer=System.Windows.Forms.Timer;

[assembly: TargetFramework(".NETFramework,Version=v4.8")]
[assembly: AssemblyCompany("N30N Gaming")]
[assembly: AssemblyTitle("N30N USB für Steam Frame")]
[assembly: AssemblyProduct("N30N USB für Steam Frame")]
[assembly: AssemblyDescription("Lokaler Dateitransfer zur Steam Frame")]
[assembly: AssemblyVersion("1.0.1.0")]
[assembly: AssemblyFileVersion("1.0.1.0")]
[assembly: DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
namespace N30N {
static class Looks {
    internal static readonly Color Bg=Color.FromArgb(8,13,30),Pane=Color.FromArgb(15,18,47),
        Border=Color.FromArgb(78,87,148),Light=Color.FromArgb(236,240,255),Muted=Color.FromArgb(193,204,238),
        Mint=Color.FromArgb(171,180,255),Amber=Color.FromArgb(255,195,102);
    internal static Font Font(int n,bool bold=false){return new Font(V15.Family,n*1.08f,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel);}
    internal static Label Label(Control c,string text,int x,int y,int w,int h,int size,Color color,bool bold=false){
        var l=new Label{UseCompatibleTextRendering=true,BackColor=Color.Transparent,Text=text,Bounds=new Rectangle(x,y,w,h),ForeColor=color,Font=Font(size,bold),AutoEllipsis=true,UseMnemonic=false,TextAlign=ContentAlignment.MiddleLeft};
        c.Controls.Add(l);return l;
    }
    internal static Button Btn(Control c,string t,int x,int y,int w,int h,bool primary=false){
        var b=new ActionButton{Primary=primary,UseMnemonic=false,Bounds=new Rectangle(x,y,w,h),Text=t,FlatStyle=FlatStyle.Flat,Font=Font(14,true),
            ForeColor=primary?Bg:Light,BackColor=Bg,Cursor=Cursors.Hand};
        b.FlatAppearance.BorderSize=0;
        b.FlatAppearance.MouseOverBackColor=primary?Color.FromArgb(137,255,220):Border;
        c.Controls.Add(b);return b;
    }
    internal static void Setup(Form f,string title,int w,int h) {
        f.SuspendLayout();f.Text=title;f.Font=Font(15);f.ForeColor=Light;f.BackColor=Bg;
        f.AutoScaleMode=AutoScaleMode.Dpi;f.AutoScaleDimensions=new SizeF(96,96);
        f.ClientSize=new Size(w,h);f.FormBorderStyle=FormBorderStyle.FixedSingle;f.MaximizeBox=false;
        f.StartPosition=FormStartPosition.CenterParent;
        f.Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
    }
}
sealed class Browser : ListView {
    internal Browser(){
        DoubleBuffered=true;View=View.Details;HeaderStyle=ColumnHeaderStyle.None;FullRowSelect=true;HideSelection=false;
        MultiSelect=true;ShowItemToolTips=true;AllowDrop=true;BorderStyle=BorderStyle.None;
        BackColor=Looks.Pane;ForeColor=Looks.Light;Font=new Font("Segoe UI",11f);OwnerDraw=true;
        Columns.Add("Name",340);Columns.Add("Größe",90,HorizontalAlignment.Right);
        SizeChanged+=(s,e)=>Fit();HandleCreated+=(s,e)=>Fit();
        DrawColumnHeader+=(s,e)=>e.DrawDefault=true;
        DrawSubItem+=(s,e)=>{
            var g=e.Graphics;var b=e.Bounds;var item=(Item)e.Item.Tag;
            using(var bg=new SolidBrush(e.Item.Selected?Color.FromArgb(65,62,143):e.ItemIndex%2==0?Looks.Pane:Color.FromArgb(20,25,59)))g.FillRectangle(bg,b);
            int k=Math.Max(1,b.Height/12);
            if(e.ColumnIndex==0){
                int y=b.Top+b.Height/2;
                using(var brush=new SolidBrush(item.Folder?Color.FromArgb(157,171,255):Looks.Muted)){
                    if(item.Folder){g.FillRectangle(brush,6*k,y-3*k,11*k,7*k);g.FillRectangle(brush,6*k,y-4*k,5*k,2*k);}
                    else{g.FillRectangle(brush,7*k,y-4*k,8*k,9*k);g.DrawLine(Pens.MidnightBlue,9*k,y,13*k,y);g.DrawLine(Pens.MidnightBlue,9*k,y+2*k,13*k,y+2*k);}
                }
                b.X+=22*k;b.Width-=24*k;
            }else b.Width-=6*k;
            using(var f=Looks.Font(e.ColumnIndex==0?14:12,item.Folder&&e.ColumnIndex==0))
            using(var ink=new SolidBrush(e.ColumnIndex==0?Looks.Light:Looks.Muted))
            using(var fmt=new StringFormat{Alignment=e.ColumnIndex==0?StringAlignment.Near:StringAlignment.Far,LineAlignment=StringAlignment.Center,FormatFlags=StringFormatFlags.NoWrap,Trimming=StringTrimming.EllipsisCharacter})
                g.DrawString(e.SubItem.Text,f,ink,b,fmt);
        };
        KeyDown+=(s,e)=>{if(e.Control&&e.KeyCode==Keys.A){BeginUpdate();foreach(ListViewItem it in Items)it.Selected=true;EndUpdate();e.SuppressKeyPress=true;}};
    }
    void Fit(){Fit(Width);}
    void Fit(int width){
        if(Columns.Count!=2||width<140)return;
        int size=width/4,name=Math.Max(40,width-size-SystemInformation.VerticalScrollBarWidth-5);
        if(Columns[0].Width!=name)Columns[0].Width=name;
        if(Columns[1].Width!=size)Columns[1].Width=size;
    }
    protected override void SetBoundsCore(int x,int y,int width,int height,BoundsSpecified specified){
        // Narrow the columns before the native control lays out its scroll bars.
        if(width<Width&&IsHandleCreated)Fit(width);
        base.SetBoundsCore(x,y,width,height,specified);
    }
    internal Item[] Selection(){return SelectedItems.Cast<ListViewItem>().Select(row=>(Item)row.Tag).ToArray();}
    internal void Fill(Item[] items){
        BeginUpdate();
        try{
            Items.Clear();
            foreach(var entry in items){
                var row=new ListViewItem(entry.Relative){Tag=entry,ToolTipText=entry.Relative};
                row.SubItems.Add(entry.Folder?"Ordner":Window.SizeText(entry.Size));Items.Add(row);
            }
            Fit();
        }finally{EndUpdate();}
    }
}
sealed partial class Window:SystemWindow {
    Label leftTitle,rightTitle,version;
    const string SiteUrl="https://n30n-gaming.de/";
    LinkLabel site;
    void OpenSite(){
        if(busy||origin!=null)return;
#if QA
        TestUrl=SiteUrl;
#else
        try{
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(SiteUrl){UseShellExecute=true});
        }catch(Exception ex)when(ex is System.ComponentModel.Win32Exception||ex is InvalidOperationException||ex is System.Security.SecurityException){
            info.Text="Bitte n30n-gaming.de im Browser öffnen.";
        }
#endif
    }
    void LayoutFooter(){
        if(!arranged||WindowState==FormWindowState.Minimized)return;
        float w=ClientSize.Width/unit,h=ClientSize.Height/unit;
        float small=Math.Max(0,Math.Min(1,(595-h)/125));
        float y=h-66+14*small,height=52-8*small,top=height*.54f;
        bool show=!busy&&info.Text.Length<=78&&info.Text.IndexOf('\n')<0;
        site.Visible=show;
        Place(info,30,y,w-188,show?top:height);
        Place(site,30,y+top,w-188,height-top);
        Place(version,w-156,y,124,height);
    }
    Button help;
    bool arranged;
    float unit=1;
    Bitmap scene;
    protected override void OnPaintBackground(PaintEventArgs e){
        if(!arranged||ClientSize.Width<=0||ClientSize.Height<=0){base.OnPaintBackground(e);return;}
        if(scene==null||scene.Size!=ClientSize){
            if(scene!=null)scene.Dispose();
            scene=new Bitmap(ClientSize.Width,ClientSize.Height);
            using(var g=Graphics.FromImage(scene))V15.Back(g,scene.Width,scene.Height,unit);
        }
        e.Graphics.DrawImageUnscaled(scene,0,0);
    }
    protected override void Dispose(bool disposing){
        if(disposing&&scene!=null){scene.Dispose();scene=null;}
        base.Dispose(disposing);
    }
    protected override void OnLoad(EventArgs e){
        base.OnLoad(e);
        using(var g=CreateGraphics())unit=g.DpiX/96f;
        var work=Screen.FromControl(this).WorkingArea;
        var nonClient=SizeFromClientSize(Size.Empty);
        unit=Math.Min(unit,Math.Max(1f,Math.Min((work.Width-nonClient.Width)/800f,(work.Height-nonClient.Height)/456f)));
        MinimumSize=SizeFromClientSize(new Size(Px(800),Px(456)));
        if(Width>work.Width||Height>work.Height){
            Size=new Size(Math.Min(Width,work.Width),Math.Min(Height,work.Height));
            if(StartPosition==FormStartPosition.CenterScreen)CenterToScreen();
        }
        arranged=true;Arrange();
    }
    protected override void OnResize(EventArgs e){
        base.OnResize(e);
        if(arranged&&WindowState!=FormWindowState.Minimized)Arrange();
    }
    int Px(float n){return (int)Math.Round(n*unit);}
    void Place(Control c,float x,float y,float width,float height){
        c.SetBounds(Px(x),Px(y),Px(x+width)-Px(x),Px(y+height)-Px(y));
    }
    void Arrange(){
        float w=ClientSize.Width/unit,h=ClientSize.Height/unit;
        float half=w/2,span=half-52,right=half+20;
        float compact=Math.Max(0,Math.Min(1,(960-w)/160));
        float stateX=470-60*compact,buttonW=151-38*compact;
        float small=Math.Max(0,Math.Min(1,(595-h)/125));
        float listTop=190-24*small,actionY=h-189+36*small,rowY=h-130+24*small;
        float pcFolder=151-34*compact,up=113-14*compact,homeW=117-41*compact;
        SuspendLayout();
        try{
            Place(connect,w-28-buttonW,10,buttonW,33);local.Bounds=connect.Bounds;
            Place(state,stateX,9,w-37-buttonW-stateX,33);
            Place(detail,stateX,44,w-stateX-26,37);
            Place(leftTitle,30,96,span-pcFolder-up-16,37);
            Place(rightTitle,right,96,span-homeW-up-16,37);
            Place(upPC,half-32-pcFolder-up,98,up,35);Place(other,half-22-pcFolder,98,pcFolder,35);
            Place(upFrame,w-42-homeW-up,98,up,35);Place(home,w-32-homeW,98,homeW,35);
            Place(pcPath,30,134,span,listTop-135);Place(dest,right,134,span,listTop-135);
            PlaceActions(leftOps,30,listTop,span);PlaceActions(rightOps,right,listTop,span);
            listTop+=35;
            Place(pc,30,listTop,span,actionY-listTop-9);blank.Bounds=pc.Bounds;
            Place(headset,right,listTop,span,actionY-listTop-9);empty.Bounds=headset.Bounds;
            Place(toFrame,30,actionY,span,43-6*small);Place(toPC,right,actionY,span,43-6*small);
            float section=(span-10)/2;
            Place(choose,30,rowY,section,40-6*small);stop.Bounds=choose.Bounds;
            Place(folders,40+section,rowY,section,40-6*small);
            float available=span-20;
            Place(refresh,right,rowY,available*.37f,40-6*small);
            Place(details,right+available*.37f+10,rowY,available*.23f,40-6*small);
            Place(help,right+available*.60f+20,rowY,available*.40f,40-6*small);
            double fraction=amount.Width/(double)Math.Max(1,progress.Width);
            Place(progress,30,h-76+14*small,w-62,4);
            amount.Size=new Size((int)Math.Round(progress.Width*fraction),progress.Height);
            LayoutFooter();
        }finally{ResumeLayout(false);}
        Invalidate(true);
    }
    Frame frame;bool busy,closed,automatic;string target="Downloads",pcDir;CancellationTokenSource cts;
    Label state,detail,dest,info,pcPath,empty,blank,amount;Button connect,folders,choose,other,stop,details,local,toFrame,toPC,upPC,upFrame,home,refresh;
    readonly Timer scan=new Timer{Interval=1000};
    string previous;
    int attempts;
    bool viaLocal,seenUsb,waiting;
    DateTime? retryAt;
    static string Attachment(){
        long arrival;var path=FrameUsb.Find(out arrival);
        return path==null?null:path+"|"+arrival;
    }
    Func<string> findDevice=Attachment;
    Func<DateTime> clock=()=>DateTime.UtcNow;
    readonly ToolTip tip=new ToolTip();string report="";
    readonly Func<bool,Action<string>,Frame> factory;
    Browser pc,headset,origin;Item[] dragged;Control progress;
    const string marker="N30N.USB.InternalSelection";
    internal Window(Func<bool,Action<string>,Frame> factory,bool auto,string startPC=null){
        this.factory=factory;automatic=auto;
        Looks.Setup(this,"N30N USB für Steam Frame   ·   Dateitransfer",960,612);StartPosition=FormStartPosition.CenterScreen;
        FormBorderStyle=FormBorderStyle.Sizable;MaximizeBox=MinimizeBox=true;SizeGripStyle=SizeGripStyle.Auto;
        DoubleBuffered=true;ResizeRedraw=true;
        string profile=Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        pcDir=startPC??Path.Combine(profile,"Downloads");
        if(!Directory.Exists(pcDir))pcDir=profile;
        state=Looks.Label(this,"●   Warte auf die Frame",470,12,298,28,16,Looks.Amber,true);
        detail=Looks.Label(this,"Entwicklermodus einschalten und USB-Datenkabel anschließen.",470,39,455,39,13,Looks.Muted);
        connect=Looks.Btn(this,"Verbinden",781,10,151,33,true);
        local=Looks.Btn(this,"ADB nutzen",781,10,151,33,true);local.Visible=false;
        leftTitle=Looks.Label(this,"Dieser PC",30,97,163,36,21,Looks.Light,true);
        rightTitle=Looks.Label(this,"Steam Frame",500,97,194,36,21,Looks.Light,true);
        upPC=Looks.Btn(this,"Ebene hoch",184,98,113,35);
        other=Looks.Btn(this,"PC-Ordner …",307,98,151,35);
        upFrame=Looks.Btn(this,"Ebene hoch",688,98,114,35);
        home=Looks.Btn(this,"Home",811,98,117,35);
        pcPath=Looks.Label(this,"",30,137,428,49,14,Looks.Mint,true);
        dest=Looks.Label(this,"",500,137,429,49,14,Looks.Mint,true);
        pc=new Browser{Bounds=new Rectangle(30,190,428,223),AccessibleName="Dateien auf dem PC"};
        headset=new Browser{Bounds=new Rectangle(500,190,428,223),AccessibleName="Dateien auf der Frame"};
        empty=Looks.Label(this,"",505,243,418,101,15,Looks.Muted);
        blank=Looks.Label(this,"Ordner ist leer",35,243,418,101,15,Looks.Muted);
        foreach(var label in new[]{empty,blank}){label.TextAlign=ContentAlignment.MiddleCenter;label.BackColor=Looks.Pane;label.AllowDrop=true;}
        Controls.Add(pc);Controls.Add(headset);
        toFrame=Looks.Btn(this,"Auf die Frame kopieren  →",30,423,428,43,true);
        toPC=Looks.Btn(this,"←  Auf den PC kopieren",500,423,428,43,true);
        choose=Looks.Btn(this,"Dateien wählen …",30,482,200,40);
        folders=Looks.Btn(this,"Ordner senden …",241,482,217,40);
        stop=Looks.Btn(this,"Abbrechen",30,482,201,40);stop.Visible=false;
        refresh=Looks.Btn(this,"Aktualisieren",500,482,154,40);
        details=Looks.Btn(this,"Bericht",665,482,93,40);
        help=Looks.Btn(this,"Hilfe & Lizenzen",769,482,159,40);
        progress=new Panel{Bounds=new Rectangle(30,536,898,4),BackColor=Looks.Border};Controls.Add(progress);
        amount=Looks.Label(progress,"",0,0,0,4,10,Looks.Mint);amount.BackColor=Looks.Mint;
        info=Looks.Label(this,"Zum Kopieren in die andere Liste oder in den Explorer ziehen.",30,546,775,52,15,Looks.Light);
        version=Looks.Label(this,"v1.0.1",805,546,124,52,13,Looks.Muted,true);version.TextAlign=ContentAlignment.MiddleRight;
        const string domain="n30n-gaming.de";
        const string lead="VR-Preise vergleichen und unsere Guides entdecken auf ";
        site=new LinkLabel{
            AutoSize=false,UseCompatibleTextRendering=true,UseMnemonic=false,
            Text=lead+domain,LinkArea=new LinkArea(lead.Length,domain.Length),
            LinkColor=Looks.Mint,ActiveLinkColor=Looks.Light,VisitedLinkColor=Looks.Mint,
            LinkBehavior=LinkBehavior.HoverUnderline,BackColor=Color.Transparent,
            TextAlign=ContentAlignment.MiddleLeft,Font=Looks.Font(13),ForeColor=Color.FromArgb(159,170,201),
            AccessibleName="N30N Gaming im Standardbrowser öffnen",TabStop=true
        };
        Controls.Add(site);
        site.LinkClicked+=(s,e)=>OpenSite();
        tip.SetToolTip(site,"Im Browser öffnen   ·   "+SiteUrl);
        info.TextChanged+=(s,e)=>{LayoutFooter();tip.SetToolTip(info,info.Text);};
        connect.Click+=(s,e)=>{if(frame!=null){Disconnect();previous=null;attempts=0;retryAt=null;waiting=false;scan.Stop();Set("Getrennt","Zum erneuten Verbinden auf „Verbinden“ klicken.",false);RefreshState();}else{attempts=0;retryAt=null;Connect(false);}};
        local.Click+=(s,e)=>{
            if(MessageBox.Show(this,"USB ist belegt. Den laufenden lokalen ADB-Dienst verwenden? Nur bei einem vertrauten Programm wie SideQuest zustimmen.","Lokales ADB verwenden",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)==DialogResult.Yes)Connect(true);
        };
        details.Click+=(s,e)=>ShowText("Übertragungsbericht",report);
        help.Click+=(s,e)=>{using(var r=new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("OFL.txt")))ShowText("Hilfe & Lizenzen",HelpText+"\n\nOxanium\n"+r.ReadToEnd());};
        leftOps=InstallActions(pc,blank,false);
        rightOps=InstallActions(headset,empty,true);
        pc.ItemActivate+=(s,e)=>EnterRow(pc);headset.ItemActivate+=(s,e)=>EnterRow(headset);
        foreach(var pane in new[]{pc,headset}){
            pane.SelectedIndexChanged+=(s,e)=>EnabledActions();
            pane.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Back){if(pane==pc)upPC.PerformClick();else upFrame.PerformClick();e.SuppressKeyPress=true;}};
            pane.ItemDrag+=(s,e)=>{
                if(frame==null||busy||origin!=null||e.Button!=MouseButtons.Left)return;
                dragged=pane.Selection();if(dragged.Length==0)return;
                origin=pane;
                try{
                    if(pane==headset)DragFromFrame(data=>pane.DoDragDrop(data,DragDropEffects.Copy));
                    else pane.DoDragDrop(new DataObject(marker,"selection"),DragDropEffects.Copy);
                }
                finally{origin=null;dragged=null;ResetHover();}
            };
        }
        foreach(var surface in new Control[]{pc,headset,empty,blank,dest,pcPath}){
            bool right=surface==headset||surface==empty||surface==dest;
            surface.AllowDrop=true;
            surface.DragEnter+=(s,e)=>CanDrop(right,e);
            surface.DragLeave+=(s,e)=>ResetHover();
            surface.DragDrop+=(s,e)=>Accept(right,e);
        }
        upPC.Click+=(s,e)=>{var parent=Directory.GetParent(pcDir);if(parent!=null)ReadPC(parent.FullName);};
        upFrame.Click+=(s,e)=>Navigate(target.Contains("/")?target.Substring(0,target.LastIndexOf('/')):"");
        home.Click+=(s,e)=>Navigate("");
        other.Click+=(s,e)=>PickFolder(false);
        refresh.Click+=(s,e)=>{ReadPC(pcDir);if(frame!=null)Navigate(target);};
        choose.Click+=(s,e)=>SelectFiles();
        folders.Click+=(s,e)=>PickFolder(true);
        toFrame.Click+=(s,e)=>Start(pc.Selection().Select(t=>t.Source).ToArray());
        toPC.Click+=(s,e)=>Start(null,headset.Selection());
        stop.Click+=(s,e)=>{if(cts!=null){cts.Cancel();stop.Enabled=false;info.Text="Abbruch läuft …";}};
        scan.Tick+=(s,e)=>CheckDevice();
        Shown+=(s,e)=>{ReadPC(pcDir);if(auto){scan.Start();CheckDevice();}};
        FormClosing+=(s,e)=>{if(busy||origin!=null){e.Cancel=true;if(cts!=null)cts.Cancel();info.Text="Bitte warten, bis der laufende Vorgang beendet ist.";return;}closed=true;scan.Stop();Disconnect();};
        FormClosed+=(s,e)=>{scan.Dispose();tip.Dispose();};
        RefreshState();ResumeLayout(true);
    }
    // The shell requests each item synchronously. Keep the USB work off the UI
    // thread. Only the active transfer may use the Frame while OLE is waiting.
    T ExportWork<T>(Func<CancellationToken,T> work,string message){
        // Explorer can call IDataObject from a worker while DoDragDrop blocks
        // this window. A synchronous Invoke would make both sides wait forever.
        // ExplorerDrag serializes requests, and origin blocks the USB scanner.
        if(InvokeRequired)return work(CancellationToken.None);
        if(busy||closed||frame==null)throw new IOException("Keine aktive Verbindung.");
        busy=true;cts=new CancellationTokenSource();var token=cts.Token;
        string prior=info.Text;
        try{
            info.Text=message;RefreshState();
            var job=Task.Run(()=>work(token));
            while(!job.IsCompleted){
                Application.DoEvents();
                if(!job.IsCompleted)Thread.Sleep(16);
            }
            return job.GetAwaiter().GetResult();
        }finally{
            cts.Dispose();cts=null;busy=false;info.Text=prior;RefreshState();
        }
    }
    ExplorerDrag CreateExport(Item[] selection){
        Frame device=frame;
        return new ExplorerDrag(marker,
            ()=>ExportWork(token=>device.DownloadPlan(selection,token).ToArray(),"Explorer   ·   Ordner werden eingelesen …"),
            (it,tmp,created)=>ExportWork(token=>{
                var watch=System.Diagnostics.Stopwatch.StartNew();
                device.Pull(it,tmp,(entry,count,verify)=>{
                    if(!token.CanBeCanceled||(!verify&&watch.ElapsedMilliseconds<120))return;
                    watch.Restart();
                    BeginInvoke((Action)(()=>{
                        if(cts==null||cts.Token!=token)return;
                        amount.Width=(int)(progress.Width*(count/(double)Math.Max(1,entry.Size)));
                        info.Text=(verify?"Prüfe  ":"Explorer   ·   "+SizeText(count)+" von "+SizeText(entry.Size)+"   ·   ")+entry.Relative;
                    }));
                },token,created);
                return true;
            },"Explorer   ·   "+it.Relative));
    }
    void DragFromFrame(Func<ExplorerDrag,DragDropEffects> send){
        var data=CreateExport(dragged);
        DragDropEffects result;
        using(data)result=send(data);
        if(busy)return; // The internal drop has its own progress and report.
        if(data.Error!=null){
            info.Text="Explorer   ·   "+data.Error;
            report=info.Text;
            if(data.LinkError!=null)Lost(data.LinkError);
            else if(data.Requested){Disconnect();Set("Bitte erneut verbinden","Übertragung zum Explorer wurde unterbrochen.",false);}
            amount.Width=0;RefreshState();
        }else if(result==DragDropEffects.Copy&&data.Prepared){
            amount.Width=progress.Width;ReadPC(pcDir);
            info.Text="An den Explorer übergeben. Windows verwaltet den Zielordner.";
        }else if(data.Requested){amount.Width=0;info.Text="Explorer-Übertragung beendet. Ziel bitte überprüfen.";}
    }
    void EnabledActions(){
        UpdateActions();
        bool ready=!busy&&frame!=null;
        toFrame.Enabled=ready&&pc.SelectedItems.Count>0;
        toPC.Enabled=ready&&headset.SelectedItems.Count>0;
    }
    void CanDrop(bool right,DragEventArgs e){
        bool ok=!busy&&frame!=null&&(e.AllowedEffect&DragDropEffects.Copy)!=0&&
            (origin==null?right&&e.Data.GetDataPresent(DataFormats.FileDrop):origin==(right?pc:headset)&&e.Data.GetDataPresent(marker));
        e.Effect=ok?DragDropEffects.Copy:DragDropEffects.None;
        if(ok){var card=right?dest:pcPath;card.BackColor=Looks.Border;card.ForeColor=Color.White;}
    }
    void ResetHover(){foreach(var card in new[]{dest,pcPath}){card.BackColor=Color.Transparent;card.ForeColor=Looks.Mint;}}
    void Accept(bool right,DragEventArgs e){
        CanDrop(right,e);ResetHover();if(e.Effect!=DragDropEffects.Copy)return;
        if(origin==null)Start((string[])e.Data.GetData(DataFormats.FileDrop));
        else if(right)Start(dragged.Select(x=>x.Source).ToArray());
        else Start(null,dragged);
    }
    void EnterRow(Browser pane){
        if(busy)return;
        var entries=pane.Selection();if(entries.Length!=1||!entries[0].Folder)return;
        if(pane==pc)ReadPC(entries[0].Source);else Navigate(entries[0].Source);
    }
    void ReadPC(string folder){
        try {
            string real=Frame.SafeLocal(folder);
            var contents=new DirectoryInfo(real).EnumerateFileSystemInfos().Where(f=>!Frame.IsBin(f.Name)&&(f.Attributes&(FileAttributes.Hidden|FileAttributes.System|FileAttributes.ReparsePoint))==0)
            .Select(f=>new Item{Relative=f.Name,Source=f.FullName,Size=f is FileInfo?((FileInfo)f).Length:0,Folder=f is DirectoryInfo})
            .OrderByDescending(f=>f.Folder).ThenBy(f=>f.Relative,StringComparer.CurrentCultureIgnoreCase).ToArray();
            pc.Fill(contents);pcDir=real;
        }catch(Exception e){info.Text="PC-Ordner nicht verfügbar. "+e.Message;}
        RefreshState();
    }
    async void Navigate(string folder){
        if(busy||frame==null)return;busy=true;RefreshState();
        try{var rows=await Task.Run(()=>frame.Browse(folder));target=folder;headset.Fill(rows);info.Text="Rechts geöffnet: "+RemotePath();}
        catch(FrameUsb.Interrupted ex){Lost(ex);info.Text="Ordnerwechsel unterbrochen.";}
        catch(Exception ex){info.Text=ex.Message;}
        finally{busy=false;RefreshState();}
    }
    string RemotePath(){return Frame.Home+(target==""?"":"/"+target);}

    void ShowText(string title,string text){
        using(var dialog=new SystemWindow()){
            Looks.Setup(dialog,title,640,460);
            var view=new TextBox{ReadOnly=true,Multiline=true,ScrollBars=ScrollBars.Vertical,BackColor=Looks.Pane,ForeColor=Looks.Light,
                Font=Looks.Font(16),BorderStyle=BorderStyle.None,Bounds=new Rectangle(20,20,600,355),Text=text.Replace("\r","").Replace("\n","\r\n")};
            dialog.Controls.Add(view);var close=Looks.Btn(dialog,"Schließen",463,393,157,44,true);close.DialogResult=DialogResult.OK;
            dialog.CancelButton=close;dialog.ResumeLayout(true);dialog.ShowDialog(this);
        }
    }
    internal const string HelpText=@"N30N USB für Steam Frame  •  1.0.1  •  Windows

1. Auf der Frame unter Steam → Einstellungen → System den Entwicklermodus einschalten. USB-Datenkabel hinten am Kopfband mit dem PC verbinden. Frame wach halten.
2. Wenn die Brille fragt, den eigenen PC bestätigen. Bei „USB belegt“ SideQuest schließen oder das bereits laufende lokale ADB bewusst auswählen.
3. Links siehst du den PC, rechts die Frame. Die Pfade über den Listen zeigen den geöffneten Ordner. Doppelklick öffnet einen Unterordner. „Ebene hoch“ wechselt zum übergeordneten Ordner.
4. Eine oder mehrere Dateien oder Ordner markieren und auf die andere Seite ziehen. Alternativ die jeweilige Kopierschaltfläche verwenden. Innerhalb der App ist der oben angezeigte Ordner der Gegenseite das Ziel. Mit Strg oder Umschalt kannst du mehrere Einträge markieren.
5. „Dateien wählen“ und „Ordner senden“ öffnen die Windows-Auswahl und kopieren direkt zur Frame. „PC-Ordner“ legt das Ziel für den Rückweg fest. Du kannst Dateien und Ordner zwischen Explorer und rechter Liste in beide Richtungen ziehen. Auch der Desktop ist ein Ziel. Beim Ablegen außerhalb der App entscheidet Windows über gleichnamige Dateien. Die App prüft die Kopie im temporären PC-Ordner vor der Übergabe an Windows. Auf der Frame werden versteckte Dateien und symbolische Links ausgelassen.

6. Rechtsklick in eine Liste öffnet das Menü. Mit „Neuer Ordner“ legst du hier einen Ordner an. „Löschen“ verschiebt die Auswahl nach Rückfrage in den versteckten .N30N-Papierkorb des aktuellen Ordners. „Zurückholen“ stellt die letzte Löschung dort wieder her. Auch nach einem Neustart. Der Papierkorb belegt weiter Speicherplatz.

7. Bei gleichen Dateinamen kannst du „Ersetzen“, „Überspringen“ oder „Abbrechen“ wählen. „Ersetzen“ tauscht die alte Datei nach erfolgreicher Prüfung aus. Die alte Version kommt dabei nicht in den Papierkorb. Beim Ziehen in den Explorer entscheidet Windows.

Innerhalb der App werden Kopien mit SHA-256 geprüft. Vorhandene Ordner werden ergänzt. Ein Abbruch lässt fertige Kopien bestehen. Nach Kabelverlust kann im Ziel ein versteckter Ordner .n30n-… zurückbleiben. Bei einem Fehler bitte neu verbinden.

Der Transfer läuft lokal ohne SSH, Internet oder Telemetrie. Nur bei Klick auf n30n-gaming.de öffnet sich die Website im Standardbrowser. Bei einer USB-Schlüsselanfrage erzeugt Windows einen Schlüssel im eigenen Benutzerprofil. Vertraue nur deinem eigenen PC. Entwicklermodus bei Nichtgebrauch ausschalten.

Kostenlose Nutzung. Details in LIZENZ.txt und KOMPONENTEN.txt neben der EXE. Eigenständiges Projekt von N30N. Keine Verbindung zu Valve oder Google.";
    void PickFolder(bool send){
        if(busy||(send&&frame==null))return;
        try{
            var active=frame;
            var path=WindowsShell.Folder(Handle,pcDir,send?"PC-Ordner senden an "+RemotePath():"PC-Ordner öffnen",send?"Ordner senden":"Ordner auswählen");
            if(path==null)return;
            if(!send)ReadPC(path);
            else if(frame!=null&&frame==active)Start(new[]{path});
            else info.Text="Verbindung geändert. Bitte das Ziel prüfen und neu auswählen.";
        }catch(Exception ex){info.Text="Ordnerauswahl fehlgeschlagen. "+ex.Message;}
    }
    void SelectFiles(){
        if(busy||frame==null)return;
        var active=frame;
        using(var f=new OpenFileDialog{AutoUpgradeEnabled=true,RestoreDirectory=true,InitialDirectory=pcDir,Multiselect=true,Title="Dateien senden an "+RemotePath(),CheckFileExists=true})
            if(f.ShowDialog(this)==DialogResult.OK&&frame==active)Start(f.FileNames);
    }
    void Set(string first,string sub,bool ok){
        state.Text="●   "+first;state.ForeColor=ok?Looks.Mint:Looks.Amber;detail.Text=sub;tip.SetToolTip(detail,sub);
    }
    void RefreshState() {
        LayoutFooter();
        bool ready=!busy&&frame!=null;
        choose.Enabled=folders.Enabled=ready;
        other.Enabled=refresh.Enabled=!busy;
        upPC.Enabled=!busy&&Directory.GetParent(pcDir)!=null;
        home.Enabled=upFrame.Enabled=ready&&target!="";
        connect.Enabled=local.Enabled=!busy;connect.Text=frame==null?"Verbinden":"Trennen";
        choose.Visible=folders.Visible=cts==null;stop.Visible=cts!=null;stop.Enabled=true;
        dest.Text=frame==null?"Noch nicht verbunden":RemotePath();
        pcPath.Text=pcDir;tip.SetToolTip(pcPath,pcDir);tip.SetToolTip(dest,dest.Text);
        details.Enabled=report.Length>0&&!busy;
        headset.Visible=headset.Items.Count>0;pc.Visible=pc.Items.Count>0;
        empty.Visible=headset.Items.Count==0;blank.Visible=pc.Items.Count==0;
        empty.Text=frame==null?"Hier erscheint die Ordnerstruktur,\nsobald die Frame verbunden ist.":"Dieser Ordner ist leer.\nDateien vom PC hier ablegen.";
        EnabledActions();
    }
    void Disconnect(){if(frame!=null)frame.Dispose();frame=null;headset.Items.Clear();local.Visible=false;connect.Visible=true;target="Downloads";}
    void Lost(Exception error){
        seenUsb=true;Disconnect();retryAt=null;
        if(!automatic||viaLocal||attempts>=3){
            Set("Verbindung prüfen",error.Message+" Bitte neu verbinden.",false);return;
        }
        int delay=2<<attempts++;
        retryAt=clock().AddSeconds(delay);
        Set("USB kurz unterbrochen","Neuer Versuch in "+delay+" s. "+error.Message,false);
    }
    void CheckDevice(){
        if(busy||closed||origin!=null||!scan.Enabled)return;
        try{
            string path=findDevice();
            if(path==null){
                if(!waiting||previous!=null||retryAt.HasValue){
                    Disconnect();previous=null;retryAt=null;attempts=0;waiting=true;
                    Set(seenUsb?"Windows erkennt die Frame nicht":"Warte auf die Frame",
                        seenUsb?"Suche läuft. Frame aufwecken, bei Bedarf USB neu verbinden.":
                        "Entwicklermodus einschalten und USB-Datenkabel anschließen.",false);
                    RefreshState();
                }
                return;
            }
            waiting=false;seenUsb=true;
            if(path!=previous){
                Disconnect();previous=path;attempts=0;retryAt=null;RefreshState();Connect(false);
            }else if(frame==null&&retryAt.HasValue&&clock()>=retryAt.Value)Connect(false);
        }catch(Exception ex){Disconnect();previous=null;waiting=false;retryAt=null;Set("USB prüfen",ex.Message,false);RefreshState();}
    }
    internal async void Connect(bool useServer) {
        if(busy||frame!=null)return;
        retryAt=null;viaLocal=useServer;waiting=false;
        if(automatic){try{previous=findDevice();scan.Start();}catch(Exception x){Set("USB prüfen",x.Message,false);return;}}
        busy=true;local.Visible=false;connect.Visible=true;RefreshState();
        Set("Verbindung wird geprüft …","Die Frame bitte wach halten.",false);
        var ui=new Progress<string>(s=>{if(!closed&&busy&&frame==null)Set("Freigabe erforderlich",s,false);});
        try {
            frame=await Task.Run(()=>factory(useServer,((IProgress<string>)ui).Report));
            var root=await Task.Run(()=>frame.Browse(""));
            target=root.Any(x=>x.Relative=="Downloads"&&x.Folder)?"Downloads":"";
            headset.Fill(target==""?root:await Task.Run(()=>frame.Browse(target)));
            attempts=0;seenUsb=true;
            Set("Frame verbunden",useServer?"USB über lokalen ADB-Dienst":"USB direkt  ·  Kopieren in beide Richtungen",true);
        } catch(FrameUsb.Busy x){Set("USB belegt",x.Message,false);local.Visible=true;connect.Visible=false;}
        catch(FrameUsb.Interrupted ex){Lost(ex);}
        catch(Exception x){Disconnect();Set("Verbindung prüfen",x.Message,false);}
        finally {busy=false;RefreshState();}
    }
    internal static string SizeText(long n){if(n<1024)return n+" B";if(n<1048576)return (n/1024d).ToString("0.#")+" KB";if(n<1073741824)return (n/1048576d).ToString("0.#")+" MB";return (n/1073741824d).ToString("0.00")+" GB";}
    #if QA
    internal void CompactPreview(){
        float old=unit;Size min=MinimumSize,original=Size;
        unit=1;MinimumSize=SizeFromClientSize(new Size(800,456));Size=MinimumSize;Arrange();
        try{Test.Shot(this,"Kompakt100");Test.CheckLayout(this);}
        finally{unit=old;MinimumSize=min;Size=original;Arrange();}
    }
    internal void TestDetection(Func<string> detect,Func<DateTime> time){
        automatic=true;findDevice=detect;clock=time;scan.Start();scan.Interval=60000;CheckDevice();
    }
    internal void TestTick(){CheckDevice();}
    internal void TestDisconnect(){connect.PerformClick();}
    internal string TestUrl {get;private set;}
    internal bool Running {get{return busy;}}
    internal bool IsConnected {get{return frame!=null;}}
    internal void DropForTest(DragEventArgs args){Accept(true,args);}
    internal Browser LeftPane{get{return pc;}}
    internal Browser RightPane{get{return headset;}}
    internal void TestFolder(){EnterRow(headset);}
    internal void TestExplorer(Func<ExplorerDrag,DragDropEffects> send){
        origin=headset;dragged=headset.Selection();
        try{DragFromFrame(send);}finally{origin=null;dragged=null;ResetHover();}
    }
    internal void TestRemoteDrag(){
        TestExplorer(data=>{
            var args=new DragEventArgs(new DataObject(data),1,0,0,DragDropEffects.Copy,DragDropEffects.None);
            Accept(false,args);return args.Effect;
        });
    }
    #endif
    internal async void Start(string[] paths,Item[] incoming=null) {
        bool download=incoming!=null;
        if(busy||frame==null||(download?incoming.Length==0:paths==null||paths.Length==0))return;
        busy=true;cts=new CancellationTokenSource();var token=cts.Token;
        report="";amount.Width=0;info.Text="Dateiliste wird vorbereitet …";RefreshState();
        var summary=new Report();string location=download?"Frame → PC   "+pcDir:"PC → Frame   "+RemotePath();
        string current="";string problem=null;
        try{
            var list=await Task.Run(()=>download?frame.DownloadPlan(incoming,token):Plan.Build(paths,token));
            long total=list.Sum(i=>i.Size);
            var stamp=System.Diagnostics.Stopwatch.StartNew();
            Action<Item,long,bool> update=(item,done,checking)=>{
                current=item.Relative;
                if(stamp.ElapsedMilliseconds<90&&done>0&&!checking)return;
                stamp.Restart();
                long count=summary.Bytes+done;string line=SizeText(count)+" von "+SizeText(total);
                string name=item.Relative;
                BeginInvoke((Action)(()=>{if(cts==null||cts.Token!=token)return;
                    info.Text=(checking?"Prüfe  ":download?"Zum PC   ·   ":"Zur Frame   ·   ")+line+"   ·   "+name;
                    amount.Width=(int)(progress.Width*(total==0?0:Math.Min(1,count/(double)total)));}));
            };
            await Task.Run(()=>{if(download)frame.Receive(pcDir,list,summary,update,token,ConfirmReplace);else frame.Transfer(target,list,summary,update,token,ConfirmReplace);});
            amount.Width=progress.Width;
            info.Text=(download?"Auf dem PC":"Auf der Frame")+"   ·   "+summary.Good+" geprüft   ·   "+(summary.Replaced>0?summary.Replaced+" ersetzt   ·   ":"")+summary.Skipped+" übersprungen   ·   "+summary.EmptyFolders+" Ordner";
            if(download)ReadPC(pcDir);else headset.Fill(await Task.Run(()=>frame.Browse(target)));
        } catch(Exception x){
            bool cancel=x is OperationCanceledException;
            problem=cancel?"Abgebrochen":x.Message;
            info.Text=problem+"   ·   "+summary.Good+" geprüft. Details im Bericht.";
            if(download)ReadPC(pcDir);
            if(x is FrameUsb.Interrupted)Lost(x);
            else{Disconnect();Set("Bitte erneut verbinden","Der Zielordner der Frame wird neu eingelesen.",false);}
        } finally{
            report=location+"\n\nGeprüfte Dateien: "+summary.Good+"\nErsetzt: "+summary.Replaced+"\nÜbersprungen: "+summary.Skipped+
                (problem!=null?"\n\n"+problem+"\n"+current:"")+"\n\n"+string.Join("\n",summary.Omitted);
            cts.Dispose();cts=null;busy=false;RefreshState();
        }
    }
}
}
