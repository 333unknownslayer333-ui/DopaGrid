using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Diagnostics;
using System.Linq;
class Party {
 static Timer timer=new Timer{Interval=30};
 static Stopwatch clock=new Stopwatch();
 static Rectangle[] home=new Rectangle[4],area=new Rectangle[4];
 static bool[] live=new bool[4],pin=new bool[4];
 static bool through;
 public static bool running;
 public static string shortcut="";
 static double seed;
 static double time;
 static Random rng=new Random();
 static Party(){timer.Tick+=(s,e)=>Frame(clock.Elapsed.TotalSeconds);}
 public static void Menu(ContextMenuStrip m){
 var button=new ToolStripMenuItem();
 button.BackColor=Color.FromArgb(65,32,115);button.ForeColor=Color.White;
 button.Font=new Font("Segoe UI",10,FontStyle.Bold);
 button.Click+=(s,e)=>Toggle();
 m.Opening+=(s,e)=>{button.Text=(running?"СТОП":"МНЕ СКУЧНО")+"    "+shortcut;};
 m.Items.Insert(0,button);
 }
 public static void Toggle(){
 if(running){Stop();return;}
 if(!Desk.all.Any(p=>p.Visible&&p.WindowState==FormWindowState.Normal))Desk.ShowAll();
 through=Desk.keys.active;
 foreach(var p in Desk.all){
 int i=p.index;live[i]=p.Visible&&p.WindowState==FormWindowState.Normal;
 home[i]=p.Bounds;area[i]=Screen.FromControl(p).WorkingArea;pin[i]=p.TopMost;
 }
 running=true;
 if(!through)Desk.keys.Toggle();
 foreach(var p in Desk.all)if(live[p.index]){p.TopMost=true;p.PartyMode(true);}
 Desk.tray.Text="DopaGrid · СТОП  "+shortcut;
 seed=rng.NextDouble()*6.28;clock.Restart();Frame(0);timer.Start();
 }
 public static void Stop(){
 if(!running)return;
 timer.Stop();clock.Stop();running=false;
 foreach(var p in Desk.all)if(live[p.index]&&!p.IsDisposed){
 p.Bounds=home[p.index];p.TopMost=pin[p.index];p.PartyMode(false);p.Invalidate();}
 if(Desk.keys.active!=through)Desk.keys.Toggle();
 Desk.keys.UpdateTray();
 }
 static double Bounce(double t){return 1-Math.Abs(t%2-1);}
 static double Smooth(double t){t=Math.Max(0,Math.Min(1,t));return t*t*(3-2*t);}
 static int Mix(int a,int b,double t){return (int)Math.Round(a+(b-a)*t);}
 public static void Frame(double t){
 if(t>=24){Stop();return;}
 time=t;
 foreach(var p in Desk.all){
 int i=p.index;if(!live[i])continue;
 var r=area[i];var b=home[i];
 double phase=seed+i*Math.PI/2,angle=phase+t*1.95;
 double x=.5+.49*Math.Cos(angle),y=.5+.49*Math.Sin(angle);
 double f=Smooth((t-4.8)*1.6);
 x+=(Bounce(t*(.67+i*.071)+phase)-x)*f;
 y+=(Bounce(t*(.88-i*.043)+phase*1.6)-y)*f;
 f=Smooth((t-10.6)*1.6);
 x+=(.5+.49*Math.Sin(angle*1.32)-x)*f;
 y+=(.5+.48*Math.Sin(angle*2.64+.5*i)-y)*f;
 f=Smooth((t-16.5)*1.65);
 double spin=angle+(t-16.5)*(t-16.5)*.13;
 double orbit=.35+.14*Math.Cos(3*t);
 x+=(.5+orbit*Math.Cos(spin)-x)*f;
 y+=(.5+orbit*Math.Sin(spin)-y)*f;
 double scale=.31+.05*Math.Sin(phase+Math.Floor(t*1.4)*2.1);
 int w=Math.Min(r.Width,Math.Max(360,(int)(r.Width*scale)));
 int h=Math.Min(r.Height,Math.Max(270,(int)Math.Min(r.Height*.46,w*.60)));
 double k=Smooth(t*1.35)*Smooth((24-t)*1.25);
 p.Bounds=new Rectangle(Mix(b.Left,r.Left+(int)(x*(r.Width-w)),k),Mix(b.Top,r.Top+(int)(y*(r.Height-h)),k),Mix(b.Width,w,k),Mix(b.Height,h,k));
 p.Invalidate();
 }}
 static Color Neon(double a){return Color.FromArgb((int)(158+96*Math.Cos(a)),(int)(158+96*Math.Cos(a+2.094)),(int)(158+96*Math.Cos(a+4.189)));}
 public static void Paint(Graphics g,int w,int h,int i,bool empty){
 double t=time,a=t*2+seed+i*1.57;
 if(w<10||h<10)return;
 using(var grad=new LinearGradientBrush(new Rectangle(0,0,w,h),Neon(a),Neon(a+2.5),45f))
 using(var rim=new Pen(grad,7))g.DrawRectangle(rim,0,0,w-1,h-1);
 if(!empty)return;
 g.SmoothingMode=SmoothingMode.AntiAlias;
 g.TranslateTransform(w/2,h/2);float size=Math.Min(w,h)/300f;g.ScaleTransform(size,size);
 for(int j=0;j<68;j++){
 double u=(j*.618+t*.56)%1,theta=j*2.4+a*.25;
 float d=(float)(50+u*u*370);
 using(var pen=new Pen(Color.FromArgb(185,Neon(a+j)),1+(float)u*3)){
 float x=(float)Math.Cos(theta),y=(float)Math.Sin(theta);
 g.DrawLine(pen,x*d,y*d,x*(d+8+32*(float)u),y*(d+8+32*(float)u));}}
 g.RotateTransform((float)(18*Math.Sin(t*4+i)));
 float z=(float)(1+.1*Math.Sin(5*t+i));g.ScaleTransform(z,z);
 using(var face=new SolidBrush(Neon(a)))g.FillEllipse(face,-90,-90,180,180);
 using(var ink=new Pen(Color.FromArgb(21,12,44),8)){
 ink.StartCap=ink.EndCap=LineCap.Round;
 foreach(int side in new[]{-1,1}){
 int x=side*33;
 if(i==1){g.DrawLine(ink,x-12,-39,x+12,-11);g.DrawLine(ink,x+12,-39,x-12,-11);}
 else if(i==2){g.DrawArc(ink,x-15,-35,30,30,195,150);}
 else {g.FillEllipse(Brushes.White,x-23,-53,46,54);g.FillEllipse(ink.Brush,x-11+(int)(9*Math.Sin(a*2)),-37+(int)(7*Math.Cos(a*2)),22,25);}
 }
 if(i==3)g.FillEllipse(ink.Brush,-21,12,42,38);
 else g.DrawArc(ink,-53,-31,106,88,22,136);
 }
 }
}
