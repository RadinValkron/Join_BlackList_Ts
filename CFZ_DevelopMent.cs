using System;
using System.IO;
using System.Text;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Diagnostics;
using System.Security.Principal;
using System.Windows.Forms;

sealed class Unblocker : Form {
    readonly Button action = new Button();
    readonly Image brandImage = LoadBrandImage();
    static Image LoadBrandImage() {
        using(var stream=typeof(Unblocker).Assembly.GetManifestResourceStream("BrandImage"))return new Bitmap(stream);
    }
    protected override void Dispose(bool disposing) { if(disposing) { brandImage.Dispose(); if(Icon!=null)Icon.Dispose(); } base.Dispose(disposing); }
    const string TitleText = "CFZ TS UnBlocker";
    public Unblocker() {
        Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        Text=TitleText; ClientSize=new Size(508,500); FormBorderStyle=FormBorderStyle.None;
        StartPosition=FormStartPosition.CenterScreen; BackColor=Color.FromArgb(17,17,17);
        DoubleBuffered=true; AutoScaleMode=AutoScaleMode.None;
        action.Text="رفع بلک TeamSpeak"; action.SetBounds(169,423,176,35);
        action.Font=new Font("Tahoma",9,FontStyle.Bold); action.BackColor=Color.FromArgb(239,239,239);
        action.ForeColor=Color.Black; action.FlatStyle=FlatStyle.Flat; action.FlatAppearance.BorderSize=0;
        action.Cursor=Cursors.Hand; action.Click+=Apply; Controls.Add(action);
        MouseDown+=delegate(object s,MouseEventArgs e) {
            if(e.Y<30 && e.X>473) { Close(); return; }
            if(e.Y<30 && e.Button==MouseButtons.Left) { ReleaseCapture(); SendMessage(Handle,0xA1, new IntPtr(2),IntPtr.Zero); }
        };
        KeyPreview=true; KeyDown+=delegate(object s,KeyEventArgs e){if(e.KeyCode==Keys.Escape)Close();};
    }
    [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool ReleaseCapture();
    [System.Runtime.InteropServices.DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr h,int m,IntPtr w,IntPtr l);
    static GraphicsPath Round(float x,float y,float w,float h,float r) {
        GraphicsPath p=new GraphicsPath(); p.AddArc(x,y,r,r,180,90);p.AddArc(x+w-r,y,r,r,270,90);
        p.AddArc(x+w-r,y+h-r,r,r,0,90);p.AddArc(x,y+h-r,r,r,90,90);p.CloseFigure();return p;
    }
    static void Box(Graphics g,Color c,float x,float y,float w,float h,float r) {using(var b=new SolidBrush(c))using(var p=Round(x,y,w,h,r))g.FillPath(b,p);}
    static void Center(Graphics g,string t,string family,float size,FontStyle style,Color c,RectangleF rect) {
        using(var f=new Font(family,size,style))using(var b=new SolidBrush(c))using(var sf=new StringFormat()){sf.Alignment=StringAlignment.Center;sf.LineAlignment=StringAlignment.Center;g.DrawString(t,f,b,rect,sf);}
    }
    protected override void OnPaint(PaintEventArgs e) {
        base.OnPaint(e);Graphics g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;
        using(var b=new SolidBrush(Color.FromArgb(0,177,200)))g.FillRectangle(b,0,0,508,5);
        Center(g,TitleText,"Georgia",9,FontStyle.Regular,Color.Gray,new RectangleF(0,7,490,20));
        Center(g,"×","Segoe UI",16,FontStyle.Regular,Color.LightSkyBlue,new RectangleF(474,3,28,24));
        g.InterpolationMode=InterpolationMode.HighQualityBicubic;
        float scale=Math.Min(420f/brandImage.Width,226f/brandImage.Height);
        float width=brandImage.Width*scale, height=brandImage.Height*scale;
        g.DrawImage(brandImage,new RectangleF((508-width)/2,36+(230-height)/2,width,height));
        Box(g,Color.White,25,280,457,34,5);
        Center(g,"C F Z  D E V E L O P M E N T","Arial",23,FontStyle.Bold,Color.Black,new RectangleF(25,278,457,38));
        Center(g,"GAME Developer","Arial",20,FontStyle.Regular,Color.White,new RectangleF(25,316,457,32));
        Center(g,"TS : ts.cfzteam.ir","Georgia",9,FontStyle.Regular,Color.Gray,new RectangleF(19,370,100,24));
        Center(g,"https://cfzteam.ir","Georgia",9,FontStyle.Regular,Color.Gray,new RectangleF(169,370,170,24));
        Center(g,"@CFZTeam","Georgia",9,FontStyle.Regular,Color.Gray,new RectangleF(397,370,90,24));
        Center(g,"ver 1.1","Segoe UI",9,FontStyle.Regular,Color.Gray,new RectangleF(450,476,55,22));
    }
    static bool IsAdmin(){using(var id=WindowsIdentity.GetCurrent())return new WindowsPrincipal(id).IsInRole(WindowsBuiltInRole.Administrator);}
    async void Apply(object sender,EventArgs e) {
        if(!IsAdmin()) {
            try { var p=new ProcessStartInfo(Application.ExecutablePath);p.UseShellExecute=true;p.Verb="runas";p.Arguments="--apply";Process.Start(p);Close(); }
            catch(System.ComponentModel.Win32Exception ex){if(ex.NativeErrorCode!=1223)MessageBox.Show(ex.Message,TitleText);}
            return;
        }
        action.Enabled=false;action.Text="در حال انجام…";
        try {
            string result=await System.Threading.Tasks.Task.Run(new Func<string>(UpdateHosts));
            MessageBox.Show(this,result,TitleText,MessageBoxButtons.OK,MessageBoxIcon.Information);
        } catch(Exception ex){MessageBox.Show(this,"عملیات انجام نشد:\n"+ex.Message,TitleText,MessageBoxButtons.OK,MessageBoxIcon.Error);}
        finally {action.Text="رفع بلک TeamSpeak";action.Enabled=true;}
    }
    static string UpdateHosts() {
        string path=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System),@"drivers\etc\hosts");
        byte[] original=File.ReadAllBytes(path);
        string content=File.ReadAllText(path);
        string[] domains={"blacklist.teamspeak.com","blacklist2.teamspeak.com"};
        var missing=new System.Collections.Generic.List<string>();
        foreach(string domain in domains){
            bool found=false;
            foreach(string raw in content.Split('\n')){
                string line=raw.Split('#')[0].Trim();
                string[] fields=line.Split(new char[]{' ','\t','\r'},StringSplitOptions.RemoveEmptyEntries);
                if(fields.Length>1 && fields[0]=="127.0.0.1")for(int i=1;i<fields.Length;i++)if(string.Equals(fields[i],domain,StringComparison.OrdinalIgnoreCase))found=true;
            }
            if(!found)missing.Add("127.0.0.1 "+domain);
        }
        string backup=null;
        if(missing.Count>0){
            backup=path+".CFZ-"+DateTime.Now.ToString("yyyyMMdd-HHmmss-ffff")+".bak";
            File.WriteAllBytes(backup,original);
            string added="\r\n# Added by TeamSpeak Unblocker\r\n"+string.Join("\r\n",missing.ToArray())+"\r\n";
            Encoding enc=new UTF8Encoding(false);
            if(original.Length>=2 && original[0]==255 && original[1]==254)enc=Encoding.Unicode;
            else if(original.Length>=2 && original[0]==254 && original[1]==255)enc=Encoding.BigEndianUnicode;
            using(var stream=new FileStream(path,FileMode.Append,FileAccess.Write,FileShare.Read)){byte[] bytes=enc.GetBytes(added);stream.Write(bytes,0,bytes.Length);}
        }
        int failed=0;
        foreach(string name in new[]{"ts3client_win64","ts3client_win32","TeamSpeak3"})foreach(var p in Process.GetProcessesByName(name))using(p){try{p.Kill();}catch{failed++;}}
        try{var psi=new ProcessStartInfo(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System),"ipconfig.exe"),"/flushdns");psi.UseShellExecute=false;psi.CreateNoWindow=true;using(var p=Process.Start(psi))p.WaitForExit(5000);}catch{}
        return (missing.Count==0?"تنظیمات از قبل موجود بود.":"تنظیمات با موفقیت اضافه شد.\nنسخهٔ پشتیبان:\n"+backup)+"\nTeamSpeak را دوباره باز کنید."+(failed>0?"\nبرخی پردازش‌ها بسته نشدند؛ آن‌ها را دستی ببندید.":"");
    }
    [STAThread] static void Main(string[] args){Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);var f=new Unblocker();if(Array.IndexOf(args,"--apply")>=0)f.Shown+=delegate{f.action.PerformClick();};Application.Run(f);}
}





