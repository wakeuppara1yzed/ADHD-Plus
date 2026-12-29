using System;
using System.IO;
using System.Net;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

static class Updates {
    const string Repo="wakeuppara1yzed/ADHD-Plus";
    internal static readonly string VersionText=typeof(Updates).Assembly.GetName().Version.ToString(3);
    public class Release {
        public string tag_name {get;set;}
        public bool draft {get;set;}
        public Asset[] assets {get;set;}
    }
    public class Asset {
        public string name {get;set;}
        public long size {get;set;}
    }
    internal sealed class Package {
        public string Version,Url,Hash;
        public long Size;
    }
    static string Setup(string v){return "ADHD-Plus-Setup-"+v+"-x64.exe";}
    static void Fetch(string url,long limit,Stream output,Action<long> progress){
        var req=(HttpWebRequest)WebRequest.Create(url);
        req.UserAgent="ADHD-Plus-Updater/"+VersionText;
        req.Timeout=8000;req.ReadWriteTimeout=20000;
        req.CachePolicy=new System.Net.Cache.RequestCachePolicy(System.Net.Cache.RequestCacheLevel.NoCacheNoStore);
        using(var response=(HttpWebResponse)req.GetResponse())
        using(var input=response.GetResponseStream()){
            if(response.ResponseUri.Scheme!="https" || response.StatusCode!=HttpStatusCode.OK)throw new IOException();
            byte[] buf=new byte[65536];long total=0;int n;
            while((n=input.Read(buf,0,buf.Length))>0){
                total+=n;
                if(total>limit)throw new InvalidDataException();
                output.Write(buf,0,n);
                if(progress!=null)progress(total);
            }
        }
    }
    static byte[] Bytes(string url,int limit){
        using(var buf=new MemoryStream()){Fetch(url,limit,buf,null);return buf.ToArray();}
    }
    internal static string VerifiedHash(byte[] data,byte[] sig,string name){
        using(var reader=new StreamReader(typeof(Updates).Assembly.GetManifestResourceStream("update-key.txt")))
        using(var key=new RSACryptoServiceProvider(new CspParameters(24){Flags=CspProviderFlags.CreateEphemeralKey})){
            key.ImportParameters(new RSAParameters{Modulus=Convert.FromBase64String(reader.ReadToEnd()),Exponent=new byte[]{1,0,1}});
            if(!key.VerifyData(data,"SHA256",sig))throw new InvalidDataException();
        }
        var matches=Regex.Matches(Encoding.UTF8.GetString(data),@"^([a-f0-9]{64})  "+Regex.Escape(name)+@"\r?$",RegexOptions.Multiline);
        if(matches.Count!=1)throw new InvalidDataException();
        return matches[0].Groups[1].Value;
    }
    internal static Package Choose(Release[] list,string installed){
        Version best=new Version(installed);
        Package found=null;
        foreach(var r in list){
            if(r.draft || r.assets==null || !Regex.IsMatch(r.tag_name??"",@"\Av(0|[1-9][0-9]{0,6})(\.(0|[1-9][0-9]{0,6})){2}\z"))continue;
            string v=r.tag_name.Substring(1);
            Version candidate;
            if(!Version.TryParse(v,out candidate) || candidate<=best)continue;
            var asset=Array.Find(r.assets,a=>a.name==Setup(v));
            if(asset==null || asset.size<=0 || asset.size>536870912 ||
                !Array.Exists(r.assets,a=>a.name=="SHA256SUMS.txt") ||
                !Array.Exists(r.assets,a=>a.name=="SHA256SUMS.txt.sig"))continue;
            best=candidate;
            found=new Package{Version=v,Size=asset.size,Url="https://github.com/"+Repo+"/releases/download/v"+v+"/"};
        }
        return found;
    }
    internal static Package Check(){
        ServicePointManager.SecurityProtocol|=SecurityProtocolType.Tls12;
        var list=Bytes("https://api.github.com/repos/"+Repo+"/releases?per_page=20",2097152);
        var p=Choose(new JavaScriptSerializer().Deserialize<Release[]>(Encoding.UTF8.GetString(list)),VersionText);
        if(p==null)return null;
        p.Hash=VerifiedHash(Bytes(p.Url+"SHA256SUMS.txt",65536),Bytes(p.Url+"SHA256SUMS.txt.sig",1024),Setup(p.Version));
        return p;
    }
    internal static string Download(Package p,Action<long> progress){
        var dir=Path.Combine(Program.Folder,"Updates");
        Directory.CreateDirectory(dir);
        string file=Path.Combine(dir,Guid.NewGuid().ToString("N")+".exe");
        try{
            using(var output=new FileStream(file,FileMode.CreateNew,FileAccess.ReadWrite,FileShare.None)){
                Fetch(p.Url+Setup(p.Version),p.Size,output,progress);
                output.Position=0;
                using(var sha=SHA256.Create()){
                    var hash=BitConverter.ToString(sha.ComputeHash(output)).Replace("-","").ToLowerInvariant();
                    if(output.Length!=p.Size || p.Hash!=hash)throw new InvalidDataException();
                }
            }
            return file;
        }catch{File.Delete(file);throw;}
    }
}

sealed partial class Shell {
    string ReadFile {get{return Path.Combine(Program.Folder,"news-read.txt");}}
    bool unread=true;
    async void CheckOnLaunch(object sender,EventArgs args){
        try{
            var p=await Task.Run(()=>Updates.Check());
            if(p==null || IsDisposed || Disposing)return;
            using(var dialog=new DownloadDialog(this,p)){
                if(dialog.ShowDialog(this)==DialogResult.OK){Close();return;}
                if(dialog.Error)ShowPanel("ADHD+",Words.Get("UpdateError"));
            }
        }catch(Exception e){Debug.WriteLine(e.Message);}
    }
    sealed class DownloadDialog:Form {
        readonly Updates.Package package;
        readonly float unit;
        readonly Stopwatch elapsed=new Stopwatch();
        int percent;
        string time="";
        bool installing;
        public bool Error;
        public DownloadDialog(Shell owner,Updates.Package p){
            package=p;unit=owner.scale;
            FormBorderStyle=FormBorderStyle.None;AutoScaleMode=AutoScaleMode.None;
            StartPosition=FormStartPosition.CenterParent;ShowInTaskbar=false;
            BackColor=C(0x17181e);DoubleBuffered=true;
            ClientSize=new Size(owner.Px(300),owner.Px(158));
            using(var box=Box(0,0,Width,Height,owner.Px(18)))Region=new Region(box);
            Shown+=Run;
        }
        async void Run(object sender,EventArgs e){
            try{
                elapsed.Start();
                long last=-200;
                string file=await Task.Run(()=>Updates.Download(package,n=>{
                    if(IsDisposed || Disposing)throw new OperationCanceledException();
                    long ms=elapsed.ElapsedMilliseconds;
                    if(ms-last<140 && n!=package.Size)return;
                    last=ms;
                    var left=TimeSpan.FromSeconds(Math.Ceiling(ms*(double)(package.Size-n)/n/1000));
                    BeginInvoke(new Action(()=>{
                        percent=(int)(n*100/package.Size);
                        time=Words.Get("Remaining")+" ≈ "+(int)left.TotalMinutes+":"+left.Seconds.ToString("00");
                        Invalidate();
                    }));
                }));
                if(IsDisposed || Disposing){File.Delete(file);return;}
                installing=true;percent=100;Refresh();
                string dir=Application.StartupPath;
                string flags="/VERYSILENT /SUPPRESSMSGBOXES /NORESTART /ADHDUPDATE=1 /DIR=\""+dir+"\"";
                if(!File.Exists(Path.Combine(dir,"unins000.exe")))flags+=" /PORTABLE=1";
                Process.Start(new ProcessStartInfo(file,flags){UseShellExecute=false}).Dispose();
                DialogResult=DialogResult.OK;
            }catch(Exception err){
                Debug.WriteLine(err.Message);
                if(!IsDisposed){Error=true;DialogResult=DialogResult.Abort;}
            }
        }
        protected override void OnPaint(PaintEventArgs e){
            var g=e.Graphics;g.ScaleTransform(unit,unit);g.SmoothingMode=SmoothingMode.AntiAlias;
            g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAlias;
            Frame(g,C(0x41434d),1,1,298,156,18);
            Mark(g,20,17,20);TextAt(g,"ADHD+  "+package.Version,14,Mint,46,12,228,30,true);
            TextAt(g,Words.Get(installing?"Install":"Download"),15,Ink,20,49,260,28,true);
            Fill(g,C(0x35373f),20,88,260,7,3.5f);
            if(percent>0)Fill(g,Mint,20,88,2.6f*percent,7,3.5f);
            if(!installing)TextAt(g,time,13,Dim,20,104,200,30);
            TextAt(g,percent+"%",14,Ink,230,104,55,30,true,true);
        }
    }
}
