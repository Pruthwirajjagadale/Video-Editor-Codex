using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Input;
using System.Windows.Threading;
using System.Windows.Markup;
using System.Threading.Tasks;
using Microsoft.Win32;
using System.Reflection;
using System.Globalization;
partial class Studio {
 Window win; Edit e=new Edit(); int sel=-1; string file="",saved,preview; bool busy,playing,sync,ready;
 Stack<string> undo=new Stack<string>(),redo=new Stack<string>();
 Dictionary<string,BitmapImage> thumbs=new Dictionary<string,BitmapImage>();
 DispatcherTimer timer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(70)};
 T Get<T>(string n){return (T)win.FindName(n);}
 TextBox Box(string n){return Get<TextBox>(n);}
 void Text(string n,string v){Get<TextBlock>(n).Text=v;}
 MediaElement movie{get{return Get<MediaElement>("Movie");}}
 Slider seek{get{return Get<Slider>("Seek");}}
 void Click(string n,Action a){Get<Button>(n).Click+=(s,b)=>Safe(a);}
 void Safe(Action a){if(busy)return;try{a();}catch(Exception ex){Error(ex);}}
 void Error(Exception ex){Text("Status",ex.Message);MessageBox.Show(win,ex.Message,"Video Editor",MessageBoxButton.OK,MessageBoxImage.Warning);}
 bool Confirm(){return saved==e.Json()||MessageBox.Show(win,"Discard unsaved project changes?","Video Editor",MessageBoxButton.YesNo)==MessageBoxResult.Yes;}
 void Pause(){timer.Stop();playing=false;movie.Pause();Get<Button>("Play").Content="▶  Play";}
 void Reset(){Pause();movie.Close();movie.Source=null;if(preview!=null)try{File.Delete(preview);}catch(IOException){}preview=null;ready=false;}
 void Change(Action a){
  var before=e.Json();a();undo.Push(before);redo.Clear();Reset();Draw();
 }
 void History(Stack<string> from,Stack<string> to){
  if(from.Count==0)return;to.Push(e.Json());e=Edit.Read(from.Pop());Reset();Draw();
 }
 void SetBusy(bool value){foreach(var n in new[]{"Top","Body","Bottom"})Get<UIElement>(n).IsEnabled=!value;Get<Button>("CancelJob").Visibility=value?Visibility.Visible:Visibility.Collapsed;}
 async Task Job(string msg,Action task,Action done){
  busy=true;Media.Cancelled=false;Pause();SetBusy(true);Text("Status",msg);
  try{await Task.Run(task);done();}catch(OperationCanceledException){Text("Status","Cancelled.");}catch(Exception ex){Error(ex);}finally{SetBusy(false);busy=false;}
 }
 async void Import(string[] paths,bool open){
  var added=new List<Clip>();var errors=new List<string>();
  await Job("Reading media…",()=>{
   foreach(var f in paths)try{Media.CheckStop();
    var c=Media.Probe(f);if(!thumbs.ContainsKey(f)){
     var b=new BitmapImage();b.BeginInit();b.CacheOption=BitmapCacheOption.OnLoad;b.UriSource=new Uri(Media.Thumb(c));b.EndInit();b.Freeze();thumbs[f]=b;
    }added.Add(c);
   }catch(OperationCanceledException){throw;}catch(Exception ex){errors.Add(Path.GetFileName(f)+" — "+ex.Message);}
  },()=>{
   if(!open&&added.Count>0)Change(()=>{foreach(var c in added){if(!e.Bin.Any(x=>x.File==c.File))e.Bin.Add(c);e.Items.Add(c.Copy());}sel=e.Items.Count-1;});
   else Draw();
   Text("Status",open?"Project opened":"Imported "+added.Count+" items. Press Play to prepare a preview.");
   if(errors.Count>0)Error(new Exception(String.Join("\n",errors.Take(4))));
  });
 }
 void Save(bool ask){
  var path=file;if(ask||file==""){var d=new SaveFileDialog{Filter="Video Editor|*.vedproj",DefaultExt=".vedproj"};if(d.ShowDialog(win)!=true)return;path=d.FileName;}
  if(!path.EndsWith(".vedproj",StringComparison.OrdinalIgnoreCase))throw new Exception("Choose a .vedproj file.");
  var temp=path+Guid.NewGuid()+".tmp";var json=e.Json();File.WriteAllText(temp,json);Media.Commit(temp,path);file=path;saved=json;Project();Text("Status","Project saved.");
 }
 void Project(){Text("Project",(file==""?"Untitled":Path.GetFileNameWithoutExtension(file))+(saved==e.Json()?"    ✓ Saved":"    • Edited"));}
 void Load(bool open){
  if(!Confirm())return;string path="";var next=new Edit();
  if(open){var d=new OpenFileDialog{Filter="Video Editor|*.vedproj"};if(d.ShowDialog(win)!=true)return;path=d.FileName;next=Edit.Read(File.ReadAllText(path));next.Validate();}
  Reset();e=next;file=path;saved=e.Json();undo.Clear();redo.Clear();sel=0;seek.Value=0;Draw();if(open)Import(e.Bin.Select(c=>c.File).ToArray(),true);
 }
 async void Play(){
  if(playing){Pause();return;}if(e.Total==0)return;
  if(preview==null){
   string path=Path.Combine(Media.Cache,Guid.NewGuid()+".mp4");
   await Job("Preparing 432p preview…",()=>Media.Render(e,path,true),()=>{preview=path;movie.Source=new Uri(path);movie.Play();Text("Status","Opening preview…");});return;
  }
  if(!ready)return;
  if(seek.Value>=e.Total-1)seek.Value=0;
  movie.Position=TimeSpan.FromSeconds(seek.Value/30);movie.Play();playing=true;timer.Start();Get<Button>("Play").Content="Ⅱ  Pause";
 }
 async void Export(){
  if(e.Total==0)return;
  var d=new SaveFileDialog{Filter="MP4 video|*.mp4",FileName="Sequence.mp4"};if(d.ShowDialog(win)!=true)return;
  if(!d.FileName.EndsWith(".mp4",StringComparison.OrdinalIgnoreCase)){Text("Status","Choose an MP4 output.");return;}
  await Job("Rendering 1080p MP4…",()=>Media.Render(e,d.FileName,false),()=>Text("Status","Exported  "+d.FileName));
 }
 int Offset(int n){return e.Items.Take(n).Sum(c=>c.Frames);}
 void Move(int delta){
  int j=sel+delta;if(sel<0||j<0||j>=e.Items.Count)return;
  Change(()=>{var c=e.Items[sel];e.Items.RemoveAt(sel);e.Items.Insert(j,c);sel=j;});
 }
 void Apply(){
  var c=e.Items[sel];int start=checked((int)Math.Round(double.Parse(Box("Start").Text)*30)),frames=checked((int)Math.Round(double.Parse(Box("Length").Text)*30)),gain=int.Parse(Box("Gain").Text);
  if(start<0||frames<1||start>c.Limit-frames||gain<0||gain>200)throw new Exception("Keep the range within "+Media.Sec(c.Limit)+" seconds and volume within 0–200%.");
  var temp=c.Copy();UpdateClip(temp);temp.Start=start;temp.Frames=frames;temp.Gain=gain;
  Change(()=>e.Items[sel]=temp);Text("Status","Applied. Press Play to render your edits.");
 }
 Brush Color(string s){return (Brush)new BrushConverter().ConvertFromString(s);}
 Canvas tracks{get{return Get<Canvas>("Tracks");}}
 Border Tile(double x,double y,double w,double h,string label,string color){
  var t=new TextBlock{Text=label,Foreground=Brushes.White,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(7,0,3,0),TextTrimming=TextTrimming.CharacterEllipsis,FontSize=13};
  var b=new Border{Width=w,Height=h,Background=Color(color),CornerRadius=new CornerRadius(4),Child=t,ClipToBounds=true};
  Canvas.SetLeft(b,x);Canvas.SetTop(b,y);tracks.Children.Add(b);return b;
 }
 Border cursor;double scale;
 string Time(int n){return String.Format("{0:00}:{1:00}:{2:00}",n/1800,n/30%60,n%30);}
 void Tick(){
  Text("Clock",Time((int)seek.Value)+" / "+Time(e.Total));if(cursor!=null)Canvas.SetLeft(cursor,94+seek.Value*scale);
 }
 void Timeline(){
  tracks.Children.Clear();double width=Math.Max(640,win.ActualWidth-75);
  scale=Math.Max(0.35,(width-95)/Math.Max(1,e.Total));tracks.Width=Math.Max(width,95+scale*e.Total);
  Tile(0,25,90,30,"T1   Title","#282D34");Tile(0,59,90,52,"V1   Video","#282D34");Tile(0,115,90,30,"A1   Music","#282D34");
  double full=scale*e.Total;
  if(e.Total>0){
   for(int i=0;i<e.Total;i+=Math.Max(30,(int)Math.Ceiling(90/(scale*30))*30))Tile(94+i*scale,0,89,22,Time(i),"#1C1F22");
   if(e.Title!="")Tile(94,25,full,30,e.Title,"#614295");
   if(e.Music!="")Tile(94,115,full,30,Path.GetFileName(e.Music),"#126359");
  }
  int at=0;
  for(int i=0;i<e.Items.Count;i++){
   int j=i;var c=e.Items[i];var b=Tile(94+at*scale,59,Math.Max(1,c.Frames*scale-2),52,c.Name,"#254759");at+=c.Frames;
   if(thumbs.ContainsKey(c.File)){b.Background=new ImageBrush(thumbs[c.File]){Stretch=Stretch.UniformToFill,Opacity=.45};}
   if(i==sel){b.BorderBrush=Color("#63F4B5");b.BorderThickness=new Thickness(2);}
   b.Cursor=Cursors.Hand;b.MouseLeftButtonDown+=(s,a)=>{var pos=a.GetPosition(tracks);sel=j;seek.Value=(pos.X-94)/scale;Draw();};
  }
  for(int i=0;i+1<e.Items.Count;i++){
   int n=e.CutFrames(i);if(n<2)continue;
   double w=Math.Max(18,n*scale);
   var mark=Tile(94+Offset(i+1)*scale-w/2,85,w,25,"◇ "+Clip.Cuts[e.Items[i].Transition],"#124D96");
   mark.ToolTip=Clip.Cuts[e.Items[i].Transition]+" · "+n+" frames";int j=i;
   mark.MouseLeftButtonDown+=(s,a)=>{sel=j;Draw();ShowTab(2);};
  }
  cursor=Tile(94,1,2,146,"","#FFFFFF");cursor.IsHitTestVisible=false;Tick();
 }
 void Draw(){
  Project();sel=Math.Min(Math.Max(0,sel),e.Items.Count-1);seek.Maximum=e.Total;
  var bin=Get<WrapPanel>("Bin");bin.Children.Clear();
  foreach(var c in e.Bin){
   var panel=new StackPanel();if(thumbs.ContainsKey(c.File))panel.Children.Add(new Image{Source=thumbs[c.File],Width=118,Height=70,Stretch=Stretch.UniformToFill});
   panel.Children.Add(new TextBlock{Text=c.Name,Width=118,TextTrimming=TextTrimming.CharacterEllipsis,FontSize=12});
   var button=new Button{Content=panel,Padding=new Thickness(3),ToolTip="Append "+c.Name};
   button.Click+=(s,a)=>Change(()=>{e.Items.Add(c.Copy());sel=e.Items.Count-1;});bin.Children.Add(button);
  }
  var clip=sel<0?null:e.Items[sel];Text("Selection",clip==null?"No clip selected":clip.Name);
  Get<StackPanel>("Props").IsEnabled=clip!=null;Box("Caption").Text=e.Title;
  Get<FrameworkElement>("Actions").IsEnabled=clip!=null;ReadInspector(clip??new Clip());
  Get<Image>("Still").Source=!ready&&clip!=null&&thumbs.ContainsKey(clip.File)?thumbs[clip.File]:null;
  Text("Hint",clip==null?"Drop footage here to start":"");
  foreach(var n in new[]{"Play","Export","Remove","Split","Left","Right"})Get<Button>(n).IsEnabled=clip!=null;
  Get<Button>("Undo").IsEnabled=undo.Count>0;Get<Button>("Redo").IsEnabled=redo.Count>0;
  Timeline();
 }
 public Studio(){
  win=(Window)XamlReader.Load(Assembly.GetExecutingAssembly().GetManifestResourceStream("Editor.xaml"));
  win.Width=Math.Min(win.Width,SystemParameters.WorkArea.Width);win.Height=Math.Min(win.Height,SystemParameters.WorkArea.Height);
  Get<Button>("CancelJob").Click+=(s,a)=>{Media.Cancelled=true;try{var p=Media.Active;if(p!=null)p.Kill();}catch{}};
  SetupInspector();saved=e.Json();Click("Import",()=>{var d=new OpenFileDialog{Multiselect=true,Filter="Video and pictures|*.mp4;*.mov;*.mkv;*.jpg;*.jpeg;*.png"};if(d.ShowDialog(win)==true)Import(d.FileNames,false);});
  win.Drop+=(s,a)=>{if(!busy&&a.Data.GetDataPresent(DataFormats.FileDrop))Import((string[])a.Data.GetData(DataFormats.FileDrop),false);};
  Click("New",()=>Load(false));Click("Open",()=>Load(true));Click("Save",()=>Save(false));Click("SaveAs",()=>Save(true));
  Click("Undo",()=>History(undo,redo));Click("Redo",()=>History(redo,undo));Click("Apply",ApplyWithStill);
  Click("Left",()=>Move(-1));Click("Right",()=>Move(1));Click("Remove",()=>Change(()=>e.Items.RemoveAt(sel)));
  Click("Split",()=>Change(()=>e.Split(sel,(int)seek.Value-Offset(sel))));
  Click("TitleApply",()=>Change(()=>e.Title=Box("Caption").Text));
  Click("Music",()=>{var d=new OpenFileDialog{Filter="Music|*.wav;*.mp3;*.m4a"};if(d.ShowDialog(win)==true)Change(()=>e.Music=d.FileName);});
  Click("Clear",()=>Change(()=>e.Music=""));Click("Play",Play);Click("Export",Export);Click("Home",()=>seek.Value=0);Click("End",()=>seek.Value=Math.Max(0,e.Total-1));
  seek.ValueChanged+=(s,a)=>{Tick();if(ready&&!sync)movie.Position=TimeSpan.FromSeconds(seek.Value/30);};
  timer.Tick+=(s,a)=>{sync=true;seek.Value=movie.Position.TotalSeconds*30;sync=false;};
  movie.MediaOpened+=(s,a)=>{if(preview==null)return;ready=true;Get<Image>("Still").Source=null;Text("Status","Preview ready");Safe(Play);};
  movie.MediaEnded+=(s,a)=>{Pause();seek.Value=0;};
  movie.MediaFailed+=(s,a)=>{Reset();Text("Status","Windows playback failed. Check media codecs or export the MP4.");};
  win.SizeChanged+=(s,a)=>Timeline();win.Closing+=(s,a)=>{a.Cancel=busy||!Confirm();if(!a.Cancel)Reset();};
  win.PreviewKeyDown+=(s,a)=>{if(busy||Keyboard.FocusedElement is TextBox)return;
   if(Keyboard.Modifiers==ModifierKeys.Control){if(a.Key==Key.S)Safe(()=>Save(false));else if(a.Key==Key.Z)Safe(()=>History(undo,redo));else if(a.Key==Key.Y)Safe(()=>History(redo,undo));else return;}
   else if(a.Key==Key.Space)Safe(Play);else return;a.Handled=true;};
  Draw();Text("Status","Import trusted local footage or drop files into the workspace.");
 }
  void Snapshot(){
  var root=(Grid)win.Content;
  var c=Media.Probe(Path.Combine(Media.Cache,"input.mp4"));
  var b=new BitmapImage(new Uri(Media.Thumb(c)));thumbs[c.File]=b;
  e.Bin.Add(c);e.Items.Add(c.Copy());e.Items.Add(c.Copy());e.Items[0].Transition=1;e.Title="Example";e.Music="music.wav";
  Draw();ShowTab(1);look.SelectedIndex=3;knobs["Zoom"].Value=110;ShowTab(2);cut.SelectedIndex=3;Apply();
  if(e.Items[0].Transition!=3||e.Items[0].Effect!=3||e.Items[0].Zoom!=110)throw new Exception("Inspector apply");
  History(undo,redo);if(e.Items[0].Transition!=1)throw new Exception("Undo");
  History(redo,undo);if(e.Items[0].Transition!=3)throw new Exception("Redo");
  if(!File.Exists(Media.Frame(e.Items[0],15)))throw new Exception("Still preview");
  root.Measure(new Size(1280,760));root.Arrange(new Rect(0,0,1280,760));root.UpdateLayout();
  var img=new RenderTargetBitmap(1280,760,96,96,PixelFormats.Pbgra32);img.Render(root);
  var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(img));
  using(var stream=File.Create(Path.Combine(Media.Cache,"layout.png")))enc.Save(stream);
  if(Environment.GetEnvironmentVariable("VE_LAYOUT_TEST")=="1")File.Copy(Path.Combine(Media.Cache,"layout.png"),Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"layout.png"),true);
 }
 [STAThread] public static void Main(string[] args){
  CultureInfo.DefaultThreadCurrentCulture=CultureInfo.InvariantCulture;
  try{
   var app=new Application();
   if(args.Length>0&&args[0]=="--test"){Check.Run();var ui=new Studio();ui.Snapshot();return;}
   app.Run(new Studio().win);
  }catch(Exception ex){File.WriteAllText(Path.Combine(Path.GetTempPath(),"VideoEditor-startup.log"),ex.ToString());Environment.ExitCode=1;if(args.Length==0)MessageBox.Show(ex.Message);}
  finally{try{if(Directory.Exists(Media.Cache))Directory.Delete(Media.Cache,true);}catch{}}
 }
}




