using System;
using System.IO;
using System.Text;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using System.Threading;
using System.Collections.Generic;

[assembly: AssemblyTitle("ADHD+")]
[assembly: AssemblyProduct("ADHD+")]
[assembly: AssemblyDescription("Instagram Reels, TikTok & YouTube Shorts")]
[assembly: AssemblyVersion("0.5.0.0")]

static class Win {
    [DllImport("user32.dll")] internal static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] internal static extern short GetAsyncKeyState(int virtualKey);
    [DllImport("user32.dll")] internal static extern bool RegisterHotKey(IntPtr h, int id,uint mods,uint key);
    [DllImport("user32.dll")] internal static extern bool UnregisterHotKey(IntPtr h, int id);
    [DllImport("user32.dll")] internal static extern IntPtr SetParent(IntPtr h, IntPtr parent);
    [DllImport("user32.dll")] internal static extern IntPtr GetParent(IntPtr h);
    [DllImport("user32.dll")] internal static extern int GetWindowLong(IntPtr h, int index);
    [DllImport("user32.dll")] internal static extern int SetWindowLong(IntPtr h, int index, int style);
    [DllImport("user32.dll")] internal static extern bool SetWindowPos(IntPtr h, IntPtr after, int x,int y,int w,int ht,uint flags);
    [DllImport("user32.dll")] internal static extern bool ShowWindow(IntPtr h,int cmd);
    [DllImport("user32.dll")] internal static extern bool IsWindow(IntPtr h);
    [DllImport("user32.dll")] internal static extern bool PostMessage(IntPtr h,int msg,IntPtr p,IntPtr l);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] internal static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] internal static extern int GetClassName(IntPtr h,StringBuilder name,int n);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] internal static extern IntPtr FindWindow(string c,string name);
    [DllImport("user32.dll")] internal static extern bool SetForegroundWindow(IntPtr hwnd);
    [DllImport("user32.dll")] internal static extern bool IsIconic(IntPtr hwnd);
    [DllImport("user32.dll")] internal static extern bool ReleaseCapture();
    [DllImport("user32.dll")] internal static extern IntPtr SendMessage(IntPtr h,int msg,IntPtr p,IntPtr l);
    [DllImport("user32.dll")] internal static extern bool SetProcessDpiAwarenessContext(IntPtr c);
    [DllImport("user32.dll")] internal static extern uint GetDpiForWindow(IntPtr hwnd);
    [DllImport("user32.dll")] internal static extern IntPtr SetFocus(IntPtr h);
    [DllImport("dwmapi.dll")] internal static extern int DwmSetWindowAttribute(IntPtr h, int key,ref int value,int len);
    internal delegate bool EnumProc(IntPtr h,IntPtr l);
    [DllImport("user32.dll")] internal static extern bool EnumWindows(EnumProc fn,IntPtr l);
    internal static string Title(IntPtr h){
        var s=new StringBuilder(70); GetWindowText(h,s,70); return s.ToString();
    }
    internal static HashSet<IntPtr> TopLevelWindows(){
        var windows=new HashSet<IntPtr>();
        EnumWindows(delegate(IntPtr h,IntPtr p){windows.Add(h);return true;},IntPtr.Zero);
        return windows;
    }
    internal static IntPtr FindBoot(string token,HashSet<IntPtr> existing){
        IntPtr found=IntPtr.Zero;
        EnumWindows(delegate(IntPtr h,IntPtr p){
            if(existing.Contains(h) || !Title(h).StartsWith(token,StringComparison.Ordinal))return true;
            var s=new StringBuilder(64); GetClassName(h,s,s.Capacity);
            if(!s.ToString().StartsWith("Chrome_WidgetWin_"))return true;
            found=h;return false;
        },IntPtr.Zero);
        return found;
    }
}
static class Program {
    internal static bool ViaHapp;
    internal static string Caption {get{return Words.Get("Caption");}}
    static void Preferences(){
        var lang=Path.Combine(Folder,"language.txt");
        Words.Load(lang);
        string mode=Path.Combine(Folder,"connection.txt");
        bool previous=Directory.Exists(Path.Combine(Folder,"Profile"));
        ViaHapp=File.Exists(mode)?File.ReadAllText(mode).Trim()!="system":previous;
        Directory.CreateDirectory(Folder);
        WriteChanged(mode,ViaHapp?"happ":"system");
    }
        internal static string Folder=ProfileFolder();
    static string ProfileFolder(){
        string local=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        // Keep existing browser sessions at their original path after the rename.
        string previous=Path.Combine(local,"Trio");
        return Directory.Exists(Path.Combine(previous,"Profile"))?previous:Path.Combine(local,"ADHD+");
    }
    internal static string Edge, Chrome, Profile;
    internal static bool UseChrome;
    internal static bool Both {get{return Edge!=null && Chrome!=null;}}
    internal static void ChangeBrowser(){
        if(!Both)return;
        UseChrome=!UseChrome;
        try{WriteChanged(Path.Combine(Folder,"browser.txt"),UseChrome?"Chrome":"Edge");}catch(IOException){}
    }
    internal static int Now {get{return Environment.TickCount;}}
    internal static int Since(int old){return unchecked(Now-old);}
    static string Locate(string relative){
        foreach(string root in new[]{Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)}) {
            string file=Path.Combine(root,relative);
            if(File.Exists(file))return file;
        }
        return null;
    }
    internal static void WriteChanged(string file, string content){
        if(!File.Exists(file) || File.ReadAllText(file)!=content) File.WriteAllText(file,content,new UTF8Encoding(false));
    }
    static void Prepare(){
        Edge=Locate(@"Microsoft\Edge\Application\msedge.exe");
        Chrome=Locate(@"Google\Chrome\Application\chrome.exe");
        if(Edge==null && Chrome==null)throw new FileNotFoundException(Words.Get("Missing"));
        string pref=Path.Combine(Folder,"browser.txt");
        UseChrome=Chrome!=null && (Edge==null || (File.Exists(pref) && File.ReadAllText(pref)=="Chrome"));

        Profile=Path.Combine(Folder,"Profile");

        if(ViaHapp)Directory.CreateDirectory(Profile);
    }
    [STAThread] static void Main(){
        try{
            try{ Win.SetProcessDpiAwarenessContext(new IntPtr(-4)); }catch(EntryPointNotFoundException){}
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using(var gate=new Mutex(false, "Local\\ADHD+ShortsWindow_118461")){
                bool first;
                try{ first=gate.WaitOne(0); }catch(AbandonedMutexException){first=true;}
                if(!first){
                    IntPtr old=IntPtr.Zero;
                    foreach(var proc in Process.GetProcessesByName(Process.GetCurrentProcess().ProcessName)){
                        using(proc)if(proc.Id!=Process.GetCurrentProcess().Id && proc.MainWindowTitle.StartsWith("ADHD+ · ")){old=proc.MainWindowHandle;break;}
                    }
                    if(Win.IsIconic(old))Win.ShowWindow(old,9);
                    Win.SetForegroundWindow(old);return;
                }
                Preferences();
                Prepare();
                try{
                    if(ViaHapp)Happ.Begin();
                    using(var window=new Shell())Application.Run(window);
                }finally{Happ.End();}
                gate.ReleaseMutex();
            }
        }catch(Exception e){
            MessageBox.Show(Words.Get("Startup")+e.Message, "ADHD+",MessageBoxButtons.OK,MessageBoxIcon.Error);

        }
    }
}
sealed class Feed {
    public readonly int Index;
    public readonly string Name, Origin, Link;
    public readonly Panel View;
    public IntPtr Window;
    public bool Pending,Failed,Waiting,ProxyError;
    Playback playback;
    public bool ManualPause {get{return playback!=null && playback.Failed;}}
    public int Opened;
    int style;
    HashSet<IntPtr> existing;
    public string Token;
    public bool Alive {get{return Window!=IntPtr.Zero && Win.IsWindow(Window) && Win.GetParent(Window)==View.Handle;}}
    public Feed(int i,string name,string origin,string link, Control parent){
        Index=i;Name=name;Origin=origin;Link=link;
        View=new Panel{Visible=false,BackColor=Color.FromArgb(15,16,20),TabStop=false};
        parent.Controls.Add(View);
    }
    public void Open(){
        Failed=false; Opened=Program.Now; Pending=true;Window=IntPtr.Zero;
        ProxyError=false;
        Waiting=Program.ViaHapp && !Happ.Ensure();
        if(!Waiting)StartBrowser();
    }
    void StartBrowser(){
        Opened=Program.Now;
        Token="ADHD+-start-"+Guid.NewGuid().ToString("N");
        string page=Path.Combine(Program.Folder,"open"+Index+".html");
        // First show a unique local document, so that only this particular app window can be attached.
        string address=Link;

        string markup="<!doctype html><meta charset=utf-8><title>"+Token+"</title>"+
            "<style>html{background:#101116;color:#b8c2c7;font:14px Segoe UI;display:grid;place-items:center;height:100%}body{text-align:center}i{display:block;color:#70efc0;font-size:26px;font-style:normal}</style>"+
            "<body><i>•••</i>"+Name+"<script>let started=false; function openFeed(){ if(started)return;started=true;location.replace("+ "\""+address+"\"" +")};addEventListener('resize',()=>setTimeout(openFeed,400),{once:true});setTimeout(openFeed,1200)</script></body>";
        Program.WriteChanged(page,markup);
        string root=Program.UseChrome?Path.Combine(Program.Folder,"ChromeProfile"):Program.Profile;
        if(!Program.ViaHapp)root=Path.Combine(Program.Folder,"System",Program.UseChrome?"Chrome":"Edge");
        string profile=Path.Combine(root,Index==2?"YouTube":Index==1?"TikTok":"Instagram");
        string args="--lang="+Words.SystemLocale+" --accept-lang="+Words.SystemLocale+" --no-first-run --no-default-browser-check --disable-background-mode --disable-sync "+
            (Program.ViaHapp?"--proxy-server=socks5://127.0.0.1:"+Happ.Port+" --disable-quic "+
            "--force-webrtc-ip-handling-policy=disable_non_proxied_udp ":"")+
            "--user-data-dir=\""+profile+"\" --window-size=396,740 --app=\""+new Uri(page).AbsoluteUri+"?"+Token+"\"";
        existing=Win.TopLevelWindows();
        playback=new Playback();
        playback.Start(Program.UseChrome?Program.Chrome:Program.Edge,args,Token);
    }
    public void Attach(){
        if(!Pending)return;
        if(Waiting){
            if(Program.Since(Opened)>20000){
                Failed=ProxyError=true;Pending=Waiting=false;
            }else if(Happ.Ready){
                Waiting=false;
                try{StartBrowser();}catch{Failed=true;Pending=false;}
            }
            return;
        }
        IntPtr h=Win.FindBoot(Token,existing);
        if(h==IntPtr.Zero){
            if(Program.Since(Opened)>8800){Failed=true;Pending=false;}
            return;
        }
        Window=h;Pending=false;
        style=Win.GetWindowLong(h,-16);
        Win.SetWindowLong(h,-16,(style&~0xcf0000&0x7fffffff)|0x40000000);
        Win.SetParent(h,View.Handle);
        if(!Alive){
            Win.SetWindowLong(h,-16,style); Win.PostMessage(h,0x10,IntPtr.Zero,IntPtr.Zero);
            Failed=true;Window=IntPtr.Zero;return;
        }
        Win.SetWindowPos(h,IntPtr.Zero,0,0,View.Width,View.Height,0x70);
    }
    public void SizePage(float dpi){
        if(!Alive)return;
        int edge=(int)Math.Round(7*dpi), top=(int)Math.Round(30*dpi);
        Win.SetWindowPos(Window,IntPtr.Zero,-edge,-top,View.Width+edge*2,View.Height+top+edge,0x14);
    }
    public void Park(){
        if(playback!=null)playback.SetHidden(true);
        View.Hide();
    }
    public void Wake(float dpi){

        if(!Alive)return;
        SizePage(dpi);View.Show();View.BringToFront();
        if(playback!=null)playback.SetHidden(false);
        if(View.FindForm().ContainsFocus || Win.GetForegroundWindow()==Window)Win.SetForegroundWindow(View.FindForm().Handle);
        if(View.FindForm().ContainsFocus || Win.GetForegroundWindow()==View.FindForm().Handle)Win.SetFocus(Window);
    }
    public void Close(){
        if(Alive){
            Win.ShowWindow(Window,0);
            Win.SetParent(Window,IntPtr.Zero);
            Win.SetWindowLong(Window,-16,style&~0x10000000);
            Win.PostMessage(Window,0x10,IntPtr.Zero,IntPtr.Zero);
        }
        if(playback!=null){playback.Dispose();playback=null;}
        View.Hide();Window=IntPtr.Zero;Pending=Waiting=false;
    }
    public void Navigate(int command){
        if(Alive)Win.PostMessage(Window,0x319,Window,new IntPtr(command<<16));
    }
}
