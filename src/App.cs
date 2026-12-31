using System;
using System.IO;
using System.Windows.Forms;
namespace N30N {
static class App {
    static Frame Open(bool useServer,Action<string> hint){
        if(!useServer)return UsbSession.Open(hint);
        string path=FrameUsb.Find();
        if(path==null)throw new FrameUsb.Interrupted("Windows meldet keine Frame am USB-Anschluss.");
        return new Frame(new Local());
    }
    [STAThread] static void Main(){
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new Window(Open,true));
    }
}
}
