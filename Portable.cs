using System;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
class Portable {
 static string Quote(string s){return "\""+Regex.Replace(s,@"(\\*)(""|$)",m=>m.Groups[1].Value+m.Groups[1].Value+(m.Groups[2].Length>0?"\\\"":""))+"\"";}
 static int Main(string[] args){
 try {
 string root=AppDomain.CurrentDomain.BaseDirectory;
 if(root.StartsWith(@"\\")) throw new Exception("Use a local drive.");
 string data=root+"data", rt=root+"runtime", entry=rt+@"\node_modules\openclaw\openclaw.mjs";
 var p=new ProcessStartInfo(rt+@"\node.exe",Quote(entry)+" "+(args.Length==0?"gateway run --bind loopback --allow-unconfigured":String.Join(" ",Array.ConvertAll(args,Quote))));
 p.UseShellExecute=false;
 p.WorkingDirectory=data;
 var e=p.EnvironmentVariables;
 foreach(string key in Environment.GetEnvironmentVariables().Keys)
 if(Regex.IsMatch(key,"^(OPENCLAW_|NODE_|NPM_CONFIG_|CLAWDBOT_|MOLTBOT_)|(_API_KEY|_TOKEN)$",RegexOptions.IgnoreCase))e.Remove(key);
 e["PATH"]=rt+";"+Environment.SystemDirectory+";"+Environment.GetFolderPath(Environment.SpecialFolder.Windows);
 e["HOME"]=e["OPENCLAW_HOME"]=data;
 e["OPENCLAW_STATE_DIR"]=data+@"\.openclaw";
 e["OPENCLAW_CONFIG_PATH"]=e["OPENCLAW_STATE_DIR"]+@"\openclaw.json";
 e["APPDATA"]=data+@"\roaming";e["LOCALAPPDATA"]=data+@"\local";
 e["TMP"]=e["TEMP"]=data+@"\tmp";
 e["OPENCLAW_NO_AUTO_UPDATE"]="1";
 foreach(string k in new[]{"APPDATA","LOCALAPPDATA","TEMP","OPENCLAW_STATE_DIR"})Directory.CreateDirectory(e[k]);
 using(var child=Process.Start(p)){child.WaitForExit();return child.ExitCode;}
 } catch(Exception ex){Console.Error.WriteLine(ex.Message);return 1;}
 }
}

