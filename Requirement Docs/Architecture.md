# M0 engineering notes

The prototype uses Windows x64 WPF on .NET Framework because the existing computer includes that compiler. Editor.xaml defines the visual tree. App.cs binds controls, snapshots history and drives WPF MediaElement. Media.cs owns the edit model, JSON serialization, probing and rendering. FFmpeg normalizes clips into temporary H.264 and PCM segments, concatenates them and optionally mixes music. The same routine creates previews and exports. This approach favors testing render consistency over interactive speed.

Before production, evaluate a supported .NET SDK, current FFmpeg builds and licensing, a bounded real-time decoder, incremental caching and a timeline model supporting independent tracks. Add source relinking, atomic recovery, editable overlays, more transport controls, export settings and installer testing. Never treat the current .vedproj schema as final.
