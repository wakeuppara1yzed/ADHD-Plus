using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

sealed partial class Shell : Form {
    readonly Feed[] feeds;
    readonly Timer pulse=new Timer{Interval=28};
    readonly ToolTip hint=new ToolTip{InitialDelay=380,ReshowDelay=120,AutoPopDelay=4500};
    readonly Dictionary<int, RectangleF> targets=new Dictionary<int, RectangleF>();
    int current=-1, hover=-1, down=-1;
    float scale=1;
    bool stopped, moving, compact, ready, shortcuts;
    const int Home=4, Back=5, Reload=6, Pin=7, Min=8, Quit=9, Retry=10, Info=11, Browser=12, Language=13, Connection=14;

    const int ResetSize=15, Triple=16, RetryPane=17, Bell=20;
    bool unlocked, triple;
    Rectangle single;
    string UnlockFile {get{return Path.Combine(Program.Folder,"x3.enabled");}}
    void ShowFeed(Feed f){
        if(f.Alive)f.Wake(scale,triple);
        else if(!f.Pending){
            try{f.Open();}catch{f.Failed=true;f.Pending=false;}
        }
    }
    void ToggleTriple(){
        if(!unlocked)return;
        var work=Screen.FromControl(this).WorkingArea;
        if(!triple){
            RememberSize();single=Bounds;triple=true;
            if(current<0)current=0;
            int width=Math.Min(work.Width,Width*3);
            int x=Math.Max(work.Left,Math.Min(work.Right-width,Left-(width-Width)/2));
            Bounds=new Rectangle(x,Top,width,Height);
            LayoutPages();
            foreach(var f in feeds)if(f!=Active)ShowFeed(f);
            ShowFeed(Active);
        }else{
            foreach(var f in feeds)if(f!=Active)f.Park();
            triple=false;
            work=Screen.FromRectangle(single).WorkingArea;
            Size size=Fit(single.Size,work);
            Bounds=new Rectangle(Math.Max(work.Left,Math.Min(single.Left,work.Right-size.Width)),
                Math.Max(work.Top,Math.Min(single.Top,work.Bottom-size.Height)),size.Width,size.Height);
            LayoutPages();
            if(Active.Alive)Active.Wake(scale);
        }
        hover=-1;hint.RemoveAll();Invalidate();
    }
    Size lastNormal;
    int lastDpi;
    Point lastOffset;
    string lastScreen;
    Rectangle StartupBounds(){
        Screen screen=Screen.FromPoint(Cursor.Position);
        string[] fields=null;
        try{
            if(File.Exists(SizeFile))fields=File.ReadAllText(SizeFile).Trim().Split(' ');
        }catch(IOException){}catch(UnauthorizedAccessException){}
        int ox=0,oy=0;
        bool positioned=fields!=null && fields.Length==6 && int.TryParse(fields[3],out ox)
            && int.TryParse(fields[4],out oy) && Math.Abs((long)ox)<100000 && Math.Abs((long)oy)<100000;
        if(positioned){
            var found=Array.Find(Screen.AllScreens,m=>m.DeviceName==fields[5]);
            if(found==null)positioned=false;else screen=found;
        }
        var work=screen.WorkingArea;
        Location=work.Location;
        try{scale=Math.Max(1,Win.GetDpiForWindow(Handle)/96f);}catch{}
        MinimumSize=new Size(Math.Min(Px(318),work.Width),Math.Min(Px(484),work.Height));
        int w,h,dpi;
        var size=BaseSize(work);
        if(fields!=null && (fields.Length==3 || fields.Length==6)
            && int.TryParse(fields[0],out w) && int.TryParse(fields[1],out h)
            && int.TryParse(fields[2],out dpi) && w>0 && h>0 && w<=65536 && h<=65536 && dpi>=48 && dpi<=960){
            double ratio=(double)Dpi/dpi;
            size=Fit(new Size((int)Math.Round(w*ratio),(int)Math.Round(h*ratio)),work);
            if(positioned){
                int x=Math.Max(0,Math.Min(work.Width-size.Width,(int)Math.Round(ox*ratio)));
                int y=Math.Max(0,Math.Min(work.Height-size.Height,(int)Math.Round(oy*ratio)));
                return new Rectangle(work.X+x,work.Y+y,size.Width,size.Height);
            }
        }
        return new Rectangle(work.X+(work.Width-size.Width)/2,work.Y+(work.Height-size.Height)/2,size.Width,size.Height);
    }
    protected override void OnLocationChanged(EventArgs e){
        base.OnLocationChanged(e);
        if(ready)RememberSize();
    }
    string SizeFile {get{return Path.Combine(Program.Folder,"window-size.txt");}}
    int Dpi {get{return (int)Math.Round(scale*96);}}
    Size Fit(Size size,Rectangle work){
        return new Size(Math.Min(work.Width,Math.Max(MinimumSize.Width,size.Width)),
                        Math.Min(work.Height,Math.Max(MinimumSize.Height,size.Height)));
    }
    Size BaseSize(Rectangle work){
        int height=Math.Min(Px(780),work.Height-Px(26));
        int width=Math.Min(Px(394),Math.Max(Px(326),(int)(height*.535)));
        return Fit(new Size(width,height),work);
    }
    void RememberSize(){
        if(triple)return;
        if(WindowState!=FormWindowState.Normal || Width<MinimumSize.Width || Height<MinimumSize.Height)return;
        if(Left<=-30000 || Top<=-30000)return;
        var screen=Screen.FromRectangle(Bounds);
        lastNormal=Size;lastDpi=Dpi;
        lastScreen=screen.DeviceName;
        lastOffset=new Point(Left-screen.WorkingArea.Left,Top-screen.WorkingArea.Top);
    }
    void SaveSize(){
        if(lastNormal.IsEmpty)return;
        try{
            Program.WriteChanged(SizeFile,lastNormal.Width+" "+lastNormal.Height+" "+lastDpi+" "+lastOffset.X+" "+lastOffset.Y+" "+lastScreen);
        }catch(IOException){}catch(UnauthorizedAccessException){}
    }
    void RestoreBaseSize(){
        var work=Screen.FromControl(this).WorkingArea;
        if(WindowState!=FormWindowState.Normal)WindowState=FormWindowState.Normal;
        var size=BaseSize(work);
        int x=Math.Max(work.Left,Math.Min(Left,work.Right-size.Width));
        int y=Math.Max(work.Top,Math.Min(Top,work.Bottom-size.Height));
        Bounds=new Rectangle(new Point(x,y),size);
        RememberSize();
        hover=-1;hint.RemoveAll();Invalidate();
    }
    float W { get{return ClientSize.Width/scale;} }
    float H { get{return ClientSize.Height/scale;} }
    int Px(float v){return (int)Math.Round(v*scale);}
    Feed Active { get{return current<0?null:feeds[current];} }
    public Shell(){
        Text=Program.Caption; BackColor=Color.FromArgb(15,16,20); ForeColor=Color.White;
        Font=new Font("Segoe UI",10);StyleHints(); FormBorderStyle=FormBorderStyle.Sizable;
        MaximizeBox=false;StartPosition=FormStartPosition.Manual;
        AutoScaleMode=AutoScaleMode.None; DoubleBuffered=true; KeyPreview=true;
        Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        SetStyle(ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint,true);
        feeds=new[]{
            new Feed(0,"Reels","Instagram","https://www.instagram.com/reels/",this),
            new Feed(1,"TikTok","For You","https://www.tiktok.com/foryou",this),
            new Feed(2,"Shorts","YouTube","https://www.youtube.com/shorts",this)
        };
        unlocked=File.Exists(UnlockFile);
        try{unread=!File.Exists(ReadFile) || File.ReadAllText(ReadFile).Trim()!=Updates.VersionText;}
        catch(IOException){}catch(UnauthorizedAccessException){}
        Shown+=CheckOnLaunch;
        Bounds=StartupBounds();
        RememberSize();
        int dark=1,round=2;
        Win.DwmSetWindowAttribute(Handle,20,ref dark,4);
        Win.DwmSetWindowAttribute(Handle,33,ref round,4);
        ready=true;
        LayoutPages();
        pulse.Tick+=Tick;
        pulse.Start();

    }
    void LayoutPages(){
        if(!ready || WindowState==FormWindowState.Minimized)return;
        compact=H<620;
        int y=Px(93);
        int span=ClientSize.Width-Px(4);
        foreach(var f in feeds){
            int left=triple?span*f.Index/3:0,right=triple?span*(f.Index+1)/3:span;
            f.View.Bounds=new Rectangle(left+Px(4),y,Math.Max(1,right-left-Px(4)),Math.Max(1,ClientSize.Height-y-Px(5)));
            if((triple || f==Active) && f.Alive)f.SizePage(scale);
        }
        Invalidate();
    }
    protected override void OnResize(EventArgs e){
        base.OnResize(e);if(!ready)return;
        RememberSize();
        if(WindowState==FormWindowState.Minimized){

            foreach(var f in feeds)if(triple || f==Active)f.Park();
            stopped=true;
        }else{
            LayoutPages();
            if(stopped)foreach(var f in feeds)if(triple || f==Active)f.Wake(scale,triple);
            stopped=false;
        }
    }
    void SelectFeed(int index,bool restart=false){
        if(index< -1 || index>2 || (index==current && !restart))return;
        if(triple && index<0)ToggleTriple();
        if(triple){
            current=index;
            if(restart)Active.Close();
            ShowFeed(Active);Invalidate();return;
        }
        if(Active!=null){
            if(Active.Waiting || (restart && index==current))Active.Close();
            else Active.Park();
        }
        current=index;hover=-1;hint.RemoveAll();
        if(Active!=null)ShowFeed(Active);
        Invalidate();
    }
    int checkedAt;

    void Tick(object sender,EventArgs args){
        if(Program.ViaHapp && Program.Since(checkedAt)>(!Happ.Ready?400:3500)){
            checkedAt=Program.Now;
            Happ.Ensure();
        }
        for(int i=0;i<feeds.Length;i++){
            Feed f=feeds[i];
            bool front=(triple || i==current) && !stopped;
            if(f.Pending){
                f.Attach();
                if(f.Alive){
                    if(front){
                        f.Wake(scale,triple);
                    }else f.Park();
                }
                Invalidate();
            }
            if(f.Window==IntPtr.Zero)continue;
            if(!f.Alive){
                f.Close();f.Failed=true;Invalidate();continue;
            }
        }
        bool manualPause=feeds[0].ManualPause || feeds[1].ManualPause || feeds[2].ManualPause;
        string caption=Program.Caption+(manualPause?" · "+Words.Get("Pause"):"");
        if(Text!=caption)Text=caption;
        bool foreground=(Win.GetForegroundWindow()==Handle || (Active!=null && Active.Alive && Win.GetForegroundWindow()==Active.Window)) && !stopped;
        if(foreground!=shortcuts)SetShortcuts(foreground);
    }
    void SetShortcuts(bool enable){
        shortcuts=enable;
        for(int i=0;i<4;i++){
            if(enable)Win.RegisterHotKey(Handle,120+i,0x4001,(uint)(i==3?0x24:0x31+i));
            else Win.UnregisterHotKey(Handle,120+i);
        }
    }
    int Hit(int x,int y){
        foreach(var pair in targets)if(pair.Value.Contains(x/scale,y/scale))return pair.Key;
        return -1;
    }
    string Hint(int id){
        switch(id){
            case Bell:return Words.Get("News");
            case Language:return Words.Get("Language");
            case Connection:return Words.Get("Settings");
            case Home:return Words.Get("GoHome");
            case Back:return Words.Get("Back");
            case Reload:return Words.Get("Reload");
            case ResetSize:return Words.Get("Reset");
            case Pin:return TopMost?Words.Get("Unpin"):Words.Get("Pin");
            case Min:return Words.Get("Min");
            case Quit:return Words.Get("Close");
            case Retry:return Words.Get("Retry");
            case Info:return Words.Get("Info");
            case Browser:return Program.UseChrome?Words.Get("Edge"):Words.Get("Chrome");
            default:return id>=0 && id<=2 ? Words.Get("Open")+feeds[id].Name+"   ·   Alt + "+(id+1):null;
        }
    }
    void ActionFor(int id){
        if(id>=RetryPane && id<RetryPane+3){SelectFeed(id-RetryPane,true);return;}
        if(id>=0 && id<3){SelectFeed(id,current==id && feeds[id].Failed);return;}
        switch(id){
            case Bell:
                ShowPanel(Words.Get("News")+" · "+Updates.VersionText,Words.Get("Changes"));
                unread=false;
                try{Program.WriteChanged(ReadFile,Updates.VersionText);}catch(IOException){}catch(UnauthorizedAccessException){}
                hover=-1;Invalidate();break;
            case Language:ShowLanguages();break;
            case Connection:
                string question=Program.ViaHapp?
                    Words.Get("SystemQ"):
                    Words.Get("HappQ");
                if(ShowPanel(Words.Get("Settings"),question,false,true)){
                    try{
                        Program.WriteChanged(Path.Combine(Program.Folder,"connection.txt"),Program.ViaHapp?"system":"happ");
                        Program.ViaHapp=!Program.ViaHapp;
                        foreach(var f in feeds)f.Close();
                        if(Program.ViaHapp)Happ.Begin();else Happ.End();
                    }catch(Exception ex){ShowPanel("ADHD+",ex.Message);}
                }
                Invalidate();break;
            case Browser:foreach(var f in feeds)f.Close();Program.ChangeBrowser();hint.RemoveAll();hover=-1;Invalidate();break;
            case Home:SelectFeed(-1);break;
            case Triple:ToggleTriple();break;
            case ResetSize:if(triple)ToggleTriple();RestoreBaseSize();break;
            case Pin:TopMost=!TopMost;hint.SetToolTip(this,Hint(Pin));Invalidate();break;
            case Min:WindowState=FormWindowState.Minimized;break;
            case Quit:Close();break;
            case Retry:SelectFeed(current,true);break;
            case Back:if(Active!=null)Active.Navigate(1);break;
            case Reload:if(Active!=null){if(Active.Alive)Active.Navigate(3);else SelectFeed(current,true);}break;
            case Info:
                if(ShowPanel(Words.Get("Info"),Words.Get("Help"),true)){
                    unlocked=true;
                    try{Program.WriteChanged(UnlockFile,"1");}catch(IOException){}catch(UnauthorizedAccessException){}
                    Invalidate();
                }
                break;
        }
    }
    protected override void OnMouseDown(MouseEventArgs e){
        base.OnMouseDown(e);
        if(e.Button!=MouseButtons.Left)return;
        down=Hit(e.X,e.Y);
        if(down<0 && e.Y<Px(44)){
            Win.ReleaseCapture();Win.SendMessage(Handle,0xa1,(IntPtr)2,IntPtr.Zero);return;
        }
        moving=true;Capture=true;Invalidate();
    }
    protected override void OnMouseMove(MouseEventArgs e){
        base.OnMouseMove(e);
        int next=Hit(e.X,e.Y);if(next==hover)return;
        hover=next;Cursor=hover<0?Cursors.Default:Cursors.Hand;
        hint.SetToolTip(this,Hint(hover));Invalidate();
    }
    protected override void OnMouseUp(MouseEventArgs e){
        base.OnMouseUp(e);
        bool clicked=moving && e.Button==MouseButtons.Left && down>=0 && down==Hit(e.X,e.Y);
        int old=down;down=-1;Capture=false;moving=false;Invalidate();
        if(clicked)ActionFor(old);
    }
    protected override void OnMouseLeave(EventArgs e){
        base.OnMouseLeave(e);hover=-1;Invalidate();
    }
    protected override bool ProcessCmdKey(ref Message msg, Keys key){
        if(key==(Keys.Alt|Keys.Home)){SelectFeed(-1);return true;}
        if(key==(Keys.Alt|Keys.D1)||key==(Keys.Alt|Keys.D2)||key==(Keys.Alt|Keys.D3)){
            SelectFeed((int)(key&Keys.KeyCode)-(int)Keys.D1);return true;
        }
        if(key==Keys.Right){SelectFeed((current+1)%feeds.Length);return true;}
        if(key==Keys.Left){SelectFeed(current<=0?feeds.Length-1:current-1);return true;}
        if(key==Keys.F5 && Active!=null){ActionFor(Reload);return true;}
        return base.ProcessCmdKey(ref msg,key);
    }
    protected override void WndProc(ref Message m){
        if(m.Msg==0x312 && ready){
            int id=m.WParam.ToInt32()-120;
            if(shortcuts && id>=0 && id<=3)SelectFeed(id==3?-1:id);
            return;
        }
        if(m.Msg==0x83 && m.WParam!=IntPtr.Zero){m.Result=IntPtr.Zero;return;}
        if(m.Msg==0x84 && ready){
            Point p=PointToClient(new Point(unchecked((short)m.LParam.ToInt64()),unchecked((short)(m.LParam.ToInt64()>>16))));
            int r=Px(5);
            bool l=p.X<r,rt=p.X>=ClientSize.Width-r,t=p.Y<r,b=p.Y>=ClientSize.Height-r;
            m.Result=(IntPtr)(t?(l?13:rt?14:12):b?(l?16:rt?17:15):l?10:rt?11:1);
            return;
        }
        if(m.Msg==0x2e0 && ready){
            scale=(m.WParam.ToInt32()&0xffff)/96f;
            base.WndProc(ref m);
            var work=Screen.FromControl(this).WorkingArea;
            MinimumSize=new Size(Math.Min(Px(318),work.Width),Math.Min(Px(484),work.Height));
            RememberSize();LayoutPages();return;
        }
        base.WndProc(ref m);
    }
    protected override void OnFormClosing(FormClosingEventArgs e){
        SaveSize();
        pulse.Stop();SetShortcuts(false);
        foreach(var f in feeds){
            if(f.Pending && !f.Waiting)f.Attach();
            f.Close();
        }
        base.OnFormClosing(e);
    }
    protected override void Dispose(bool disposing){
        if(disposing){pulse.Dispose();hint.Dispose();}
        base.Dispose(disposing);
    }
}
