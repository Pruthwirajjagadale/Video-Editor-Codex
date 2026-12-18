using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Reflection;
using System.Collections.Generic;

partial class Studio {
 readonly Dictionary<string,Slider> knobs=new Dictionary<string,Slider>();
 readonly List<StackPanel> pages=new List<StackPanel>();
 readonly string[] tabs={"Transform","Effects","Transitions","Timing"};
 int page;
 ComboBox look,cut;
 CheckBox flipX,flipY;
 void ShowTab(int tab){
  page=tab;
  for(int i=0;i<4;i++){
   pages[i].Visibility=tab==i?Visibility.Visible:Visibility.Collapsed;
   Get<Button>(tabs[i]).Background=Color(tab==i?"#0053A9":"#282E34");
  }
  Get<ScrollViewer>("InspectorScroll").ScrollToTop();
 }
 void Label(int p,string text){
  pages[p].Children.Add(new TextBlock{Text=text,TextWrapping=TextWrapping.Wrap,FontSize=13,Foreground=Color("#C8D2DC"),Margin=new Thickness(0,4,0,5)});
 }
 void Knob(int p,string field,string label,int min,int max,string unit){
  var row=new DockPanel();var t=new TextBlock{Foreground=Color("#72EAC1")};
  DockPanel.SetDock(t,Dock.Right);row.Children.Add(t);row.Children.Add(new TextBlock{Text=label});
  pages[p].Children.Add(row);
  var s=new Slider{Minimum=min,Maximum=max,TickFrequency=1,IsSnapToTickEnabled=true,IsMoveToPointEnabled=true,Margin=new Thickness(0,3,0,7),SmallChange=1};
  Action update=()=>t.Text=((int)s.Value)+unit;
  s.ValueChanged+=(o,a)=>update();update();knobs[field]=s;pages[p].Children.Add(s);
 }
 ComboBox Options(int p,string[] labels){
  var box=new ComboBox{ItemsSource=labels,SelectedIndex=0,Foreground=Brushes.Black,Padding=new Thickness(6),Margin=new Thickness(0,2,0,12)};
  pages[p].Children.Add(box);return box;
 }
 async void ApplyWithStill(){
  Apply();
  var c=e.Items[sel].Copy();
  int frame=Math.Max(0,Math.Min(c.Frames-1,(int)seek.Value-Offset(sel)));
  seek.Value=Offset(sel)+frame;
  System.Windows.Media.Imaging.BitmapImage result=null;
  await Job("Updating clip still…",()=>{
   string path=Media.Frame(c,frame);
   result=new System.Windows.Media.Imaging.BitmapImage();result.BeginInit();
   result.CacheOption=System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
   result.UriSource=new Uri(path);result.EndInit();result.Freeze();System.IO.File.Delete(path);
  },()=>{Get<Image>("Still").Source=result;Text("Status","Applied. Clip still only. Use Try ▶ to see transitions, fades and titles.");});
 }
 void SetupInspector(){
  for(int i=0;i<4;i++){
   int j=i;var panel=Get<StackPanel>(tabs[i]+"Panel");pages.Add(panel);Click(tabs[i],()=>ShowTab(j));
  }
  Knob(0,"Zoom","Scale",25,250,"%");Knob(0,"PanX","Position X",-100,100,"%");Knob(0,"PanY","Position Y",-100,100,"%");
  Knob(0,"Angle","Rotation",-180,180,"°");Knob(0,"Opacity","Opacity",0,100,"%");
  flipX=new CheckBox{Content="Flip horizontal",Foreground=Brushes.White,Margin=new Thickness(0,3,0,6)};
  flipY=new CheckBox{Content="Flip vertical",Foreground=Brushes.White};
  pages[0].Children.Add(flipX);pages[0].Children.Add(flipY);
  Label(1,"Clip effect");look=Options(1,Clip.Looks);
  Knob(1,"Light","Brightness",-100,100,"%");Knob(1,"Contrast","Contrast",0,200,"%");Knob(1,"ColorLevel","Saturation",0,200,"%");
  Label(2,"Transition to the next clip");cut=Options(2,Clip.Cuts);
  Knob(2,"Span","Duration",2,90," fr");
  Label(2,"30 frames = 1 second. Short cuts use the available duration. Missing footage holds the edge frame.");
  Knob(2,"FadeIn","Fade in",0,90," fr");Knob(2,"FadeOut","Fade out",0,90," fr");
  Label(2,"Fades affect this clip only. Choose Cut to remove a transition.");
  Click("Default",()=>{if(sel<0)return;var c=e.Items[sel];var t=new Clip{Start=c.Start,Frames=c.Frames};ReadInspector(t);Text("Status","Defaults loaded. Apply to reset this clip’s visual settings and gain.");});
  Click("Watch",()=>{Apply();if(page==2&&sel+1<e.Items.Count&&e.Items[sel].Transition!=0)seek.Value=Math.Max(0,Offset(sel+1)-e.CutFrames(sel)-10);else seek.Value=Offset(sel);Play();});
  ShowTab(0);
 }
 void ReadInspector(Clip c){
  foreach(var k in knobs)k.Value.Value=(int)typeof(Clip).GetField(k.Key).GetValue(c);
  flipX.IsChecked=c.FlipX;flipY.IsChecked=c.FlipY;
  cut.SelectedIndex=c.Transition;look.SelectedIndex=c.Effect;
  bool next=sel>=0&&sel+1<e.Items.Count;
  cut.IsEnabled=next;knobs["Span"].IsEnabled=next;
  Text("Boundary",next?"Next  /  "+e.Items[sel+1].Name:"Add a following clip to enable transitions.");
  Box("Start").Text=Media.Sec(c.Start);Box("Length").Text=Media.Sec(c.Frames);Box("Gain").Text=c.Gain.ToString();
 }
 void UpdateClip(Clip c){
  foreach(var k in knobs)typeof(Clip).GetField(k.Key).SetValue(c,(int)k.Value.Value);
  c.FlipX=flipX.IsChecked==true;c.FlipY=flipY.IsChecked==true;
  c.Effect=look.SelectedIndex;c.Transition=cut.SelectedIndex;
  c.CheckVisual();
 }
}

