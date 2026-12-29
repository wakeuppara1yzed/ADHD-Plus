using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

sealed partial class Shell {
    static Color C(int rgb){return Color.FromArgb(unchecked((int)0xff000000)|rgb);}
    static readonly Color Ink=C(0xf6f7fb), Dim=C(0xa6a7b5), Mint=C(0x74f4c2), Black=C(0x0f1014);
    static GraphicsPath Box(float x,float y,float w,float h,float r){
        var p=new GraphicsPath();
        r=Math.Min(Math.Min(w,h)*.5f,r);float d=r*2;
        p.AddArc(x,y,d,d,180,90);p.AddArc(x+w-d,y,d,d,270,90);
        p.AddArc(x+w-d,y+h-d,d,d,0,90);p.AddArc(x,y+h-d,d,d,90,90);p.CloseFigure();return p;
    }
    static void Fill(Graphics g,Color c,float x,float y,float w,float h,float r){
        using(var path=Box(x,y,w,h,r))using(var b=new SolidBrush(c))g.FillPath(b,path);
    }
    static void Frame(Graphics g,Color c,float x,float y,float w,float h,float r,float width=1){
        using(var path=Box(x,y,w,h,r))using(var b=new Pen(c,width))g.DrawPath(b,path);
    }
    static void Stroke(Graphics g,Color c,float width,params float[] coords){
        var a=new PointF[coords.Length/2];for(int i=0;i<a.Length;i++)a[i]=new PointF(coords[i*2],coords[i*2+1]);
        using(var pen=new Pen(c,width){StartCap=LineCap.Round,EndCap=LineCap.Round,LineJoin=LineJoin.Round})g.DrawLines(pen,a);
    }
    static void TextAt(Graphics g,string txt,float size,Color color,float x,float y,float width,float height,bool bold=false,bool center=false,bool alignLeft=false){
        using(var f=UiFont(txt,size,bold))
        using(var b=new SolidBrush(color))
        using(var fmt=new StringFormat{Alignment=center?StringAlignment.Center:alignLeft && Words.Arabic(txt)?StringAlignment.Far:StringAlignment.Near,LineAlignment=StringAlignment.Center,FormatFlags=StringFormatFlags.NoWrap | (Words.Arabic(txt)?StringFormatFlags.DirectionRightToLeft:0),Trimming=StringTrimming.EllipsisCharacter})
            g.DrawString(txt,f,b,new RectangleF(x,y,width,height),fmt);
    }
    static void Mark(Graphics g,float x,float y,float size){
        var s=g.Save();g.TranslateTransform(x,y);g.ScaleTransform(size/32,size/32);
        var colors=new[]{C(0xff9a73),C(0xb6a6ff),Mint};
        for(int i=0;i<3;i++)Stroke(g,colors[i],6.3f,3.8f+i*9.3f,25,9.7f+i*9.3f,7);
        g.Restore(s);
    }
    static void Play(Graphics g,Color c,float x,float y,float z){
        using(var b=new SolidBrush(c))using(var pen=new Pen(c,z*.17f){LineJoin=LineJoin.Round}){
            PointF[] a={new PointF(x-z*.32f,y-z*.44f),new PointF(x+z*.44f,y),new PointF(x-z*.32f,y+z*.44f)};
            g.FillPolygon(b,a);g.DrawPolygon(pen,a);
        }
    }
    static void Platform(Graphics g,int index,float x,float y,float size){
        var s=g.Save();g.TranslateTransform(x,y);g.ScaleTransform(size/36,size/36);
        if(index==0){
            using(var shape=Box(1,1,34,34,9))using(var grad=new LinearGradientBrush(new PointF(10,36),new PointF(25,0),Color.Orange,Color.Purple)){
                grad.InterpolationColors=new ColorBlend(4){Colors=new[]{C(0xffbc40),C(0xff384b),C(0xea138a),C(0x8841f8)},Positions=new[]{0f,.34f,.65f,1f}};g.FillPath(grad,shape);
            }
            Frame(g,Color.White,7,7,22,22,6.6f,2.2f);
            using(var pen=new Pen(Color.White,2.2f))g.DrawEllipse(pen,12.5f,12.5f,11,11);
            g.FillEllipse(Brushes.White,23,10,3,3);
        }else if(index==1){
            Fill(g,C(0x060609),1,1,34,34,9);
            for(int i=0;i<3;i++){
                float dx=i==0?-1.35f:i==1?1.35f:0,dy=dx*.8f;
                Color c=i==0?C(0x24f6ec):i==1?C(0xfd2855):Color.White;
                var layer=g.Save();g.TranslateTransform(dx,dy);
                using(var path=new GraphicsPath())using(var brush=new SolidBrush(c)){
                    path.AddLine(17,6,21.7f,6);
                    path.AddBezier(21.7f,6,22,10,24.5f,12.4f,28.5f,12.7f);
                    path.AddLine(28.5f,12.7f,28.5f,17.2f);
                    path.AddBezier(28.5f,17.2f,26,17.2f,23.5f,16.3f,21.7f,14.9f);
                    path.AddLine(21.7f,14.9f,21.7f,22.7f);
                    path.AddBezier(21.7f,22.7f,21.7f,32.8f,6,33,6,22.6f);
                    path.AddBezier(6,22.6f,6,17.6f,10.2f,14,15,14.9f);
                    path.AddLine(15,14.9f,15,19.5f);
                    path.AddBezier(15,19.5f,12.8f,18.6f,10.5f,20.2f,10.5f,22.6f);
                    path.AddBezier(10.5f,22.6f,10.5f,27,17,27,17,22.6f);
                    path.CloseFigure();g.FillPath(brush,path);
                }
                g.Restore(layer);
            }
        }else{
            var t=g.Save();g.TranslateTransform(18,18);g.RotateTransform(-29);
            Fill(g,C(0xff2145),-13,-15,29,16,8);
            Fill(g,C(0xff2145),-16,-1,29,16,8);
            Fill(g,C(0xff2145),-7,-9,14,18,4);g.Restore(t);
            Play(g,Color.White,18,18,9);
        }
        g.Restore(s);
    }
    void HeaderButton(Graphics g,int id,float x,float w){
        targets[id]=new RectangleF(x,4,w,36);
        if(hover==id || (id==Pin && TopMost))Fill(g,id==Quit?C(0xb83645):id==Pin && TopMost?C(0x173b34):C(0x282a31),x+2,6,w-4,32,8);
        var s=g.Save();g.TranslateTransform(x+w*.5f,22);
        Color color=id==Pin && TopMost?Mint:hover==id?Ink:C(0xc3c5d0);
        using(var p=new Pen(color,1.45f)){
            switch(id){
                case Bell:
                    g.DrawArc(p,-5,-7,10,10,180,180);
                    Stroke(g,color,1.45f,-5,-2,-5,1,-7,5,7,5,5,1,5,-2);
                    g.DrawArc(p,-2,5,4,4,10,160);
                    using(var dot=new SolidBrush(Mint))g.FillEllipse(dot,2,-10,8,8);
                    break;
                case Min:Stroke(g,color,1.4f,-5,1,5,1);break;
                case Quit:Stroke(g,color,1.4f,-5,-5,5,5);Stroke(g,color,1.4f,5,-5,-5,5);break;
                case ResetSize:
                    Frame(g,color,-4.5f,-7,9,14,2,1.35f);
                    Stroke(g,color,1.25f,-1.2f,4.5f,1.2f,4.5f);
                    Stroke(g,color,1.25f,-9,-2,-7,0,-9,2);
                    Stroke(g,color,1.25f,9,-2,7,0,9,2);
                    break;
                case Pin:g.RotateTransform(39);Stroke(g,color,1.4f,-4,-7,4,-7);Stroke(g,color,1.4f,-3,-7,-3,-1,-5.7f,2,5.7f,2,3,-1,3,-7);Stroke(g,color,1.4f,0,2,0,8);break;
                case Back:Stroke(g,color,1.6f,1,-6,-5,0,1,6);Stroke(g,color,1.6f,-5,0,7,0);break;
                case Reload:g.DrawArc(p,-6,-6,12,12,22,293);Stroke(g,color,1.5f,5,-7,5,-3,1,-3);break;
                case Info:g.DrawEllipse(p,-7,-7,14,14);Stroke(g,color,1.55f,0,-.7f,0,3.6f);Stroke(g,color,1.8f,0,-3.65f,0,-3.5f);break;
            }
        }
        g.Restore(s);
    }
    void Header(Graphics g){
        bool home=current==-1;
        if(!home){
            targets[Home]=new RectangleF(6,4,106,36);
            if(hover==Home)Fill(g,C(0x282a31),6,5,106,34,8);
        }
        Mark(g,15,11,22);TextAt(g,"ADHD+",17,Ink,41,0,73,43,true);
        bool bell=home && unread;
        bool tight=bell && unlocked && W<353;
        float slot=home?Math.Min(36,(W-(unlocked?200:167)-(bell?27:0)+(tight?18:0))/5):W<357?29:36;
        if(bell)HeaderButton(g,Bell,106,26);
        if(unlocked){
            float x=home?W-3-5*slot-90+(tight?18:0):Math.Min(176,W-3-4*slot-31);
            targets[Triple]=new RectangleF(x,6,31,32);
            Fill(g,triple?C(0x173b34):hover==Triple?C(0x30333a):C(0x1e2026),x,9,31,26,9);
            TextAt(g,"×3",14,Mint,x,9,31,26,true,true);
        }
        HeaderButton(g,Quit,W-3-slot,slot-1);HeaderButton(g,Min,W-3-2*slot,slot-1);
        HeaderButton(g,Pin,W-3-3*slot,slot-1);HeaderButton(g,ResetSize,W-3-4*slot,slot-1);
        if(home){
            HeaderButton(g,Info,W-3-5*slot,slot-1);
            float lx=W-3-5*slot-56+(tight?18:0);
            targets[Language]=new RectangleF(lx,5,tight?37:55,34);
            Fill(g,hover==Language?C(0x30333a):C(0x1e2026),lx,9,tight?37:55,26,10);
            TextAt(g,Words.Code.ToUpperInvariant(),12,Mint,lx+3,9,31,26,true,true);
            if(!tight)Stroke(g,Dim,1.4f,lx+36,20,lx+40,24,lx+44,20);
        }
        else{ float step=unlocked && W<330?27:32; HeaderButton(g,Back,112,step);HeaderButton(g,Reload,112+step,step); }
        if(home)return;
        float tw=(W-20)/3f;
        Fill(g,C(0x1b1c22),8,44,W-16,42,13);
        for(int i=0;i<3;i++){
            float x=10+tw*i; targets[i]=new RectangleF(x,44,tw,43);
            if(current==i || hover==i)Fill(g,current==i?C(0x35373f):C(0x262830),x+1,47,tw-2,36,10);
            if(current==i)Frame(g,C(0x4b4d57),x+1,47,tw-2,36,10);
            float left=x+tw*.5f-(i==0?30:34);
            Platform(g,i,left,55,20);
            TextAt(g,feeds[i].Name,13f,current==i?Ink:C(0xc8cad4),left+23,46,62,37,true);
        }
    }
    static void Star(Graphics g,float x,float y,float r,Color color){
        using(var p=new GraphicsPath())using(var b=new SolidBrush(color)){
            p.AddBezier(x,y-r,x+.12f*r,y-.16f*r,x+.16f*r,y-.12f*r,x+r,y);
            p.AddBezier(x+r,y,x+.16f*r,y+.12f*r,x+.12f*r,y+.16f*r,x,y+r);
            p.AddBezier(x,y+r,x-.12f*r,y+.16f*r,x-.16f*r,y+.12f*r,x-r,y);
            p.AddBezier(x-r,y,x-.16f*r,y-.12f*r,x-.12f*r,y-.16f*r,x,y-r);
            g.FillPath(b,p);
        }
    }
    static void Poster(Graphics g,float x,float y,float degrees,int which,Color a,Color b){
        var state=g.Save();
        g.TranslateTransform(x,y);g.RotateTransform(degrees);
        for(int i=4;i>0;i--)Fill(g,Color.FromArgb(22,0,0,0),-40-i,3-64+i,80+2*i,129,15);
        using(var path=Box(-40,-64,80,128,14))
        using(var brush=new LinearGradientBrush(new PointF(-28,-65),new PointF(24,64),a,b)){
            g.FillPath(brush,path);
            var clip=g.Save();g.SetClip(path,CombineMode.Intersect);
            for(int i=0;i<19;i++){
                using(var p=new Pen(Color.FromArgb(95,255,255,255),.8f))
                    g.DrawBezier(p,-66,40+i*3,-6,62-i*3,-32,-53+i*4,63,-29+i*4);
            }
            using(var p=new Pen(Color.FromArgb(65,255,255,255),23))g.DrawArc(p,-72,-102,125,133,18,174);
            g.Restore(clip);
        }
        Frame(g,Color.FromArgb(130,255,255,255),-40,-64,80,128,14,1.05f);
        const float cx=0; // Each platform mark is centered in the rotated local coordinate system.
        if(which==2)Fill(g,Color.White,cx-22,-22,44,44,13);
        Platform(g,which,cx-20,-20,40);
        Fill(g,Color.FromArgb(180,255,255,255),-13,54,26,2,1);
        g.Restore(state);
    }
    void Art(Graphics g,float center,float size){
        var state=g.Save();
        g.TranslateTransform(W*.5f,center);g.ScaleTransform(size,size);
        using(var p=new GraphicsPath()){
            p.AddEllipse(-182,-127,364,254);
            using(var glow=new PathGradientBrush(p){CenterColor=C(0x293345),SurroundColors=new[]{Black}})g.FillPath(glow,p);
        }
        Poster(g,-69,9,-17,2,C(0xff806e),C(0xe21d47));
        Poster(g,69,9,17,0,C(0xceafff),C(0x7853f6));
        Poster(g,0,-5,0,1,C(0x99f9cc),C(0x14ac98));
        Star(g,-123,-49,7,C(0xffad86));Star(g,124,39,9,C(0xc7abff));Star(g,85,-69,5,Mint);
        Star(g,-124,37,3,Ink);Star(g,128,-25,3,Ink);
        g.Restore(state);
    }
    void Landing(Graphics g){
        float width=Math.Min(W-42,404),x=(W-width)/2;
        float rh=compact?62:75, gap=compact?8:11;
        float listH=rh*3+gap*2;
        float bottom=compact?81:111;
        float y=Math.Min(H-bottom-listH,H*.5f+6);
        float title=y-(compact?66:80);
        if(title>129)Art(g,(title+50)/2,Math.Min(W/275,Math.Min(1.32f,(title-62)/173)));
        TextAt(g,Words.Get("Choose"),compact?23:27,Ink,0,title,W,38,true,true);
        TextAt(g,Words.Get("ChooseHint"),14,Dim,0,title+38,W,22,false,true);
        for(int i=0;i<3;i++){
            float top=y+i*(rh+gap),cy=top+rh/2;
            targets[i]=new RectangleF(x,top,width,rh);
            bool over=hover==i;
            Fill(g,down==i?C(0x303338):over?C(0x25272e):C(0x1b1c22),x,top,width,rh,17);
            Frame(g,over?C(0x565966):C(0x303139),x,top,width,rh,17);
            Platform(g,i,x+17,cy-19,38);
            TextAt(g,feeds[i].Name,16.5f,Ink,x+69,cy-23,width-138,25,true);
            TextAt(g,i==1?Words.Get("ForYou"):feeds[i].Origin,13,Dim,x+69,cy+1,width-132,21);
            float ax=x+width-30;
            Stroke(g,over?Mint:Dim,1.65f,ax-2,cy-5,ax+3,cy,ax-2,cy+5);
        }
        float tipTop=y+listH+Math.Min(26,(H-y-listH-57)*.48f);
        float bw=Program.UseChrome?128:144;
        if(Program.Both)targets[Browser]=new RectangleF(W*.5f-bw/2,tipTop,bw,31);
        Fill(g,hover==Browser?C(0x30333a):C(0x1e2026),W*.5f-bw/2,tipTop,bw,31,15.5f);
        TextAt(g,Program.UseChrome?"Google Chrome":"Microsoft Edge",13,Ink,W*.5f-bw/2,tipTop,bw-(Program.Both?14:0),30,true,true);
        if(Program.Both){
            float q=W*.5f+bw/2-19;
            Stroke(g,Mint,1.3f,q-3,tipTop+13,q,tipTop+10,q+3,tipTop+13);
            Stroke(g,Mint,1.3f,q-3,tipTop+18,q,tipTop+21,q+3,tipTop+18);
        }
        targets[Connection]=new RectangleF(W/2-109,tipTop+33,218,25);
        TextAt(g,Program.ViaHapp?Words.Get("Happ"):Words.Get("System"),13,hover==Connection?Ink:Mint,0,tipTop+34,W,23,false,true);
    }
    protected override void OnPaint(PaintEventArgs e){
        if(!ready)return;
        Graphics g=e.Graphics;
        g.Clear(Black);g.SmoothingMode=SmoothingMode.AntiAlias;g.PixelOffsetMode=PixelOffsetMode.HighQuality;
        g.TextRenderingHint=TextRenderingHint.AntiAlias;g.ScaleTransform(scale,scale);
        targets.Clear();
        if(current<0)Landing(g);
        else foreach(var f in feeds){
            if((!triple && f!=Active) || f.Alive)continue;
            float left=f.View.Left/scale,width=f.View.Width/scale;
            var saved=g.Save();
            g.TranslateTransform(left,0);
            g.SetClip(new RectangleF(0,93,width,H-93));
            float mid=(H+93)*.5f;
            Platform(g,f.Index,width*.5f-25,mid-84,50);
            TextAt(g,f.ProxyError?Words.Get("Offline"):f.Waiting?Words.Get("Connecting"):f.Failed?Words.Get("Failed"):Words.Get("Opening")+f.Name+"…",18,Ink,0,mid-21,width,31,true,true);
            if(f.ProxyError)TextAt(g,Words.Get("Check"),13,Dim,0,mid+5,width,22,false,true);
            if(f.Failed){
                float x=(width-186)*.5f;targets[RetryPane+f.Index]=new RectangleF(left+x,mid+28,186,45);
                Fill(g,Mint,x,mid+28,186,45,13);
                TextAt(g,Words.Get("Retry"),15,Black,x,mid+28,186,45,true,true);
            }
            g.Restore(saved);
        }
        Header(g);
        Frame(g,C(0x3a3b43),.5f,.5f,W-1,H-1,8);
        base.OnPaint(e);
    }
}
