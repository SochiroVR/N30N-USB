using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

namespace N30N {
class SystemWindow:Form {
    [DllImport("dwmapi.dll")]
    static extern int DwmSetWindowAttribute(IntPtr hwnd,int attribute,ref int value,int size);
    internal static bool DarkMode(){
        if(SystemInformation.HighContrast)return false;
        try{return object.Equals(Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize","AppsUseLightTheme",1),0);}
        catch(System.Security.SecurityException){return false;}
        catch(UnauthorizedAccessException){return false;}
        catch(System.IO.IOException){return false;}
    }
    void UpdateChrome(){
        int dark=DarkMode()?1:0;
        // An older DWM may decline the attribute. Leave the system frame intact.
        DwmSetWindowAttribute(Handle,20,ref dark,sizeof(int));
    }
    protected override void OnHandleCreated(EventArgs e){base.OnHandleCreated(e);UpdateChrome();}
    protected override void WndProc(ref Message m){
        base.WndProc(ref m);
        if((m.Msg==0x1a||m.Msg==0x31a)&&IsHandleCreated&&!Disposing)UpdateChrome();
    }
}

static class WindowsShell {
    [ComImport,Guid("DC1C5A9C-E88A-4DDE-A5A1-60F82A20AEF7")] class OpenDialog {}
    [ComImport,Guid("43826D1E-E718-42EE-BC55-A1E261C37BFE"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IShellItem {
        void BindToHandler(IntPtr context,ref Guid handler,ref Guid iid,out IntPtr result);
        void GetParent(out IShellItem parent);
        void GetDisplayName(uint format,[MarshalAs(UnmanagedType.LPWStr)]out string value);
    }
    // Entries through GetResult in IFileDialog vtable order.
    [ComImport,Guid("42F85136-DB7E-439C-85F1-E4075D135FC8"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IFileDialog {
        [PreserveSig] int Show(IntPtr owner);
        void SetFileTypes(uint count,IntPtr specs);
        void SetFileTypeIndex(uint i);
        void GetFileTypeIndex(out uint i);
        void Advise(IntPtr handler,out uint cookie);
        void Unadvise(uint cookie);
        void SetOptions(uint flags);
        void GetOptions(out uint flags);
        void SetDefaultFolder(IShellItem item);
        void SetFolder(IShellItem item);
        void GetFolder(out IShellItem item);
        void GetCurrentSelection(out IShellItem item);
        void SetFileName([MarshalAs(UnmanagedType.LPWStr)]string name);
        void GetFileName(out IntPtr name);
        void SetTitle([MarshalAs(UnmanagedType.LPWStr)]string title);
        void SetOkButtonLabel([MarshalAs(UnmanagedType.LPWStr)]string label);
        void SetFileNameLabel([MarshalAs(UnmanagedType.LPWStr)]string label);
        void GetResult(out IShellItem item);
    }
    [DllImport("shell32.dll",CharSet=CharSet.Unicode,ExactSpelling=true,PreserveSig=false)]
    internal static extern void SHCreateItemFromParsingName(string path,IntPtr context,ref Guid iid,out IShellItem item);
    const uint PickFolders=0x20,ForceFileSystem=0x40,PathMustExist=0x800,NoChangeDir=8,DontAddToRecent=0x2000000;
    internal static string Folder(IntPtr owner,string start,string title,string action){
        var dialog=(IFileDialog)new OpenDialog();
        IShellItem initial=null,chosen=null;
        try{
            uint opts;dialog.GetOptions(out opts);
            dialog.SetOptions(opts|PickFolders|ForceFileSystem|PathMustExist|NoChangeDir|DontAddToRecent);
            dialog.SetTitle(title);dialog.SetOkButtonLabel(action);
            if(System.IO.Directory.Exists(start)){
                Guid iid=typeof(IShellItem).GUID;
                SHCreateItemFromParsingName(start,IntPtr.Zero,ref iid,out initial);
                dialog.SetFolder(initial);
            }
#if QA
            // Verify shell initialization and path marshalling without displaying a modal window.
            if(owner==IntPtr.Zero){
                dialog.GetOptions(out opts);
                if((opts&PickFolders)==0)throw new InvalidOperationException();
                string path;initial.GetDisplayName(0x80058000,out path);return path;
            }
#endif
            int result=dialog.Show(owner);
            if(result==unchecked((int)0x800704C7))return null;
            Marshal.ThrowExceptionForHR(result);
            dialog.GetResult(out chosen);
            string selected;chosen.GetDisplayName(0x80058000,out selected);
            return selected;
        }finally{
            if(chosen!=null)Marshal.ReleaseComObject(chosen);
            if(initial!=null)Marshal.ReleaseComObject(initial);
            Marshal.ReleaseComObject(dialog);
        }
    }
}
}
