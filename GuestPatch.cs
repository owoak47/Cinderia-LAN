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
public static void Apply(string folder){
var dll=Path.Combine(folder,"Assembly-CSharp.dll");
var source=Path.Combine(folder,"CinderiaGuest.dll");
var tmp=dll+".guest";
if(H(dll)!=hash)throw new Exception("僅支援 coop_beta 27486982 原版，請核對遊戲版本。");
File.Copy(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"CinderiaGuest.dll"),source);
a=Read(dll);d=Read(source);
var resolver=(DefaultAssemblyResolver)a.AssemblyResolver;resolver.AddSearchDirectory(folder);
try{
var t=a.GetType("Rogue.MyNetManager");
Hook(t,"Awake","Reset");
var gui=new MethodDefinition("OnGUI",MethodAttributes.Private|MethodAttributes.HideBySig,a.TypeSystem.Void);t.Methods.Add(gui);
var g=gui.Body.GetILProcessor();g.Emit(OpCodes.Ldarg_0);g.Emit(OpCodes.Call,Ref("Draw"));g.Emit(OpCodes.Ret);
var move=t.NestedTypes.Single(x=>x.Name.StartsWith("<ConnectWithRetry>")).Methods.Single(x=>x.Name=="MoveNext");
var il=move.Body.GetILProcessor();var get=il.Body.Instructions.Single(i=>i.OpCode==OpCodes.Call&&i.Operand.ToString().Contains("::获取Client连接目标"));
il.InsertAfter(get,il.Create(OpCodes.Call,Ref("Target")));
a.Write(tmp);
var check=Read(tmp);
if(check.GetTypes().SelectMany(x=>x.Methods).Where(x=>x.HasBody).SelectMany(x=>x.Body.Instructions).Count(x=>x.OpCode==OpCodes.Call&&x.Operand.ToString().Contains(" CinderiaDirect::"))!=3)throw new Exception("Verification failed");
File.Replace(tmp,dll,null);
check.Dispose();
}finally{resolver.Dispose();a.Dispose();d.Dispose();}
}}
