using System;
using System.IO;
using System.IO.Pipes;
using System.Diagnostics;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using System.Collections.Generic;

// One private pipe per dedicated app browser. There is no listening TCP port.
sealed class Playback : IDisposable {
    readonly AnonymousPipeServerStream commands=new AnonymousPipeServerStream(PipeDirection.Out,HandleInheritability.Inheritable);
    readonly AnonymousPipeServerStream responses=new AnonymousPipeServerStream(PipeDirection.In,HandleInheritability.Inheritable);
    readonly AutoResetEvent changed=new AutoResetEvent(false);
    readonly JavaScriptSerializer json=new JavaScriptSerializer();
    volatile int desired; // 0 single, 1 hidden, 2 simultaneous
    volatile bool done;
    int serial;
    string session,token;
    Stream reader;
    public volatile bool Failed;
    public void Start(string exe,string args,string marker){
        token=marker;
        string flags=" --remote-debugging-pipe --remote-debugging-io-pipes="+commands.GetClientHandleAsString()+","+responses.GetClientHandleAsString();
        try{
            using(Process.Start(new ProcessStartInfo(exe,args+flags){UseShellExecute=false,WindowStyle=ProcessWindowStyle.Normal})){}
        }finally{
            commands.DisposeLocalCopyOfClientHandle();
            responses.DisposeLocalCopyOfClientHandle();
        }
        new Thread(Loop){IsBackground=true,Name="Feed playback"}.Start();
    }
    public void Display(bool visible,bool multiple=false){
        int next=!visible?1:multiple?2:0;
        if(!done && desired!=next){desired=next;changed.Set();}
    }
    Dictionary<string,object> Call(string method,object args){
        var m=new Dictionary<string,object>{{"id",++serial},{"method",method},{"params",args}};
        if(session!=null)m.Add("sessionId",session);
        var bytes=Encoding.UTF8.GetBytes(json.Serialize(m)+"\0");
        commands.Write(bytes,0,bytes.Length);
        while(!done){
            using(var buf=new MemoryStream()){
                int b;
                while((b=reader.ReadByte())>0){
                    if(buf.Length>2097152)throw new IOException();
                    buf.WriteByte((byte)b);
                }
                if(b<0)throw new EndOfStreamException();
                var msg=json.Deserialize<Dictionary<string,object>>(Encoding.UTF8.GetString(buf.ToArray()));
                if(!msg.ContainsKey("id") || (int)msg["id"]!=serial)continue;
                if(!msg.ContainsKey("result"))throw new InvalidOperationException(method);
                return (Dictionary<string,object>)msg["result"];
            }
        }
        throw new OperationCanceledException();
    }
    // A hidden feed pauses its media and blocks autoplay until reactivated.
    // Remember only videos that were actually playing, including their exact time.
    const string PauseScript=@"(()=>{
        if(window!==window.top)return;
        const saved=new Map();
        function stop(m){
            if(!(m instanceof HTMLMediaElement) || m.paused || m.ended)return;
            if(!saved.has(m))saved.set(m,[m.currentTime,m.currentSrc]);
            m.pause();
        }
        const onplay=e=>stop(e.target);
        document.addEventListener('play',onplay,true);
        document.addEventListener('playing',onplay,true);
        document.addEventListener('adhd-feed-resume',()=>{
            document.removeEventListener('play',onplay,true);
            document.removeEventListener('playing',onplay,true);
            for(const [m,[t,src]] of saved){
                if(!m.isConnected || m.currentSrc!==src)continue;
                if(t>0 && Number.isFinite(m.duration) && Math.abs(m.currentTime-t)>.12)
                    try{m.currentTime=t;}catch{}
                if(m.paused)m.play().catch(()=>{});
            }
            saved.clear();
        },{once:true});
        document.querySelectorAll('video,audio').forEach(stop);
    })()";
    // Start the video occupying the largest visible area once per entry.
    // Leave subsequent user pauses alone, including after returning to single view.
    const string StartScript=@"(()=>{
        if(window!==window.top)return;
        let tries=0,busy=false;
        const timer=setInterval(start,200);
        function finish(){
            clearInterval(timer);
            document.removeEventListener('adhd-feed-leave',finish);
        }
        function start(){
            if(++tries>60){finish();return}
            if(busy)return;
            let best=null,area=0;
            for(const v of document.querySelectorAll('video')){
                const r=v.getBoundingClientRect();
                const a=Math.max(0,Math.min(innerWidth,r.right)-Math.max(0,r.left))*
                        Math.max(0,Math.min(innerHeight,r.bottom)-Math.max(0,r.top));
                if(a>area && v.readyState>=1 && getComputedStyle(v).visibility!=='hidden'){
                    area=a;best=v;
                }
            }
            if(!best)return;
            if(!best.paused){finish();return}
            busy=true;
            best.play().then(finish,()=>{busy=false});
        }
        document.addEventListener('adhd-feed-leave',finish,{once:true});
        start();
    })()";
    void Signal(string name){
        try{
            Call("Runtime.evaluate",new {expression="document.dispatchEvent(new Event('adhd-feed-"+name+"'))",userGesture=true});
        }catch(InvalidOperationException){ /* document was replaced */ }
    }
    void Loop(){
        try{
            reader=new BufferedStream(responses,16384);
            string id=null;
            for(int i=0;!done && i<180 && id==null;i++){
                var targets=(System.Collections.IEnumerable)Call("Target.getTargets",new {})["targetInfos"];
                foreach(Dictionary<string,object> t in targets){
                    if((string)t["type"]=="page" && ((string)t["url"]).EndsWith("?"+token,StringComparison.Ordinal)){
                        id=(string)t["targetId"];break;
                    }
                }
                if(id==null)Thread.Sleep(40);
            }
            if(id==null || done)throw new IOException();
            session=(string)Call("Target.attachToTarget",new {targetId=id,flatten=true})["sessionId"];
            Call("Page.enable",new {});
            int applied=0;
            string hook=null;
            while(!done){
                int next=desired;
                if(next==applied){changed.WaitOne();continue;}
                if(hook!=null){
                    Call("Page.removeScriptToEvaluateOnNewDocument",new {identifier=hook});
                    hook=null;
                    Signal(applied==1?"resume":"leave");
                }
                if(next==2 || applied==2)
                    Call("Emulation.setFocusEmulationEnabled",new {enabled=next==2});
                if(next!=0){
                    hook=(string)Call("Page.addScriptToEvaluateOnNewDocument",new {
                        source=next==1?PauseScript:StartScript,worldName="ADHDPlusPlayback",runImmediately=true
                    })["identifier"];
                }
                applied=next;
            }
        }catch(Exception ex){
            if(!done){Failed=true;Debug.WriteLine(ex.Message);}
        }finally{
            if(!Failed){responses.Dispose();commands.Dispose();}
        }
    }
    public void Dispose(){
        done=true;changed.Set();
        ThreadPool.QueueUserWorkItem(delegate{commands.Dispose();responses.Dispose();});
    }
}
