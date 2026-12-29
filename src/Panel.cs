using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

sealed partial class Shell {
    // Separate collections keep the two static Inter weights distinct in GDI+.
    sealed class Typeface {
        readonly PrivateFontCollection fonts=new PrivateFontCollection();
        readonly IntPtr data;
        public readonly FontFamily Family;
        public Typeface(string name){
            using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream(name)){
                if(stream==null)return;
                byte[] bytes=new BinaryReader(stream).ReadBytes((int)stream.Length);
                data=Marshal.AllocCoTaskMem(bytes.Length);
                Marshal.Copy(bytes,0,data,bytes.Length);
                fonts.AddMemoryFont(data,bytes.Length);
                if(fonts.Families.Length>0)Family=fonts.Families[0];
            }
        }
        ~Typeface(){fonts.Dispose();if(data!=IntPtr.Zero)Marshal.FreeCoTaskMem(data);}
    }
    static readonly Typeface regular=new Typeface("Regular.ttf"),strong=new Typeface("Strong.ttf");
    static Font UiFont(string text,float size,bool bold=false){
        var family=(bold?strong:regular).Family;
        string face=Words.Face(text,bold);
        if(family!=null && face.StartsWith("Segoe") && !Words.Arabic(text))
            return new Font(family,size,FontStyle.Regular,GraphicsUnit.Pixel);
        return new Font(face,size,FontStyle.Regular,GraphicsUnit.Pixel);
    }
    sealed class LanguageRenderer:ToolStripProfessionalRenderer {
        public LanguageRenderer():base(new MenuColors()){RoundedEdges=false;}
        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e){
            // Keep RTL names in the same left-aligned column as other names.
            e.Graphics.TextRenderingHint=TextRenderingHint.AntiAlias;
            int k=e.ToolStrip.Items.IndexOf(e.Item)+1;
            if(k<1 || k>=Words.Codes.Length){base.OnRenderItemText(e);return;}
            float unit=e.Item.Height/30f;
            TextAt(e.Graphics,Words.Codes[k].ToUpperInvariant(),11*unit,k==Words.Index?Mint:Dim,7*unit,0,27*unit,e.Item.Height,true,true);
            TextAt(e.Graphics,Words.Name(k),13*unit,e.TextColor,42*unit,0,Math.Min(e.Item.Width,e.ToolStrip.ClientSize.Width)-54*unit,e.Item.Height,k==Words.Index,alignLeft:true);
        }
    }
    void StyleHints(){
        hint.OwnerDraw=true;
        hint.Popup+=delegate(object sender,PopupEventArgs e){
            string t=hint.GetToolTip(this);
            if(String.IsNullOrEmpty(t))return;
            using(var g=CreateGraphics())using(var f=UiFont(t,Px(13)))
                e.ToolTipSize=new Size((int)Math.Ceiling(g.MeasureString(t,f).Width)+Px(22),Px(33));
        };
        hint.Draw+=delegate(object sender,DrawToolTipEventArgs e){
            e.Graphics.Clear(C(0x252730));e.Graphics.TextRenderingHint=TextRenderingHint.AntiAlias;
            TextAt(e.Graphics,e.ToolTipText,Px(13),Ink,0,0,e.Bounds.Width,e.Bounds.Height,false,true);
        };
    }
    sealed class DialogButton:Button {
        public bool Primary, Cross;
        bool over;
        protected override void OnMouseEnter(EventArgs e){over=true;base.OnMouseEnter(e);Invalidate();}
        protected override void OnMouseLeave(EventArgs e){over=false;base.OnMouseLeave(e);Invalidate();}
        protected override void OnPaint(PaintEventArgs e){
            var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=TextRenderingHint.AntiAlias;
            float z=g.DpiX/96f,w=Width/z,h=Height/z;g.ScaleTransform(z,z);
            g.Clear(BackColor);
            if(!Cross || over)Fill(g,Primary?(over?C(0xa6ffdc):Mint):(over?C(0x363943):C(0x292c35)),1,1,w-2,h-2,11);
            if(Cross){
                float x=w/2,y=h/2;
                Stroke(g,Ink,1.5f,x-4,y-4,x+4,y+4);Stroke(g,Ink,1.5f,x-4,y+4,x+4,y-4);
            }else TextAt(g,Text,14,Primary?Black:Ink,0,0,w,h,true,true);
            if(Focused && ShowFocusCues)Frame(g,Primary?Black:Mint,4,4,w-8,h-8,8,1.2f);
        }
    }
    sealed class PanelDialog:Form {
        readonly bool info;
        RectangleF trigger;
        protected override void OnMouseClick(MouseEventArgs e){
            base.OnMouseClick(e);
            if(!info || e.Button!=MouseButtons.Left || !trigger.Contains(e.X/unit,e.Y/unit))return;
            using(var prompt=new Form{BackColor=BackColor,FormBorderStyle=FormBorderStyle.None,
                ShowInTaskbar=false,StartPosition=FormStartPosition.CenterParent,AutoScaleMode=AutoScaleMode.None,
                ClientSize=new Size(U(264),U(70))})
            using(var font=UiFont("ADHD+",17,true)){
                using(var shape=Box(0,0,prompt.Width,prompt.Height,U(15)))prompt.Region=new Region(shape);
                var input=new TextBox{BorderStyle=BorderStyle.None,Font=font,BackColor=BackColor,
                    ForeColor=Ink,TextAlign=HorizontalAlignment.Center,MaxLength=64,Width=U(174),Left=U(16)};
                input.Top=(prompt.Height-input.PreferredHeight)/2;
                var ok=new DialogButton{Primary=true,Text="OK",BackColor=BackColor,
                    Bounds=new Rectangle(U(196),U(14),U(54),U(42)),DialogResult=DialogResult.OK};
                prompt.Controls.Add(input);prompt.Controls.Add(ok);prompt.AcceptButton=ok;
                prompt.KeyPreview=true;
                prompt.KeyDown+=(sender,key)=>{if(key.KeyCode==Keys.Escape)prompt.DialogResult=DialogResult.Cancel;};
                if(prompt.ShowDialog(this)==DialogResult.OK && input.Text=="HESOYAM")DialogResult=DialogResult.Yes;
            }
        }
        readonly string heading,body,note;
        readonly float unit,w,h,pad,bodyY,bodyH,noteY,noteH,rowsY,sz,titleSize,titleH;
        int U(float n){return (int)Math.Round(unit*n);}
        static float Paragraph(Graphics g,string value,float x,float y,float width,float size,Color color,bool draw,bool bold=false){
            using(var f=UiFont(value,size,bold))
            using(var b=new SolidBrush(color))
            using(var fmt=new StringFormat()){
                if(Words.Arabic(value))fmt.FormatFlags=StringFormatFlags.DirectionRightToLeft;
                float height=(float)Math.Ceiling(g.MeasureString(value,f,(int)width,fmt).Height)+2;
                if(draw)g.DrawString(value,f,b,new RectangleF(x,y,width,height),fmt);
                return height;
            }
        }
        DialogButton AddAction(string label,float x,float y,float width,float height,DialogResult result,bool primary=false,bool cross=false){
            var button=new DialogButton{Primary=primary,Cross=cross,DialogResult=result,Text=label,AccessibleName=label,Cursor=Cursors.Hand,
                BackColor=BackColor,Bounds=new Rectangle(U(x),U(y),U(width),U(height)),TabStop=!cross,UseVisualStyleBackColor=false};
            Controls.Add(button);return button;
        }
        public PanelDialog(Shell owner,string title,string message,bool help,bool confirm){
            unit=owner.scale;info=help;heading=title;body=message;note=Words.Get("Sites");
            Text=title;BackColor=C(0x17181e);ForeColor=Ink;DoubleBuffered=true;AutoScaleMode=AutoScaleMode.None;
            FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=false;StartPosition=FormStartPosition.Manual;
            var work=Screen.FromControl(owner).WorkingArea;
            w=Math.Min(412,Math.Min(work.Width/unit-6,Math.Max(304,owner.W-24)));pad=w<340?16:21;
            sz=14;titleSize=w<340?17:19;
            using(var g=owner.CreateGraphics()){
                g.TextRenderingHint=TextRenderingHint.AntiAlias;
                titleH=Paragraph(g,heading,0,0,w-pad*2-36,titleSize,Ink,false,true);
                bodyY=57+titleH;
                for(;;){
                    bodyH=Paragraph(g,body,0,0,w-pad*2,sz,Ink,false);
                    rowsY=bodyY+bodyH+14;
                    noteY=rowsY+164;
                    noteH=info?Paragraph(g,note,0,0,w-pad*2,sz,Dim,false):0;
                    h=(info?noteY+noteH:bodyY+bodyH)+82;
                    if(h<work.Height/unit-8 || sz<=11)break;
                    sz-=.5f;
                }
            }
            ClientSize=new Size(U(w),U(h));
            Location=new Point(Math.Max(work.Left,Math.Min(work.Right-Width,owner.Left+(owner.Width-Width)/2)),
                Math.Max(work.Top,Math.Min(work.Bottom-Height,owner.Top+(owner.Height-Height)/2)));
            float bw=(w-pad*2-8)/2;
            if(confirm){
                var no=AddAction(Words.Get("Cancel"),pad,h-62,bw,43,DialogResult.Cancel);
                AddAction(Words.Get("Apply"),pad+bw+8,h-62,bw,43,DialogResult.Yes,true);
                CancelButton=no;ActiveControl=no;
            }else{
                var ok=AddAction(Words.Get("Close"),pad,h-62,w-pad*2,43,DialogResult.OK,true);
                AcceptButton=ok;ActiveControl=ok;
            }
            var cross=AddAction(Words.Get("Close"),w-pad-25,12,30,30,DialogResult.Cancel,false,true);
            if(!confirm)CancelButton=cross;
            using(var shape=Box(0,0,Width,Height,U(19)))Region=new Region(shape);
        }
        protected override void OnPaint(PaintEventArgs e){
            var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=TextRenderingHint.AntiAlias;
            g.ScaleTransform(unit,unit);float inner=w-2*pad;
            Frame(g,C(0x41434d),.75f,.75f,w-1.5f,h-1.5f,18,1.3f);
            Mark(g,pad,17,20);TextAt(g,"ADHD+",13,Mint,pad+24,13,80,28,true);
            Paragraph(g,heading,pad,49,inner-36,titleSize,Ink,true,true);
            Paragraph(g,body,pad,bodyY,inner,sz,C(0xd1d2dc),true);
            if(!info)return;
            using(var font=UiFont(heading,titleSize,true))
            using(var fmt=new StringFormat()){
                if(Words.Arabic(heading))fmt.FormatFlags=StringFormatFlags.DirectionRightToLeft;
                int length=heading.IndexOfAny(new[]{' ','与','と'});
                fmt.SetMeasurableCharacterRanges(new[]{new CharacterRange(0,length<0?heading.Length:length)});
                using(var area=g.MeasureCharacterRanges(heading,font,new RectangleF(pad,49,inner-36,titleH),fmt)[0])
                    trigger=area.GetBounds(g);
            }
            Fill(g,C(0x21232b),pad,rowsY,inner,148,13);
            Frame(g,C(0x30323c),pad,rowsY,inner,148,13);
            string[] names={"Reels","TikTok","Shorts",Words.Get("Home")};
            for(int i=0;i<4;i++){
                float cy=rowsY+18.5f+37*i;
                if(i!=0)Stroke(g,C(0x333640),1,pad+12,cy-18.5f,w-pad-12,cy-18.5f);
                if(i<3)Platform(g,i,pad+12,cy-10,20);else Mark(g,pad+13,cy-9,18);
                TextAt(g,names[i],13.5f,Ink,pad+41,cy-14,inner-149,28,true);
                float kw=i==3?46:23,kx=w-pad-12-kw;
                Key(g,"Alt",kx-46,cy,30);TextAt(g,"+",12,Dim,kx-16,cy-11,16,22,false,true);
                Key(g,i==3?"Home":(i+1).ToString(),kx,cy,kw);
            }
            Paragraph(g,note,pad,noteY,inner,sz,C(0xbfc2d0),true);
        }
        static void Key(Graphics g,string text,float x,float y,float width){
            Fill(g,C(0x31343f),x,y-10.5f,width,21,5);
            Frame(g,C(0x444854),x,y-10.5f,width,21,5);
            TextAt(g,text,11.5f,Ink,x,y-11,width,22,true,true);
        }
    }
    bool ShowPanel(string title,string body,bool info=false,bool confirm=false){
        hint.RemoveAll();hover=-1;Invalidate();
        using(var dialog=new PanelDialog(this,title,body,info,confirm))return dialog.ShowDialog(this)==DialogResult.Yes;
    }
}
