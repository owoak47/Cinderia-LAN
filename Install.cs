using System;using System.IO;using System.Linq;using Mono.Cecil;using Mono.Cecil.Cil;using System.Security.Cryptography;
class Install{
const string hash="2ccf9b28098ce8d7a796a576450035129c8d7265ea593ee198a947ac5fe46d54";
static string H(string p){using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(File.ReadAllBytes(p))).Replace("-","").ToLowerInvariant();}
static ModuleDefinition Read(string file){return ModuleDefinition.ReadModule(new MemoryStream(File.ReadAllBytes(file)));}
static ModuleDefinition a,d;
static MethodReference Ref(string n){return a.ImportReference(d.GetType("CinderiaDirect").Methods.Single(x=>x.Name==n));}
static void Hook(TypeDefinition t,string name,string func){
var il=t.Methods.Single(x=>x.Name==name).Body.GetILProcessor();
il.InsertBefore(il.Body.Instructions.First(),il.Create(OpCodes.Call,Ref(func)));
}
static int Main(string[] args){
try{
var dir=AppDomain.CurrentDomain.BaseDirectory;
if(args.Length==0){Console.WriteLine("Drag the Cinderia folder here and press Enter:");args=new[]{Console.ReadLine().Trim().Trim('"')};}
var path=Path.GetFullPath(args[0]);
if(System.Diagnostics.Process.GetProcessesByName("Cinderia").Length!=0)throw new Exception("Close Cinderia first.");
var folder=Path.Combine(path,@"Cinderia_Data\Managed");
var dll=Path.Combine(folder,"Assembly-CSharp.dll");var ext=Path.Combine(folder,"CinderiaDirect.dll");
var back=Path.Combine(path,"LAN-Backup-27486982");var bak=Path.Combine(back,"original.bin");var record=Path.Combine(back,"installed.txt");
var source=Path.Combine(dir,"CinderiaDirect.dll");
var tmp=dll+".direct-"+Guid.NewGuid().ToString("N");
if(File.Exists(record)&&File.ReadAllText(record)==H(dll)){
if(H(bak)==hash && H(dll)=="6c4ba4114f871ff1f10c29a740f97758c11a1d49b78c2aac8bb5f18fae14d2c4" &&
File.Exists(ext)&&H(ext)=="039421c692e59e3a56c430ede7d264ea74072196851ffc54a46e5c33f174d465" && H(ext)!=H(source) &&
(args.Length==1||args[1]=="update")){
var old=Path.Combine(back,"direct-v1.bin");
if(!File.Exists(old))File.Copy(ext,old);
if(H(old)!=H(ext))throw new Exception("Backup mismatch");
File.Copy(source,tmp);File.Replace(tmp,ext,null);
Console.WriteLine("Updated "+H(ext));return 0;
}
if(args.Length<2){Console.WriteLine("Already installed. Type RESTORE to uninstall.");if(Console.ReadLine()!="RESTORE")return 0;}
else if(args[1]!="restore")return 0;
if(H(bak)!=hash)throw new Exception("Backup mismatch");
File.Copy(bak,tmp);File.Replace(tmp,dll,null);
if(File.Exists(ext)&&H(ext)==H(source))File.Delete(ext);
Console.WriteLine("Restored "+H(dll));return 0;
}
if(H(dll)!=hash||args.Length>1)throw new Exception("Unsupported version or modified game.");
Directory.CreateDirectory(back);
if(!File.Exists(bak))File.Copy(dll,bak);
if(H(bak)!=hash||File.Exists(ext)&&H(ext)!=H(source))throw new Exception("Conflicting files.");
a=Read(dll);d=Read(source);
var resolver=(DefaultAssemblyResolver)a.AssemblyResolver;resolver.AddSearchDirectory(folder);
var t=a.GetType("Rogue.MyNetManager");
Hook(t,"Awake","Reset");Hook(t,"Update","Tick");
var gui=new MethodDefinition("OnGUI",MethodAttributes.Private|MethodAttributes.HideBySig,a.TypeSystem.Void);t.Methods.Add(gui);
var g=gui.Body.GetILProcessor();g.Emit(OpCodes.Ldarg_0);g.Emit(OpCodes.Call,Ref("Draw"));g.Emit(OpCodes.Ret);
var gate=a.GetType("Rogue.HadesHybridTransport").Methods.Single(x=>x.Name=="拒绝非本机直连");
gate.Body.Instructions.Single(i=>i.OpCode==OpCodes.Call&&i.Operand.ToString().Contains("IPAddress::IsLoopback")).Operand=Ref("Accept");
var move=t.NestedTypes.Single(x=>x.Name.StartsWith("<ConnectWithRetry>")).Methods.Single(x=>x.Name=="MoveNext");
var il=move.Body.GetILProcessor();var get=il.Body.Instructions.Single(i=>i.OpCode==OpCodes.Call&&i.Operand.ToString().Contains("::获取Client连接目标"));
il.InsertAfter(get,il.Create(OpCodes.Call,Ref("Target")));
a.Write(tmp);
var check=Read(tmp);
if(check.GetTypes().SelectMany(x=>x.Methods).Where(x=>x.HasBody).SelectMany(x=>x.Body.Instructions).Count(x=>x.OpCode==OpCodes.Call&&x.Operand.ToString().Contains(" CinderiaDirect::"))!=5)throw new Exception("Verification failed");
File.Copy(source,ext,true);File.WriteAllText(record,H(tmp));File.Replace(tmp,dll,null);
Console.WriteLine("Installed "+H(dll));
return 0;
}catch(Exception ex){Console.WriteLine(ex);return 1;}
}}
