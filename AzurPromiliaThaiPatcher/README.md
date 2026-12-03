# Azur Promilia Thai Patcher (source)

[ภาษาไทยอยู่ด้านล่าง](#ภาษาไทย)

Source code for the Thai patch installer for **Azur Promilia JP** (`v0.6.26-th.1`, aligned with CPDD `v0.6.26` / content `3330236`): a lightweight single-file WPF app (.NET 10, `~978 KB`) that automatically downloads `ThaiPatchPayload.bin` (`125.9 MB`) from GitHub Releases with SHA-256 verification.

> [!NOTE]
> The clean-room Thai translation (`72,213 / 72,213`, 100% on content `3330236`) and `32` Thai in-game news articles are ready. Binary payload `ThaiPatchPayload.bin` is hosted in GitHub Releases (`v0.6.26-th.1`) and cached automatically in `%LOCALAPPDATA%\AzurPromiliaThaiPatcher\`.

## What works in this code
- **Backup and restore:** original JP files are backed up with SHA-256 checks before every change, and can be restored to Japanese.
- **CPDD `English Graphic Replacement` coexistence:** patches `0release_default_package_3330236.bytes` in-place (`manifest_patch` + auto MD5) so Thai text installs cleanly on top of CPDD's English UI graphics and optional mods.
- **Direct game launch & Local Wiki:** primary **เข้าเกม** button launches `AzurPromiliaJP.exe` directly (with optional `-force-d3d11` for upscalers), plus an **เปิด Wiki** button for `story_reader.html`.
- **12 optional mods (rebased for Build `3330236`):**
  - Motion sickness: disable Motion Blur, Radial Blur, Shared Camera Shake, and Camera Smoothing
  - Visual and UI: disable TAA, no character fade with expanded pitch, hide HUD UID
  - Performance & Display: Async Shaders (DX11), lower async shader wait, lower GC time slice, HDR Display, Force DX11 (`-force-d3d11`)
  - In-Game News: 32 clean-room Thai announcements (`NewsThaiCatalog.json`)

## Building
You'll need the .NET 10 SDK on Windows.

```powershell
dotnet publish AzurPromiliaThaiPatcher.csproj -c Release -r win-x64 --no-self-contained -p:PublishSingleFile=true -o publish
```

`--self-test` checks the embedded Thai patch, so there's nothing to check until new files are added.

---

## ภาษาไทย

โค้ดของตัวติดตั้งแพตช์ภาษาไทยสำหรับ **Azur Promilia JP** (`v0.6.26-th.1`, วิ่งตามเลขรุ่น CPDD `v0.6.26` / content `3330236`) เป็นแอป WPF (.NET 10) ไฟล์เดียวขนาดเบา (`~978 KB`) ที่ดาวน์โหลด `ThaiPatchPayload.bin` (`125.9 MB`) จาก GitHub Releases พร้อมตรวจ SHA-256 อัตโนมัติ

> [!NOTE]
> คำแปลไทยชุด clean-room (`72,213 / 72,213` ครบ 100% บน content `3330236`) และข่าวในเกม `32` บทความพร้อมใช้งานแล้ว ไฟล์ `ThaiPatchPayload.bin` แยกโฮสต์ไว้บน GitHub Releases (`v0.6.26-th.1`) และแคชอัตโนมัติใน `%LOCALAPPDATA%\AzurPromiliaThaiPatcher\`

### ใช้อะไรได้บ้าง
- **สำรองและคืนค่า:** สำรองไฟล์ต้นฉบับ JP พร้อมตรวจ SHA-256 ก่อนแก้ทุกครั้ง และคืนค่าเป็นภาษาญี่ปุ่นได้
- **ใช้งานร่วมกับ CPDD `English Graphic Replacement` ได้:** แก้ตาราง `0release_default_package_3330236.bytes` แบบ in-place (`manifest_patch` + MD5 อัตโนมัติ) ลงภาษาไทยทับภาพ UI อังกฤษและม็อดเสริมของ CPDD ได้โดยไม่ชนกัน
- **เปิดเกมตรง & Local Wiki:** ปุ่ม **เข้าเกม** เปิด `AzurPromiliaJP.exe` โดยตรง (รองรับ `-force-d3d11` สำหรับ Upscaler) พร้อมปุ่ม **เปิด Wiki** (`story_reader.html`)
- **ม็อดเสริม 12 รายการ (อัปเดต offset ตรง Build `3330236`):**
  - ลดอาการเวียนหัว: ปิด Motion Blur, ปิด Radial Blur, ปิดกล้องสั่น, ปิด Camera Smoothing
  - ภาพและ UI: ปิด TAA, ไม่ซ่อนตัวละครเมื่อซูมใกล้และขยายมุมก้มเงย, ซ่อนเลข UID บนหน้าจอ
  - ประสิทธิภาพและจอภาพ: Async Shaders (DX11), ลดเวลารอ Async Shader, ลดเวลา GC ต่อรอบ, เปิด HDR Display, บังคับเปิดเกมด้วย DX11 (`-force-d3d11`)
  - ข่าวในเกม: แปลประกาศข่าวภาษาไทยครบ 32 บทความ (`NewsThaiCatalog.json`)

### วิธีบิลด์
ต้องมี .NET 10 SDK บน Windows

```powershell
dotnet publish AzurPromiliaThaiPatcher.csproj -c Release -r win-x64 --no-self-contained -p:PublishSingleFile=true -o publish
```

`--self-test` ใช้ตรวจแพตช์ไทยที่ฝังในแอป ตอนนี้จึงยังไม่มีอะไรให้ตรวจ จนกว่าจะเพิ่มไฟล์ชุดใหม่
