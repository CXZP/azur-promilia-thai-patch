# Azur Promilia Thai Patcher (source)

[ภาษาไทยอยู่ด้านล่าง](#ภาษาไทย)

Source code for the Thai patch installer for **Azur Promilia JP** (`v0.6.36-th.1`, aligned with CPDD `v0.6.36` / content `3421686`): a lightweight single-file WPF app (.NET 10, `~950 KB`) that automatically downloads `ThaiPatchPayload.bin` (`170 MB`) from GitHub Releases with SHA-256 verification.

> [!NOTE]
> Thai for all `72,244` catalog entries of content `3421686` (plus `3,136` of `3,573` strings built into the game) and `39` Thai in-game news articles are ready. Binary payload `ThaiPatchPayload.bin` is hosted in GitHub Releases (`v0.6.36-th.1`) and cached automatically in `%LOCALAPPDATA%\AzurPromiliaThaiPatcher\`.

## What works in this code
- **Backup and restore:** original JP files are backed up with SHA-256 checks before every change, and can be restored to Japanese.
- **Payload update detection:** tracks `PayloadId` / `PayloadLabel` so dropping a newer `ThaiPatchPayload.bin` next to the app switches the primary button to **อัปเดต** automatically.
- **Works next to CPDD mods:** before installing, reads CPDD's `gameplay-installed.json` (read-only) and refuses only while CPDD's English text is installed. CPDD-modded files the Thai patch also writes are listed in the journal and return to CPDD's version on restore. **เปิด CPDD** restores Japanese here before opening CPDD.
- **Direct game launch & Local Wiki:** primary **เข้าเกม** button launches `AzurPromiliaJP.exe` directly, plus an **เปิด Wiki** button that unpacks the offline wiki carried in the payload (story, characters and game data) to `%LOCALAPPDATA%\AzurPromiliaThaiPatcher\wiki\` on first use.
- **Thai in-game news:** 39 Thai announcements (`NewsThaiCatalog.json`), toggled from the main page; turning it off never overwrites an announcement the game has downloaded again.
- **No optional mods:** TAA, Async Shaders, shader wait, GC slice, HDR, Force DX11 and CPDD font-only were removed in `v0.6.36-th.1`. If an older build left any of them behind, the main page offers a one-time cleanup that restores only the values those mods wrote.

## Building & Self-Test
You'll need the .NET 10 SDK on Windows.

```powershell
dotnet publish AzurPromiliaThaiPatcher.csproj -c Release -r win-x64 --no-self-contained -p:PublishSingleFile=true -o publish
```

To verify all entries in `ThaiPatchPayload.bin` bit-exact against a clean JP game copy (without touching your live game folder):

```powershell
.\publish\AzurPromiliaThaiPatcher.exe --self-test "<path-to-clean-jp-root>" "<path-to-report.log>"
```

---

## ภาษาไทย

โค้ดของตัวติดตั้งแพตช์ภาษาไทยสำหรับ **Azur Promilia JP** (`v0.6.36-th.1`, วิ่งตามเลขรุ่น CPDD `v0.6.36` / content `3421686`) เป็นแอป WPF (.NET 10) ไฟล์เดียวขนาดเบา (`~950 KB`) ที่ดาวน์โหลด `ThaiPatchPayload.bin` (`170 MB`) จาก GitHub Releases พร้อมตรวจ SHA-256 อัตโนมัติ

> [!NOTE]
> คำแปลไทยครบทั้ง `72,244` รายการของ content `3421686` (และข้อความที่ฝังในตัวเกมอีก `3,136` จาก `3,573` รายการ) และข่าวในเกม `39` บทความพร้อมใช้งานแล้ว ไฟล์ `ThaiPatchPayload.bin` แยกโฮสต์ไว้บน GitHub Releases (`v0.6.36-th.1`) และแคชอัตโนมัติใน `%LOCALAPPDATA%\AzurPromiliaThaiPatcher\`

### ใช้อะไรได้บ้าง
- **สำรองและคืนค่า:** สำรองไฟล์ต้นฉบับ JP พร้อมตรวจ SHA-256 ก่อนแก้ทุกครั้ง และคืนค่าเป็นภาษาญี่ปุ่นได้
- **ตรวจจับแพ็กเกจใหม่:** เก็บ `PayloadId` / `PayloadLabel` เพื่อเปลี่ยนปุ่มหลักเป็น **อัปเดต** อัตโนมัติเมื่อวาง `ThaiPatchPayload.bin` ชุดใหม่ไว้ข้างตัวแอป
- **ใช้คู่กับม็อดของ CPDD ได้:** ก่อนติดตั้งจะอ่าน `gameplay-installed.json` ของ CPDD (อ่านอย่างเดียว) จะไม่ยอมติดตั้งก็ต่อเมื่อ CPDD ยังติดตั้งภาษาอังกฤษอยู่ ไฟล์ที่ม็อด CPDD แก้และแพตช์ไทยต้องเขียนทับด้วยจะขึ้นในบันทึก และกลับเป็นเวอร์ชันของ CPDD เมื่อคืนค่า JP ส่วนปุ่ม **เปิด CPDD** จะคืนค่า JP ฝั่งนี้ให้ก่อนเปิด CPDD
- **เปิดเกมตรง & Local Wiki:** ปุ่ม **เข้าเกม** เปิด `AzurPromiliaJP.exe` โดยตรง พร้อมปุ่ม **เปิด Wiki** ที่แตก Wiki ออฟไลน์ (เนื้อเรื่อง ตัวละคร ข้อมูลในเกม) จากแพ็กเกจไปไว้ที่ `%LOCALAPPDATA%\AzurPromiliaThaiPatcher\wiki\` ตอนกดครั้งแรก
- **ข่าวในเกม:** แปลประกาศข่าวเป็นภาษาไทย 39 บทความ (`NewsThaiCatalog.json`) เปิด-ปิดจากหน้าหลัก ตอนปิดจะไม่เอาไฟล์เก่าไปทับข่าวที่เกมโหลดใหม่แล้ว
- **ไม่มีม็อดเสริมแล้ว:** ปิด TAA, Async Shaders, ลดเวลารอ Shader, GC, HDR, บังคับ DX11 และฟอนต์ไทยแบบ Font-only ถูกถอดออกใน `v0.6.36-th.1` ถ้าแพตเชอร์รุ่นก่อนทิ้งค่าไว้ หน้าหลักจะมีปุ่มคืนค่าให้กดครั้งเดียว โดยคืนเฉพาะค่าที่ม็อดเหล่านั้นเขียนไว้

### วิธีบิลด์และทดสอบ
ต้องมี .NET 10 SDK บน Windows

```powershell
dotnet publish AzurPromiliaThaiPatcher.csproj -c Release -r win-x64 --no-self-contained -p:PublishSingleFile=true -o publish
```

ตรวจความถูกต้องของ `ThaiPatchPayload.bin` แบบ bit-exact กับโฟลเดอร์เกม JP ต้นฉบับ (ไม่แตะโฟลเดอร์เกมจริง):

```powershell
.\publish\AzurPromiliaThaiPatcher.exe --self-test "<path-to-clean-jp-root>" "<path-to-report.log>"
```
