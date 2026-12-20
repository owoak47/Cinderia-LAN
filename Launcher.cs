using System;
using System.IO;
using System.Diagnostics;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using Microsoft.Win32;
class Guest {
 static string home=AppDomain.CurrentDomain.BaseDirectory;
 static string FindGame(){
 string steam=Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam","SteamPath","") as string;
 if(!String.IsNullOrEmpty(steam)){
 string vdf=Path.Combine(steam,@"steamapps\libraryfolders.vdf");
 if(File.Exists(vdf))foreach(string line in File.ReadLines(vdf)){
 Match m=Regex.Match(line,"^\\s*\"path\"\\s+\"([^\"]+)\"");
 if(!m.Success)continue;
 string lib=Path.Combine(m.Groups[1].Value.Replace(@"\\",@"\"),"steamapps");
 string path=Path.Combine(lib,@"common\Cinderia");
 if(File.Exists(Path.Combine(lib,"appmanifest_3214610.acf"))&&File.Exists(Path.Combine(path,"Cinderia.exe")))return path;
 }
 }
 using(var dlg=new OpenFileDialog{Title="選擇 Steam 內的 Cinderia.exe",Filter="Cinderia|Cinderia.exe"}){
 return dlg.ShowDialog()==DialogResult.OK?Path.GetDirectoryName(dlg.FileName):null;
 }
 }
 static void CopyTree(string src,string dst){
 Directory.CreateDirectory(dst);
 foreach(string f in Directory.EnumerateFileSystemEntries(src)){
 var flags=File.GetAttributes(f);
 if((flags&FileAttributes.ReparsePoint)!=0)throw new IOException("不支援連結目錄或檔案。");
 string name=Path.GetFileName(f);
 if(name=="Temp"||name=="CinderiaDirect.dll")continue;
 string dest=Path.Combine(dst,name);
 if((flags&FileAttributes.Directory)!=0)CopyTree(f,dest);
 else File.Copy(f,dest);
 }
 }
 static int Run(bool test){
 string game=FindGame();
 if(game==null)return 1;
 if(!test && Process.GetProcessesByName("Cinderia").Length!=0)throw new Exception("請先關閉遊戲。");
 if(!test && Process.GetProcessesByName("steam").Length==0)throw new Exception("請先開啟 Steam 並登入。");
 string root=Path.GetFullPath(Path.GetTempPath());
 string session=Path.Combine(root,"CinderiaGuest-"+Guid.NewGuid().ToString("N"));
 if(Directory.Exists(session)||session.StartsWith(Path.GetFullPath(game)+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new IOException("暫存路徑異常。");
 Directory.CreateDirectory(session);
 try{
 Console.WriteLine("正在建立暫時遊戲副本，請保留此視窗。");
 foreach(var name in new[]{"Cinderia.exe","UnityPlayer.dll","UnityCrashHandler64.exe","crashpad_handler.exe","crashpad_wer.dll"})
 File.Copy(Path.Combine(game,name),Path.Combine(session,name));
 foreach(var name in new[]{"Cinderia_Data","MonoBleedingEdge","D3D12"})CopyTree(Path.Combine(game,name),Path.Combine(session,name));
 string managed=Path.Combine(session,@"Cinderia_Data\Managed");
 if(test)File.Copy(Path.Combine(game,@"LAN-Backup-27486982\original.bin"),Path.Combine(managed,"Assembly-CSharp.dll"),true);
 Install.Apply(managed);
 if(test){Console.WriteLine("PASS: guest copy + 3 hooks");return 0;}
 var info=new ProcessStartInfo(Path.Combine(session,"Cinderia.exe")){WorkingDirectory=session,UseShellExecute=false};
 info.EnvironmentVariables["SteamAppId"]="3214610";
 Console.WriteLine("進入基地後按 F8，填入房主 IP，按 Join。遊戲結束後將自動清理暫存。");
 using(var p=Process.Start(info))p.WaitForExit();
 return 0;
 }finally{
 if(Path.GetDirectoryName(session).TrimEnd('\\')==root.TrimEnd('\\')&&Regex.IsMatch(Path.GetFileName(session),"^CinderiaGuest-[0-9a-f]{32}$")&&(File.GetAttributes(session)&FileAttributes.ReparsePoint)==0){
 for(int i=0;i<8;i++)try{Directory.Delete(session,true);Console.WriteLine("暫存已清除。");break;}catch(IOException){System.Threading.Thread.Sleep(500);}
 if(Directory.Exists(session))throw new IOException("暫存未能清除："+session);
 }
 }
 }
 [STAThread]static int Main(string[] args){
 Console.OutputEncoding=System.Text.Encoding.UTF8;
 bool test=args.Length==1&&args[0]=="--test-copy";
 try{return Run(test);}catch(Exception e){Console.WriteLine(e.Message);if(!test)MessageBox.Show(e.Message,"Cinderia LAN");return 1;}
 }
}
