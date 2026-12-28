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
    static void TextAt(Graphics g,string txt,float size,Color color,float x,float y,float width,float height,bool bold=false,bool center=false){
        using(var f=new Font(bold?"Segoe UI Semibold":"Segoe UI",size,FontStyle.Regular,GraphicsUnit.Pixel))
        using(var b=new SolidBrush(color))
        using(var fmt=new StringFormat{Alignment=center?StringAlignment.Center:StringAlignment.Near,LineAlignment=StringAlignment.Center,FormatFlags=StringFormatFlags.NoWrap,Trimming=StringTrimming.EllipsisCharacter})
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
                using(var p=new Pen(c,4.35f)){
                    g.DrawArc(p,8.35f+dx,17.4f+dy,10.8f,10.8f,-90,270);
                    g.DrawLine(p,19.1f+dx,23.1f+dy,19.1f+dx,5.8f+dy);
                    g.DrawArc(p,19.1f+dx,-1.7f+dy,16.9f,16.9f,90,90);
                }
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
                case Min:Stroke(g,color,1.4f,-5,1,5,1);break;
                case Quit:Stroke(g,color,1.4f,-5,-5,5,5);Stroke(g,color,1.4f,5,-5,-5,5);break;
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
        HeaderButton(g,Quit,W-39,35);HeaderButton(g,Min,W-75,35);HeaderButton(g,Pin,W-111,35);
        if(home){
            HeaderButton(g,Info,W-147,35);
            float lx=W-203;
            targets[Language]=new RectangleF(lx,5,55,34);
            Fill(g,hover==Language?C(0x30333a):C(0x1e2026),lx,9,55,26,10);
            TextAt(g,"EN",11.5f,Program.English?Mint:Dim,lx,9,25,26,true,true);
            TextAt(g,"/",11,Dim,lx+23,9,9,26,false,true);
            TextAt(g,"RU",11.5f,Program.English?Dim:Mint,lx+30,9,25,26,true,true);
        }
        else{ HeaderButton(g,Back,116,33);HeaderButton(g,Reload,150,33); }
        if(home)return;
        float tw=(W-20)/3f;
        Fill(g,C(0x1b1c22),8,44,W-16,42,13);
        for(int i=0;i<3;i++){
            float x=10+tw*i; targets[i]=new RectangleF(x,44,tw,43);
            if(current==i || hover==i)Fill(g,current==i?C(0x35373f):C(0x262830),x+1,47,tw-2,36,10);
            if(current==i)Frame(g,C(0x4b4d57),x+1,47,tw-2,36,10);
            float left=x+tw*.5f-(i==0?30:34);
            Platform(g,i,left,55,20);
            TextAt(g,feeds[i].Name,13.4f,current==i?Ink:C(0xc8cad4),left+24,46,57,37,true);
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
        if(which==2){
            using(var b1=new SolidBrush(Color.FromArgb(238,18,26,34)))g.FillEllipse(b1,-21,-21,42,42);
            Play(g,Color.White,1,0,15);
        }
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
        Poster(g,-59,9,-19,0,C(0xffad7d),C(0xf14c86));
        Poster(g,59,9,19,1,C(0xceafff),C(0x7853f6));
        Poster(g,0,-5,0,2,C(0x99f9cc),C(0x14ac98));
        Star(g,-117,-49,7,C(0xffad86));Star(g,118,39,9,C(0xc7abff));Star(g,85,-69,5,Mint);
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
        if(title>129)Art(g,(title+50)/2,Math.Min(1.32f,(title-62)/173));
        TextAt(g,L("Выберите ленту","Choose a feed"),compact?24:28,Ink,0,title,W,38,true,true);
        TextAt(g,L("Свайп вбок меняет платформу","Swipe sideways to switch platforms"),14,Dim,0,title+38,W,22,false,true);
        for(int i=0;i<3;i++){
            float top=y+i*(rh+gap),cy=top+rh/2;
            targets[i]=new RectangleF(x,top,width,rh);
            bool over=hover==i;
            Fill(g,down==i?C(0x303338):over?C(0x25272e):C(0x1b1c22),x,top,width,rh,17);
            Frame(g,over?C(0x565966):C(0x303139),x,top,width,rh,17);
            Platform(g,i,x+17,cy-19,38);
            TextAt(g,feeds[i].Name,17,Ink,x+69,cy-23,width-138,25,true);
            TextAt(g,i==1?L("Для вас","For You"):feeds[i].Origin,13,Dim,x+69,cy+1,width-132,21);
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
        TextAt(g,Program.ViaHapp?L("Подключение через Happ  ›","Connection: Happ  ›"):L("Системное подключение  ›","Connection: System  ›"),12.5f,hover==Connection?Ink:Mint,0,tipTop+34,W,23,false,true);
    }
    protected override void OnPaint(PaintEventArgs e){
        if(!ready)return;
        Graphics g=e.Graphics;
        g.Clear(Black);g.SmoothingMode=SmoothingMode.AntiAlias;g.PixelOffsetMode=PixelOffsetMode.HighQuality;
        g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;g.ScaleTransform(scale,scale);
        targets.Clear();
        if(current<0)Landing(g);
        else if(!Active.Alive){
            float mid=(H+93)*.5f;
            Platform(g,current,W*.5f-25,mid-84,50);
            TextAt(g,Active.ProxyError?L("Happ не подключён","Happ is offline"):Active.Waiting?L("Подключаем Happ…","Connecting to Happ…"):Active.Failed?L("Не удалось открыть ленту","Could not open feed"):L("Открываем ","Opening ")+Active.Name+"…",18,Ink,0,mid-21,W,31,true,true);
            if(Active.ProxyError)TextAt(g,L("Проверьте сервер и порт 10808 в Happ","Check the Happ server and port 10808"),13,Dim,0,mid+5,W,22,false,true);
            if(Active.Failed){
                float x=(W-186)*.5f;targets[Retry]=new RectangleF(x,mid+28,186,45);
                Fill(g,Mint,x,mid+28,186,45,13);
                TextAt(g,L("Попробовать снова","Try again"),15,Black,x,mid+28,186,45,true,true);
            }
        }
        Header(g);
        Frame(g,C(0x3a3b43),.5f,.5f,W-1,H-1,8);
        base.OnPaint(e);
    }
}
