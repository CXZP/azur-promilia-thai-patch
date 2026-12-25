<p align="center">
  <img src="docs/banner.svg" alt="Azur Promilia Thai Patcher" width="100%"/>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/BUILD-36073714-0EA5E9?style=for-the-badge&labelColor=1E293B" alt="Game build 36073714"/>
  <img src="https://img.shields.io/badge/RELEASE-v0.6.40--th.3-10B981?style=for-the-badge&labelColor=1E293B" alt="Release v0.6.40-th.3"/>
  <img src="https://img.shields.io/badge/CPDD%20UPSTREAM-v0.6.40-22C55E?style=for-the-badge&labelColor=1E293B" alt="Aligned with CPDD v0.6.40"/>
  <img src="https://img.shields.io/badge/WINDOWS-10%20%2F%2011%20X64-0284C7?style=for-the-badge&labelColor=1E293B" alt="Windows 10/11 x64"/>
  <img src="https://img.shields.io/badge/LICENSE-MIT-8B5CF6?style=for-the-badge&labelColor=1E293B" alt="MIT License"/>
</p>

<p align="center">
  <a href="#ภาษาไทย">ภาษาไทย</a> ·
  <a href="#status">Status</a> ·
  <a href="#about-this-fork">About this fork</a> ·
  <a href="#using-it-alongside-cpdd">Alongside CPDD</a> ·
  <a href="#in-game-news">In-Game News</a> ·
  <a href="#safety--recovery">Safety &amp; Recovery</a> ·
  <a href="#building-from-source">Building</a> ·
  <a href="#contributing">Contributing</a> ·
  <a href="#credits">Credits</a>
</p>

---

## ภาษาไทย

repo นี้เป็น fork ของ [CPDD (Lani27/azur-promilia-english-patch)](https://github.com/Lani27/azur-promilia-english-patch) รุ่นล่าสุด **`v0.6.40-th.3`** (วิ่งตามเลขรุ่น CPDD **v0.6.40** · Build **36073714**) เพื่อดูแลฝั่งภาษาไทยโดยเฉพาะ ทำตามเวลาว่าง อาจตอบช้าหรือพักไปเป็นช่วง ๆ

**แบ่งหน้าที่กับ CPDD ยังไง**
- **ตัวแอป standalone (`v0.6.40-th.3`):** โหลดแค่ **`AzurPromiliaThaiPatcher.exe`** (`1.3 MB`) ตัวเดียว แอปจะดาวน์โหลด `ThaiFontsBase.bin` (ฟอนต์ `137 MB`) กับ `ThaiTextPack.bin` (คำแปลและข่าว `4 MB`) ให้เอง ตรวจ SHA-256 แล้วเก็บแคชไว้ใน `%LOCALAPPDATA%\AzurPromiliaThaiPatcher\packs\` รอบต่อไปโหลดเฉพาะแพ็กที่เปลี่ยน กติกาจัดหน้าจอ `layout_rules.json` (`64 KB`) ก็อัปเดตแยกได้ มีปุ่มเปิดเกมตรง (`AzurPromiliaJP.exe`) และปุ่ม **เปิด Wiki** สำหรับอ่านเนื้อเรื่อง ตัวละคร และข้อมูลในเกมแบบออฟไลน์ (`ThaiWikiPack.zip` `7.8 MB` โหลดเมื่อกดปุ่มนี้เท่านั้น ส่วนรูปภาพแอปดึงจากเกมในเครื่องตอนกดครั้งแรก)
- **เกมออก hotfix ก็ยังติดตั้งได้:** แอปอ่าน manifest ของเกมในเครื่องเพื่อหาตำแหน่งไฟล์เอง แล้วใส่คำแปลและปรับหน้าจอบนไฟล์ชุดปัจจุบันของเกม ข้อความที่เกมเพิ่มใหม่จะเป็นภาษาญี่ปุ่นจนกว่าแพ็กคำแปลจะอัปเดต ถ้าเกมเปลี่ยนไฟล์ฟอนต์หลัก แอปจะหยุดติดตั้งแล้วแจ้งให้ทราบ
- **ใช้คู่กับม็อดของ CPDD:** แอปนี้ลงแพตช์ภาษาไทยอย่างเดียว ไม่มีม็อดเสริมของตัวเองแล้ว ม็อดให้ตั้งใน CPDD ก่อน แล้วค่อยกลับมากดติดตั้งภาษาไทย ม็อดที่แก้ไฟล์เดียวกับแพตช์ไทย (Special Kibo indicators, No Camera Fade, Disable Camera Smoothing, Zoom and FOV, English Graphic Replacement) ยังทำงานต่อหลังติดตั้งภาษาไทย ส่วนฟอนต์ของ Change Font จะถูกฟอนต์ไทยทับไว้ชั่วคราวระหว่างที่ติดตั้งภาษาไทย และถ้าม็อดของ CPDD วางไฟล์ hotfix (`Assembly-CSharp.dll`) ชุดที่ไม่มีส่วนแสดงชื่อเต็มไว้ แอปจะไม่ทับไฟล์นั้น ชื่อเควสต์และชื่อจุดโต้ตอบภาษาไทยที่ยาวจึงถูกตัดเป็น … ตราบที่ไฟล์นั้นยังอยู่ ส่วนภาษาอังกฤษของ CPDD ใช้คู่กับภาษาไทยไม่ได้ ถ้ายังติดตั้งอยู่แอปจะให้กด **Restore Japanese** ใน CPDD ก่อน ปุ่ม **เปิด CPDD** ในแอปจะคืนค่า JP ให้ก่อนเปิด CPDD
- **คำแปลไทย:** ข้อความภาษาญี่ปุ่นทุกบรรทัดในเกมแปลเป็นไทยครบแล้ว ทั้ง **72,518** รายการในชุดคำแปลของ Build `36073714` และข้อความในหน้าจออีก `3,136` รายการ (ที่เหลือเป็นคำภาษาอังกฤษที่เกมใช้อยู่แล้ว ตัวเลข และข้อความทดสอบของผู้พัฒนา) ส่วนฝั่ง CPDD ([issue #28](https://github.com/Lani27/azur-promilia-english-patch/issues/28), [#42](https://github.com/Lani27/azur-promilia-english-patch/issues/42), แพ็ก [language-th-20261212.1](https://github.com/Lani27/azur-promilia-english-patch/releases/tag/language-th-20261212.1)) โหลดใช้ใน CPDD ได้เลยที่ **Settings → Game language → ไทย**
- **ใช้ฐานคำแปลเดียวกัน:** แก้คำเป็น Unicode ปกติที่ฐานกลางเดียว เพื่อส่งเข้า CPDD ได้ตลอด ส่วนฝั่ง fork เอาฐานเดียวกันมาเกลาการแสดงผลในเกม ทั้งวางสระและวรรณยุกต์ให้ถูกตำแหน่ง ตัดบรรทัดภาษาไทยตามคำ และปรับหน้าจอที่ข้อความไทยล้นหรือทับกัน ด้วยฟอนต์ **MiSans Thai Medium**, **MiSans Thai Semibold** และ **Noto Serif Thai Bold**
- **ข่าวในเกม:** มีชุดประกาศข่าวไทย **39 บทความ** เปิด-ปิดได้จากหน้าหลัก
- **ตัวแพตช์รุ่นเก่า (v2.2.0–v2.5.0):** มีคำแปลชุดที่ถอน ([issue #8](https://github.com/Lani27/azur-promilia-english-patch/issues/8)) ฝังอยู่ จึงเอาออกแล้ว ถ้ายังติดตั้งไว้ กด **คืนค่า JP** หรือ **Restore Japanese** ใน CPDD ได้เลย

**อยากช่วย?** ส่งคำแปลตรงที่ CPDD ด้วยชุด [translator-files-20261212.1](https://github.com/Lani27/azur-promilia-english-patch/releases/tag/translator-files-20261212.1) ก็ได้ หรือเปิด issue ส่งภาพหน้าจอพร้อมจุดที่อยากแก้มาที่นี่ก็ได้ รายละเอียดอยู่ใน [CONTRIBUTING.md](CONTRIBUTING.md)

---

## Status

<p align="center">
  <img src="docs/metrics.svg" alt="Project status" width="100%"/>
</p>

- **Standalone Release (`v0.6.40-th.3` · `Build 36073714`):** Lightweight **`AzurPromiliaThaiPatcher.exe`** (`1.3 MB`) automatically downloads and SHA-256-verifies `ThaiFontsBase.bin` (fonts, `137 MB`) and `ThaiTextPack.bin` (translations and news, `4 MB`), then only fetches a pack again when it changes. Screen adjustments come from `layout_rules.json` (`64 KB`). Every Japanese string in the game is in Thai: all **72,518** entries of the Build `36073714` catalog plus `3,136` built-in UI strings (the rest are English labels the Japanese game already uses, numbers and developer placeholders), with Thai vowels and tone marks placed correctly, Thai line breaks by word and screens adjusted where Thai text overflowed, set in **MiSans Thai** and **Noto Serif Thai**. Also includes **39 Thai in-game news articles** and an **Open Wiki** button: an offline reader for the story, characters and game data; `ThaiWikiPack.zip` (`7.8 MB`) is downloaded only when you press the button, and the app takes its pictures from your installed game on first open.
- **Game hotfixes:** the app reads the installed game's own manifests to find each file, then puts the Thai text and screen adjustments into the game's current files. Text the game adds stays Japanese until the text pack is updated. If a hotfix replaces the main font files, the app stops and says so.
- **Thai patch only:** `v0.6.36-th.1` removes every optional mod (TAA, Async Shaders, shader wait, GC slice, HDR, Force DX11, CPDD font-only). Mods, English UI graphics and upscaler options belong to CPDD. If an older build left `boot.config`, TAA or font-only changes behind, the main page shows a one-time **คืนค่า** button that puts back only the values those mods wrote.
- **Thai on CPDD:** Live on upstream CPDD via **Settings → Game language → ไทย** ([language-th-20261212.1](https://github.com/Lani27/azur-promilia-english-patch/releases/tag/language-th-20261212.1), [#28](https://github.com/Lani27/azur-promilia-english-patch/issues/28), [#42](https://github.com/Lani27/azur-promilia-english-patch/issues/42); `65,850` matched on kit `20261212.1`).
- **Refreshed contributor kit:** [translator-files-20261212.1](https://github.com/Lani27/azur-promilia-english-patch/releases/tag/translator-files-20261212.1) (`72,244` entries, includes `REVIEW.html` / `review.json`).
- **Old releases (`v2.2.0–v2.5.0`):** Contained the withdrawn translation ([#8](https://github.com/Lani27/azur-promilia-english-patch/issues/8)) and remain withdrawn. If installed, use **คืนค่า JP** (Restore JP) or **Restore Japanese** in CPDD.

---

## About this fork

This repository is a fork of [Lani27/azur-promilia-english-patch](https://github.com/Lani27/azur-promilia-english-patch) (CPDD), aligned with **v0.6.40** (`Build 36073714`). It is maintained in spare time for Thai localization polish, Thai UI layout/typography, Thai UI graphics and the standalone `AzurPromiliaThaiPatcher` tool (`v0.6.40-th.3`); replies can be slow and updates may pause from time to time.

- `AzurPromiliaThaiPatcher/`, `docs/`, `SECURITY.md` and `LICENSE` are this project's own files.
- `languages.json`, `channel.json` and `android-channel.json` are kept untouched from upstream so the fork stays cleanly synced with CPDD.
- **CPDD is the main community patcher.** Download **[AzurPromiliaEnglish.exe](https://github.com/Lani27/azur-promilia-english-patch/releases/download/patcher-v0.6.40/AzurPromiliaEnglish.exe)** (v0.6.40+) and choose **Settings → Game language → ไทย** for the hosted Thai pack, English, other community languages, camera/comfort/HUD mods, automatic game updates and upscaler options. This fork is not affiliated with or endorsed by CPDD.

> [!IMPORTANT]
> Both CPDD and this tool work only on a legally installed copy of the Japanese PC client (`AzurPromiliaJP.exe`) that you already own. Neither bundles game executables, decryption keys or game archives. Every modified file is backed up with SHA-256 verification and can be restored to stock Japanese.

---

## Using it alongside CPDD

- **Shared translation base:** All Thai wording fixes are authored in plain Unicode (no PUA or `U+200B` in the master JSON), so every fix can be exported straight to CPDD (`translations.th.zip`) and also built into this fork's shaped Thai text pack.
- **CPDD mods + Thai:** set up mods in CPDD first, then install Thai. Before installing, `AzurPromiliaThaiPatcher` reads CPDD's own `gameplay-installed.json` (read-only). It refuses only while CPDD's **English text** is installed (run **Restore Japanese** in CPDD first). Files CPDD has modded are left alone unless the Thai patch also writes the same file. Two such cases are handled so the mods keep working: the game text/table pool that **Special Kibo indicators** changes gets the Thai strings put into CPDD's version, and the patch's own copy of the world camera takes CPDD's **No Camera Fade**, **Disable Camera Smoothing** and **Zoom and FOV** values. When **English Graphic Replacement** has rewritten `qdfevq…`, the Thai part is appended to CPDD's version and its manifest offsets move with it, so CPDD's English images stay. **Change Font**'s fonts (`sdf_a00/b00/c00`, `fallback_sdf_*`, `ast_b00_origin_SDF`) are overridden by the Thai fonts while Thai is installed. If CPDD's mods placed a HybridCLR hotfix (`Assembly-CSharp.dll`) without the full-text methods, the Thai patch leaves it in place, so long Thai quest and interaction names are cut to "…" while that file stays. **คืนค่า JP** puts back each file as it was before Thai (CPDD's version).
- **Opening CPDD:** **เปิด CPDD** restores Japanese first (if Thai is installed), then opens CPDD. After changing mods there, install Thai again.

---

## In-Game News

The **แปลประกาศข่าวในเกมเป็นภาษาไทย** toggle on the main page replaces the Japanese text of **39** announcements in the game's local announcement cache (`%USERPROFILE%\AppData\LocalLow\YostarJP\AzurPromiliaJP\HTTPCache`) with Thai. An announcement is only changed when its cached body matches the exact Japanese source (SHA-256) the translation was made from. Open the in-game news page once so the game caches it, close the game, then turn the toggle on. Turning it off restores the cached originals, but never over a copy the game has downloaded again since.

---

## Safety & Recovery

- **Automatic SHA-256 backups:** original JP files are hashed and stored in `%LOCALAPPDATA%\AzurPromiliaLangManager\backups\` before anything is written.
- **If the app closes mid-install:** each file's backup details are saved before it's changed. If the app closes mid-patch, the next launch offers a one-click **กู้คืนแพตช์ค้าง** (recover interrupted patch).
- **Integrity check:** **ตรวจ SHA-256** checks every patched or original JP file against its expected hash.
- **CPDD guard:** installation is refused while CPDD's English text is installed.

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

- **Thai translation:** send updates straight to [CPDD](https://github.com/Lani27/azur-promilia-english-patch/blob/main/CONTRIBUTING.md) using [translator-files-20261212.1](https://github.com/Lani27/azur-promilia-english-patch/releases/tag/translator-files-20261212.1), or open an issue here first so fixes land in both this fork and CPDD.
- **Thai UI graphics:** welcome here, since CPDD's artwork is English only so far. [docs/THAI_UI_GRAPHICS.md](docs/THAI_UI_GRAPHICS.md) lists every image kept per language.
- **Patcher bugs and code:** issues and pull requests are welcome.

---

## Credits

- **[CPDD — Azur Promilia English Patch](https://github.com/Lani27/azur-promilia-english-patch) (Lani27 and contributors):** the upstream of this fork, the community patcher, the translator kits, hosted Thai pack integration, and research identifying the configuration fields used by visual and performance toggles.
- **Xiaomi:** **MiSans Thai** (Medium and Semibold), used for the in-game Thai sans-serif typography.
- **The Noto Project Authors:** **Noto Serif Thai Bold**, **Noto Sans Thai**, and **Noto Sans** (SIL Open Font License 1.1), used for in-game Thai serif titles and legacy uGUI toast fallback.
- **LY Corporation:** **LINE Seed Sans TH** (SIL Open Font License 1.1), used in `AzurPromiliaThaiPatcher`'s own interface.

---

## License

Code in this repository's `AzurPromiliaThaiPatcher/` folder is licensed under the [MIT License](LICENSE). Fonts are covered by [FONT-LICENSES.md](FONT-LICENSES.md).
Azur Promilia is a trademark of Manjuu Co., Ltd. and Yostar, Inc. This is an unofficial community tool.
