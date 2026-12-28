using System;
using System.IO;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Win32;

static class Happ {
    const string Settings=@"HKEY_CURRENT_USER\Software\Happ\OrganizationDefaults\Preferences";
    static readonly string Root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"FlyFrogLLC","Happ");
    static readonly string Client=Path.Combine(Root,"Happ.exe");
    static readonly string Core=Path.Combine(Root,"core","xray.exe");
    internal const int Port=10808;
    static bool sent, running;
    static int ownedPid, borrowedPid;
    static readonly System.Collections.Generic.List<string> restore=new System.Collections.Generic.List<string>();
    static int sentAt;
    internal static bool Ready;
    const string Advanced=Settings+@"\AdvancedSettings";
    static bool CorrectPort(){
        return Convert.ToString(Registry.GetValue(Settings+@"\allowConnectionFromLAN","Socks5Port",0))==Port.ToString();
    }
    static bool Off(string name){
        var v=Convert.ToString(Registry.GetValue(Advanced,name,null));
        return v=="0" || v.Equals("false",StringComparison.OrdinalIgnoreCase);
    }
    static void Restore(){
        foreach(var key in restore){
            try{if(Off(key))Registry.SetValue(Advanced,key,"true",RegistryValueKind.String);}catch{}
        }
        restore.Clear();
    }
    static void Command(string action){
        using(Process.Start(new ProcessStartInfo(Client,"happ://"+action){UseShellExecute=false,WindowStyle=ProcessWindowStyle.Hidden})){}
    }
    internal static void Begin(){
        if(running)return;
        running=true;
        Ensure();
    }
    internal static void End(){
        if(!running)return;
        running=false;
        try{
            if(sent || ownedPid!=0){
                int pid=Listener();
                // A close immediately after launch can precede the SOCKS listener.
                for(int i=0;sent && pid==0 && i<30;i++){
                    System.Threading.Thread.Sleep(60);pid=Listener();
                }
                if(Off("tun") && Off("systemProxy") && (sent || (pid!=0 && pid==ownedPid))){
                    Command("disconnect");
                    for(int i=0;i<30 && Listener()!=0;i++)System.Threading.Thread.Sleep(60);
                }
            }
        }catch{}finally{
            Restore();Ready=sent=false;ownedPid=borrowedPid=0;
        }
    }
    [DllImport("iphlpapi.dll")]
    static extern uint GetExtendedTcpTable(IntPtr data,ref int length,bool sort,int family,int type,uint reserved);
    static int Listener(){
        int size=0;
        GetExtendedTcpTable(IntPtr.Zero,ref size,false,2,3,0);
        if(size<4)return 0;
        var ptr=Marshal.AllocHGlobal(size);
        try{
            if(GetExtendedTcpTable(ptr,ref size,false,2,3,0)!=0)return 0;
            int count=Marshal.ReadInt32(ptr);
            for(int i=0;i<count && 4+(i+1)*24<=size;i++){
                int pos=4+i*24;
                if(Marshal.ReadInt32(ptr,pos+4)!=0x0100007f)continue;
                int port=256*Marshal.ReadByte(ptr,pos+8)+Marshal.ReadByte(ptr,pos+9);
                if(port!=Port)continue;
                using(var p=Process.GetProcessById(Marshal.ReadInt32(ptr,pos+20))){
                    return string.Equals(p.MainModule.FileName,Core,StringComparison.OrdinalIgnoreCase)?p.Id:0;
                }
            }
        }finally{Marshal.FreeHGlobal(ptr);}
        return 0;
    }
    internal static bool Ensure(){
        Ready=false;
        try{
            if(!running || !CorrectPort() || !File.Exists(Client))return false;
            int pid=Listener();
            if(pid!=0){
                if(sent)ownedPid=pid;
                if(pid!=ownedPid)borrowedPid=pid;
                sent=false;Ready=true;return true;
            }
            // Never take over a connection the user started or reconnect it on manual stop.
            if(borrowedPid!=0 || (sent && Program.Since(sentAt)<8500))return false;
            foreach(var p in Process.GetProcessesByName("xray")){
                using(p){if(string.Equals(p.MainModule.FileName,Core,StringComparison.OrdinalIgnoreCase))return false;}
            }
            if(ownedPid!=0 && (!Off("tun") || !Off("systemProxy")))return false;
            foreach(string key in new[]{"tun","systemProxy"}){
                if(Off(key))continue;
                if(!string.Equals(Convert.ToString(Registry.GetValue(Advanced,key,null)),"true",StringComparison.OrdinalIgnoreCase))return false;
                Registry.SetValue(Advanced,key,"false",RegistryValueKind.String);
                restore.Add(key);
            }
            Command("connect");
            sent=true;sentAt=Program.Now;ownedPid=0;
        }catch{if(!sent && ownedPid==0)Restore();}
        return false;
    }
}
