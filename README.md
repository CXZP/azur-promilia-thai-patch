<p align="center">
  <img src="docs/banner.svg" alt="Azur Promilia Thai Patcher" width="100%"/>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/CONTENT-3330236-0EA5E9?style=for-the-badge&labelColor=1E293B" alt="Target Content 3330236"/>
  <img src="https://img.shields.io/badge/CPDD%20UPSTREAM-v0.6.23-10B981?style=for-the-badge&labelColor=1E293B" alt="Synced with CPDD v0.6.23"/>
  <img src="https://img.shields.io/badge/THAI%20PACK-LIVE%20ON%20CPDD-22C55E?style=for-the-badge&labelColor=1E293B" alt="Thai Pack Live on CPDD"/>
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

repo นี้เป็น fork ของ [CPDD (Lani27/azur-promilia-english-patch)](https://github.com/Lani27/azur-promilia-english-patch) ซิงก์ตาม upstream รุ่น **v0.6.23** (เนื้อหาเกม **3330236**) เพื่อดูแลงานภาษาไทยและเครื่องมือเสริมของฝั่งไทยโดยเฉพาะ ทำตามเวลาว่าง อาจตอบช้าหรือหยุดไปบ้างเป็นช่วงๆ

**สถานะตอนนี้**
- **คำแปลไทย clean-room ชุดใหม่เปิดใช้บน CPDD แล้ว:** ส่งผ่าน [issue #28](https://github.com/Lani27/azur-promilia-english-patch/issues/28) และเผยแพร่ในแพ็ก [language-th-20261202-v0.6.23](https://github.com/Lani27/azur-promilia-english-patch/releases/tag/language-th-20261202-v0.6.23) แล้ว ใช้ใน CPDD **v0.6.23+** ได้เลยโดยเลือก **Settings → Game language → ไทย** แล้วกด **Apply translation**
- **ความครอบคลุมบนแคตตาล็อก content 3330236 (`72,213` รายการ):** ตรงกับภาษาไทย **68,174** รายการ และ fallback เป็นภาษาอังกฤษ **4,039** รายการ (ส่วนใหญ่ `3,726` รายการคือต้นฉบับอ้างอิงอังกฤษอัปเดตและเก็บคำแปลไทยเดิมไว้ใน `review.th.json`, `189` รายการคือข้อความใหม่ของ content `3330236`, `124` รายการคือฟอร์แมตที่ต้องปรับ)
- **ฟอนต์ไทย:** ใช้ **MiSans Thai Medium**, **MiSans Thai Semibold** และ **Noto Serif Thai Bold** ตรงกันทั้งฝั่ง CPDD และฝั่ง fork
- **การทำงานร่วมกันระหว่าง CPDD กับ fork นี้:** ใช้ฐานคำแปล clean-room ชุดเดียวกันเป็น Unicode ปกติ (ไม่มี PUA/`U+200B`) เพื่อส่งขึ้น CPDD ได้ตลอด ส่วนฝั่ง fork นี้เน้นเพิ่มการจัดการสระวรรณยุกต์ (HarfBuzz/PUA), การตัดคำไทย (`U+200B`), รูป UI ภาษาไทย และการเกลาคำในเนื้อเรื่อง
- **ตัวแพตช์รุ่นเก่า (v2.2.0–v2.5.0):** มีคำแปลชุดที่ถอน ([issue #8](https://github.com/Lani27/azur-promilia-english-patch/issues/8)) ฝังอยู่ จึงไม่มีให้โหลดแล้ว ถ้าติดตั้งไว้ กด **คืนค่า JP** ในแพตช์ หรือ **Restore Japanese** ใน CPDD ได้เลย

**อยากช่วย?** ส่งคำแปลตรงที่ CPDD ด้วยชุด [translator-files-20261202.5](https://github.com/Lani27/azur-promilia-english-patch/releases/tag/translator-files-20261202.5) ก็ได้ หรือเปิด issue ส่งภาพหน้าจอ/คำแก้มาที่นี่ก่อนก็ได้ รายละเอียดอยู่ใน [CONTRIBUTING.md](CONTRIBUTING.md)

---

## Status

<p align="center">
  <img src="docs/metrics.svg" alt="Project status" width="100%"/>
</p>

- **Clean-room Thai on CPDD (`v0.6.23`):** Published in [language-th-20261202-v0.6.23](https://github.com/Lani27/azur-promilia-english-patch/releases/tag/language-th-20261202-v0.6.23) ([#28](https://github.com/Lani27/azur-promilia-english-patch/issues/28)) with **68,174 matching Thai entries** and **4,039 English fallbacks** against the **72,213-entry** catalog for content **3330236**. Uses **MiSans Thai Medium**, **MiSans Thai Semibold**, and **Noto Serif Thai Bold**.
- **Pending in-game visual work:** Upstream CPDD `v0.6.23` does not yet include Thai word segmentation (`U+200B`) or HarfBuzz/PUA cluster shaping. Combining marks, wrapping and legacy UI text are being reviewed and tracked for follow-up improvements.
- **Refreshed contributor kit:** [translator-files-20261202.5](https://github.com/Lani27/azur-promilia-english-patch/releases/tag/translator-files-20261202.5) retains previous Thai wording in `review.th.json` / `review.th.html`.
- **Old releases (`v2.2.0–v2.5.0`):** Contained the withdrawn translation ([#8](https://github.com/Lani27/azur-promilia-english-patch/issues/8)) and remain withdrawn. If installed, use **คืนค่า JP** (Restore JP) or **Restore Japanese** in CPDD.

---

## About this fork

This repository is a fork of [Lani27/azur-promilia-english-patch](https://github.com/Lani27/azur-promilia-english-patch) (CPDD), synced with **v0.6.23** (`content 3330236`). It is maintained for Thai localization polish, Thai UI graphics and the optional standalone `AzurPromiliaThaiPatcher` tool.

- `AzurPromiliaThaiPatcher/`, `docs/`, `SECURITY.md` and `LICENSE` are this project's own files.
- `languages.json`, `channel.json` and `android-channel.json` are kept untouched from upstream so the fork stays cleanly synced with CPDD.
- **CPDD is the main community patcher.** Download **[AzurPromiliaEnglish.exe](https://github.com/Lani27/azur-promilia-english-patch/releases/download/patcher-v0.6.23/AzurPromiliaEnglish.exe)** (v0.6.23+) and choose **Settings → Game language → ไทย** for the hosted Thai pack, English, other community languages, automatic game updates and upscaler options. This fork is not affiliated with or endorsed by CPDD.

> [!IMPORTANT]
> Both CPDD and this tool work only on a legally installed copy of the Japanese PC client (`AzurPromiliaJP.exe`) that you already own. Neither bundles game executables, decryption keys or game archives. Every modified file is backed up with SHA-256 verification and can be restored to stock Japanese.

---

## Using it alongside CPDD

- **Shared translation base:** All Thai wording fixes are authored in plain Unicode (no PUA or `U+200B` in the master JSON), so every fix can be exported straight to CPDD (`translations.th.zip`) and also built into this fork's shaped Thai payload.
- **One patcher at a time on the game folder:** `AzurPromiliaThaiPatcher` detects CPDD and will not install Thai files while CPDD has a translation applied, so the two tools never overwrite each other's backups. To switch between CPDD and the standalone patcher, run **Restore Japanese** (or **คืนค่า JP**) first.

---

## Optional Mods

Every mod in the **ม็อดเสริม** tab of `AzurPromiliaThaiPatcher` is self-contained and can be undone in one click. They work on the stock Japanese client as well as a patched one.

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
