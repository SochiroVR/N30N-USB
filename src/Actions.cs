using System;
using System.IO;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace N30N {
sealed partial class Window {
    sealed class Actions {
        internal Button create,remove,restore;
        internal ContextMenuStrip menu;
    }
    Actions leftOps,rightOps;
    sealed class MenuColors:ProfessionalColorTable {
        public override Color MenuItemSelected{get{return Looks.Border;}}
        public override Color MenuItemBorder{get{return Looks.Mint;}}
        public override Color ToolStripDropDownBackground{get{return Looks.Pane;}}
        public override Color MenuBorder{get{return Looks.Border;}}
    }
    Actions InstallActions(Browser pane,Label placeholder,bool remote){
        var bar=new Actions{
            create=Looks.Btn(this,W.NewFolder,0,0,124,30),
            remove=Looks.Btn(this,W.DeletePrompt,0,0,104,30),
            restore=Looks.Btn(this,W.Restore,0,0,120,30)
        };
        bar.create.Click+=(s,e)=>Manage(remote,0);
        bar.remove.Click+=(s,e)=>Manage(remote,1);
        bar.restore.Click+=(s,e)=>Manage(remote,2);
        tip.SetToolTip(bar.restore,W.UndoHint);
        var menu=bar.menu=new ContextMenuStrip{ShowImageMargin=false,ShowCheckMargin=false,
            BackColor=Looks.Pane,ForeColor=Looks.Light,Renderer=new ToolStripProfessionalRenderer(new MenuColors())};
        var open=new ToolStripMenuItem(W.OpenFolder,null,(s,e)=>EnterRow(pane));
        var send=new ToolStripMenuItem(remote?W.CopyPC:W.CopyFrame,null,(s,e)=>(remote?toPC:toFrame).PerformClick());
        var create=new ToolStripMenuItem(W.NewPrompt,null,(s,e)=>bar.create.PerformClick()){ShortcutKeyDisplayString=W.NewKey};
        var remove=new ToolStripMenuItem(W.DeletePrompt,null,(s,e)=>bar.remove.PerformClick()){ShortcutKeyDisplayString=W.DeleteKey};
        var restore=new ToolStripMenuItem(W.UndoPrompt,null,(s,e)=>bar.restore.PerformClick()){ShortcutKeyDisplayString=W.UndoKey};
        menu.Items.AddRange(new ToolStripItem[]{open,send,new ToolStripSeparator(),create,remove,restore,new ToolStripSeparator(),
            new ToolStripMenuItem(W.Refresh,null,(s,e)=>refresh.PerformClick())});
        foreach(ToolStripItem item in menu.Items)item.ForeColor=Looks.Light;
        menu.Opening+=(s,e)=>{
            open.Text=W.OpenFolder;send.Text=remote?W.CopyPC:W.CopyFrame;
            create.Text=W.NewPrompt;remove.Text=W.DeletePrompt;restore.Text=W.UndoPrompt;
            create.ShortcutKeyDisplayString=W.NewKey;remove.ShortcutKeyDisplayString=W.DeleteKey;
            restore.ShortcutKeyDisplayString=W.UndoKey;menu.Items[7].Text=W.Refresh;
            if(busy||origin!=null||(remote&&frame==null)){e.Cancel=true;return;}
            var selection=pane.Selection();
            open.Visible=selection.Length==1&&selection[0].Folder;
            send.Visible=remove.Visible=selection.Length>0;
            send.Enabled=frame!=null;
            menu.Items[2].Visible=selection.Length>0;
        };
        pane.ContextMenuStrip=placeholder.ContextMenuStrip=menu;
        pane.MouseDown+=(s,e)=>{
            if(e.Button!=MouseButtons.Right||busy)return;
            var row=pane.GetItemAt(e.X,e.Y);
            if(row==null||!row.Selected){
                pane.SelectedItems.Clear();
                if(row!=null){row.Selected=true;row.Focused=true;}
            }
        };
        pane.KeyDown+=(s,e)=>{
            if(e.KeyData==Keys.Delete)bar.remove.PerformClick();
            else if(e.KeyData==(Keys.Control|Keys.Shift|Keys.N))bar.create.PerformClick();
            else if(e.KeyData==(Keys.Control|Keys.Z))bar.restore.PerformClick();
            else return;
            e.SuppressKeyPress=true;
        };
        FormClosed+=(s,e)=>menu.Dispose();
        return bar;
    }
    void PlaceActions(Actions bar,float x,float y,float width){
        float third=(width-14)/3;
        Place(bar.create,x,y,third+4,29);
        Place(bar.remove,x+third+11,y,third-8,29);
        Place(bar.restore,x+third*2+10,y,third+4,29);
    }
    void UpdateActions(){
        if(leftOps==null||rightOps==null)return;
        leftOps.create.Enabled=leftOps.restore.Enabled=!busy;
        rightOps.create.Enabled=rightOps.restore.Enabled=!busy&&frame!=null;
        leftOps.remove.Enabled=!busy&&pc.SelectedItems.Count>0;
        rightOps.remove.Enabled=!busy&&frame!=null&&headset.SelectedItems.Count>0;
    }
    string FolderName(string path){
        using(var dialog=new SystemWindow()){
            Looks.Setup(dialog,W.NewFolder,510,178);
            Looks.Label(dialog,path,18,8,474,52,14,Looks.Muted);
            var input=new TextBox{Font=new Font("Segoe UI",11f),Bounds=new Rectangle(20,66,469,32),MaxLength=255,Text=W.NewFolder};
            dialog.Controls.Add(input);
            var cancel=Looks.Btn(dialog,W.Cancel,170,119,150,38);cancel.DialogResult=DialogResult.Cancel;
            var ok=Looks.Btn(dialog,W.Create,330,119,159,38,true);ok.DialogResult=DialogResult.OK;
            dialog.AcceptButton=ok;dialog.CancelButton=cancel;
            dialog.Shown+=(s,e)=>{input.Focus();input.SelectAll();};
            dialog.ResumeLayout(true);
            return dialog.ShowDialog(this)==DialogResult.OK?input.Text:null;
        }
    }
    bool Question(string title,string text,string action,string decline,bool abort){
        using(var dialog=new SystemWindow()){
            Looks.Setup(dialog,title,536,272);
            var view=new TextBox{ReadOnly=true,Multiline=true,ScrollBars=ScrollBars.Vertical,TabStop=false,
                Font=new Font("Segoe UI",10.5f),BackColor=Looks.Pane,ForeColor=Looks.Light,BorderStyle=BorderStyle.None,
                Bounds=new Rectangle(18,18,500,174),Text=text.Replace("\n","\r\n")};
            dialog.Controls.Add(view);
            var yes=Looks.Btn(dialog,action,18,210,155,42);yes.DialogResult=DialogResult.Yes;
            var no=Looks.Btn(dialog,decline,184,210,174,42,true);no.DialogResult=DialogResult.No;
            if(abort){
                var cancel=Looks.Btn(dialog,W.Cancel,369,210,149,42);cancel.DialogResult=DialogResult.Cancel;
                dialog.CancelButton=cancel;
            }else dialog.CancelButton=no;
            dialog.AcceptButton=no;dialog.Shown+=(s,e)=>no.Focus();dialog.ResumeLayout(true);
            var answer=dialog.ShowDialog(this);
            if(abort&&answer==DialogResult.Cancel)throw new OperationCanceledException();
            return answer==DialogResult.Yes;
        }
    }
#if QA
    internal Func<string,bool> TestConfirm;
    internal Func<string,string> TestName;
#endif
    bool ConfirmReplace(string path){
        if(InvokeRequired)return (bool)Invoke(new Func<string,bool>(ConfirmReplace),path);
        if(cts==null||cts.IsCancellationRequested)return false;
#if QA
        if(TestConfirm!=null)return TestConfirm(path);
#endif
        return Question(W.ReplaceQuestion,W.Exists+path+
            W.ReplaceWarning,
            W.Replace,W.Skip,true);
    }
    async void Manage(bool remote,int mode){
        if(busy||origin!=null||closed||(remote&&frame==null))return;
        Frame device=remote?frame:null;
        string folder=remote?target:pcDir,where=remote?RemotePath():pcDir;
        var selected=(remote?headset:pc).Selection();
        if(mode==1&&selected.Length==0)return;
        busy=true;RefreshState();
        string result=null;
        try{
            if(mode==0){
                string name;
#if QA
                if(TestName!=null)name=TestName(where);else
#endif
                name=FolderName(where);
                if(name==null)return;
                await Task.Run(()=>Frame.NewFolder(device,folder,name));
                result=W.Created+name;
            }else{
                bool restore=mode==2;
                string group=null;
                if(restore){
                    var last=await Task.Run(()=>Frame.Latest(device,folder));
                    group=last.Key;selected=last.Value;
                }
                string title=restore?W.RestoreQuestion:W.TrashQuestion;
                string message=(remote?"Steam Frame":W.PC)+"   ·   "+where+"\n\n"+
                    (restore?W.Protected:W.MoveWarning)+
                    "\n\n"+selected.Length+W.Selected+string.Join("\n",selected.Select(x=>(x.Folder?W.FolderTag:"")+x.Relative));
                bool proceed;
#if QA
                if(TestConfirm!=null)proceed=TestConfirm(message);else
#endif
                proceed=Question(title,message,restore?W.Restore:W.Delete,W.Cancel,false);
                if(!proceed)return;
                await Task.Run(()=>Frame.Recycle(device,folder,selected,restore,group));
                result=selected.Length+(restore?W.Restored:W.Trashed);
            }
        }catch(FrameUsb.Interrupted ex){Lost(ex);result=W.Review;}
        catch(Exception ex){result=ex.Message;}
        finally{
            try{
                if(result!=null){
                    info.Text=result;
                    if(remote&&frame==device)headset.Fill(await Task.Run(()=>device.Browse(folder)));
                    else if(!remote)ReadPC(folder);
                }
            }catch(FrameUsb.Interrupted ex){Lost(ex);}
            catch(Exception ex){Disconnect();Set(W.Reconnect,ex.Message,false);}
            busy=false;RefreshState();
        }
    }
}
}
