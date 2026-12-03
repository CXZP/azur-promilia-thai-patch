<p align="center">
  <img src="docs/banner.svg" alt="Azur Promilia Thai Patcher" width="100%"/>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/CONTENT-3330236-0EA5E9?style=for-the-badge&labelColor=1E293B" alt="Target Content 3330236"/>
  <img src="https://img.shields.io/badge/RELEASE-v0.6.26--th.1-10B981?style=for-the-badge&labelColor=1E293B" alt="Release v0.6.26-th.1"/>
  <img src="https://img.shields.io/badge/CPDD%20UPSTREAM-v0.6.26-22C55E?style=for-the-badge&labelColor=1E293B" alt="Aligned with CPDD v0.6.26"/>
  <img src="https://img.shields.io/badge/WINDOWS-10%20%2F%2011%20X64-0284C7?style=for-the-badge&labelColor=1E293B" alt="Windows 10/11 x64"/>
  <img src="https://img.shields.io/badge/LICENSE-MIT-8B5CF6?style=for-the-badge&labelColor=1E293B" alt="MIT License"/>
</p>

<p align="center">
  <a href="#ภาษาไทย">ภาษาไทย</a> ·
  <a href="#status">Status</a> ·
  <a href="#about-this-fork">About this fork</a> ·
  <a href="#using-it-alongside-cpdd">Alongside CPDD</a> ·
  <a href="#optional-mods">Optional Mods</a> ·
  <a href="#safety--recovery">Safety &amp; Recovery</a> ·
  <a href="#building-from-source">Building</a> ·
  <a href="#contributing">Contributing</a> ·
  <a href="#credits">Credits</a>
</p>

---

## ภาษาไทย

repo นี้เป็น fork ของ [CPDD (Lani27/azur-promilia-english-patch)](https://github.com/Lani27/azur-promilia-english-patch) รุ่นล่าสุด **`v0.6.26-th.1`** (วิ่งตามเลขรุ่น CPDD **v0.6.26** · content **3330236**) เพื่อดูแลฝั่งภาษาไทยโดยเฉพาะ ทำตามเวลาว่าง อาจตอบช้าหรือพักไปเป็นช่วง ๆ

**แบ่งหน้าที่กับ CPDD ยังไง**
- **ตัวแอป standalone (`v0.6.26-th.1`):** โหลดแค่ **`AzurPromiliaThaiPatcher.exe`** (`~978 KB`) ตัวเดียว แอปจะดาวน์โหลด `ThaiPatchPayload.bin` (`125.9 MB`) จาก GitHub Releases พร้อมตรวจ SHA-256 และแคชลง `%LOCALAPPDATA%\AzurPromiliaThaiPatcher\` ให้อัตโนมัติ มีปุ่มเปิดเกมตรง (`AzurPromiliaJP.exe`) และปุ่ม **เปิด Wiki** (`story_reader.html`)
- **ใช้ร่วมกับภาพ UI อังกฤษและม็อดของ CPDD ได้ทันที:** แก้ตาราง `0release_default_package_3330236.bytes` แบบ in-place (`manifest_patch`) ทำให้เปิด **English Graphic Replacement** และม็อดเสริมของ CPDD `v0.6.26` แล้วลงภาษาไทยทับได้เลยโดยไม่ชน SHA-256
- **คำแปลไทย clean-room:** ฐานคำแปลของ fork ครอบคลุมแคตตาล็อก `3330236` ครบ **72,213 / 72,213 (100%)** แล้ว ส่วนฝั่ง CPDD ([issue #28](https://github.com/Lani27/azur-promilia-english-patch/issues/28), แพ็ก [language-th-20261202-v0.6.23](https://github.com/Lani27/azur-promilia-english-patch/releases/tag/language-th-20261202-v0.6.23)) โหลดใช้ใน CPDD **v0.6.23+** ได้เลยที่ **Settings → Game language → ไทย**
- **ใช้ฐานคำแปลเดียวกัน:** แก้คำเป็น Unicode ปกติที่ฐานกลางเดียว เพื่อส่งเข้า CPDD ได้ตลอด ส่วนฝั่ง fork เอาฐานเดียวกันมาต่อยอดเรื่องการแสดงผลในเกม (จัดสระวรรณยุกต์ด้วย HarfBuzz/PUA + ตัดคำไทยด้วย `U+200B` + เกลาคำเนื้อเรื่อง) ด้วยฟอนต์ชุดเดียวกันคือ **MiSans Thai Medium**, **MiSans Thai Semibold** และ **Noto Serif Thai Bold**
- **ข่าวในเกม:** แปลครบ **32 / 32 บทความ** ตามประกาศภาษาอังกฤษล่าสุดของ CPDD `v0.6.26` แล้ว
- **ตัวแพตช์รุ่นเก่า (v2.2.0–v2.5.0):** มีคำแปลชุดที่ถอน ([issue #8](https://github.com/Lani27/azur-promilia-english-patch/issues/8)) ฝังอยู่ จึงเอาออกแล้ว ถ้ายังติดตั้งไว้ กด **คืนค่า JP** หรือ **Restore Japanese** ใน CPDD ได้เลย

**อยากช่วย?** ส่งคำแปลตรงที่ CPDD ด้วยชุด [translator-files-20261202.5](https://github.com/Lani27/azur-promilia-english-patch/releases/tag/translator-files-20261202.5) ก็ได้ หรือเปิด issue ส่งภาพหน้าจอพร้อมจุดที่อยากแก้มาที่นี่ก็ได้ รายละเอียดอยู่ใน [CONTRIBUTING.md](CONTRIBUTING.md)

---

## Status

<p align="center">
  <img src="docs/metrics.svg" alt="Project status" width="100%"/>
</p>

- **Standalone Release (`v0.6.26-th.1` · `content 3330236`):** Lightweight **`AzurPromiliaThaiPatcher.exe`** (`~978 KB`) automatically downloads & SHA-256-verifies `ThaiPatchPayload.bin` (`125.9 MB`) from GitHub Releases. Includes **72,213 / 72,213 (100%)** clean-room Thai (`68,765` gameplay + `3,135/3,573` static UI + `25` UI auto-size bundles), **32 Thai in-game news articles**, HarfBuzz/PUA cluster shaping + `U+200B` Thai wrapping with **MiSans Thai** & **Noto Serif Thai**, and an integrated **Open Wiki** launcher (`story_reader.html`).
- **CPDD `v0.6.26` Coexistence:** In-place manifest patching (`manifest_patch` + auto MD5) allows installing the Thai Patch cleanly on top of CPDD's **English Graphic Replacement** and optional mods without SHA-256 conflicts.
- **Clean-room Thai on CPDD:** Also live on upstream CPDD via **Settings → Game language → ไทย** ([language-th-20261202-v0.6.23](https://github.com/Lani27/azur-promilia-english-patch/releases/tag/language-th-20261202-v0.6.23), [#28](https://github.com/Lani27/azur-promilia-english-patch/issues/28)).
- **Refreshed contributor kit:** [translator-files-20261202.5](https://github.com/Lani27/azur-promilia-english-patch/releases/tag/translator-files-20261202.5) retains previous Thai wording in `review.th.json` / `review.th.html`.
- **Old releases (`v2.2.0–v2.5.0`):** Contained the withdrawn translation ([#8](https://github.com/Lani27/azur-promilia-english-patch/issues/8)) and remain withdrawn. If installed, use **คืนค่า JP** (Restore JP) or **Restore Japanese** in CPDD.

---

## About this fork

This repository is a fork of [Lani27/azur-promilia-english-patch](https://github.com/Lani27/azur-promilia-english-patch) (CPDD), aligned with **v0.6.26** (`content 3330236`). It is maintained for Thai localization polish, Thai UI graphics and the standalone `AzurPromiliaThaiPatcher` tool (`v0.6.26-th.1`).

- `AzurPromiliaThaiPatcher/`, `docs/`, `SECURITY.md` and `LICENSE` are this project's own files.
- `languages.json`, `channel.json` and `android-channel.json` are kept untouched from upstream so the fork stays cleanly synced with CPDD.
- **CPDD is the main community patcher.** Download **[AzurPromiliaEnglish.exe](https://github.com/Lani27/azur-promilia-english-patch/releases/download/patcher-v0.6.26/AzurPromiliaEnglish.exe)** (v0.6.26+) and choose **Settings → Game language → ไทย** for the hosted Thai pack, English, other community languages, automatic game updates and upscaler options. This fork is not affiliated with or endorsed by CPDD.

> [!IMPORTANT]
> Both CPDD and this tool work only on a legally installed copy of the Japanese PC client (`AzurPromiliaJP.exe`) that you already own. Neither bundles game executables, decryption keys or game archives. Every modified file is backed up with SHA-256 verification and can be restored to stock Japanese.

---

## Using it alongside CPDD

- **Shared translation base:** All Thai wording fixes are authored in plain Unicode (no PUA or `U+200B` in the master JSON), so every fix can be exported straight to CPDD (`translations.th.zip`) and also built into this fork's shaped Thai payload.
- **CPDD English Graphic Replacement & Mods Coexistence:** `AzurPromiliaThaiPatcher` checks CPDD's `english_installed` state and patches `0release_default_package_3330236.bytes` in-place (`manifest_patch`), so you can enable CPDD's **English Graphic Replacement** (and optional mods) and install the Thai Patch cleanly on top without SHA-256 conflicts. If full CPDD English text is installed, run **Restore Japanese** in CPDD first.

---

## Optional Mods

Every mod in the **ม็อดเสริม** tab of `AzurPromiliaThaiPatcher` is self-contained and can be undone in one click. They work on the stock Japanese client as well as a patched one.

| Category | Mod | Mechanism |
| :--- | :--- | :--- |
| **Motion Sickness** | Disable Motion Blur | In-place sub-bundle toggle (`ast_motion_blur_volume`) |
| **Motion Sickness** | Disable Radial Blur | In-place sub-bundle toggle (`ast_effectpost_volume`, `ast_story_volume`) |
| **Motion Sickness** | Disable Shared Camera Shake | Zeroes all 18 noise amplitudes (`ast_camera6DShake`) |
| **Motion Sickness** | Disable Camera Smoothing | Zeroes POV acceleration/deceleration (`no_camera_smoothing`, pairs cleanly with Camera Fade) |
| **Visual & UI** | Disable TAA | Updates `setting_<UID>_42` and `_36` in `HKCU\Software\YostarJP\AzurPromiliaJP` |
| **Visual & UI** | No Character Fade & Expanded Pitch | Disables character/NPC/mount fade and expands vertical pitch (`-89°..89°`) across all 5 cameras |
| **Visual & UI** | Hide HUD UID | Sets UID label opacity to 0 (`moduleNetworkInfo.prefab`) |
| **Performance** | Async Shaders (DX11) | `d3d11-runtime-async-shader=1` in `boot.config` |
| **Performance** | Lower Shader Wait Budget | `d3d11-runtime-async-shader-wait-budget-ms=2.000000` in `boot.config` |
| **Performance** | Lower GC Max Time Slice | `gc-max-time-slice=1` in `boot.config` |
| **Display & Upscaler** | HDR Display | `hdr-display-enabled=1` in `boot.config` |
| **Display & Upscaler** | Force DX11 (Upscaler Options) | Launches `AzurPromiliaJP.exe` with `-force-d3d11` for OptiScaler / DLSS / FSR |
| **In-Game News** | Thai In-Game News (32 Articles) | Patches cached announcement HTML bodies into clean-room Thai |

---

## Safety & Recovery

- **Automatic SHA-256 backups:** original JP files are hashed and stored in `%LOCALAPPDATA%\AzurPromiliaLangManager\backups\` before anything is written.
- **Crash-safe journal (`in_progress_journal.json`):** each file's backup details are saved before it's changed. If the app closes mid-patch, the next launch offers a one-click **กู้คืนแพตช์ค้าง** (recover interrupted patch).
- **Integrity check:** **ตรวจ SHA-256** checks every patched or original JP file against its expected hash.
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

---

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md). In short:

- **Thai translation:** send updates straight to [CPDD](https://github.com/Lani27/azur-promilia-english-patch/blob/main/CONTRIBUTING.md) using [translator-files-20261202.5](https://github.com/Lani27/azur-promilia-english-patch/releases/tag/translator-files-20261202.5), or open an issue here first so fixes land in both this fork and CPDD.
- **Thai UI graphics:** welcome here, since CPDD's artwork is English only so far. [docs/THAI_UI_GRAPHICS.md](docs/THAI_UI_GRAPHICS.md) lists every image kept per language.
- **Patcher bugs and code:** issues and pull requests are welcome.

---

## Credits

- **[CPDD — Azur Promilia English Patch](https://github.com/Lani27/azur-promilia-english-patch) (Lani27 and contributors):** the upstream of this fork, the community patcher, the translator kits, hosted Thai pack integration, and research identifying the asset targets and configuration fields used by the visual and comfort mods.
- **Xiaomi:** **MiSans Thai** (Medium and Semibold), used for the in-game Thai sans-serif typography.
- **The Noto Project Authors:** **Noto Serif Thai Bold** (SIL Open Font License 1.1), used for in-game Thai serif titles and names.
- **LY Corporation:** **LINE Seed Sans TH** (SIL Open Font License 1.1), used in `AzurPromiliaThaiPatcher`'s own interface.

---

## License

Code in this repository's `AzurPromiliaThaiPatcher/` folder is licensed under the [MIT License](LICENSE). Fonts are covered by [FONT-LICENSES.md](FONT-LICENSES.md).
Azur Promilia is a trademark of Manjuu Co., Ltd. and Yostar, Inc. This is an unofficial community tool.
