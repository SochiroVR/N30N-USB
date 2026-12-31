using System;
using System.IO;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Reflection;
using System.Runtime.InteropServices;

namespace N30N {
static class V15 {
    static readonly PrivateFontCollection fonts=new PrivateFontCollection();
    static readonly IntPtr data;
    internal static readonly FontFamily Family;
    internal static readonly Bitmap Logo,Wall;
    static Bitmap Read(string name){using(var s=Assembly.GetExecutingAssembly().GetManifestResourceStream(name))using(var img=new Bitmap(s))return new Bitmap(img);}
    static V15(){
        Logo=Read("Logo");Wall=Read("Wall");
        using(var s=Assembly.GetExecutingAssembly().GetManifestResourceStream("Oxanium")){
            var b=new BinaryReader(s).ReadBytes((int)s.Length);
            data=Marshal.AllocCoTaskMem(b.Length);Marshal.Copy(b,0,data,b.Length);
            fonts.AddMemoryFont(data,b.Length);
        }
        Family=fonts.Families[0];
    }
    static Color C(string value){return ColorTranslator.FromHtml("#"+value);}
    internal static LinearGradientBrush Edge(RectangleF r,bool text=false) {
        var g=new LinearGradientBrush(r,Color.White,Color.Black, text?13.5f:13f);
        g.InterpolationColors=text?new ColorBlend{Colors=new[]{C("2846ed"),C("7988ff"),C("b376ff"),C("e239ff"),C("9009ce")},Positions=new[]{0f,.25f,.5f,.75f,1f}}
            :new ColorBlend{Colors=new[]{C("3184ff"),C("8367ff"),C("e348ec")},Positions=new[]{0f,.51f,1f}};
        return g;
    }
    internal static GraphicsPath Cut(float w,float h,float clip){
        var p=new GraphicsPath();
        p.AddPolygon(new[]{new PointF(0,0),new PointF(w-clip,0),new PointF(w,clip),new PointF(w,h),new PointF(0,h)});return p;
    }
    internal static void Back(Graphics g,int w,int h,float unit) {
        if(w==0||h==0)return;
        g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.SmoothingMode=SmoothingMode.AntiAlias;
        float scale=Math.Max((float)w/Wall.Width,(float)h/Wall.Height);int wide=(int)(Wall.Width*scale),height=(int)(Wall.Height*scale);
        g.DrawImage(Wall,(w-wide)/2,(h-height)/2,wide,height);
        using(var b=new SolidBrush(Color.FromArgb(95,8,13,30)))g.FillRectangle(b,0,0,w,h);
        float width=w/unit,tall=h/unit;
        float small=Math.Max(0,Math.Min(1,(595-tall)/125));
        g.ScaleTransform(unit,unit);
        using(var glass=new LinearGradientBrush(new RectangleF(0,0,width,tall),Color.FromArgb(195,8,19,58),Color.FromArgb(161,47,15,67),20f))
            g.FillRectangle(glass,0,0,width,82);
        using(var key=Edge(new RectangleF(0,0,width,3)))g.FillRectangle(key,0,0,width,3);
        var saved=g.Save();float brand=Math.Min(1,(width-8)/910f);g.ScaleTransform(brand,brand);g.TranslateTransform(0,40*(1/brand-1));
        g.DrawImage(Logo,25,17,172,46.63f);
        using(var path=new GraphicsPath()){
            path.AddString("USB Transfer",Family,(int)FontStyle.Bold,30,new PointF(222,23),StringFormat.GenericTypographic);
            using(var paint=Edge(path.GetBounds(),true))g.FillPath(paint,path);
        }
        g.Restore(saved);
        using(var panel=new SolidBrush(Color.FromArgb(166,8,13,30))){
            g.FillRectangle(panel,18,89,width/2-28,tall-169+14*small);g.FillRectangle(panel,width/2+8,89,width/2-28,tall-169+14*small);
            g.FillRectangle(panel,18,tall-69+14*small,width-36,57-10*small);
        }
        g.ResetTransform();
    }
}
sealed class ActionButton:Button {
    internal bool Primary;bool over;
    protected override void OnMouseEnter(EventArgs e){over=true;base.OnMouseEnter(e);Invalidate();}
    protected override void OnMouseLeave(EventArgs e){over=false;base.OnMouseLeave(e);Invalidate();}
    protected override void OnPaint(PaintEventArgs e){
        var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
        var r=ClientRectangle;bool strong=Enabled&&(over||Primary);
        using(var shape=V15.Cut(Width-1,Height-1,Height*.2f))
        using(var paint=new LinearGradientBrush(r,strong?Color.FromArgb(35,71,159):Color.FromArgb(24,51,117),strong?Color.FromArgb(86,42,139):Color.FromArgb(57,33,100),15f))
        using(var border=V15.Edge(r))
        using(var pen=new Pen(border,Primary?2.5f:1f)){
            g.FillPath(paint,shape);g.DrawPath(pen,shape);
            g.FillRectangle(border,1,Height-3,Width-2,2);
            if(!Enabled)using(var dim=new SolidBrush(Color.FromArgb(140,8,13,30)))g.FillPath(dim,shape);
        }
        using(var sf=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center,FormatFlags=StringFormatFlags.NoWrap})
        using(var ink=new SolidBrush(Enabled?Looks.Light:Looks.Muted)){
            float width=g.MeasureString(Text,Font,Int32.MaxValue,sf).Width;
            if(width<=Width-10)g.DrawString(Text,Font,ink,r,sf);
            else using(var fit=new Font(Font.FontFamily,Math.Max(1f,Font.Size*(Width-10)/width),Font.Style,Font.Unit))
                g.DrawString(Text,fit,ink,r,sf);
        }
        if(Focused&&ShowFocusCues)g.DrawRectangle(Pens.White,4,4,Width-10,Height-10);
    }
}
}
