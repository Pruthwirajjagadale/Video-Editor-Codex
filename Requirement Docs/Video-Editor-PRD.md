# Windows Video Editor | Product requirements and engineering specification

**Version 0.3 • Draft for review • Implementation has not started**

| Field | Decision |
|---|---|
| Product owner | Project owner |
| Implementation audience | Codex and future maintainers |
| Source | [FEATURES.md](../FEATURES.md), draft 0.1. All 58 requirements are reproduced below. |
| Confirmed | Windows desktop video editing, a modern green-to-cobalt-blue gradient theme, eventual .exe distribution and project materials under Desktop/Video-Editor-Codex. Finalize features before building. |
| Proposed baseline | Windows 11 x64, offline single-user editing, one sequence per project, SDR output, an installed executable and an offline installer. |
| Change control | Record owner decisions in section 12 and update affected IDs, tests and version together. Resolve conflicts with the owner before changing scope. |

## 1. Product outcome

A creator can assemble phone footage, music, a logo and titles into a finished video on a Windows PC. They can interrupt a session, recover edits and export a file that plays independently of the editor. The editor never modifies source media. Local editing requires no account, network connection, subscription or watermark.

**First release success** means a standard Windows user can complete the reference edit in section 10 on a clean machine, reopen it with the same timing and appearance, survive an interrupted save and export through the software path. All R and W requirements must have recorded evidence. Hardware paths must pass on each configuration advertised as supported.

**Scope boundary.** The first release includes R01–R20 and W01–W07. C, A and P items describe the later backlog. Keep their future data needs in mind without adding placeholder buttons, cloud services or plugin execution to the first release. No portable single-file guarantee, public launch or particular framework has been approved.

## 2. Instructions for Codex

1. Use the Desktop project folder as the repository root. Read this document and the feature inventory before each milestone. Preserve unrelated files and user edits.
2. Wait for product scope approval before implementation. Start with M0 once authorized. Select a stack from measured prototype results and record the rationale in Requirement Docs/Architecture.md.
3. Implement one testable milestone at a time. Reference requirement IDs in tests and changes. Keep the application runnable at every milestone. Use generated or licensed fixtures and keep personal footage outside version control.
4. Maintain Requirement Docs/Verification.md with requirement ID, build, machine, test, expected and actual results, evidence path and status. Use Pending, Pass, Fail or Blocked. Document skipped hardware tests explicitly.
5. Keep application code in src/, automated checks in tests/, build scripts in scripts/, packaging in installer/, disposable output in build/ and distributable artifacts in releases/. Create these directories when needed.
6. At each milestone report completed IDs, commands run, evidence, defects and next dependencies. Never mark a feature complete based only on visible controls or successful compilation.

## 3. User workflow and interface

| Surface | Primary interaction | Empty, busy and error states |
|---|---|---|
| Home | New, Open, Recent, Recover. New asks for location and preset. | Missing recent files offer Locate or Remove from list. Recovery shows timestamps and opens a copy. |
| Media panel, left | Drop files, select a bin, search, inspect metadata and drag to a track. | Empty panel shows Import. Pending items display progress. A failed item offers details and retry. |
| Preview, center | Play, step, scrub, adjust overlays and choose playback quality. | Empty frames display the sequence background. Missing video displays a labeled placeholder. |
| Inspector, right | Edit selected clip properties numerically or on canvas. | With no selection show sequence settings. Invalid values retain the previous value with an inline explanation. |
| Timeline, bottom | Stack tracks, trim edges, split at playhead, select ranges and arrange linked media. | Locked tracks disable edits. Show a proposed drop position and reject invalid collisions before committing. |
| Export | Review range, destination, format, audio and estimated size. | Preflight lists blocking issues. Running jobs show progress and cancel. Success offers Open folder. |

Proposed default shortcuts include Ctrl+N/O/S for new/open/save, Ctrl+Shift+S for Save As, Space for playback, arrows for frame steps, I/O for range boundaries, Ctrl+B for split, Delete for a gap, Shift+Delete for ripple, Ctrl+Z/Y for undo/redo and Ctrl+E for export. Text entry takes priority over timeline commands. Detect shortcut conflicts and allow reset. Provide visible focus, accessible names and keyboard access to core controls. Test at 100%, 150% and 200% scaling.

### 3.1 Editor appearance

![Editor concept with media on the left, a coastal preview in the center, Transform controls on the right and three timeline tracks below](Editor-Concept.png)

**Figure 1.** Proposed Windows workspace. The selected video clip drives the Transform panel. The white playhead crosses the title, picture and audio at the same moment. The footage and project name are illustrative.

**R17 visual requirements.** Use a modern green-to-cobalt-blue gradient as the editor’s signature. The proposed default is a dark workspace with neutral surfaces. Keep the preview, thumbnails, scopes and exported frames free of interface tint. The specifications below take precedence over illustrative details in Figure 1.

| Visual element | Implementation guidance |
|---|---|
| Gradient | Interpolate horizontally from emerald green #18E58A at the left edge to cobalt blue #0047AB at the right. Use the full gradient on the app mark, active tab underline and primary action border. |
| Primary actions | Use the gradient on New Project, Export and Start Export. Put white text and icons on a solid #17212D inset with a 2 px gradient border to preserve contrast across both ends. Keep secondary actions neutral. |
| Surfaces | Use #121416 for the canvas, #1C1F22 for panels and #292D31 for raised fields. Set primary text to #F5F7FA and secondary text to #B9C3CF. |
| Type and spacing | Use Segoe UI at 14 px for controls, 16 px semibold for panel headings and tabular digits for timecodes. Use an 8 px spacing grid, 6 px corner radii and thin dividers. All sizes are device-independent. |
| Selection | Show a 2 px mint outline and trim handles on the selected clip. Pair active tab underlines with bold labels. Use a white playhead with a dark edge and a triangular head. |
| Track identity | Distinguish titles, video and audio by track names and icons as well as purple title strips, video thumbnails and teal waveforms. Keep clip labels readable on a dark backing. |

### 3.2 Interaction and visual acceptance

- Keep Export in the upper right and the timeline across the full width. At 1440 × 900 logical pixels, start with side panels near 24% and 22% of the width and the timeline near one third of the height. Let the user resize each region.
- On narrow windows, collapse side panels into labeled toggles before shrinking the preview further. Keep playback, timeline navigation and Export reachable. Restore the previous layout when space returns.
- On hover, lighten the control surface. On press, darken it. Use a separate visible keyboard focus ring. Explain disabled actions and pair errors with text and an icon. Respect Windows contrast themes by replacing decorative gradients with system colors.
- For T07, compare Home, Editor and Export against these rules at 100%, 150% and 200% display scaling. Verify normal text contrast of at least 4.5:1 and control boundaries and focus indicators of at least 3:1 against adjacent colors. Verify keyboard focus, selection and errors remain identifiable in grayscale.
- In the reference project, toggle the interface theme and compare the same paused frame and exported frame with matching render settings. Interface colors must never enter the media render graph.

## 4. Media contract and release requirements

### Inputs and outputs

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

### Release 1 requirements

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

## 5. Editing behavior and data model

### 5.1 Time and compositing

- Store sequence time as integer frame positions and a rational frame rate. Offer 24, 25, 30, 50 and 60 fps plus 24000/1001, 30000/1001 and 60000/1001. Display non-drop frame counts with the rate clearly labeled. Use actual media timestamps for variable-rate sources.
- Represent every interval as [start, end). A clip starting at 10 and ending at 40 occupies 30 frames. Splitting at 25 creates [10,25) and [25,40). Reject zero-length pieces. An Out command includes the displayed frame by storing its successor.
- Convert each absolute boundary to the nearest audio sample at 48 kHz using rational arithmetic. A span receives the difference between its boundary sample indices. Avoid accumulating rounded per-frame durations. Account for encoder delay during verification.
- Apply orientation metadata once, then crop, color adjustments, scale, flip, rotation about center, translation and opacity. Composite lower tracks first, with upper tracks drawn over them. Use consistent alpha handling for PNG and text. Mix audible audio separately. Empty regions produce background and silence.
- Use SDR Rec.709 for the first export profile. Honor declared source color range and matrix. Flag unsupported HDR input before insertion. Default fit preserves the full picture. Fill centers and crops excess. Preview quality changes sampling resolution only.
- Default speed is 1×. Proposed positive range is 0.25× to 4×. Map timeline elapsed time to source time using the speed ratio. Keep linked audio aligned and disclose pitch changes. A freeze creates a still of the selected frame with no repeated audio.

### 5.2 Editing invariants

| Operation | Result |
|---|---|
| Move or trim | Snap to nearby boundaries when enabled. Reject negative starts, source overruns and same-track overlaps except declared transitions. A trim changes the source boundary without moving other clips. |
| Linked edit | Validate all affected tracks before applying. A lock on any affected member rejects the entire action. Unlink preserves timing. Relink records the chosen sync offset. |
| Delete | Remove selected instances only. Removing a referenced bin item requires resolving its timeline uses. No operation deletes source files. |
| Ripple | For one contiguous selection, remove its interval and shift downstream clips on participating tracks by that duration. Reject if another clip crosses the removed interval, a lock blocks movement or linked tracks would drift. Show affected tracks first. |
| Dissolve | Attach to the shared cut between adjacent clips. For N frames require floor(N/2) frames of incoming pre-roll and the remaining outgoing post-roll. Offer a shorter valid duration if handles are insufficient. Preserve sequence duration. |
| Undo | Treat one user intent, including linked changes, as one command. Redo is cleared by a new edit. Track unsaved changes relative to the saved revision. History may reset on reopen. |

### 5.3 Proposed project format

Use a versioned UTF-8 JSON document with extension .vedproj. Store original media by reference. Never embed executable commands, access tokens or generated cache files. The fields below describe the logical contract, independent of UI technology.

| Record | Required information |
|---|---|
| Project | Schema version, stable project ID, name, revision, timestamps, bins, assets, sequence and export defaults |
| Asset | ID, kind, original and project-relative paths, file size, modification time, fingerprint, stream metadata, orientation, duration and time base |
| Sequence | ID, dimensions, frame-rate numerator and denominator, audio rate, color profile, background, ordered tracks, markers and optional export range |
| Track | ID, type, name, order, lock, visibility, mute, solo, gain and ordered clip IDs |
| Clip | ID, track and asset or generator ID, stream index, timeline start and duration, source start timestamp, speed ratio, link group, sync offset, effects, transform and audio settings |
| Title or still | Content or asset reference, style, font identity, canvas coordinates and explicit duration |
| Transition | Type, participating clip IDs, cut position, duration and parameters |

Validate references, finite numbers, bounds and schema version before replacing the active session. Reject unsupported newer versions without overwriting them. Migrate older versions on a copy with a backup. Resolve relative paths first, then original paths. Require confirmation for changed fingerprints. Distinguish unavailable media from a corrupt project.

### 5.4 Saving, recovery and storage

Write to a unique sibling temporary file, flush, validate and replace the destination atomically where supported. Keep the previous valid file if replacement fails. Save As rebases relative paths. Duplicate assigns a separate project ID. Autosave dirty projects every two minutes by default and retain ten validated revisions per project, including unnamed sessions. Recovery never overwrites the last manual save automatically.

Store runtime settings, recovery copies, diagnostic logs and regenerable cache in separate per-user application data directories. Cache keys include asset fingerprint, stream, parameters and engine version. Evict only unused generated data within the configured budget. Never include recovery files in cache cleanup. Project and export destinations remain user controlled.

## 6. Proposed architecture and interfaces

Use a desktop UI with a UI-independent editing core and a replaceable media engine. Evaluate a Windows-native .NET/WPF shell and an FFmpeg-based media backend first. This is a candidate for M0. Validate frame access, audio timing, deployment, licensing and preview performance before committing to dependencies.

| Component | Responsibility and interface |
|---|---|
| Desktop shell | Translate gestures into commands. Render read-only state and job events. Never block the UI thread on decoding, scanning or rendering. |
| Editing core | Apply a command against a revision and return a new revision with an inverse operation or a validation error. Keep edit decisions independent from decoder state. |
| Media service | Probe streams, decode at a timestamp, generate thumbnails and waveforms, and return structured per-file errors. Limit concurrency and cancel stale requests. |
| Playback engine | Build a bounded frame queue. Use audio as playback clock when audible, otherwise use a monotonic clock. Discard stale results after a seek. Decode from an earlier keyframe to the requested frame. |
| Render engine | Evaluate the same timeline graph for preview and export. Use full resolution and every output frame during export. Never export preview frame drops. |
| Audio engine | Resample to the project mix rate, apply clip gain, fades and track gain, respect mute/solo, meter peaks and mix in floating point. |
| Persistence | Validate, migrate, save, restore and relink projects. Keep project state separate from machine-specific settings. |
| Job coordinator | Assign job IDs, track progress, enforce cancellation, release handles and report failures. Keep editing responsive during background work. |
| Windows integration | Manage application paths, file dialogs, display scaling, device changes, installation, upgrade and uninstall. |

### Export transaction

1. Capture an immutable revision, selected range and preset. Subsequent edits belong to the next export.
2. Validate media in range, fonts, writable destination, output dimensions, encoder availability and estimated disk space. Prevent writing over sources or project files. Offer explicit substitution for missing fonts.
3. Start with an MP4 profile using H.264, 8-bit 4:2:0 video, sequence frame rate and stereo AAC at 48 kHz. Require even dimensions for this profile. Allow quality or bitrate control. Identify estimates as approximate.
4. Render to a unique temporary output in the destination directory. Report progress by completed timeline duration. If hardware initialization fails, offer software encoding. Restart failed jobs from the beginning.
5. Finalize and probe streams, duration and decodability before committing. Reconfirm replacement if the destination changed during rendering. On cancellation or failure remove only the job's own temporary file and preserve prior output. Return a useful error and retry action.

### Privacy and robustness

Treat projects and media as untrusted data. Limit parsing and decoding resources, validate paths, avoid shell interpolation and disable automatic network retrieval. Do not execute content from a project. Keep logs local and redact sensitive paths by default. Require a deliberate user action for any future upload. Use synthetic fixtures for crash tests.

## 7. Windows executable delivery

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

## 8. Implementation milestones

| Milestone | Scope | Exit evidence |
|---|---|---|
| M0 • Feasibility | W01, W04, W05, W07. Confirm hardware and test the candidate media engine. | On a clean PC, launch a packaged prototype, decode phone footage, seek, mix audio, draw a title and export 60 seconds offline. Record dependency terms, performance, size and architecture decision. |
| M1 • Project shell | R01–R04, R17, R19, R20, W03 | Import a mixed folder, reopen a saved project, recover a dirty session, relink moved footage and retain preferences. |
| M2 • Editing core | R05–R09, R15, R18 | Pass deterministic edit, history, lock, seek, sync and cache tests. Play a two-track sequence. |
| M3 • Finishing | R10–R14 | Match reference frames and audio samples on a transformed, titled and mixed sequence with a transition. |
| M4 • Delivery | R16, W01–W07 | Produce both executables from a documented build. Pass cancellation, fallback, installation, upgrade and removal tests. |
| M5 • Release candidate | All R and W IDs | Execute section 10, review all evidence and publish an internal build manifest, supported format matrix, known limitations and release notes. |

## 9. Verification matrix

For every R and W row, test its acceptance criterion as well as the relevant failure cases below. Keep source hashes before and after destructive-looking operations. Tests must run against disposable copies.

| Test | Coverage | Pass condition |
|---|---|---|
| T01 | R01, R02, R15, W03 | Save, duplicate and reopen Unicode paths. Interrupt a write and simulate a full disk. Previous valid save survives, recovery opens separately and duplicate edits stay isolated. |
| T02 | R03, R04, R20 | Mix valid, corrupt, silent, rotated and variable-rate media. Reject only failures. Relink a moved folder and detect a different file with the same name. Logs omit private paths. |
| T03 | R05–R08, R15 | Split [10,40) at 25, undo and redo. Reject boundary splits and locked linked moves. Verify gap versus ripple behavior and zero partial mutations on rejection. |
| T04 | R09–R12, R14 | Compare preview and decoded export at title start, final visible frame, first absent frame and dissolve midpoint. Verify crop, orientation, alpha, speed and freeze timing. |
| T05 | R08, R11, R13 | Use synchronized flashes and clicks. Check start, midpoint and end over ten minutes at fractional fps. Sync error after decoding stays within one project frame. Verify fades, gain, mute and solo. |
| T06 | R16, R18, W04 | Render a range, cancel over an existing file, disconnect a source and simulate encoder failure. Previous file stays intact. Software retry produces the expected frame count. Cache clearing leaves source hashes unchanged. |
| T07 | R17, R19, R20 | Complete the core workflow by keyboard, change shortcuts, restart, reset layout and remove the audio device during playback. Keep settings consistent and offer a recovery action. |
| T08 | W01–W07 | Install offline on a clean Windows account, run with standard privileges, repair, upgrade and uninstall. Verify version metadata, notices, manifest, dependency availability and retained user data. |

### Proposed performance targets

Establish the reference CPU, GPU, RAM, SSD, OS build and driver versions in M0. Measure release builds plugged into power with the same local fixture. Record cold and warm results separately. These targets are provisional until benchmarked.

| Metric | Proposed threshold and method |
|---|---|
| Launch | Median time to interactive Home at most 5 seconds across five cold launches. |
| Playback | After two seconds of warm-up, drop at most 1% of frames over 60 seconds of 1080p30 H.264 with one title and two audio tracks at full preview quality. |
| Seeking | 95th percentile at most 350 ms from seek request to correct displayed frame across 50 random warm seeks in the same fixture. |
| Cancellation | Acknowledge within 250 ms and release the temporary output within 5 seconds under normal local disk conditions. |
| Stability | Complete 30 minutes of repeated edits, seeks and exports without crashes, unreleased output handles or unbounded queue growth. Record peak memory and throughput. |

## 10. Release acceptance walkthrough


1. Install offline on a clean target PC and launch from Start. Create a 1080p 30 fps project in a folder containing spaces and Unicode characters.
2. Import two phone clips, a transparent PNG, a music track and one deliberately invalid file. Verify that valid media remains available after the error.
3. Assemble a 60-second edit. Split and trim linked clips, add a dissolve, overlay the logo, show a five-second title and fade the music. Undo and redo the last edit.
4. Save and reopen. Compare title timing, clip positions, preview frames and mix. Move one source, relink it and confirm the edit remains intact.
5. Test recovery on a disposable project after an interrupted session. Confirm both the last manual save and recovery copy are available.
6. Cancel an export over an existing file and verify that file is unchanged. Export again to a new MP4 and play it in an independent player. Check dimensions, duration within one frame, title boundaries and audio sync at the start and end.
7. Repeat export with software encoding. Record playback drops, seek latency, peak memory and render time on the target PC before setting performance thresholds.
8. Upgrade and uninstall. Verify original media, projects and rendered files remain accessible.

Use a 30 fps sequence with exactly 1,800 output frames. Place the title on frames [90,240). Check frames 89, 90, 239 and 240. Record the installer hash, test machine, input fixture hashes, output stream details and results in the verification log. Block release for data loss, corrupt output, repeatable crashes in supported workflows or unmet mandatory acceptance checks.

## 11. Later releases

The following original IDs remain reserved. Before implementing a later item, define its supported inputs, failure behavior, performance budget and test fixtures. Creative tools depend on the shared render graph. AI work depends on reversible commands and A08 controls. Collaboration and extensions require separate trust and permission reviews.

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

## 12. Decisions and revision history

| Decision | Working assumption | Resolve by |
|---|---|---|
| D01 • Audience and priorities | Individual creators editing phone footage, tutorials and social videos. R01–R20 form the initial baseline. | Before authorizing M0 |
| D02 • Hardware and operating system | Windows 11 x64 with software fallback. Record actual hardware and representative footage. | M0 |
| D03 • Distribution | Installed VideoEditor.exe plus an offline VideoEditor-Setup.exe. A portable build would require separate validation. | M0 |
| D04 • Technology | Prototype the candidate in section 6. Record alternative choices if benchmarks or redistribution terms rule it out. | M0 exit |
| D05 • Branding and licensing | Working name Video Editor. Confirm publisher, public or personal distribution, dependency budget and signing arrangements. | Before distribution |
| D06 • Online processing | Offline first release. Decide whether later AI processing can use external services. | Before A-series design |

**Revision 0.3** adds the requested green-to-cobalt theme, an editor concept and visual checks for R17 and T07. Exact shades, dark surfaces and dimensions are proposed.

**Revision 0.2** incorporates the 58 IDs from the draft inventory and adds proposed engineering contracts, milestones and verification gates. Owner approval is pending. No implementation or test results are claimed.

