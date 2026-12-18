# Development build 0.1

Local smoke test passed with exit code 0. All PRD IDs remain pending full acceptance.

- R03, R05–R08 and R15 partially exercised by synthetic media probing, splitting and JSON round trip. Real file picker, history and saved-session reopening require manual checks.
- R12, R13, R16 and W01 partially exercised by rendering synthetic footage with title and music to proxy and 1080p MP4. Tested audio presence, duration, decoding, replacing a generated test destination, still picture and silent video. Visual quality, precise sync, cancellation and Windows playback remain unverified.
- R17 offscreen WPF layout tested at 1280 × 760. Verify real display scaling, keyboard access and smaller windows.
- W02–W07 remain open. No installer, clean-machine validation or public release. Do not distribute the prototype.

## 0.2 Inspector and visual rendering

The local automated test passed four transition pixel checks at preview resolution, rendered all seven presets, checked sequence duration, tested the WPF Inspector apply and history logic offscreen, and rendered a transformed dissolve at 1080p with audio. Interactive playback, real footage, subjective quality and color matching remain unverified.
