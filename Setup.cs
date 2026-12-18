using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;
using System.Web.Script.Serialization;
using System.Diagnostics;
using System.Reflection;
class Setup {
 static string dest=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"NexBoardSync");
 const string key=@"Software\Mozilla\NativeMessagingHosts\org.flextab.sync";
 const string uninstall=@"Software\Microsoft\Windows\CurrentVersion\Uninstall\NexBoardSync";
 static void Extract(string name,string path){using(Stream s=Assembly.GetExecutingAssembly().GetManifestResourceStream(name))using(FileStream f=File.Create(path)){s.CopyTo(f);}}
 [STAThread] static void Main(string[] args){Application.EnableVisualStyles();try{
 if(args.Length>0 && args[0]=="/uninstall"){
 if(MessageBox.Show("Remove NexBoard Sync? Your JSON backups will remain.","NexBoard Sync",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
 using(var k=Registry.CurrentUser.OpenSubKey(key)){if(k!=null && String.Equals(k.GetValue("") as string,Path.Combine(dest,"host.json"),StringComparison.OrdinalIgnoreCase))Registry.CurrentUser.DeleteSubKeyTree(key,false);}
 Registry.CurrentUser.DeleteSubKeyTree(uninstall,false);
 foreach(string name in new[]{"host.json","folder.txt","NexBoardSync.exe"}){string p=Path.Combine(dest,name);if(File.Exists(p))File.Delete(p);}
 MessageBox.Show("Removed. The setup executable can be deleted after closing this window.");return;}
 using(var dlg=new FolderBrowserDialog()){dlg.Description="Choose NexBoard synchronization folder";dlg.ShowNewFolderButton=true;
 string old=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"FlexTabSyncUniversal","folder.txt");string current=Path.Combine(dest,"folder.txt");if(File.Exists(current))old=current;if(File.Exists(old)){string p=File.ReadAllText(old).Trim();if(Directory.Exists(p))dlg.SelectedPath=p;}
 if(dlg.ShowDialog()!=DialogResult.OK)return;Directory.CreateDirectory(dest);string exe=Path.Combine(dest,"NexBoardSync.exe"),manifest=Path.Combine(dest,"host.json"),setup=Path.Combine(dest,"NexBoard-Sync-Setup.exe");
 Extract("host.exe",exe);File.WriteAllText(current,dlg.SelectedPath,new UTF8Encoding(false));
 File.WriteAllText(manifest,new JavaScriptSerializer().Serialize(new {name="org.flextab.sync",description="NexBoard Sync",path=exe,type="stdio",allowed_extensions=new[]{"{bb67d030-552c-4ae8-b4b2-0e44e9452811}","{fe030d93-eb75-4db2-9940-7d9bd08383b7}"}}),new UTF8Encoding(false));
 string self=Assembly.GetExecutingAssembly().Location;if(!String.Equals(self,setup,StringComparison.OrdinalIgnoreCase))File.Copy(self,setup,true);
 using(var k=Registry.CurrentUser.CreateSubKey(key))k.SetValue("",manifest);
 using(var k=Registry.CurrentUser.CreateSubKey(uninstall)){k.SetValue("DisplayName","NexBoard Sync");k.SetValue("DisplayVersion","1.0.5");k.SetValue("UninstallString","\""+setup+"\" /uninstall");k.SetValue("InstallLocation",dest);k.SetValue("NoModify",1);k.SetValue("NoRepair",1);}
 MessageBox.Show("NexBoard Sync installed.\nFolder: "+dlg.SelectedPath,"NexBoard Sync");}
 }catch(Exception e){MessageBox.Show(e.Message,"NexBoard Sync",MessageBoxButtons.OK,MessageBoxIcon.Error);}}
}
