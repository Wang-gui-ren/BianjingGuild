using UnityEngine;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Collections.Generic;
using System.Collections.Concurrent;
public class Room:IDisposable{
 public const int Port=29862;
 TcpListener listener;
 public bool host;int cap;
 public volatile bool closed;
 public List<TcpClient> peers=new List<TcpClient>();
 public class Signal{public int id;public string data;public Signal(int i,string v){id=i;data=v;}}
 public ConcurrentQueue<Signal> messages=new ConcurrentQueue<Signal>();
 void Emit(int i,string s){if(!closed)messages.Enqueue(new Signal(i,s));}
 void Threaded(ThreadStart f){new Thread(()=>{try{f();}catch(Exception ex){Emit(0,"!"+ex.Message);}}){IsBackground=true}.Start();}
 public void Listen(int count){
 host=true;cap=count-1;listener=new TcpListener(IPAddress.Any,Port);listener.Start(cap);
 Threaded(()=>{for(int i=1;i<=cap&&!closed;i++){var c=listener.AcceptTcpClient();Register(c,i);}listener.Stop();});}
 public void Join(string address){
 host=false;if(!IPAddress.TryParse(address,out IPAddress ip)||ip.AddressFamily!=AddressFamily.InterNetwork)throw new Exception("请输入房主的 IPv4 地址");
 Threaded(()=>{var c=new TcpClient();var r=c.BeginConnect(ip,Port,null,null);if(!r.AsyncWaitHandle.WaitOne(6000)){c.Close();throw new Exception("连接超时");}c.EndConnect(r);Register(c,0);});}
 void Register(TcpClient c,int id){
 c.NoDelay=true;c.SendTimeout=1800;
 lock(peers){if(closed){c.Close();return;}peers.Add(c);}
 if(host)Send(c,"I"+id);Emit(id,"+");
 Threaded(()=>{var input=new BinaryReader(c.GetStream());
 while(!closed){
 int n=input.ReadUInt16();if(n<1||n>(host?96:4096)||messages.Count>100)break;
 var bytes=input.ReadBytes(n);if(bytes.Length<n)break;Emit(id,System.Text.Encoding.UTF8.GetString(bytes));}
 Emit(id,"!连接断开");});}
 void Send(TcpClient c,string m){
 try{byte[] b=System.Text.Encoding.UTF8.GetBytes(m);var o=new BinaryWriter(c.GetStream());o.Write((ushort)b.Length);o.Write(b);o.Flush();}catch{Emit(0,"!发送失败");}}
 public void SendAll(string s){lock(peers)foreach(var c in peers)Send(c,s);}
 public void Dispose(){closed=true;listener?.Stop();lock(peers)foreach(var c in peers)c.Close();}
}
public partial class River{
 Room link;int seat,connected;string address="127.0.0.1",message="";string local="";
 void StartNet(bool create){
 try{seat=create?0:-1;mode=2;aiSeat=-1;link=new Room();connected=1;message="";
 if(create){local=string.Join(" / ",Dns.GetHostAddresses(Dns.GetHostName()).Where(q=>q.AddressFamily==AddressFamily.InterNetwork&&!IPAddress.IsLoopback(q)).Select(q=>q.ToString()).Take(3));link.Listen(num);}
 else link.Join(address.Trim());
 }catch(Exception err){link?.Dispose();link=null;message=err.Message;}}
 void Leave(){link?.Dispose();link=null;mode=0;lesson=false;seat=0;message="";showUI=true;summary=confirm=guide=walk=veil=false;FreeCursor();Preview();}
 void OnApplicationQuit(){link?.Dispose();}
 void Broadcast(){if(link!=null&&link.host)link.SendAll("S"+JsonUtility.ToJson(state));}
 void NetworkTick(){
 while(link!=null&&link.messages.TryDequeue(out var m)){
 string s=m.data;
 if(s.StartsWith("!")){if(state.phase==3){link.Dispose();link=null;return;}Leave();Notify("连接已关闭，请重新开房");return;}
 if(link.host){
 if(s=="+"&&mode==2){connected++;if(connected==num)NewGame();}
 else if(s.Length==2&&s[0]=='C'&&m.id>=1&&m.id<num)Say(m.id,s[1]-'0');
 else if(s.StartsWith("M")&&mode==1&&m.id==state.Active){
 string[] a=s.Substring(1).Split(',');int[] v=new int[6];
 if(a.Length!=6)continue;bool ok=true;
 for(int j=0;j<6;j++)if(!int.TryParse(a[j],out v[j]))ok=false;
 if(ok&&v[0]==state.seq)Run(v.Skip(1).ToArray());}
 }else if(s.StartsWith("I")){if(!int.TryParse(s.Substring(1),out seat)||seat<1||seat>3)Leave();}
 else if(s.Length==3&&s[0]=='C')Say(s[1]-'0',s[2]-'0');
 else if(s.StartsWith("S")){
 try{var data=JsonUtility.FromJson<Guild>(s.Substring(1));
 if(data.count<2||data.count>4||data.seq<0||data.seq>70||data.height.Length!=24||data.height.Any(u=>u<0||u>3))throw new Exception();
 int old=mode==1?state.phase:-1,r=state.Round;
 if(old!=1)ClearMeet();state=data;Updated(old,r);
 }catch{Leave();Notify("房间状态异常");}}}}
 void Lobby(float w,float h){
 float x=w/2-295,y=h/2-205;Panel(x,y,590,410);Txt(new Rect(x+32,y+15,536,74),"汴京行会   /   同城联机",30,tea,false,true);
 if(link==null){
 Txt(new Rect(x+32,y+96,520,34),"主菜单已选 "+num+" 人，全城目标 "+Guild.Target(num,strictTarget)+" 单。人数到齐自动开局。",17,charcoal);
 if(Btn(x+32,y+146,526,48,"创建房间",true))StartNet(true);
 Txt(new Rect(x+32,y+214,522,36),"或输入房主的局域网 IPv4 地址",16,slate);
 GUIStyle input=new GUIStyle(GUI.skin.textField){font=font,fontSize=20,alignment=TextAnchor.MiddleLeft};
 address=GUI.TextField(new Rect(x+32,y+256,305,44),address,15,input);
 if(Btn(x+346,y+256,212,44,"加入房间"))StartNet(false);
 Txt(new Rect(x+32,y+304,527,36),message.Length>34?message.Substring(0,34):message,15,tea);
 }else{
 Txt(new Rect(x+32,y+108,526,60),link.host?"已入席  "+connected+" / "+num+"     等待其他玩家":"正在等待房主开局",22,charcoal);
 Txt(new Rect(x+32,y+175,528,58),link.host?local:address,18,tea);
 Txt(new Rect(x+32,y+239,526,47),"同一局域网  ·  TCP "+Room.Port+"  ·  房主保持在线",16,slate);}
 if(Btn(x+32,y+347,526,41,"返回主菜单"))Leave();}
}

