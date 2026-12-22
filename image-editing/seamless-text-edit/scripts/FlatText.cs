using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Runtime.InteropServices;

// Single line on a solid background. Fit the original text before laying out its replacement.
public static class FlatText {
    public sealed class Match {
        public string FontName, Weight, Ink, Background;
        public int Pixels;
        public double Similarity;
        public Rectangle Original, Replacement;
        public bool Fits;
    }
    static int Delta(Color a, Color b) {
        return Math.Max(Math.Abs(a.R-b.R), Math.Max(Math.Abs(a.G-b.G),Math.Abs(a.B-b.B)));
    }
    static Rectangle Bounds(Bitmap img, Color bg) {
        int l=img.Width,t=img.Height,r=-1,b=-1;
        var data=img.LockBits(new Rectangle(0,0,img.Width,img.Height),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);
        try {
            int[] row=new int[data.Width];
            int blank=bg.ToArgb();
            for(int y=0;y<data.Height;y++) {
                Marshal.Copy(IntPtr.Add(data.Scan0,y*data.Stride),row,0,row.Length);
                for(int x=0;x<row.Length;x++) {
                    if(row[x]==blank) continue;
                    l=Math.Min(l,x); r=Math.Max(r,x);
                    t=Math.Min(t,y); b=Math.Max(b,y);
                }
            }
        } finally { img.UnlockBits(data); }
        return r<l ? Rectangle.Empty : Rectangle.FromLTRB(l,t,r+1,b+1);
    }
    static Bitmap Render(string text, Font font, Color bg, Color ink) {
        int pad=(int)font.Size;
        int w;
        using(var probe=new Bitmap(2,2))
        using(var g=Graphics.FromImage(probe))
            w=(int)Math.Ceiling(g.MeasureString(text,font,Int32.MaxValue,StringFormat.GenericTypographic).Width)+2*pad;
        if(w>10000) throw new ArgumentException("Line too long.");
        var bmp=new Bitmap(w,4*pad);
        using(var g=Graphics.FromImage(bmp))
        using(var brush=new SolidBrush(ink)) {
            g.Clear(bg);
            g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
            g.DrawString(text,font,brush,pad,pad,StringFormat.GenericTypographic);
        }
        return bmp;
    }
    static double Score(Bitmap src, Rectangle a, Bitmap sample, Rectangle b, Color bg) {
        if (b.IsEmpty || Math.Abs(a.Width-b.Width)>Math.Max(5,a.Width*0.18)
                      || Math.Abs(a.Height-b.Height)>Math.Max(3,a.Height*0.2)) return 0;
        double sum=0, shared=0;
        for(int y=0;y<a.Height;y++) for(int x=0;x<a.Width;x++) {
            int i=Delta(src.GetPixel(a.Left+x,a.Top+y),bg);
            int j=Delta(sample.GetPixel(b.Left+(int)((x+0.5)*b.Width/a.Width),
                                      b.Top+(int)((y+0.5)*b.Height/a.Height)),bg);
            shared+=2*Math.Min(i,j);
            sum+=i+j;
        }
        return shared/sum * Math.Min(a.Width,b.Width)/Math.Max(a.Width,b.Width)
                          * Math.Min(a.Height,b.Height)/Math.Max(a.Height,b.Height);
    }
    public static Match Fit(Bitmap image, Rectangle area, string before, string after,
                            string align, string family, bool apply) {
        if (!new Rectangle(0,0,image.Width,image.Height).Contains(area) ||
            area.Width<5 || area.Height<5 || area.Width>4096 || area.Height>512)
            throw new ArgumentException("Invalid box. Select one isolated line.");
        foreach(string s in new[]{before,after})
            if(String.IsNullOrWhiteSpace(s) || s.Length>160 || s.Trim()!=s || s.IndexOfAny(new[]{'\n','\r','\t'})>=0)
                throw new ArgumentException("Use a single nonempty line without outer whitespace.");
        if(before==after) throw new ArgumentException("No text change requested.");
        using(var src=image.Clone(area,PixelFormat.Format32bppArgb)) {
            Color bg=src.GetPixel(0,0),ink=bg;
            int max=0;
            for(int y=0;y<src.Height;y++) for(int x=0;x<src.Width;x++) {
                Color p=src.GetPixel(x,y);
                int d=Delta(p,bg);
                if(p.A!=255 || (d>0 && (x<2 || y<2 || x>=src.Width-2 || y>=src.Height-2)))
                    throw new ArgumentException("Need opaque flat background with two clear pixels on each side.");
                if(d>max){ max=d; ink=p; }
            }
            if(max<30) throw new ArgumentException("Insufficient contrast.");
            // All antialiased pixels should be blends of two colors.
            for(int y=0;y<src.Height;y++) for(int x=0;x<src.Width;x++) {
                Color p=src.GetPixel(x,y);
                double k=Delta(p,bg)/(double)max;
                if(Math.Abs(p.R-bg.R-k*(ink.R-bg.R))>5 ||
                   Math.Abs(p.G-bg.G-k*(ink.G-bg.G))>5 ||
                   Math.Abs(p.B-bg.B-k*(ink.B-bg.B))>5)
                    throw new ArgumentException("Multiple ink colors or complex background.");
            }
            var a=Bounds(src,bg);
            if(a.Height<6 || a.Height>160) throw new ArgumentException("Unsupported lettering height.");
            var m=new Match{Ink="#"+ink.Name.Substring(2),Background="#"+bg.Name.Substring(2)};
            var names=String.IsNullOrEmpty(family)
                ? new[]{"Microsoft YaHei","SimSun","SimHei","DengXian","KaiTi","Arial","Segoe UI","Calibri","Times New Roman"}
                : new[]{family};
            Rectangle orig=Rectangle.Empty;
            foreach(string name in names)
            foreach(var style in new[]{FontStyle.Regular,FontStyle.Bold}) {
                for(int px=Math.Max(6,(int)(a.Height*.85));px<=Math.Ceiling(a.Height*1.65)+2;px++) {
                    using(var f=new Font(name,px,style,GraphicsUnit.Pixel))
                    using(var tmp=Render(before,f,bg,ink)) {
                        Rectangle rect=Bounds(tmp,bg);
                        double s=Score(src,a,tmp,rect,bg);
                        if(s<=m.Similarity) continue;
                        m.FontName=f.Name; m.Weight=style.ToString(); m.Pixels=px;
                        m.Similarity=s; orig=rect;
                    }
                    if(m.Similarity>=0.99999) break;
                }
                if(m.Similarity>=0.99999) break;
            }
            if(m.Similarity<=0) throw new ArgumentException("No compatible font. Verify box and source text.");
            using(var f=new Font(m.FontName,m.Pixels,(FontStyle)Enum.Parse(typeof(FontStyle),m.Weight),GraphicsUnit.Pixel))
            using(var replacement=Render(after,f,bg,ink)) {
                var b=Bounds(replacement,bg);
                if(b.IsEmpty) throw new ArgumentException("No visible replacement.");
                int left=a.X+(align=="right" ? a.Width-b.Width : align=="center" ? (a.Width-b.Width)/2 : 0);
                int top=a.Y+b.Y-orig.Y;
                var dest=new Rectangle(left,top,b.Width,b.Height);
                m.Fits=new Rectangle(1,1,src.Width-2,src.Height-2).Contains(dest);
                m.Original=new Rectangle(area.X+a.X,area.Y+a.Y,a.Width,a.Height);
                dest.Offset(area.Location);
                m.Replacement=dest;
                if(apply) {
                    if(!m.Fits || m.Similarity<0.74)
                        throw new ArgumentException("Insufficient match or space. Review proposal first.");
                    for(int y=0;y<a.Height;y++) for(int x=0;x<a.Width;x++)
                        image.SetPixel(m.Original.X+x,m.Original.Y+y,bg);
                    for(int y=0;y<b.Height;y++) for(int x=0;x<b.Width;x++)
                        image.SetPixel(dest.X+x,dest.Y+y,replacement.GetPixel(b.X+x,b.Y+y));
                }
            }
            return m;
        }
    }
    public static void SaveNew(Bitmap image,string path){
        if(!path.EndsWith(".png",StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("Use PNG output.");
        using(var stream=new FileStream(path,FileMode.CreateNew,FileAccess.Write))
            image.Save(stream,ImageFormat.Png);
    }
}
