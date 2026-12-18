using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Web.Script.Serialization;

public partial class Clip {
 public string File; public int Start,Frames,Limit,Gain=100; public bool Audio,Photo;
 public Clip Copy(){return (Clip)MemberwiseClone();}
 public string Name {get{return Path.GetFileName(File);}}
}
public partial class Edit {
 public int Version=1;
 public List<Clip> Bin=new List<Clip>(), Items=new List<Clip>();
 public string Title="", Music="";
 public int Total {get{return Items.Sum(c=>c.Frames);}}
 public string Json(){return new JavaScriptSerializer().Serialize(this);}
 public static Edit Read(string json){return new JavaScriptSerializer().Deserialize<Edit>(json);}
 public void Validate(){
  if(Version!=1||Title==null||Title.Length>80||Music==null)throw new Exception("Unsupported project.");
  foreach(var c in Bin.Concat(Items)){
   Media.Local(c.File);c.CheckVisual();
   if(c.Start<0||c.Frames<1||c.Limit-c.Frames<c.Start||c.Limit<1||c.Gain<0||c.Gain>200)throw new Exception("Invalid clip settings.");
  }
  if(Music!="")Media.Local(Music);
 }
 public void Split(int index,int offset){
  var c=Items[index]; if(offset<=0||offset>=c.Frames)throw new Exception("Seek inside the selected clip first.");
  var next=c.Copy();c.Transition=0;c.FadeOut=0;next.FadeIn=0;next.Start+=offset;next.Frames-=offset;c.Frames=offset;Items.Insert(index+1,next);
 }
}
public static partial class Media {
 public static volatile bool Cancelled; public static Process Active;
 public static void CheckStop(){if(Cancelled)throw new OperationCanceledException();}
 public static string Cache=Path.Combine(Path.GetTempPath(),"VideoEditor-"+Guid.NewGuid().ToString("N"));
 static string Q(string s){return "\""+s+"\"";}
 public static void Local(string f){
  if(String.IsNullOrEmpty(f)||!System.Text.RegularExpressions.Regex.IsMatch(f,@"^[A-Za-z]:\\")||f.Contains("\"")||!File.Exists(f))throw new Exception("Missing or invalid local file: "+f);
 }
 public static string Run(string tool,string args){
  Directory.CreateDirectory(Cache);
  var psi=new ProcessStartInfo(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,tool+".exe"),args);
  psi.WorkingDirectory=Cache;psi.CreateNoWindow=true;psi.UseShellExecute=false;psi.RedirectStandardOutput=true;psi.RedirectStandardError=true;
  CheckStop(); using(var p=Process.Start(psi)){Active=p;if(Cancelled){try{p.Kill();}catch{} CheckStop();}
   var err=p.StandardError.ReadToEndAsync();var result=p.StandardOutput.ReadToEnd();p.WaitForExit();Active=null;CheckStop();
   if(p.ExitCode!=0)throw new Exception(tool+": "+err.Result.Substring(0,Math.Min(600,err.Result.Length)));
   return result.Trim();
  }
 }
 public static void FF(string args){Run("ffmpeg","-nostdin -v error -y "+args);}
 public static Clip Probe(string f){
  Local(f);var c=new Clip{File=f};string ext=Path.GetExtension(f).ToLowerInvariant();
  c.Photo=ext==".jpg"||ext==".jpeg"||ext==".png";
  string info=Run("ffprobe","-v error -protocol_whitelist file -show_entries stream=codec_type:format=duration -of default=nw=1 "+Q(f));
  if(!info.Contains("codec_type=video"))throw new Exception("Choose a video or picture.");
  c.Audio=info.Contains("codec_type=audio");
  c.Frames=c.Photo?150:checked((int)Math.Round(double.Parse(info.Split(new[]{"duration="},StringSplitOptions.None).Last(),CultureInfo.InvariantCulture)*30));
  if(c.Frames<1)throw new Exception("No usable frames.");
  c.Limit=c.Photo?108000:c.Frames;return c;
 }
 public static string Thumb(Clip c){
  string f=Path.Combine(Cache,Guid.NewGuid()+".jpg");
  FF("-protocol_whitelist file -i "+Q(c.File)+" -frames:v 1 -vf scale=480:-2 "+Q(f));return f;
 }
 public static string Sec(int n){return (n/30.0).ToString("0.######",CultureInfo.InvariantCulture);}
 public static void Commit(string tmp,string dest){if(File.Exists(dest))File.Replace(tmp,dest,null);else File.Move(tmp,dest);}
 public static void Render(Edit e,string dest,bool small){
  e.Validate();if(e.Items.Count==0)throw new Exception("Add footage first.");
  if(e.Items.Concat(e.Bin).Any(c=>String.Equals(c.File,dest,StringComparison.OrdinalIgnoreCase))||String.Equals(e.Music,dest,StringComparison.OrdinalIgnoreCase))throw new Exception("Choose a different output from the source.");
  int w=small?768:1920,h=small?432:1080;
  string tmp=dest+"."+Guid.NewGuid()+".mp4";
  string id=Guid.NewGuid().ToString("N");
  Directory.CreateDirectory(Cache);
  var files=new List<string>();
  try{
   File.WriteAllText(Path.Combine(Cache,id+".txt"),e.Title,new UTF8Encoding(false));
   foreach(var c in e.Items){
    var part=id+"-"+files.Count+".mkv";files.Add(part);
    Segment(e,files.Count-1,w,h,id,part,small);
   }
   File.WriteAllLines(Path.Combine(Cache,id+".list"),files.Select(f=>"file "+f),new UTF8Encoding(false));
   FF("-f concat -safe 1 -i "+id+".list "+(e.Music==""?"-map 0:v -map 0:a":"-protocol_whitelist file -i "+Q(e.Music)+" -filter_complex \"[1:a]volume=0.25[m];[0:a][m]amix=inputs=2:duration=first:dropout_transition=0,volume=2[a]\" -map 0:v -map \"[a]\"")+" -t "+Sec(e.Total)+" -c:v copy -c:a aac -b:a 192k -movflags +faststart "+Q(tmp));
   Run("ffprobe","-v error -show_entries format=duration "+Q(tmp));CheckStop();Commit(tmp,dest);
  }finally{
   foreach(string f in files.Concat(new[]{id+".txt",id+".list"}))File.Delete(Path.Combine(Cache,f));
   if(File.Exists(tmp))File.Delete(tmp);
  }
 }
}


