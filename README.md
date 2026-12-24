# Codex Dragon Boot Pro — Fullscreen DWM-Fusion Boot Animation Launcher

> **Unofficial community desktop customization launcher** for OpenAI Codex (Windows).  
> [中文说明](./README_CN.md) · **Zero modification to official Codex files** · **100% Reversible**

---

![Next-Gen Smoked-Glass FUI Preview](./docs/fui-hud-preview.jpg)

---

## Why Codex Dragon Boot Pro?

- **True Per-Monitor V2 High-DPI Fullscreen (1080p / 2K / 3K / 4K)**: Covers your entire physical screen cleanly under 125%–250% Windows scaling with deep cosmic obsidian `#04060E` framing—**no window offset, no white flash, no early app pop-through**.
- **Seamless DWM Spatial Fusion Handoff**: Uses Windows Desktop Window Manager (`DwmRegisterThumbnail`) to bloom and cross-dissolve your real Codex window smoothly from the animation core into 1:1 pixel alignment.
- **Next-Gen Smoked Frosted-Glass FUI (60fps)**: Real per-frame backdrop-filter frosted glass panels, 16-channel real audio-reactive FFT spectrum with peak-hold dots, dual-trace neural oscilloscope, 36-tick mechanical ring dial, and luxury cinema subtitles.
- **100% Commercial-Safe Open-Source Typography**: All FUI overlays are rendered exclusively with SIL OFL 1.1 fonts (`Space Grotesk`, `Inter`, `JetBrains Mono`, `Libre Bodoni Italic`).
- **Safe & Reversible**: Never patches or modifies official OpenAI Codex binaries. One click to install, one click to restore your original desktop shortcut.

---

## Free Open-Source Launcher vs. Pro Media Pack

| Feature | Free Launcher (This Repo · MIT) | Pro Original CG Pack (Paid) | Custom Commission |
| :--- | :---: | :---: | :---: |
| Fullscreen High-DPI DWM-Fusion Launcher (`src/`) | Included | Included (Pre-built `.exe`) | Included |
| Bring Your Own MP4 Support (`config.json`) | Included | Included | Included |
| Original 1080p 60fps Smoked-Glass FUI + Cinema Subtitles Edition | — | **Included (No Watermark)** | **Custom Name / Voice / Character** |
| Clean Cinema Subtitles Edition + Pure Wallpaper Edition (3-in-1) | — | **Included (High@L4.2)** | **Included** |
| Mastered `-14.5 LUFS` 48kHz Audio + One-Click `.bat` Installer | — | **Included** | **Included** |

### Pro Original Media Pack & Custom Commissions
Want a turnkey 100% original 1080p 60fps Game-CG boot animation pack (zero watermark, mastered `-14.5 LUFS` audio, 3-in-1 editions) or a bespoke custom character / voice / HUD commission?
- Open an **Issue** or **Discussion** in this repository for updates and custom commission inquiries.

---

## Quick Start (Build Free Launcher from Source)

Requirements: Windows 10 / 11 (uses built-in .NET Framework 4.x — zero external SDK required).

```powershell
git clone https://github.com/pundeersuvash1994-prog/codex-dragon-boot-pro.git
cd codex-dragon-boot-pro

# 1. Place your own 1080p MP4 at media\startup_ultimate_hud_60fps.mp4 (or edit config.json)
# 2. Build & run self-test
powershell -ExecutionPolicy Bypass -File .\build.ps1

# 3. Install desktop shortcut (backs up original Codex.lnk automatically)
.\Install-CodexDragonBoot.bat
```

- Press **`Esc`** or click top-right **`Skip Esc`** anytime during playback.
- Run **`Uninstall-Restore.bat`** anytime to restore your original desktop `Codex.lnk`.

---

## License & Legal Notice
- Launcher source code (`src/` and `.ps1`/`.bat` scripts): [MIT License](./LICENSE).
- Paid Pro Media Pack assets: [Commercial Media End-User License](./MEDIA_LICENSE.md).
- Bundled open-source font licenses: [`THIRD_PARTY_LICENSES/`](./THIRD_PARTY_LICENSES/).
- **Disclaimer**: Unofficial community project. Not affiliated with or endorsed by OpenAI.
