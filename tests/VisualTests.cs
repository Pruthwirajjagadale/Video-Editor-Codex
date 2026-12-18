using System;
using System.IO;
public static class VisualTests {
 public static void Run(){
  Media.FF("-f lavfi -i color=black:s=160x90:d=1 -frames:v 1 black.png");
  Media.FF("-f lavfi -i color=white:s=160x90:d=1 -frames:v 1 white.png");
  var dark=Media.Probe(Path.Combine(Media.Cache,"black.png"));
  var light=Media.Probe(Path.Combine(Media.Cache,"white.png"));
  var e=new Edit();string path=Path.Combine(Media.Cache,"visual.mp4");
  for(int i=0;i<5;i++){
   var c=(i%2==0?dark:light).Copy();c.Frames=12;c.Transition=i+1;c.Span=8;if(i==4)c.Transition=0;e.Items.Add(c);
  }
  e=Edit.Read(e.Json());Media.Render(e,path,true);
  Media.FF("-i visual.mp4 -vf scale=4:4,format=gray -f rawvideo pixels.raw");
  byte[] data=File.ReadAllBytes(Path.Combine(Media.Cache,"pixels.raw"));
  if(data.Length!=960)throw new Exception("Bad frame count "+data.Length/16);
  if(data[0]>30||data[12*16]<75||data[12*16]>190||data[17*16]<230)throw new Exception("Dissolve samples "+data[0]+" "+data[192]+" "+data[272]);
  if(data[24*16]>60||data[24*16+3]<200)throw new Exception("Horizontal wipe");
  if(data[36*16]<200||data[36*16+12]>60)throw new Exception("Vertical wipe");
  if(data[48*16]>30)throw new Exception("Dip");
  e.Items.Clear();
  for(int i=0;i<Clip.Looks.Length;i++){
   var c=light.Copy();c.Frames=6;c.Effect=i;c.FlipX=true;c.FlipY=true;c.Light=-10;c.Contrast=90;c.ColorLevel=50;c.PanX=5;c.FadeIn=2;c.FadeOut=2;e.Items.Add(c);
  }
  Media.Render(e,path,true);
  if(Math.Abs(Media.Probe(path).Frames-e.Total)>1)throw new Exception("Effect duration");
 }
}
