# Azur Promilia Thai Patcher (source)

[ภาษาไทยอยู่ด้านล่าง](#ภาษาไทย)

Source code for the Thai patch installer for **Azur Promilia JP** (`v0.6.40-th.2`, aligned with CPDD `v0.6.40` / Build `35620693`): a lightweight single-file WPF app (.NET 10, `1.3 MB`) that automatically downloads `ThaiFontsBase.bin` (`136 MB`) and `ThaiTextPack.bin` (`4 MB`) from GitHub Releases with SHA-256 verification.

> [!NOTE]
> Every Japanese string in Build `35620693` is in Thai: all `72,513` catalog entries and `3,136` built-in UI strings (the rest are English labels, numbers and developer placeholders), plus `39` Thai in-game news articles. The packs are hosted in GitHub Releases and cached in `%LOCALAPPDATA%\AzurPromiliaThaiPatcher\packs\`.

## What works in this code
- **Backup and restore:** original JP files are backed up with SHA-256 checks before every change, and can be restored to Japanese.
- **Split packs:** `thai-channel.json` on `main` lists the version, SHA-256, size and URL of each pack, and the app downloads only the ones that changed. Packs placed next to the app are used as they are, without a download.

  | Pack | Size | Contents |
  |---|---|---|
  | `ThaiFontsBase.bin` | 136 MB | Thai fonts and base files |
  | `ThaiTextPack.bin` | 4 MB | translations, static UI text, news |
  | `ThaiWikiPack.zip` | 7.8 MB | offline Wiki, downloaded only by **เปิด Wiki** |
  | `layout_rules.json` | 64 KB | screen adjustments |

- **Game hotfixes:** files are located through the installed game's own manifests, the Thai strings are put into its current string table, and `LayoutLive.cs` applies the layout rules to its current screens. A box the rules can't find is skipped and logged. New text stays Japanese until the text pack is updated; if the main font files were replaced, the install stops.
- **Works next to CPDD mods:** before installing, reads CPDD's `gameplay-installed.json` (read-only) and refuses only while CPDD's English text is installed. CPDD-modded files the Thai patch also writes are listed in the journal and return to CPDD's version on restore. Two limits: CPDD's **Change Font** is overridden by the Thai fonts while Thai is installed, and a CPDD hotfix DLL without the full-text methods is left in place, so long Thai quest and interaction names are cut to "…" while it stays. **เปิด CPDD** restores Japanese here before opening CPDD.
- **Direct game launch & Local Wiki:** primary **เข้าเกม** button launches `AzurPromiliaJP.exe` directly, plus an **เปิด Wiki** button that downloads and unpacks `ThaiWikiPack.zip` (story, characters and game data) to `%LOCALAPPDATA%\AzurPromiliaThaiPatcher\wiki\` on first use; its pictures are extracted from the installed game (read-only) at the same time.
- **Thai in-game news:** 39 Thai announcements (`NewsThaiCatalog.json`), toggled from the main page; turning it off never overwrites an announcement the game has downloaded again.
- **No optional mods:** TAA, Async Shaders, shader wait, GC slice, HDR, Force DX11 and CPDD font-only were removed in `v0.6.36-th.1`. If an older build left any of them behind, the main page offers a one-time cleanup that restores only the values those mods wrote.

## Building & Self-Test
You'll need the .NET 10 SDK on Windows.

```powershell
dotnet publish AzurPromiliaThaiPatcher.csproj -c Release -r win-x64 --no-self-contained -p:PublishSingleFile=true -o publish
```

Put `ThaiFontsBase.bin` and `ThaiTextPack.bin` next to the app. To verify all their entries bit-exact against a clean JP game copy (without touching your live game folder):

```powershell
.\publish\AzurPromiliaThaiPatcher.exe --self-test "<path-to-clean-jp-root>" "<path-to-report.log>"
```

---

## ภาษาไทย

โค้ดของตัวติดตั้งแพตช์ภาษาไทยสำหรับ **Azur Promilia JP** (`v0.6.40-th.2`, วิ่งตามเลขรุ่น CPDD `v0.6.40` / Build `35620693`) เป็นแอป WPF (.NET 10) ไฟล์เดียวขนาดเบา (`1.3 MB`) ที่ดาวน์โหลด `ThaiFontsBase.bin` (`136 MB`) และ `ThaiTextPack.bin` (`4 MB`) จาก GitHub Releases พร้อมตรวจ SHA-256 อัตโนมัติ

> [!NOTE]
> ข้อความภาษาญี่ปุ่นทุกบรรทัดของ Build `35620693` แปลเป็นไทยครบแล้ว ทั้ง `72,513` รายการในชุดคำแปล และข้อความในหน้าจอ `3,136` รายการ (ที่เหลือเป็นคำภาษาอังกฤษ ตัวเลข และข้อความทดสอบของผู้พัฒนา) พร้อมข่าวในเกม `39` บทความ แพ็กอยู่บน GitHub Releases และแคชไว้ใน `%LOCALAPPDATA%\AzurPromiliaThaiPatcher\packs\`

### ใช้อะไรได้บ้าง
- **สำรองและคืนค่า:** สำรองไฟล์ต้นฉบับ JP พร้อมตรวจ SHA-256 ก่อนแก้ทุกครั้ง และคืนค่าเป็นภาษาญี่ปุ่นได้
- **แพ็กแยก:** `thai-channel.json` บน `main` ระบุรุ่น SHA-256 ขนาด และ URL ของแต่ละแพ็ก แอปโหลดเฉพาะแพ็กที่เปลี่ยน ถ้าวางแพ็กไว้ข้างตัวแอป แอปจะใช้ไฟล์นั้นเลยโดยไม่ดาวน์โหลด

  | แพ็ก | ขนาด | ข้างใน |
  |---|---|---|
  | `ThaiFontsBase.bin` | 136 MB | ฟอนต์ไทยและไฟล์ฐาน |
  | `ThaiTextPack.bin` | 4 MB | คำแปล ข้อความในหน้าจอ ข่าว |
  | `ThaiWikiPack.zip` | 7.8 MB | Wiki ออฟไลน์ โหลดเมื่อกด **เปิด Wiki** เท่านั้น |
  | `layout_rules.json` | 64 KB | กติกาจัดหน้าจอ |

- **รองรับ hotfix ของเกม:** หาไฟล์จาก manifest ของเกมในเครื่อง ใส่คำแปลลงในตารางข้อความชุดปัจจุบัน และให้ `LayoutLive.cs` จัดหน้าจอบนไฟล์ชุดปัจจุบัน ช่องที่หาไม่เจอจะข้ามและลงบันทึกไว้ ข้อความที่เกมเพิ่มใหม่จะเป็นภาษาญี่ปุ่นจนกว่าแพ็กคำแปลจะอัปเดต ถ้าเกมเปลี่ยนไฟล์ฟอนต์หลัก แอปจะหยุดติดตั้ง
- **ใช้คู่กับม็อดของ CPDD ได้:** ก่อนติดตั้งจะอ่าน `gameplay-installed.json` ของ CPDD (อ่านอย่างเดียว) จะไม่ยอมติดตั้งก็ต่อเมื่อ CPDD ยังติดตั้งภาษาอังกฤษอยู่ ไฟล์ที่ม็อด CPDD แก้และแพตช์ไทยต้องเขียนทับด้วยจะขึ้นในบันทึก และกลับเป็นเวอร์ชันของ CPDD เมื่อคืนค่า JP มีข้อจำกัด 2 ข้อ คือฟอนต์ของ Change Font จะถูกฟอนต์ไทยทับไว้ชั่วคราวระหว่างที่ติดตั้งภาษาไทย และถ้ามีไฟล์ hotfix ของ CPDD ที่ไม่มีส่วนแสดงชื่อเต็ม แอปจะไม่ทับไฟล์นั้น ชื่อเควสต์และชื่อจุดโต้ตอบภาษาไทยที่ยาวจะถูกตัดเป็น … ตราบที่ไฟล์ยังอยู่ ส่วนปุ่ม **เปิด CPDD** จะคืนค่า JP ฝั่งนี้ให้ก่อนเปิด CPDD
- **เปิดเกมตรง & Local Wiki:** ปุ่ม **เข้าเกม** เปิด `AzurPromiliaJP.exe` โดยตรง พร้อมปุ่ม **เปิด Wiki** ที่โหลด `ThaiWikiPack.zip` (เนื้อเรื่อง ตัวละคร ข้อมูลในเกม) แล้วแตกไปไว้ที่ `%LOCALAPPDATA%\AzurPromiliaThaiPatcher\wiki\` ตอนกดครั้งแรก พร้อมดึงรูปจากเกมที่ติดตั้งในเครื่อง (อ่านอย่างเดียว)
- **ข่าวในเกม:** แปลประกาศข่าวเป็นภาษาไทย 39 บทความ (`NewsThaiCatalog.json`) เปิด-ปิดจากหน้าหลัก ตอนปิดจะไม่เอาไฟล์เก่าไปทับข่าวที่เกมโหลดใหม่แล้ว
- **ไม่มีม็อดเสริมแล้ว:** ม็อดปิด TAA, Async Shaders, ลดเวลารอ Shader, GC, HDR, บังคับ DX11 และฟอนต์ไทยแบบ Font-only ถูกถอดออกใน `v0.6.36-th.1` ถ้าแพตเชอร์รุ่นก่อนทิ้งค่าไว้ หน้าหลักจะมีปุ่มคืนค่าให้กดครั้งเดียว โดยคืนเฉพาะค่าที่ม็อดเหล่านั้นเขียนไว้

### วิธีบิลด์และทดสอบ
ต้องมี .NET 10 SDK บน Windows

```powershell
dotnet publish AzurPromiliaThaiPatcher.csproj -c Release -r win-x64 --no-self-contained -p:PublishSingleFile=true -o publish
```

วาง `ThaiFontsBase.bin` กับ `ThaiTextPack.bin` ไว้ข้างตัวแอป แล้วตรวจความถูกต้องของทุกรายการแบบ bit-exact กับโฟลเดอร์เกม JP ต้นฉบับ (ไม่แตะโฟลเดอร์เกมจริง):

```powershell
.\publish\AzurPromiliaThaiPatcher.exe --self-test "<path-to-clean-jp-root>" "<path-to-report.log>"
```
