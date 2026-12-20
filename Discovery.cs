using System;
using System.Net;
using System.Net.Sockets;
using System.Net.NetworkInformation;
using System.Text;
using System.Collections.Generic;
internal static class Discovery {
 const int Port=39782;
 const string Prefix="Cinderia/27486982/";
 static UdpClient udp;
 static string id;
 static long due;
 static bool serving;
 internal static string error="";
 internal static readonly List<IPEndPoint> rooms=new List<IPEndPoint>();
 static Dictionary<IPAddress,long> seen=new Dictionary<IPAddress,long>();
 static List<IPAddress> mine=new List<IPAddress>();
 static List<IPAddress> masks=new List<IPAddress>();
 static long Now(){return DateTime.UtcNow.Ticks/10000;}
 internal static void Close(){
 if(udp!=null)udp.Close();udp=null;rooms.Clear();seen.Clear();due=0;error="";
 }
 static void Network(){
 mine.Clear();masks.Clear();
 foreach(var n in NetworkInterface.GetAllNetworkInterfaces()){
 if(n.OperationalStatus!=OperationalStatus.Up||n.NetworkInterfaceType==NetworkInterfaceType.Tunnel||n.NetworkInterfaceType==NetworkInterfaceType.Loopback)continue;
 var p=n.GetIPProperties();bool gateway=false;
 foreach(var g in p.GatewayAddresses)if(g.Address.AddressFamily==AddressFamily.InterNetwork&&!g.Address.Equals(IPAddress.Any))gateway=true;
 if(!gateway)continue;
 foreach(var u in p.UnicastAddresses)if(CinderiaDirect.Private(u.Address)&&u.IPv4Mask!=null){
 mine.Add(u.Address);masks.Add(u.IPv4Mask);
 }
 }
 }
 internal static bool Nearby(IPAddress a){
 if(mine.Contains(a))return false;
 for(int i=0;i<mine.Count;i++)if(CinderiaDirect.Match(mine[i],a,masks[i]))return true;
 return false;
 }
 static void Send(string s,IPEndPoint ep){
 var b=Encoding.ASCII.GetBytes(s);udp.Send(b,b.Length,ep);
 }
 internal static void Poll(bool host,ushort port){
 long now=Now();
 if(udp!=null && serving!=host)Close();
 try{
 if(udp==null){
 if(now<due)return;
 Network();
 id=Guid.NewGuid().ToString("N");serving=host;
 udp=new UdpClient(host?Port:0);udp.EnableBroadcast=!host;udp.Ttl=1;
 udp.Client.Blocking=false;error="";
 }
 if(!host&&now>=due){
 due=now+2500;
 for(int i=0;i<mine.Count;i++){
 var ip=mine[i].GetAddressBytes();var mask=masks[i].GetAddressBytes();
 if(mask[0]!=255||mask[3]>=254)continue;
 for(int j=0;j<4;j++)ip[j]=(byte)(ip[j]|~mask[j]);
 var target=new IPAddress(ip);
 if(CinderiaDirect.Private(target))Send(Prefix+"?"+id,new IPEndPoint(target,Port));
 }
 }
 for(int j=0;j<12&&udp.Available>0;j++){
 IPEndPoint ep=null;var b=udp.Receive(ref ep);
 if(b.Length>64||!Nearby(ep.Address))continue;
 string packet=Encoding.ASCII.GetString(b);
 if(host){
 if(!packet.StartsWith(Prefix+"?",StringComparison.Ordinal)||packet.Length!=Prefix.Length+33||now<due)continue;
 Guid token;if(!Guid.TryParseExact(packet.Substring(Prefix.Length+1),"N",out token))continue;
 Send(Prefix+"!"+token.ToString("N")+":"+port,ep);due=now+100;
 }else{
 string start=Prefix+"!"+id+":";
 ushort p;
 if(ep.Port!=Port||!packet.StartsWith(start,StringComparison.Ordinal)||!ushort.TryParse(packet.Substring(start.Length),out p)||p==0)continue;
 int index=rooms.FindIndex(x=>x.Address.Equals(ep.Address));
 if(index<0&&rooms.Count>=16)continue;
 var room=new IPEndPoint(ep.Address,p);
 if(index<0)rooms.Add(room);else rooms[index]=room;
 seen[ep.Address]=now;
 }
 }
 rooms.RemoveAll(x=>now-seen[x.Address]>8000);
 }catch(Exception){Close();error="Search unavailable - use IP";due=now+5000;}
 }
}
