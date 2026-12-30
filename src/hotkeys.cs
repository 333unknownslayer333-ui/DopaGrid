using System;
using System.Windows.Forms;
using System.Runtime.InteropServices;
class GameKeys:NativeWindow,IDisposable {
 [DllImport("user32")]static extern bool RegisterHotKey(IntPtr h,int id,uint mods,uint key);
 [DllImport("user32")]static extern bool UnregisterHotKey(IntPtr h,int id);
 [DllImport("user32",EntryPoint="GetWindowLongW")]static extern int GetStyle(IntPtr h,int i);
 [DllImport("user32",EntryPoint="SetWindowLongW")]static extern int SetStyle(IntPtr h,int i,int value);
 [DllImport("user32")]static extern bool SetLayeredWindowAttributes(IntPtr h,uint color,byte alpha,uint flags);
 const int layered=0x80000,through=0x20,noActivate=0x8000000;
 public bool active;
 public string shortcut="";
 public GameKeys(){
 CreateHandle(new CreateParams{Parent=new IntPtr(-3)});
 foreach(Keys k in new[]{Keys.F7,Keys.F6,Keys.F5})if(RegisterHotKey(Handle,2,0x4006,(uint)k)){Party.shortcut="Ctrl + Shift + "+k;break;}foreach(Keys key in new[]{Keys.F8,Keys.F9,Keys.F10}){
 if(RegisterHotKey(Handle,1,0x4006,(uint)key)){shortcut="Ctrl + Shift + "+key;break;}}
 }
 public void Dispose(){if(Party.shortcut!="")UnregisterHotKey(Handle,2);if(shortcut!="")UnregisterHotKey(Handle,1);DestroyHandle();}
 protected override void WndProc(ref Message m){
 if(m.Msg==0x312&&m.WParam.ToInt32()==2){Party.Toggle();return;}if(m.Msg==0x312&&m.WParam.ToInt32()==1){Party.Stop();Toggle();return;}
 base.WndProc(ref m);}
 public void UpdateTray(){
 Desk.tray.Text="DopaGrid · "+(active?"Клики насквозь":"Управление")+"  "+shortcut;
 }
 public void Toggle(){
 active=!active;
 foreach(var p in Desk.all)Apply(p);
 UpdateTray();
 }
 public void Apply(Player p){
 if(p.IsDisposed||!p.IsHandleCreated)return;
 IntPtr h=p.Handle;int style=GetStyle(h,-20);
 if(active){
 p.glass.SuspendBar();
 SetStyle(h,-20,style|through|layered|noActivate);
 SetLayeredWindowAttributes(h,0,(byte)Math.Round(255*p.Opacity),2);
 }else{
 style&=~(through|noActivate);
 if(p.Opacity>=1)style&=~layered;
 SetStyle(h,-20,style);
 p.Invalidate(true);
 }
 }
 public void AddMenu(ContextMenuStrip m){
 var item=new ToolStripMenuItem("Клики насквозь"+(shortcut==""?"":"    "+shortcut));
 item.Checked=active;
 item.Click+=(s,e)=>{Party.Stop();Toggle();};
 m.Opening+=(s,e)=>item.Checked=active;
 m.Items.Add(item);
 m.Items.Add(new ToolStripSeparator());
 }
}

