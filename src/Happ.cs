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
    static bool sent;
    static int sentAt;
    internal static bool Ready;
    internal static bool LocalMode(){
        foreach(string name in new[]{"tun","systemProxy"}){
            var value=Registry.GetValue(Settings+@"\AdvancedSettings",name,null);
            if(!String.Equals(Convert.ToString(value),"false",StringComparison.OrdinalIgnoreCase) && Convert.ToString(value)!="0")return false;
        }
        return Convert.ToString(Registry.GetValue(Settings+@"\allowConnectionFromLAN","Socks5Port",0))==Port.ToString();
    }
    [DllImport("iphlpapi.dll")]
    static extern uint GetExtendedTcpTable(IntPtr data,ref int length,bool sort,int family,int type,uint reserved);
    static bool IsHappListener(){
        int size=0;
        GetExtendedTcpTable(IntPtr.Zero,ref size,false,2,3,0);
        if(size<4)return false;
        var ptr=Marshal.AllocHGlobal(size);
        try{
            if(GetExtendedTcpTable(ptr,ref size,false,2,3,0)!=0)return false;
            int count=Marshal.ReadInt32(ptr);
            for(int i=0;i<count && 4+(i+1)*24<=size;i++){
                int pos=4+i*24;
                if(Marshal.ReadInt32(ptr,pos+4)!=0x0100007f)continue;
                int port=256*Marshal.ReadByte(ptr,pos+8)+Marshal.ReadByte(ptr,pos+9);
                if(port!=Port)continue;
                using(var p=Process.GetProcessById(Marshal.ReadInt32(ptr,pos+20))){
                    return string.Equals(p.MainModule.FileName,Core,StringComparison.OrdinalIgnoreCase);
                }
            }
        }finally{Marshal.FreeHGlobal(ptr);}
        return false;
    }
    internal static bool Ensure(){
        Ready=false;
        try{
            if(!LocalMode())return false;
            if(IsHappListener()){sent=false;Ready=true;return true;}
            if((!sent || Program.Since(sentAt)>8500) && File.Exists(Client)){
                sent=true;sentAt=Program.Now;
                using(Process.Start(new ProcessStartInfo(Client,"happ://connect"){UseShellExecute=false,WindowStyle=ProcessWindowStyle.Hidden})){}
            }
        }catch(Exception){return false;}
        return false;
    }
}
