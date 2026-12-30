using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Reflection;
using System.Drawing;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Runtime.InteropServices;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
[assembly:AssemblyTitle("DopaGrid")]
[assembly:AssemblyVersion("1.0.0.0")]
class Boot {
 [DllImport("user32")] static extern bool SetProcessDPIAware();
 [DllImport("shell32")] static extern int SetCurrentProcessExplicitAppUserModelID(string s);

 public static string dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"DopaGrid");
 static string bin=Path.Combine(dir,"1.0.3537.50");
 static void Extract(string key,string name){
 using(var s=Assembly.GetExecutingAssembly().GetManifestResourceStream(key)){
 var p=Path.Combine(bin,name);
 if(!File.Exists(p)||!File.ReadAllBytes(p).SequenceEqual(Read(s)))File.WriteAllBytes(p,Read(s));
 }}
 static byte[] Read(Stream s){s.Position=0;using(var m=new MemoryStream()){s.CopyTo(m);return m.ToArray();}}
 [STAThread] static void Main(){
 try{
 SetProcessDPIAware();SetCurrentProcessExplicitAppUserModelID("DopaGrid.Desktop");
 bool first;using(var mutex=new System.Threading.Mutex(true,"DopaGridDesktop",out first)){
 if(!first){MessageBox.Show("Сначала закройте запущенную версию DopaGrid через меню в трее, затем откройте DopaGrid Chaos.");return;}
 Directory.CreateDirectory(bin);
 Extract("GlassLicense","LiquidGlass-LICENSE.txt");Extract("Core","Microsoft.Web.WebView2.Core.dll");Extract("Forms","Microsoft.Web.WebView2.WinForms.dll");Extract("Loader","WebView2Loader.dll");Extract("License","LICENSE.txt");
 AppDomain.CurrentDomain.AssemblyResolve+=(o,e)=>{string n=new AssemblyName(e.Name).Name;return n=="Microsoft.Web.WebView2.Core"||n=="Microsoft.Web.WebView2.WinForms"?Assembly.LoadFrom(Path.Combine(bin,n+".dll")):null;};
 Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
 Desk.Run(bin);
 }}catch(Exception ex){MessageBox.Show(ex.Message,"DopaGrid");}
 }
}
class Desk {
 public static Player[] all;
 public static NotifyIcon tray;
 public static Icon logo=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
 public static bool exiting; public static GameKeys keys;
 public static string config=Path.Combine(Boot.dir,"windows.txt");
 public static void Save(){
 if(all==null||Party.running)return;
 try{File.WriteAllLines(config,all.Select(p=>String.Join(" ",p.place.X,p.place.Y,p.place.Width,p.place.Height,p.TopMost?1:0,p.id,p.transparency,p.glassTransparency)).ToArray());}catch(IOException){}
 }
 public static void Quit(){Party.Stop();exiting=true;Save();tray.Dispose();Application.Exit();}
 public static void ShowAll(){Party.Stop();foreach(var p in all)p.BringBack();}
 public static void Grid(Screen screen,bool show){
 Party.Stop();var r=screen.WorkingArea;int w=(r.Width-18)/2,h=(r.Height-18)/2;
 foreach(var p in all){int i=p.index;p.WindowState=FormWindowState.Normal;p.Bounds=new Rectangle(r.Left+6+i%2*(w+6),r.Top+6+i/2*(h+6),w,h);if(show)p.BringBack();}
 }
 public static void Common(ContextMenuStrip m,Player p){
 Party.Menu(m);keys.AddMenu(m);m.Items.Add("Показать все окна",null,(s,e)=>ShowAll());
 m.Items.Add("Сетка 2 × 2",null,(s,e)=>Grid(p==null?Screen.FromPoint(Cursor.Position):Screen.FromControl(p),true));
 m.Items.Add("Закрепить все поверх окон",null,(s,e)=>{foreach(var a in all){a.TopMost=true;a.glass.Invalidate();}});
 m.Items.Add("Открепить все",null,(s,e)=>{foreach(var a in all){a.TopMost=false;a.glass.Invalidate();}});
 m.Items.Add(new ToolStripSeparator());
 m.Items.Add("Выйти из DopaGrid",null,(s,e)=>Quit());
 }
 public static void Run(string bin){
 CoreWebView2Environment.SetLoaderDllFolderPath(bin);
 all=Enumerable.Range(0,4).Select(i=>new Player(i)).ToArray();
 Grid(Screen.PrimaryScreen,false);
 if(File.Exists(config))try{
 var lines=File.ReadAllLines(config);
 foreach(var p in all){var a=lines[p.index].Split(' ');var b=new Rectangle(int.Parse(a[0]),int.Parse(a[1]),int.Parse(a[2]),int.Parse(a[3]));
 if(Screen.AllScreens.Any(sc=>sc.WorkingArea.Contains(new Point(b.X+100,b.Y+15)))&&b.Width<=16000&&b.Height<=10000)p.Bounds=b;
 p.TopMost=a[4]=="1";p.id=Player.Parse(a[5]);int v;if(a.Length>=8){if(int.TryParse(a[6],out v))p.SetTransparency(false,v);if(int.TryParse(a[7],out v))p.SetTransparency(true,v);}}
 }catch(Exception){}
 tray=new NotifyIcon{Icon=logo,Text="DopaGrid",Visible=true,ContextMenuStrip=new ContextMenuStrip()};
 keys=new GameKeys();keys.UpdateTray();Common(tray.ContextMenuStrip,null);tray.MouseClick+=(s,e)=>{if(e.Button==MouseButtons.Left){if(Party.running)Party.Stop();else if(keys.active)keys.Toggle();else ShowAll();}};
 foreach(var p in all){p.Show();if(p.id!="")p.Play(false,false);}

 if(keys.shortcut!="Ctrl + Shift + F8")tray.ShowBalloonTip(5000,"DopaGrid",keys.shortcut==""?"Сочетания заняты. Переключайте клики через меню в трее.":"Клики насквозь переключаются через "+keys.shortcut,ToolTipIcon.Info);try{Application.Run();}finally{keys.Dispose();}
 }
}
class Player:Form{
 public int index;
 public Rectangle place{get;set;}
 public string id="",error="";
 public WebView2 web;

 public TextBox box=new TextBox();
 Panel input=new Panel();
 Button go=new Button();
 public Color accent,sky; public Glass glass; public int transparency,glassTransparency=14;
 bool editing=true;
 int version;
 ToolTip tip=new ToolTip();
 const int bar=1;
 [DllImport("user32")]static extern bool ReleaseCapture();
 [DllImport("user32")]static extern IntPtr SendMessage(IntPtr h,int m,int w,int l);
 static Color C(string hex){return ColorTranslator.FromHtml("#"+hex);}
 public Player(int i){
 index=i;Text="DopaGrid  /  0"+(i+1);Icon=Desk.logo;TopMost=true;
 accent=C(new[]{"BA9AFF","56E3CE","FFA06C","FF82B7"}[i]);sky=C(new[]{"51378F","11605F","883B31","812957"}[i]);
 FormBorderStyle=FormBorderStyle.None;StartPosition=FormStartPosition.Manual;AutoScaleMode=AutoScaleMode.None;
 BackColor=C("12121B");DoubleBuffered=true;ResizeRedraw=true;MinimumSize=new Size(360,270);
 glass=new Glass(this);input.BackColor=C("242432");box.BackColor=input.BackColor;box.ForeColor=Color.White;box.BorderStyle=BorderStyle.None;box.Font=new Font("Segoe UI",11);
 input.Controls.Add(box);Controls.Add(input);
 go.FlatStyle=FlatStyle.Flat;go.FlatAppearance.BorderSize=0;go.BackColor=accent;go.ForeColor=BackColor;go.Text="▶";go.Font=new Font("Segoe UI Symbol",13);go.Cursor=Cursors.Hand;go.Click+=(s,e)=>Submit();Controls.Add(go);
 tip.SetToolTip(go,"Открыть видео  ·  Enter");
 box.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;Submit();}else if(e.KeyCode==Keys.Escape&&id!=""){e.SuppressKeyPress=true;Edit(false);}};
 box.TextChanged+=(s,e)=>{if(error!=""){error="";Invalidate();}};
 Shown+=(s,e)=>{place=Bounds;SendMessageText(box.Handle,0x1501,1,"Вставь ссылку YouTube");};
 HandleCreated+=(s,e)=>{if(Desk.keys!=null&&Desk.keys.active)Desk.keys.Apply(this);};LocationChanged+=(s,e)=>Remember();
 FormClosing+=(s,e)=>{if(!Desk.exiting&&e.CloseReason==CloseReason.UserClosing){e.Cancel=true;Party.Stop();Hide();if(web!=null)web.Dispose();web=null;version++;if(!Desk.all.Any(a=>a.Visible))BeginInvoke(new Action(Desk.Quit));else Desk.Save();}};
 }
 [DllImport("user32",CharSet=CharSet.Unicode,EntryPoint="SendMessageW")]static extern IntPtr SendMessageText(IntPtr h,int m,int w,string l);
 void Remember(){if(!Party.running&&WindowState==FormWindowState.Normal&&Width>=360)place=Bounds;}
 public void BringBack(){bool hidden=!Visible;Show();WindowState=FormWindowState.Normal;Activate();if(hidden&&id!="")Play(false);}
 public static string Parse(string raw){
 string v=raw.Trim();string pat=@"\A[A-Za-z0-9_-]{11}\z";
 if(Regex.IsMatch(v,pat))return v;
 Uri u;if(!Uri.TryCreate(v.Contains("://")?v:"https://"+v,UriKind.Absolute,out u))return "";
 string host=u.Host.ToLowerInvariant();var a=u.AbsolutePath.Trim('/').Split('/');
 if(host=="youtu.be"||host=="www.youtu.be")v=a[0];
 else if(host=="youtube.com"||host.EndsWith(".youtube.com")||host=="www.youtube-nocookie.com"){
 v=a[0]=="watch"?HttpUtility.ParseQueryString(u.Query)["v"]:a.Length>1&&new[]{"shorts","live","embed","v"}.Contains(a[0])?a[1]:"";
 }else return "";
 return v!=null&&Regex.IsMatch(v,pat)?v:"";
 }
 public void Submit(){string next=Parse(box.Text);if(next==""){error="Проверь ссылку на видео YouTube";Invalidate();box.Focus();return;}id=next;Desk.Save();Play(false);}
 void Edit(bool on){
 editing=on;error="";input.Visible=go.Visible=on&&!Party.running;
 if(web!=null)web.Visible=!on;
 if(on){box.Text=id==""?"":"https://youtu.be/"+id;box.Focus();box.SelectAll();}
 Invalidate();
 }
 public async void Play(bool site,bool start=true){
 int n=++version;
 try{
 if(web==null){
 web=new WebView2{CreationProperties=new CoreWebView2CreationProperties{UserDataFolder=Path.Combine(Boot.dir,"Browser")},DefaultBackgroundColor=Color.Black};
 Controls.Add(web);Arrange();
 }
 Edit(false);
 await web.EnsureCoreWebView2Async(null);
 if(n!=version||IsDisposed)return;
 var core=web.CoreWebView2;core.Settings.AreDevToolsEnabled=false;
 core.NewWindowRequested-=Popup;core.NewWindowRequested+=Popup;
 core.NavigationCompleted-=Done;core.NavigationCompleted+=Done;

 if(site)core.Navigate("https://www.youtube.com/watch?v="+id);
 else {
 string folder=Path.Combine(Boot.dir,"pages"+index);
 Directory.CreateDirectory(folder);
 File.WriteAllText(Path.Combine(folder,"player.html"),"<!doctype html><style>body{background:black;margin:0}iframe{border:none;width:100%;height:100%;position:absolute}</style><iframe allow='autoplay; encrypted-media; picture-in-picture; fullscreen' allowfullscreen src='https://www.youtube.com/embed/"+id+"?playsinline=1&amp;rel=0"+(start?"&amp;autoplay=1&amp;mute=1":"")+"'></iframe>");
 core.SetVirtualHostNameToFolderMapping("dopagrid.desktop",folder,CoreWebView2HostResourceAccessKind.Deny);
 core.Navigate("https://dopagrid.desktop/player.html?v="+id);
 }
 }catch(Exception){if(n==version){Edit(true);error="Не удалось открыть WebView2";Invalidate();}}
 }
 void Done(object s,CoreWebView2NavigationCompletedEventArgs e){if(!e.IsSuccess&&e.WebErrorStatus!=CoreWebView2WebErrorStatus.OperationCanceled){Edit(true);error="Нет соединения с YouTube";Invalidate();}}
 void Popup(object s,CoreWebView2NewWindowRequestedEventArgs e){e.Handled=true;Uri u;if(e.IsUserInitiated&&Uri.TryCreate(e.Uri,UriKind.Absolute,out u)&&u.Scheme=="https")System.Diagnostics.Process.Start(u.AbsoluteUri);}
 public void PartyMode(bool on){input.Visible=go.Visible=editing&&!on;if(!on)Arrange();} void Arrange(){
 int w=Math.Min(480,Width-48),x=(Width-w)/2,y=Height*2/3-6;
 input.SetBounds(x,y,w-50,44);box.SetBounds(18,11,input.Width-28,24);go.SetBounds(x+w-46,y,46,44);using(var curve=new System.Drawing.Drawing2D.GraphicsPath()){curve.AddArc(0,0,44,44,90,180);curve.AddLine(22,0,input.Width,0);curve.AddLine(input.Width,0,input.Width,44);curve.CloseFigure();input.Region=new Region(curve);curve.Reset();curve.AddEllipse(1,0,44,44);go.Region=new Region(curve);}
 if(web!=null)web.SetBounds(4,4,Width-8,Height-8);
 }
 protected override void OnResize(EventArgs e){base.OnResize(e);if(Width>=360&&Height>=270){Arrange();Remember();}}
 public void SetTransparency(bool panel,int v){
 v=Math.Max(0,Math.Min(80,v));
 if(panel)glassTransparency=v;
 else {transparency=v;Opacity=1-v/100.0;if(Desk.keys!=null&&Desk.keys.active)Desk.keys.Apply(this);}
 }
 void Slider(ContextMenuStrip m,bool panel){
 string name=panel?"Прозрачность панели":"Прозрачность окна";
 int v=panel?glassTransparency:transparency;
 var title=m.Items.Add(name+"   "+v+" %");
 title.Enabled=false;
 var t=new TrackBar{Minimum=0,Maximum=80,TickStyle=TickStyle.None,Value=v,AutoSize=false,Width=245,Height=30,BackColor=SystemColors.Control};
 t.ValueChanged+=(s,e)=>{SetTransparency(panel,t.Value);title.Text=name+"   "+t.Value+" %";Desk.Save();};
 m.Items.Add(new ToolStripControlHost(t){AutoSize=false,Size=new Size(245,30)});
 }
 void PlayerMenu(){
 var m=new ContextMenuStrip();
 Slider(m,false);Slider(m,true);m.Items.Add(new ToolStripSeparator());m.Items.Add("Изменить ссылку",null,(s,e)=>Edit(true));
 if(id!=""){
 m.Items.Add("Открыть страницу YouTube здесь",null,(s,e)=>Play(true));
 m.Items.Add("Вернуться к плееру",null,(s,e)=>Play(false));
 m.Items.Add("Очистить окно",null,(s,e)=>{version++;if(web!=null)web.Dispose();web=null;id="";Edit(true);Desk.Save();});
 }
 m.Items.Add(new ToolStripSeparator());Desk.Common(m,this);Activate();glass.menuOpen=true;m.Closed+=(s,e)=>{glass.menuOpen=false;if(!IsDisposed&&IsHandleCreated)BeginInvoke(new Action(m.Dispose));};m.Show(this,new Point(Math.Max(0,Width-m.GetPreferredSize(Size.Empty).Width-5),33));
 }
 protected override void OnMouseDown(MouseEventArgs e){
 base.OnMouseDown(e);if(e.Button==MouseButtons.Right){PlayerMenu();return;}
 if(e.Button!=MouseButtons.Left)return;
 ActionAt(-1);} public void ActionAt(int k){switch(k){
 case 0:Edit(!editing||id=="");break;
 case 1:TopMost=!TopMost;glass.TopMost=TopMost;Invalidate();break;
 case 2:Desk.Grid(Screen.FromControl(this),true);break;
 case 3:PlayerMenu();break;
 case 4:WindowState=FormWindowState.Minimized;break;
 case 5:Close();break;
 default:ReleaseCapture();SendMessage(Handle,0xA1,2,0);break;
 }}
 protected override void WndProc(ref Message m){
 if(m.Msg==0x84&&WindowState==FormWindowState.Normal){
 var p=PointToClient(Cursor.Position);int x=p.X<4?1:p.X>=Width-4?2:0,y=p.Y<4?1:p.Y>=Height-4?2:0;
 if(x+y>0){m.Result=(IntPtr)(y==1?12+x:y==2?15+x:9+x);return;}}
 base.WndProc(ref m);}
 void LabelAt(Graphics g,string t,float size,Color c,int x,int y,int w,int h,bool bold){
 using(var f=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))
 TextRenderer.DrawText(g,t,f,new Rectangle(x,y,w,h),c,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPadding|TextFormatFlags.SingleLine);
 }
 public void DrawIcons(Graphics g,int w){using(var a=new SolidBrush(accent)){  g.FillRectangle(a,10,9,2,8);g.FillRectangle(a,14,6,2,14);g.FillRectangle(a,18,10,2,6);
 LabelAt(g,"DopaGrid",12,Color.White,24,1,55,26,true);LabelAt(g,"0"+(index+1),12,accent,80,1,20,26,true);
 for(int i=0;i<6;i++){
 int x=w-146+i*26;

 var state=g.Save();g.TranslateTransform(x,13);g.ScaleTransform(0.75f,0.75f);g.TranslateTransform(-x,-20);using(var p=new Pen(i==1&&TopMost?accent:C("DEDDEB"),1.6f)){
 g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 if(i==0){g.DrawLine(p,x-7,20,x+7,20);g.DrawLine(p,x,13,x,27);}
 if(i==1){Point[] pts={new Point(x-5,13),new Point(x+5,13),new Point(x+4,19),new Point(x+7,22),new Point(x-7,22),new Point(x-4,19)};if(TopMost)g.FillPolygon(a,pts);else g.DrawPolygon(p,pts);g.DrawLine(p,x,22,x,29);}
 if(i==2)for(int j=0;j<4;j++)g.DrawRectangle(p,x-7+9*(j%2),13+9*(j/2),5,5);
 if(i==3)for(int j=-1;j<2;j++)g.FillEllipse(Brushes.White,x+j*6-1,19,3,3);
 if(i==4)g.DrawLine(p,x-6,23,x+6,23);
 if(i==5){g.DrawLine(p,x-5,15,x+5,25);g.DrawLine(p,x-5,25,x+5,15);}
 }g.Restore(state);} g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.None;
 }} protected override void OnPaint(PaintEventArgs e){
 var g=e.Graphics;int w=Width,h=Height;
 using(var a=new SolidBrush(accent)){
 if(Party.running){Party.Paint(g,w,h,index,editing);return;}if(editing&&h>=260&&w>=360){
 int horizon=h*2/3-64,mid=w/2,r=Math.Min(52,(horizon-bar)/3);
 using(var grad=new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(0,bar,w,horizon-bar+2),BackColor,sky,90f))g.FillRectangle(grad,0,bar,w,horizon-bar);
 var rng=new Random(index+13);
 for(int j=0;j<w/10;j++){int x=rng.Next(w),y=rng.Next(bar+2,horizon);g.FillRectangle(a,x,y,2,2);if(j%13==0){g.FillRectangle(a,x-2,y,6,2);g.FillRectangle(a,x,y-2,2,6);}}
 for(int dy=-r;dy<r;dy+=3){int dx=(int)Math.Sqrt(r*r-dy*dy);g.FillRectangle(a,mid-dx,horizon-r+dy,dx*2,dy>0?2:3);}
 for(int layer=0;layer<2;layer++)
 using(var b=new SolidBrush(layer==0?Color.FromArgb(155,BackColor):BackColor)){
 double v=0;
 for(int x=0;x<w;x+=5){v=Math.Max(-10,Math.Min(10,v+rng.Next(-4,5)));int ht=(int)(r*(0.6+0.38*Math.Cos(x*0.021+index+layer))*Math.Min(1,Math.Abs(x-mid)/(r*2.0)))+(int)v+12;g.FillRectangle(b,x,horizon-ht,5,ht+1);}
 }
 using(var rim=Glass.Lens(go.Right-input.Left+10,54,accent))g.DrawImageUnscaled(rim,input.Left-5,input.Top-5);LabelAt(g,"Плеер 0"+(index+1),22,Color.White,0,horizon+6,w,42,true);
 LabelAt(g,error==""?(id==""?"Вставь ссылку и нажми Enter":"Enter  —  открыть      Esc  —  назад"):error,14,error==""?C("B6B4C9"):C("FF918B"),0,input.Bottom+5,w,26,false);
 }}
 using(var outline=new Pen(TopMost?accent:C("51515D")))g.DrawRectangle(outline,0,0,w-1,h-1);
 }
}










