using System;
using System.Net;
using System.Net.NetworkInformation;
using UnityEngine;
using Mirror;
public static class CinderiaDirect {
 static string ip="", port="7777", message="", local="";
 static int until;
 static bool visible;
 static string next;
 static ushort nextPort;
 public static bool Private(IPAddress a){
 var b=a.GetAddressBytes();
 return b.Length==4 && (b[0]==10 || b[0]==192 && b[1]==168 || b[0]==172 && b[1]>=16 && b[1]<=31);
 }
 public static bool Match(IPAddress a, IPAddress b, IPAddress mask){
 if(!Private(a)||!Private(b)||a.Equals(b)||mask==null)return false;
 var x=a.GetAddressBytes();var y=b.GetAddressBytes();var m=mask.GetAddressBytes();
 if(m.Length!=4||m[0]!=255)return false;
 bool zeros=true,ones=true;
 for(int i=0;i<4;i++){
 if((x[i]&m[i])!=(y[i]&m[i]))return false;
 zeros&=(y[i]&~m[i])==0;ones&=(y[i]|m[i])==255;
 }
 return !zeros&&!ones;
 }
 static bool Scan(IPAddress peer){
 string names="";
 try{
 foreach(var n in NetworkInterface.GetAllNetworkInterfaces()){
 if(n.OperationalStatus!=OperationalStatus.Up||n.NetworkInterfaceType==NetworkInterfaceType.Loopback||n.NetworkInterfaceType==NetworkInterfaceType.Tunnel)continue;
 var p=n.GetIPProperties();
 bool gateway=false;
 foreach(var g in p.GatewayAddresses)if(g.Address.AddressFamily==System.Net.Sockets.AddressFamily.InterNetwork&&!g.Address.Equals(IPAddress.Any))gateway=true;
 if(!gateway)continue;
 foreach(var u in p.UnicastAddresses){
 if(!Private(u.Address))continue;
 if(peer!=null && Match(u.Address,peer,u.IPv4Mask))return true;
 names+=u.Address+"  ";
 }
 }
 }catch(Exception){names="";}
 if(peer==null)local=names;
 return false;
 }
 static int Remaining(){return Math.Max(0,unchecked(until-Environment.TickCount))/1000;}
 public static bool Accept(IPAddress a){
 if(IPAddress.IsLoopback(a))return true;
 if(!open||Remaining()==0||!Scan(a))return false;
 open=false;message="LAN peer accepted: "+a;return true;
 }
 static bool open;
 public static (string,ushort) Target((string,ushort) old){
 if(next==null)return old;
 var result=(next,nextPort);next=null;return result;
 }
 static kcp2k.KcpTransport bound;
 static void Bind(kcp2k.KcpTransport k,bool lan){
 bool old=kcp2k.KcpServer.LoopbackOnly;
 bound=null;
 try{
 k.ServerStop();kcp2k.KcpServer.LoopbackOnly=!lan;k.ServerStart();
 if(lan)bound=k;
 }catch(Exception ex){
 open=false;message="UDP bind failed. Restart the game.";
 Debug.LogException(ex);
 try{k.ServerStop();kcp2k.KcpServer.LoopbackOnly=true;k.ServerStart();}catch(Exception err){Debug.LogException(err);}
 }finally{kcp2k.KcpServer.LoopbackOnly=old;}
 }
 public static void Tick(){
 if(open && bound!=null && NetworkServer.active)Discovery.Poll(true,bound.Port);
 else if(!visible || !NetworkServer.active || NetworkServer.connections.Count!=1)Discovery.Close();
 if(bound==null)return;
 if(!NetworkServer.active||!bound.ServerActive()){bound=null;open=false;return;}
 if(open&&Remaining()==0){open=false;message="LAN closed";}
 if(!open&&NetworkServer.connections.Count==1)Bind(bound,false);
 }
 static int page;
 public static void Reset(){Discovery.Close();page=0;visible=open=false;next=null;message="";bound=null;}
 static bool Hybrid(NetworkManager nm){
 object tr=nm.transport;
 if(tr!=null && tr.GetType().Name=="HadesBadNetworkTransport"){
 var prop=tr.GetType().GetProperty("WrappedTransport",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic);
 tr=prop==null?null:prop.GetValue(tr,null);
 }
 return tr!=null && tr.GetType().Name=="HadesHybridTransport";
 }
 public static void Draw(NetworkManager nm){
 var e=Event.current;
 if(e.type==EventType.KeyDown && e.keyCode==KeyCode.F8){
 visible=!visible;if(visible)Scan(null);e.Use();
 }
 if(!visible)return;
 if(!open && Event.current.type==EventType.Layout && NetworkServer.active && NetworkServer.connections.Count==1)Discovery.Poll(false,0);
 GUI.depth=-9000;
 var r=new Rect((Screen.width-424)/2,(Screen.height-394)/2,424,394);
 GUI.BeginGroup(r);
 GUI.Box(new Rect(0,0,424,394),"CINDERIA    /    LAN DIRECT                                   F8");
 if(GUI.Button(new Rect(382,4,34,22),"X"))visible=false;
 var k=nm.GetComponent<kcp2k.KcpTransport>();
 bool host=NetworkServer.active && k!=null && k.ServerActive();
 GUI.Label(new Rect(16,32,396,24),"Local IP: "+local);
 GUI.Label(new Rect(16,58,390,25),host?"Host UDP "+k.Port+"    |    Trusted LAN only":NetworkClient.isConnected?"Connected":"Waiting for local host...");
 bool can=host && NetworkServer.connections.Count==1 && local!="";
 GUI.enabled=can && Hybrid(nm);
 if(open&&Remaining()==0)open=false;
 if(GUI.Button(new Rect(16,87,392,32),open?"Close LAN  ("+Remaining()+" s)":"Host  /  Allow one LAN peer for 120 s")){
 open=!open;until=unchecked(Environment.TickCount+120000);message=open?"Waiting for a player...":"LAN closed";
 Discovery.Close();if(open)Bind(k,true);
 }
 GUI.enabled=true;
 GUI.Label(new Rect(16,131,242,23),"Host IPv4");GUI.Label(new Rect(260,131,100,23),"UDP port");
 ip=GUI.TextField(new Rect(16,155,231,28),ip,15);
 port=GUI.TextField(new Rect(260,155,65,28),port,5);
 GUI.enabled=can && !open;
 bool join=GUI.Button(new Rect(333,155,75,28),"Join");
 GUI.enabled=true;
 GUI.Label(new Rect(16,186,400,24),message);
 GUI.Label(new Rect(16,218,400,24),"Open at home base only. Use a trusted LAN.");
 GUI.Label(new Rect(16,248,275,24),Discovery.error!=""?Discovery.error:Discovery.rooms.Count>0?"LAN rooms   /   click to fill":open?"Waiting for guests":"Looking for LAN hosts...");
 if(page*3>=Discovery.rooms.Count)page=0;
 if(Discovery.rooms.Count>3 && GUI.Button(new Rect(306,246,102,25),"Next page"))page=(page+1)%((Discovery.rooms.Count+2)/3);
 for(int i=0;i<3 && page*3+i<Discovery.rooms.Count;i++){
 var room=Discovery.rooms[page*3+i];
 if(GUI.Button(new Rect(16,276+i*35,392,30),room.Address+"      UDP "+room.Port+"     >")){
 ip=room.Address.ToString();port=room.Port.ToString();message="Selected. Press Join to connect.";
 }
 }
 GUI.EndGroup();
 if(join){
 IPAddress a;ushort v;
 if(!IPAddress.TryParse(ip.Trim(),out a)||a.ToString()!=ip.Trim()||!Scan(a)||!ushort.TryParse(port,out v)||v==0){message="Check subnet, IPv4 and port.";return;}
 open=false;Discovery.Close();next=a.ToString();nextPort=v;visible=false;message="";
 nm.SendMessage("切换为Client",SendMessageOptions.RequireReceiver);
 }
 }
}
