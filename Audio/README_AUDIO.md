# Audio Slots (Optional, Free Only)

No audio files are required to compile or play the prototype. When adding sound later, keep files lightweight (compressed `.ogg` or `.wav` mono) for Android/iOS:

- `energy_tag.ogg` — Short fictional pulse sound triggered by `EnergyTagger.OnTagFired`.
- `hit_confirm.ogg` — Soft tick when `OnTagFired(true)` hits an opponent.
- `ui_click.ogg` — Subtle menu button click.

Volume is already controlled globally by `SettingsPanelUI` via `AudioListener.volume`.
