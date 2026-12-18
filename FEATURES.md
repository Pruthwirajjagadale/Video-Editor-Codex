# Video Editor for Windows
Product requirements • Draft 0.1 • Planning only

## Development brief

Build a Windows desktop application that lets a person assemble local media on a multitrack timeline, preview edits, save a project and export a finished video. Deliver a Windows executable. Keep project files, development documents, source and release artifacts under the Video-Editor-Codex project root during development.

Only the Windows desktop target and eventual .exe delivery are confirmed product requirements. The scope and priorities below are proposals. Finalize scope before implementation. Each ID describes a capability that can be selected independently subject to its dependencies. No framework, media engine, AI provider or commercial license has been selected.

## Release 1 user journey

Open the editor without signing in, create a project, import footage, arrange clips and music, add a title, preview, save, reopen and export a playable MP4. The entire journey should work offline. Preserve original media and add no watermark.

## Inputs and outputs

| Input | Proposed behavior |
|---|---|
| Project | Choose name, save location, width, height, frame rate and background color. Offer match-first-video, 1920×1080 landscape, 1080×1920 portrait and 1080×1080 square. Confirm changes to existing sequences. |
| Video | First test MP4 with H.264 video and AAC audio, including silent clips, phone rotation metadata and variable frame rates. Inspect streams before import. Identify unsupported streams by filename and suggest conversion. |
| Audio | Accept PCM WAV, MP3 and AAC in M4A. Support mono and stereo. Keep audio synchronized when source and project rates differ. |
| Still images | Accept JPEG and PNG including transparency. Start at five seconds per image and allow duration edits. |
| Editing commands | Accept mouse, keyboard, drag and drop and numeric property entry. Apply commands to the visible selection. Disable operations on locked tracks. |
| Text | Accept Unicode text, line breaks, installed fonts, size, color, alignment, position and duration. Warn when fonts are missing. |
| Project file | Store a versioned edit description with media references, sequence settings, tracks, clip timing, properties, titles and export preferences. Try relative paths when folders move. |
| Export | Choose destination, filename, range, dimensions, frame rate, quality or bitrate and audio settings. Default to the sequence settings and MP4 with H.264 and AAC. Confirm overwrites. |
| Later inputs | Add MOV, MKV, WebM, HEVC, AV1, GIF, SVG, image sequences, subtitles, LUTs, microphone, camera, screen capture and optional AI prompts as corresponding features ship. Publish tested container and codec combinations. |

## Release 1 requirements

| ID | Capability | Acceptance criterion |
|---|---|---|
| R01 | Project dashboard | Create, open, save, Save As, duplicate and reopen recent projects. Prompt on closing unsaved edits. A duplicate can be edited independently. |
| R02 | Recovery | Write rotating autosaves separately from manual saves. After an interrupted session offer a dated recovery copy and preserve the last manual save. |
| R03 | Media bin | Import multiple files or a folder by picker or drop. Display thumbnails, duration, resolution, frame rate and audio details. Search, sort, organize into bins and flag duplicates. Report failures individually. |
| R04 | Missing media | Keep placeholders with original timing. Relink files or a moved folder, verify matches and prevent accidental export with unresolved media in the selected range. |
| R05 | Timeline | Add, rename, reorder and remove video and audio tracks. Stack overlays above base footage. Lock, hide, mute and solo relevant tracks. Allow gaps and overlapping layers. |
| R06 | Cutting | Move, split at playhead, trim either end, copy, paste, duplicate and delete. Ordinary deletion leaves a gap. Ripple deletion closes the selected gap and respects locks. Block conflicting edits with a reason. |
| R07 | Precision | Zoom around the playhead, scroll, snap to edges and markers, toggle snapping, set in/out points and step one frame. Show timecode and selection duration. |
| R08 | Linked media | Move and trim linked picture and sound together. Allow unlink, relink and detach. Warn when linked items drift out of sync. |
| R09 | Preview | Play, pause, seek, loop a range, switch full screen, show guides and capture a frame. Reduced preview resolution must leave final export quality unchanged. |
| R10 | Picture | Set position, scale, rotation, crop, flip, opacity and fit/fill. Reset individual properties. Create picture-in-picture with a transparent overlay. |
| R11 | Timing | Set constant speed, freeze a frame and change still duration. Update displayed duration and linked audio timing after speed changes. |
| R12 | Titles | Edit text on the preview, set styling and background, move and resize it and trim its timeline span. Render the title only during that span. |
| R13 | Sound | Draw waveforms, adjust clip and track gain, fade in/out, mute and show stereo peak meters with clipping warnings. Mix audible tracks into export. |
| R14 | Basic finishing | Apply adjustable fades, cross dissolves, brightness, contrast and saturation. Explain when a transition needs more source footage. |
| R15 | History | Undo and redo timeline and property changes. Treat a continuous drag as one operation. Saving and reopening must reproduce the saved edit. |
| R16 | Export | Render full sequence or marked range. Show progress, elapsed time, estimate and cancel. Check space and write permissions. Preserve any existing destination on failure or cancellation. |
| R17 | Workspace | Use a media bin, preview, property inspector and timeline with resizable panels. Provide keyboard shortcuts, focus indicators, tooltips, scaling support and reset layout. |
| R18 | Performance | Allow preview quality and cache location changes. Use supported hardware acceleration with software fallback. Clearing generated cache must preserve projects and sources. |
| R19 | Preferences | Persist project defaults, autosave interval, playback device, shortcuts, theme and export presets across launches. Provide reset to defaults. |
| R20 | Diagnostics | Show actionable errors for corrupt media, unavailable devices, low disk space and failed renders. Offer local diagnostic logs with private paths redacted before sharing. |

## Future feature catalog

Each row defines the intended result for a later milestone. Move individual items into a release only after reviewing feasibility and test coverage.

### Release 2 • Creative editing

| ID | Feature | Intended result |
|---|---|---|
| C01 | Project organization | Manage multiple sequences in tabs, templates, snapshots and version history. Collect referenced media into a portable copy that opens after moving it. |
| C02 | Library | Add tags, favorites, hover previews, smart filters and cross-project assets. Generate proxies in the background and switch back to originals for final rendering. |
| C03 | Advanced trimming | Add razor, roll, slip, slide, ripple trim, gap detection, grouping, color labels, track heights, marker notes and nested clips. Prevent circular nesting. |
| C04 | Monitoring | Add source and program monitors, variable shuttle playback, before/after views, dropped-frame counts and external display output. |
| C05 | Motion | Animate transform, opacity, audio and effect parameters with keyframes, easing, Bézier curves and motion paths. Copy keys, loop animations, parent layers and save presets. |
| C06 | Retiming and layout | Add reverse, speed ramps, pitch preservation, stabilization, motion blur, anchor points, perspective, split screens and blurred backgrounds. |
| C07 | Transitions | Preview and customize wipes, slides, zooms, blur, glitch, light leaks and 3D transitions. Save easing and duration presets and apply to multiple cuts. |
| C08 | Compositing | Stack, reorder and bypass effects. Add adjustment layers, blend modes, chroma key and inverted or feathered masks. Include blur, sharpen, glow, shadow, grain, vignette, shake, distortion, pixelation and vintage looks. |
| C09 | Color | Add exposure, temperature, tint, highlights, shadows, black/white levels, wheels, curves, HSL, selective color, LUT import, shot matching, histogram, waveform and vectorscope. |
| C10 | Graphics | Add animated titles, lower thirds, scrolling credits, typewriter effects, text paths, outlines, gradients, shapes, arrows, stickers and reusable brand kits. |
| C11 | Captions | Create and time cues, flag overlaps, style captions, control wrapping and animate word highlights. Import/export SRT, VTT and ASS with warnings for unsupported styling. Offer burn-in or sidecar output. |
| C12 | Audio studio | Add mixer, pan, EQ, compressor, limiter, normalization, loudness meters, pitch, ducking, noise and reverb reduction, waveform sync, beat markers and voice-over recording. |
| C13 | Capture | Select display, window or region, webcam, microphone and system audio. Provide countdown, visible recording status, pause, stop, cursor/click emphasis and optional keystroke display. Import takes as separate tracks. |
| C14 | Assets | Browse music, sound effects, stock media, overlays, filters, templates and downloadable packs. Record author, license, attribution and permitted use for each bundled asset. |
| C15 | Delivery | Queue background and batch renders, individual clips, audio-only, GIF, image sequences and transparent output. Add MOV, MKV, WebM, AVI, HEVC, AV1 and intermediate codecs where supported. Validate alpha and resolution combinations through 4K and 8K. |
| C16 | Presets | Offer editable 16:9, 9:16, 4:5, 1:1 and 2.39:1 presets with crop preview, file-size estimate and completion notifications. |
| C17 | Workspace and speed | Add dockable panels, multi-monitor layouts, saved workspaces, command search, onboarding, simple and advanced views, pre-rendering, resource meters, cache budgets and cleanup. |

### Release 3 • Optional AI and automation

| ID | Feature | Intended result |
|---|---|---|
| A01 | Transcription | Generate editable multilingual, speaker-labeled captions with word timings. Search speech and map transcript selections to timeline ranges. |
| A02 | Smart cuts | Detect pauses, filler words, scene changes and suggested cuts. Preview the proposed removals and apply them as one reversible edit. |
| A03 | Short videos | Suggest highlights from long footage, create separate short sequences, reframe tracked subjects and align cuts to music beats. |
| A04 | Subject tools | Track objects and faces, blur identities, isolate subjects, replace backgrounds, remove objects and refine masks manually. Allow frame-by-frame inspection. |
| A05 | Enhancement | Compare upscaling, frame interpolation, automatic color correction and voice cleanup against the source before applying. |
| A06 | Language tools | Translate captions, generate narration and create dubbed tracks with authorized voices. Preserve the original track. |
| A07 | Search and assistant | Find footage by description, suggest thumbnails and convert text instructions into a reviewable list of editing commands. Require confirmation before applying the list. |
| A08 | AI controls | Show model size, hardware needs, processing location, progress and cancellation. Require opt-in before uploading media. Keep manual editing available without models or internet. |

### Release 4 • Professional workflows

| ID | Feature | Intended result |
|---|---|---|
| P01 | Multicam | Align angles by timecode or audio, switch angles during playback and refine cuts while preserving master audio. |
| P02 | Advanced finishing | Add rotoscoping, HDR color management, professional monitoring and 360-degree editing with an explicit output color space. |
| P03 | Extensions | Support versioned effects, VST audio plugins, macros, scripts and batch jobs. Allow startup with third-party extensions disabled. |
| P04 | Interchange | Import and export supported XML, EDL, AAF and OpenTimelineIO timelines. Report unsupported effects, timing changes and missing references. |
| P05 | Collaboration | Add optional project sharing, timestamped comments, comparisons, cloud backup, sync and conflict recovery. Keep private local projects separate. |
| P06 | Administration | Import/export preferences, manage language and privacy settings and offer user-controlled application updates. |

## Windows executable delivery

Proposed baseline is Windows 11 x64. Confirm the target machine and other Windows versions before selecting dependencies. The installed application and the installer serve different purposes.

| ID | Deliverable | Release check |
|---|---|---|
| W01 | VideoEditor.exe | Launch the desktop editor from Start or Explorer as a standard user. No development tools, terminal commands or separately installed media utilities should be required. |
| W02 | VideoEditor-Setup.exe | Provide one downloadable offline installer containing the application and required redistributable components. Register a Start menu shortcut and uninstall entry. A portable single-file application is a separate option. |
| W03 | Local storage | Install binaries separately from writable settings, cache, backups and user-selected project locations. Support spaces and Unicode paths. |
| W04 | Compatibility | Test with and without hardware encoding. Check available GPU capabilities at runtime and expose a software option. Document tested OS, CPU, GPU, memory, driver and disk requirements. |
| W05 | Release integrity | Assign version, icon and publisher metadata. Review redistribution terms for codecs, runtimes, fonts, models and assets. Include required notices. Plan signing and timestamping of installer and executable before public distribution. |
| W06 | Upgrade and removal | Test clean installation, upgrade, repair and uninstall. Preserve user projects, source footage and exports. Back up a project before a format migration. |
| W07 | Build reproducibility | Record dependency versions, build instructions and packaging settings. Produce versioned release artifacts and checksums. Verify on a clean Windows machine without a developer environment. |

## First release verification scenario

1. Install offline on a clean target PC and launch from Start. Create a 1080p 30 fps project in a folder containing spaces and Unicode characters.
2. Import two phone clips, a transparent PNG, a music track and one deliberately invalid file. Verify that valid media remains available after the error.
3. Assemble a 60-second edit. Split and trim linked clips, add a dissolve, overlay the logo, show a five-second title and fade the music. Undo and redo the last edit.
4. Save and reopen. Compare title timing, clip positions, preview frames and mix. Move one source, relink it and confirm the edit remains intact.
5. Test recovery on a disposable project after an interrupted session. Confirm both the last manual save and recovery copy are available.
6. Cancel an export over an existing file and verify that file is unchanged. Export again to a new MP4 and play it in an independent player. Check dimensions, duration within one frame, title boundaries and audio sync at the start and end.
7. Repeat export with software encoding. Record playback drops, seek latency, peak memory and render time on the target PC before setting performance thresholds.
8. Upgrade and uninstall. Verify original media, projects and rendered files remain accessible.

## Decisions still open

- Primary editing workflow and must-have features for the first release.
- Target Windows versions, processor architecture, RAM, GPU, storage and representative source footage.
- Whether a portable standalone executable is required in addition to the proposed installer.
- Personal use or public distribution, product name, publisher and signing arrangements.
- Offline-only or optional cloud features, AI priorities and budget for licensed components.
