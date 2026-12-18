using System;
using System.Globalization;

public partial class Clip {
 public int Zoom=100, PanX,PanY,Angle,Opacity=100,Light,Contrast=100,ColorLevel=100,Effect,Transition,Span=15,FadeIn,FadeOut;
 public bool FlipX,FlipY;
 public static readonly string[] Looks={"Original","Monochrome","Warm","Cool","Soft blur","Sharpen","Vignette","Negative"};
 public static readonly string[] Cuts={"Cut","Cross dissolve","Wipe right","Wipe down","Dip to black"};
 public void CheckVisual(){
  if(Zoom<25||Zoom>250||PanX< -100||PanX>100||PanY< -100||PanY>100||Angle< -180||Angle>180||Opacity<0||Opacity>100||Light< -100||Light>100||Contrast<0||Contrast>200||ColorLevel<0||ColorLevel>200||Effect<0||Effect>=Looks.Length||Transition<0||Transition>=Cuts.Length||Span<2||Span>90||FadeIn<0||FadeOut<0||FadeIn>90||FadeOut>90)throw new Exception("Invalid visual settings.");
 }
}
public partial class Edit {
 public int CutFrames(int i){
  if(i<0||i+1>=Items.Count||Items[i].Transition==0)return 0;
  int length=Math.Min(Items[i].Span,Math.Min(Items[i].Frames,Items[i+1].Frames));return length<2?0:length;
 }
}
public static partial class Media {
 static string Num(double v){return v.ToString("0.######",CultureInfo.InvariantCulture);}
 static string Visual(Clip c,int w,int h){
  int a=(int)Math.Round(w*c.Zoom/200.0)*2,b=(int)Math.Round(h*c.Zoom/200.0)*2;
  string v="fps=30,scale="+a+":"+b+":force_original_aspect_ratio=decrease,pad="+a+":"+b+":(ow-iw)/2:(oh-ih)/2,setsar=1,format=yuv420p";
  if(c.FlipX)v+=",hflip";if(c.FlipY)v+=",vflip";
  if(c.Light!=0||c.Contrast!=100||c.ColorLevel!=100)v+=",eq=brightness="+Num(c.Light/100.0)+":contrast="+Num(c.Contrast/100.0)+":saturation="+Num(c.ColorLevel/100.0);
  string[] look={"",",hue=s=0",",colorbalance=rs=0.17:bs=-0.12",",colorbalance=rs=-0.12:bs=0.17",",gblur=sigma="+Num(w/200.0),",unsharp=5:5:1.25",",vignette",",negate"};
  v+=look[c.Effect];
  if(c.Angle!=0)v+=",rotate="+Num(c.Angle*Math.PI/180)+":ow=hypot(iw\\,ih):oh=ow";
  if(a!=w||b!=h||c.Angle!=0||c.PanX!=0||c.PanY!=0){
   int x=w*c.PanX/100,y=h*c.PanY/100;
   int dx=Math.Max(0,(w-a)/2)+Math.Abs(x)+2,dy=Math.Max(0,(h-b)/2)+Math.Abs(y)+2; if(c.Angle!=0){dx+=w/2;dy+=h/2;} v+=",pad=iw+"+2*dx+":ih+"+2*dy+":"+dx+":"+dy+",crop="+w+":"+h+":(iw-ow)/2-("+x+"):(ih-oh)/2-("+y+")";
  }
  if(c.Opacity<100)v+=",lutyuv=y='(val-16)*"+Num(c.Opacity/100.0)+"+16':u='(val-128)*"+Num(c.Opacity/100.0)+"+128':v='(val-128)*"+Num(c.Opacity/100.0)+"+128'";
  return v+",format=yuv420p";
 }
 static string Source(Clip c,int frame){
  return (c.Photo?"-loop 1 -framerate 30 ":"-ss "+Sec(frame)+" ")+"-protocol_whitelist file -i "+Q(c.File)+" ";
 }
 public static string Frame(Clip c,int frame){
  string path=System.IO.Path.Combine(Cache,Guid.NewGuid()+".png");
  FF(Source(c,c.Start+frame)+"-vf "+Q(Visual(c,768,432))+" -frames:v 1 "+Q(path));
  return path;
 }
 static string Mix(int kind,bool incoming,int n,int frames){
  string t=incoming?"(T*30+"+(n/2)+")":"(T*30-"+(frames-n/2)+")";
  string p="clip(("+t+"+0.5)/"+n+",0,1)";
  string a=incoming?"B":"A",b=incoming?"A":"B";
  string exp=kind==1?a+"*(1-"+p+")+"+b+"*"+p:"if(lt("+(kind==2?"X/W":"Y/H")+","+p+"),"+b+","+a+")";
  return "blend=all_expr='"+exp+"':shortest=1:enable='"+(incoming?"lt(t,"+Sec(n-n/2)+")":"gte(t,"+Sec(frames-n/2-1)+")")+"'";
 }
 static void Segment(Edit e,int i,int w,int h,string id,string part,bool small){
  var c=e.Items[i];int n=e.CutFrames(i-1),m=e.CutFrames(i);
  string inputs=Source(c,c.Start)+(c.Audio?"":"-f lavfi -i anullsrc=r=48000:cl=stereo ");
  int idx=c.Audio?1:2;
  string main=Visual(c,w,h);
  int fi=Math.Min(c.FadeIn,c.Frames),fo=Math.Min(c.FadeOut,c.Frames);
  if(n>0&&e.Items[i-1].Transition==4)fi=Math.Max(fi,n-n/2);
  if(m>0&&c.Transition==4)fo=Math.Max(fo,m/2);
  if(fi>0)main+=",fade=t=in:s=0:n="+fi;
  if(fo>0)main+=",fade=t=out:s="+(c.Frames-fo)+":n="+fo;
  string graph="[0:v:0]"+main+",tpad=stop_mode=clone:stop=2,trim=end_frame="+c.Frames+",setpts=N/(30*TB)[base];";
  string last="[base]";
  if(n>=2&&e.Items[i-1].Transition!=4){
   var prev=e.Items[i-1];int end=prev.Start+prev.Frames;
   inputs+=Source(prev,Math.Min(end,prev.Limit-1));
   graph+="["+(idx++)+":v:0]"+Visual(prev,w,h)+",trim=end_frame="+(n-n/2)+",tpad=stop_mode=clone:stop="+c.Frames+",setpts=N/(30*TB)[prev];"+last+"[prev]"+Mix(prev.Transition,true,n,c.Frames)+"[into];";
   last="[into]";
  }
  if(m>=2&&c.Transition!=4){
   var next=e.Items[i+1];int avail=Math.Min(next.Start,m/2);
   inputs+=Source(next,next.Start-avail);
   graph+="["+idx+":v:0]"+Visual(next,w,h)+",trim=end_frame="+(avail+1)+",tpad=start_mode=clone:start="+(c.Frames-avail)+",setpts=N/(30*TB)[next];"+last+"[next]"+Mix(c.Transition,false,m,c.Frames)+"[outgoing];";
   last="[outgoing]";
  }
  graph+=last+"null";
  if(e.Title!="")graph+=",drawtext=fontfile='C\\:/Windows/Fonts/segoeuib.ttf':textfile="+id+".txt:expansion=none:fontcolor=white:fontsize="+(w/24)+":x=(w-tw)/2:y=(h-th)/2:shadowx=2:shadowy=2";
  graph+="[picture]";
  FF(inputs+"-filter_complex_threads 2 -filter_complex "+Q(graph)+" -map \"[picture]\" -map "+(c.Audio?"0":"1")+":a:0 -t "+Sec(c.Frames)+" -af volume="+Num(c.Gain/100.0)+",apad -ar 48000 -ac 2 -c:a pcm_s16le -c:v libx264 -threads 4 -preset "+(small?"ultrafast -crf 25":"veryfast -crf 19")+" "+part);
 }
}



