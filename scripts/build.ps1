$ErrorActionPreference='Stop'
Set-Location (Split-Path $PSScriptRoot)
$fx="$env:windir\Microsoft.NET\Framework64\v4.0.30319"
New-Item -ItemType Directory -Path releases -Force | Out-Null
if (!(Test-Path node_modules\@ffmpeg-installer\win32-x64\ffmpeg.exe)) {
 npm.cmd ci --ignore-scripts --no-audit --no-fund
 if($LASTEXITCODE){throw 'Dependency install failed'}
}
foreach($tool in 'ffmpeg','ffprobe'){Copy-Item "node_modules\@$tool-installer\win32-x64\$tool.exe" releases -Force}
& "$fx\csc.exe" /nologo /target:winexe /platform:x64 /optimize+ /out:releases\VideoEditor.exe /resource:src\Editor.xaml,Editor.xaml /r:System.Web.Extensions.dll /r:System.Xaml.dll "/r:$fx\WPF\WindowsBase.dll" "/r:$fx\WPF\PresentationCore.dll" "/r:$fx\WPF\PresentationFramework.dll" src\*.cs tests\*.cs
if($LASTEXITCODE){throw 'Compilation failed'}
