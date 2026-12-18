using System;
using System.IO;
public static class Check{
 public static void Run(){VisualTests.Run();
  Media.FF("-f lavfi -i testsrc2=size=320x180:rate=30 -f lavfi -i sine=frequency=440 -t 2 -c:v libx264 -c:a aac input.mp4");
  Media.FF("-f lavfi -i sine=frequency=880 -t 2 music.wav");
  var c=Media.Probe(Path.Combine(Media.Cache,"input.mp4"));
  var e=new Edit();e.Bin.Add(c);e.Items.Add(c.Copy());e.Title="North Atlantic 100%";e.Music=Path.Combine(Media.Cache,"music.wav");
  e.Split(0,30);e=Edit.Read(e.Json());if(e.Total!=60||e.Items[1].Start!=30)throw new Exception("Split failed");
  Media.Thumb(c);
  var f=Path.Combine(Media.Cache,"out.mp4");
  e.Items[0].Transition=1;e.Items[1].Effect=1;e.Items[1].Zoom=80;e.Items[1].Angle=15;e.Items[1].Opacity=85;Media.Render(e,f,true);Media.Render(e,f,false);
  var result=Media.Probe(f);if(!result.Audio||Math.Abs(result.Frames-60)>1)throw new Exception("Duration "+result.Frames);
  Media.FF("-i out.mp4 -f null -");
  Media.FF("-i input.mp4 -an -c copy silent.mp4");
  var st=Media.Probe(Media.Thumb(c));st.Frames=30;
  e.Items.Clear();e.Items.Add(st);e.Items.Add(Media.Probe(Path.Combine(Media.Cache,"silent.mp4")));e.Music="";e.Title="";
  e.Items[0].Transition=2;Media.Render(e,f,true);if(Math.Abs(Media.Probe(f).Frames-90)>1)throw new Exception("Still or silent duration mismatch");
 }
}



