# Video Editor 0.2 — local development build

Double-click releases/VideoEditor.exe. Leave ffmpeg.exe and ffprobe.exe in the same folder. Use trusted local files only. This unsigned prototype uses older FFmpeg utilities for feasibility testing. Replace them with maintained, reviewed builds and complete redistribution and license review before distribution.

1. Import a short MP4 or JPEG/PNG. Imported files are appended in order. Click a bin thumbnail to append another instance.
2. Click a timeline clip to select it and set the playhead. Use Earlier, Later, Split and Remove. In point and duration use seconds with a decimal point. Timing / Title contains timing and volume. Apply commits both timing and gain.
3. Enter a short title and press Set title. Clear it and press Set title to remove it. Music starts at zero at reduced gain and plays once.
4. Press Play to prepare the 432p proxy. Before preparation the viewer shows the selected source thumbnail. Space toggles playback outside text fields. Each edit invalidates the proxy. Cancel stops preparation or export.
5. Save with Ctrl+S. Keep source paths unchanged. Ctrl+Z and Ctrl+Y navigate edit history. Save before closing. There is no recovery yet.
6. Export MP4 produces 1920 × 1080 at 30 fps with H.264 and stereo AAC. Use short test clips and allow temporary disk space for intermediate renders.

## Development

From this folder run scripts/build.ps1 in PowerShell. The Windows .NET Framework 4.x compiler builds WPF with embedded XAML. npm ci restores pinned utilities if absent. Close the editor before rebuilding.

Run the smoke test from the repository root in PowerShell.

    (Start-Process .\releases\VideoEditor.exe -ArgumentList '--test' -WindowStyle Hidden -Wait -PassThru).ExitCode

Zero indicates success. Failure details go to the Windows temporary folder in VideoEditor-startup.log. The test uses generated media and clears its own temporary directory.


## Inspector workflow

Select a video block in V1. Switch between the four Inspector tabs and press Apply before selecting a different clip. Apply updates the clip still. Try ▶ commits and prepares playback, starting just before a chosen cut in the Transitions tab. Ctrl+Z undoes an applied change. Reset loads visual defaults and 100% gain. Press Apply to commit the reset.

- Transform adjusts scale, position in percent of canvas, rotation, opacity over black, and flips.
- Effects selects a single preset plus brightness, contrast and saturation. Choose Original to clear the preset.
- Transitions applies a dissolve, horizontal or vertical wipe, or dip to black from this clip into its next neighbor. Select the earlier clip. The transition follows that clip if moved. The duration is in frames at 30 fps and limited by both clip lengths. At least two frames on each side are required. When spare footage is unavailable, a boundary frame is held. Audio remains a straight cut. Fade in and out apply to individual clips.
- Timing / Title retains timing, gain and the separate Set title command.

Use the new build to reopen saved projects. Previous builds ignore new settings and can discard them on save.
