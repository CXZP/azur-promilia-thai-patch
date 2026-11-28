<p align="center">
  <img src="docs/banner.svg" alt="Azur Promilia Thai Patcher" width="100%"/>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/BUILD-3273853-0EA5E9?style=for-the-badge&labelColor=1E293B" alt="Target Build 3273853"/>
  <img src="https://img.shields.io/badge/THAI%20TEXT-REBUILDING-F59E0B?style=for-the-badge&labelColor=1E293B" alt="Thai text: new translation in progress"/>
  <img src="https://img.shields.io/badge/WINDOWS-10%20%2F%2011%20X64-0284C7?style=for-the-badge&labelColor=1E293B" alt="Windows 10/11 x64"/>
  <img src="https://img.shields.io/badge/LICENSE-MIT-8B5CF6?style=for-the-badge&labelColor=1E293B" alt="MIT License"/>
</p>

<p align="center">
  <a href="#status">Status</a> ·
  <a href="#about-this-fork">About this fork</a> ·
  <a href="#optional-mods">Optional Mods</a> ·
  <a href="#safety--recovery">Safety &amp; Recovery</a> ·
  <a href="#building-from-source">Building</a> ·
  <a href="#contributing">Contributing</a> ·
  <a href="#credits">Credits</a>
</p>

---

## ภาษาไทยโดยย่อ

repo นี้คือโค้ดของ **Azur Promilia Thai Patcher** สำหรับเกม Azur Promilia เวอร์ชัน PC ญี่ปุ่น ย้ายมาเป็น fork ของ [CPDD (Lani27/azur-promilia-english-patch)](https://github.com/Lani27/azur-promilia-english-patch)

**ตอนนี้ยังไม่มีคำแปลภาษาไทยใน repo นี้** คำแปลชุดเดิมถอนออกทั้งหมดแล้ว เพราะส่วนหนึ่งมาจากงานของผู้อื่นที่ไม่ได้อนุญาตให้เผยแพร่ ([รายละเอียดใน issue #8 ของ CPDD](https://github.com/Lani27/azur-promilia-english-patch/issues/8)) คำแปลชุดใหม่กำลังแปลจาก blank kit ของ CPDD และจะเพิ่มเข้ามาเมื่อพร้อมเท่านั้น

ตัวแพตช์รุ่นเก่า (v2.2.0–v2.5.0) มีคำแปลชุดที่ถอนออกฝังอยู่ ไม่มีให้ดาวน์โหลดแล้ว หากติดตั้งไว้ ให้กด **คืนค่า JP** ในแพตช์ หรือใช้ **Restore Japanese** ใน CPDD

---

## Status

<p align="center">
  <img src="docs/metrics.svg" alt="Project status" width="100%"/>
</p>

- **Thai text:** none is included. The previous Thai translation was withdrawn after a redistribution report ([Lani27/azur-promilia-english-patch#8](https://github.com/Lani27/azur-promilia-english-patch/issues/8)): part of it was built on someone else's translation without asking them first. Everything built on it is gone from this repository, including the embedded text payload, the Thai news catalog and the Thai wording list for UI graphics.
- **New translation:** being translated from CPDD's blank kit. It will be added only when it is complete and checked. No date is promised.
- **Old releases:** v2.2.0 to v2.5.0 embedded the withdrawn text and are no longer distributed. If you installed one, use **คืนค่า JP** (Restore JP) in the patcher, or **Restore Japanese** in CPDD.
- **What works in this source tree:** backup and restore, crash recovery, integrity checks and the optional mods below. Installing Thai text needs a translated mod folder or ZIP that you supply yourself; the built-in Thai package and the CPDD font add-on are disabled until new files exist.

---

## About this fork

This repository is a fork of [Lani27/azur-promilia-english-patch](https://github.com/Lani27/azur-promilia-english-patch) (CPDD). It replaces the earlier standalone repository `CXZP/AzurPromiliaThaiPatcher`.

- `AzurPromiliaThaiPatcher/`, `docs/`, `SECURITY.md` and `LICENSE` are this project's own files.
- `languages.json`, `channel.json` and `android-channel.json` come from upstream unchanged, so the fork can keep syncing. Nothing in this project reads them.
- **CPDD remains the main community patcher.** Use it for English and its hosted languages. This project is not affiliated with or endorsed by CPDD, and CPDD does not distribute Thai.

> [!IMPORTANT]
> This tool works only on a legally installed copy of the Japanese PC client (`AzurPromiliaJP.exe`) that you already own. It does not distribute game executables, decryption keys or game archives. Every file it changes is backed up first with SHA-256 verification and can be restored to stock Japanese.

---

## Optional Mods

Every mod in the **ม็อดเสริม** tab is self-contained and reversible in one click. They work on the stock Japanese client as well as a patched one.

| Category | Mod | Mechanism |
| :--- | :--- | :--- |
| **Motion Sickness** | Disable Motion Blur | In-place sub-bundle toggle (`ast_motion_blur_volume`) |
| **Motion Sickness** | Disable Radial Blur | In-place sub-bundle toggle (`ast_effectpost_volume`, `ast_story_volume`) |
| **Motion Sickness** | Disable Shared Camera Shake | Zeroes all 18 noise amplitudes (`ast_camera6DShake`) |
| **Visual & UI** | Disable TAA | Updates `setting_<UID>_42` and `_36` in `HKCU\Software\YostarJP\AzurPromiliaJP` |
| **Visual & UI** | No Character Fade & Expanded Pitch | Disables character/NPC/mount fade and expands vertical pitch (`-89°..89°`) across all 5 cameras |
| **Visual & UI** | Hide HUD UID | Sets UID label opacity to 0 (`moduleNetworkInfo.prefab`) |
| **Performance** | Async Shaders (DX11) | `d3d11-runtime-async-shader=1` in `boot.config` |
| **Performance** | Lower Shader Wait Budget | `d3d11-runtime-async-shader-wait-budget-ms=2.000000` in `boot.config` |
| **Performance** | Lower GC Max Time Slice | `gc-max-time-slice=1` in `boot.config` |
| **Display** | HDR Display | `hdr-display-enabled=1` in `boot.config` |

The Thai in-game news and the Thai font add-on for CPDD are switched off in this build because their data files were removed. If you enabled either one with an old release, its **remove** button still works and restores the original files.

---

## Using it alongside CPDD

The patcher detects CPDD. It refuses to install Thai files while CPDD has English applied, so the two tools never overwrite each other's backups. Restore Japanese in CPDD first if you want to switch.

---

## Safety & Recovery

- **Automatic SHA-256 backups:** original JP files are hashed and stored in `%LOCALAPPDATA%\AzurPromiliaLangManager\backups\` before any write.
- **Crash-safe journal (`in_progress_journal.json`):** each file's backup metadata is saved before it is modified. If the app closes mid-patch, the next launch offers a one-click **กู้คืนแพตช์ค้าง** (recover interrupted patch).
- **Auto-updater:** checks this repository's GitHub Releases, verifies `SHA256SUMS.txt` when present, replaces the executable and restarts with settings and backups kept. There are no releases yet.
- **Integrity check:** **ตรวจ SHA-256** verifies every patched or original JP file against its expected hash.
- **Non-shifting mod slices:** asset-based mods overwrite only their own sub-bundle slice (never larger than the original) and update only that entry's size, CRC32 and manifest MD5.

---

## Building from Source

### Requirements
- Windows 10 / 11 (x64)
- [.NET 10 SDK](https://dotnet.microsoft.com/download)

### Publish a single-file executable
```powershell
dotnet publish AzurPromiliaThaiPatcher\AzurPromiliaThaiPatcher.csproj `
  -c Release -r win-x64 --no-self-contained -p:PublishSingleFile=true -o publish
```

The `--self-test` command verifies the embedded Thai payload, so it has nothing to check until a new payload is added.

---

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md). In short:

- **Thai translation:** send it straight to [CPDD](https://github.com/Lani27/azur-promilia-english-patch/blob/main/CONTRIBUTING.md), or here first if you'd like it polished. This fork keeps a second version tuned to *try* to display well in the game: nothing cut off or overflowing, the right size and font, and natural wording.
- **Thai UI graphics:** welcome here; CPDD's artwork is English only so far.
- **Patcher bugs and code:** issues and pull requests are welcome.

This is a spare-time project, so replies can be slow and work may pause now and then.

---

## Credits

- **[CPDD — Azur Promilia English Patch](https://github.com/Lani27/azur-promilia-english-patch) (Lani27 and contributors):** the upstream of this fork, the community patcher ecosystem, the translator kits and earlier research identifying the asset targets and configuration fields used by the visual and comfort mods (Motion Blur, Radial Blur, Shared Camera Shake, TAA, Character Fade, Hide HUD UID and DX11 Async Shaders).
- **LY Corporation:** **LINE Seed Sans TH**, under the SIL Open Font License 1.1, used in the patcher's own interface.

---

## License

Code in this repository's `AzurPromiliaThaiPatcher/` folder is licensed under the [MIT License](LICENSE). Fonts are covered by [FONT-LICENSES.md](FONT-LICENSES.md).
Azur Promilia is a trademark of Manjuu Co., Ltd. and Yostar, Inc. This is an unofficial community tool.
