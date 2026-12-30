using System.Drawing.Drawing2D;
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
class Glass : Form {
 Player owner;
 Timer timer=new Timer{Interval=45};
 int hover=-1,delay=0;
 double fade; public bool menuOpen;
 ToolTip tip=new ToolTip{InitialDelay=380,ReshowDelay=100};
 Bitmap surface;
 [DllImport("user32")]static extern IntPtr WindowFromPoint(Point p);
 [DllImport("user32")]static extern IntPtr GetAncestor(IntPtr h,int flags);
 protected override bool ShowWithoutActivation{get{return true;}}
 protected override CreateParams CreateParams{get{var c=base.CreateParams;c.ExStyle|=0x80|0x08000000;return c;}}
 public Glass(Player p){
 owner=p;FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=false;StartPosition=FormStartPosition.Manual;
 AutoScaleMode=AutoScaleMode.None;DoubleBuffered=true;ResizeRedraw=true;
 timer.Tick+=(s,e)=>Tick();
 p.VisibleChanged+=(s,e)=>{timer.Enabled=p.Visible;if(!p.Visible)ResetBar();};
 p.LocationChanged+=(s,e)=>{if(Visible)AlignBar();};
 p.SizeChanged+=(s,e)=>{if(Visible)AlignBar();};
 p.Disposed+=(s,e)=>Dispose();
 }
 protected override void Dispose(bool disposing){if(disposing){timer.Dispose();tip.Dispose();if(surface!=null){surface.Dispose();surface=null;}}base.Dispose(disposing);}
 void ResetBar(){Hide();delay=0;fade=0;hover=-1;}
 void AlignBar(){
 if(owner.WindowState==FormWindowState.Minimized){ResetBar();return;}
 var b=new Rectangle(owner.Left+6,owner.Top+5,owner.Width-12,28);
 if(Bounds!=b)Bounds=b;
 }
 public void SuspendBar(){menuOpen=false;ResetBar();} public void Tick(){if(Desk.keys!=null&&Desk.keys.active){if(Visible)ResetBar();return;}
 if(!owner.Visible||owner.WindowState==FormWindowState.Minimized){ResetBar();return;}
 Point pt=Cursor.Position,q=owner.PointToClient(pt);
 bool over=q.X>=0&&q.X<owner.Width&&q.Y>=0&&q.Y<(Visible?39:12);
 if(over){var root=GetAncestor(WindowFromPoint(pt),2);over=root==owner.Handle||(Visible&&root==Handle);}
 Animate(over||menuOpen);
 }
 public void Animate(bool over){
 if(over)delay=4;
 else if(delay>0){delay--;return;}
 if(!over&&!Visible)return;
 fade=Math.Max(0,Math.Min(1,fade+(over?.42:-.34)));
 if(fade==0){ResetBar();return;}
 double op=fade*(100-owner.glassTransparency)/100;
 if(Math.Abs(Opacity-op)>.001)Opacity=op;
 if(!Visible){AlignBar();TopMost=owner.TopMost;Show(owner);}
 }
 protected override void OnResize(EventArgs e){
 base.OnResize(e);if(Width<100||Height!=28)return;
 using(var path=new GraphicsPath()){
 path.AddArc(0,0,28,28,90,180);path.AddArc(Width-28,0,28,28,270,180);path.CloseFigure();
 Region=new Region(path);}
 if(surface!=null){surface.Dispose();surface=null;}
 }
 // Specular map adapted from archisvaze/liquid-glass, MIT (see LiquidGlass-LICENSE.txt).
 public static Bitmap Lens(int w,int h,Color tint){
 var b=new Bitmap(w,h);double r=h*.5;
 for(int y=0;y<h;y++)for(int x=0;x<w;x++){
 double dx=x+.5-Math.Min(w-r,Math.Max(r,x+.5)),dy=y+.5-r;
 double dist=Math.Sqrt(dx*dx+dy*dy),depth=r-dist;
 if(depth<-.5)continue;
 double dot=Math.Abs((dx*.50-dy*.866)/Math.Max(.01,dist));
 double edge=Math.Sqrt(Math.Max(0,1-(1-depth)*(1-depth)));
 double shine=dot*edge;
 double u=(x+Math.Cos(dy/r*1.57)*6)/w;
 double glint=.5+.5*Math.Cos(u*11+dy*.11);
 double spec=(shine*shine*(.4+.6*glint)*190+Math.Exp(-Math.Abs(depth)*.6)*39);
 double f=.09+.19*glint+.08*Math.Cos(dy/r*3.14)+.08*Math.Exp(-Math.Abs(depth));
 int light=(int)(spec+13+Math.Max(0,-dy)*1.25);
 b.SetPixel(x,y,Color.FromArgb(Math.Min(255,light+(int)(f*tint.R)),Math.Min(255,light+3+(int)(f*tint.G)),Math.Min(255,light+16+(int)(f*tint.B))));
 }return b;
 }
 protected override void OnPaint(PaintEventArgs e){
 var g=e.Graphics;
 if(surface==null)surface=Lens(Width,28,owner.accent);
 g.DrawImageUnscaled(surface,0,0);
 if(hover>=0){using(var br=new SolidBrush(hover==5?Color.FromArgb(190,210,55,80):Color.FromArgb(55,255,255,255))){g.SmoothingMode=SmoothingMode.AntiAlias;g.FillEllipse(br,Width-157+26*hover,3,22,22);}}
 owner.DrawIcons(g,Width);
 }
 public int Hit(Point pt){return pt.X>=Width-159&&pt.X<Width-3?(pt.X-Width+159)/26:-1;}
 protected override void OnMouseMove(MouseEventArgs e){base.OnMouseMove(e);int k=Hit(e.Location);if(k!=hover){hover=k;tip.SetToolTip(this,k<0?"Перетащить окно":new[]{"Изменить ссылку",owner.TopMost?"Открепить":"Поверх всех окон","Сетка 2 × 2","Меню и прозрачность","Свернуть","Закрыть окно"}[k]);Invalidate();}}
 protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);hover=-1;Invalidate();}
 protected override void OnMouseDown(MouseEventArgs e){base.OnMouseDown(e);owner.ActionAt(e.Button==MouseButtons.Right?3:Hit(e.Location));if(!IsDisposed)Invalidate();}
}


