using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using System.Drawing;
using System.Windows.Forms;
using System.Reflection;

static class Words {
    static readonly Dictionary<string,string[]> rows=new Dictionary<string,string[]>();
    internal static readonly string SystemLocale=CultureInfo.CurrentUICulture.Name;
    internal static string[] Codes;
    internal static int Index=1;
    internal static string Code {get{return Codes[Index];}}
    static Words(){
        using(var reader=new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("Languages.txt"))){
            string line;
            while((line=reader.ReadLine())!=null){
                if(line.Length==0)continue;
                var cells=line.Split('|');
                if(Codes==null)Codes=cells;
                if(cells.Length!=Codes.Length)throw new InvalidDataException(cells[0]);
                rows.Add(cells[0],cells);
            }
        }
    }
    internal static void Load(string file){
        var language=File.Exists(file)?File.ReadAllText(file).Trim().ToLowerInvariant():CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        Index=Math.Max(1,Array.IndexOf(Codes,language));
    }
    internal static string Name(int i){return rows["Name"][i];}
    internal static string Get(string key){
        switch(key){
            case "Edge":return Get("Switch")+" · Edge";
            case "Chrome":return Get("Switch")+" · Chrome";
            case "GoHome":return Get("Home")+"   ·   Alt + Home";
            case "Caption":return "ADHD+ · "+rows[key][Index];
            case "Happ":case "System":return rows[key][Index]+"  ›";
            case "Startup":return rows[key][Index]+Environment.NewLine;
            case "Open":case "Opening":return rows[key][Index]+" ";
        }
        return rows[key][Index];
    }
    internal static bool Arabic(string s){foreach(char c in s)if(c>=0x600 && c<=0x6ff)return true;return false;}
    internal static string Face(string s,bool bold){
        foreach(char c in s){
            if(c>=0xac00 && c<=0xd7af)return "Malgun Gothic";
            if(c>=0x3040 && c<=0x9fff)return Code=="ja"?"Yu Gothic UI":"Microsoft YaHei UI";
            if(c>=0x900 && c<=0x97f)return "Nirmala UI";
        }
        return bold?"Segoe UI Semibold":"Segoe UI";
    }
}
sealed partial class Shell {
    sealed class MenuColors:ProfessionalColorTable {
        public override Color ToolStripDropDownBackground{get{return C(0x1b1c22);}}
        public override Color MenuBorder{get{return C(0x41434b);}}
        public override Color MenuItemSelected{get{return C(0x343741);}}
        public override Color MenuItemBorder{get{return C(0x41434b);}}
    }
    ContextMenuStrip languages;
    void ChooseLanguage(int index){
        try{
            Program.WriteChanged(Path.Combine(Program.Folder,"language.txt"),Words.Codes[index]);
            Words.Index=index;Text=Program.Caption;
        }catch(Exception ex){ShowPanel("ADHD+",ex.Message);}
        hover=-1;hint.RemoveAll();Invalidate();
    }
    void ShowLanguages(){
        if(languages==null){
            languages=new ContextMenuStrip{ShowImageMargin=false,ShowCheckMargin=false,BackColor=C(0x1b1c22),ForeColor=Ink,
                Renderer=new LanguageRenderer()};
            for(int i=1;i<Words.Codes.Length;i++){
                int choice=i;
                var item=new ToolStripMenuItem(Words.Codes[i].ToUpperInvariant()+"     "+Words.Name(i));
                item.AutoSize=false;item.Width=Px(144);item.Height=Px(30);
                item.Click+=delegate{ChooseLanguage(choice);};
                languages.Items.Add(item);
            }
            Disposed+=delegate{languages.Dispose();};
        }
        for(int i=0;i<languages.Items.Count;i++){
            languages.Items[i].ForeColor=Words.Index==i+1?Mint:Ink;
            languages.Items[i].Size=new Size(Px(144),Px(30));
        }
        languages.AutoSize=false;
        languages.Size=new Size(Px(144)+languages.Padding.Horizontal,Px(30)*languages.Items.Count+languages.Padding.Vertical);
        var anchor=targets[Language];
        languages.Show(this,new Point(Px(anchor.X),Px(anchor.Bottom)));
    }
}
