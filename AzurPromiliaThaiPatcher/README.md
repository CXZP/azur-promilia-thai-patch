# Azur Promilia Thai Patcher (source)

[ภาษาไทยอยู่ด้านล่าง](#ภาษาไทย)

Source code for the Thai patch installer for **Azur Promilia JP** (Build `3273853`): a single-file WPF app (.NET 10) that works offline.

> [!IMPORTANT]
> This folder has no Thai translation yet. `ThaiPatchPayload.bin` (the embedded Thai text and fonts) and `NewsThaiCatalog.json` (Thai in-game news) were removed because they were built from the withdrawn translation. The buttons that need them stay off until new files exist.

## What works in this code
- **Backup and restore:** original JP files are backed up with SHA-256 checks before every change, and can be restored to Japanese.
- **Recovery after an interrupted install:** a checkpoint is saved before each file is written; if the app closes mid-way, the next launch offers a recover button.
- **Install from a folder or ZIP:** use a Thai mod you're allowed to use, from the "ตำแหน่งไฟล์" tab.
- **10 optional mods:**
  - Motion sickness: disable Motion Blur, Radial Blur and camera shake
  - Visual and UI: disable TAA, no character fade with expanded pitch, hide the on-screen UID
  - Performance (`boot.config`): Async Shaders (DX11), lower async shader wait, lower GC time slice, HDR Display
- **Removing old add-ons:** if you turned on Thai news or the Thai font for CPDD with an old release, its remove button still works.

## Building
You'll need the .NET 10 SDK on Windows.

```powershell
dotnet publish AzurPromiliaThaiPatcher.csproj -c Release -r win-x64 --no-self-contained -p:PublishSingleFile=true -o publish
```

`--self-test` checks the embedded Thai patch, so there's nothing to check until new files are added.

---

## ภาษาไทย

โค้ดของตัวติดตั้งแพตช์ภาษาไทยสำหรับ **Azur Promilia JP** (Build `3273853`) เป็นแอป WPF (.NET 10) ไฟล์เดียว ทำงานแบบออฟไลน์

> [!IMPORTANT]
> โฟลเดอร์นี้ยังไม่มีคำแปลภาษาไทย ไฟล์ `ThaiPatchPayload.bin` (ข้อความไทยและฟอนต์ที่ฝังในแอป) กับ `NewsThaiCatalog.json` (ข่าวในเกมภาษาไทย) ถูกเอาออก เพราะสร้างจากคำแปลชุดที่ถอนไป ปุ่มที่ต้องใช้ไฟล์พวกนี้จึงยังปิดอยู่ จนกว่าจะมีไฟล์ชุดใหม่

### ใช้อะไรได้บ้าง
- **สำรองและคืนค่า:** สำรองไฟล์ต้นฉบับ JP พร้อมตรวจ SHA-256 ก่อนแก้ทุกครั้ง และคืนค่าเป็นภาษาญี่ปุ่นได้
- **กู้คืนเมื่อติดตั้งค้าง:** บันทึก checkpoint ก่อนเขียนแต่ละไฟล์ ถ้าแอปปิดกลางทาง เปิดใหม่จะมีปุ่มกู้คืนให้
- **ติดตั้งจากโฟลเดอร์หรือ ZIP:** ใช้ม็อดภาษาไทยที่คุณใช้ได้ ผ่านแท็บ "ตำแหน่งไฟล์"
- **ม็อดเสริม 10 รายการ:**
  - ลดอาการเวียนหัว: ปิด Motion Blur, ปิด Radial Blur, ปิดกล้องสั่น
  - ภาพและ UI: ปิด TAA, ไม่ซ่อนตัวละครเมื่อซูมใกล้และขยายมุมก้มเงย, ซ่อนเลข UID บนหน้าจอ
  - ประสิทธิภาพ (`boot.config`): Async Shaders (DX11), ลดเวลารอ Async Shader, ลดเวลา GC ต่อรอบ, เปิด HDR Display
- **ถอนของเดิม:** ถ้าเคยเปิดข่าวไทยหรือฟอนต์ไทยสำหรับ CPDD ด้วยรุ่นเก่า ปุ่มถอนยังใช้ได้

### วิธีบิลด์
ต้องมี .NET 10 SDK บน Windows

```powershell
dotnet publish AzurPromiliaThaiPatcher.csproj -c Release -r win-x64 --no-self-contained -p:PublishSingleFile=true -o publish
```

`--self-test` ใช้ตรวจแพตช์ไทยที่ฝังในแอป ตอนนี้จึงยังไม่มีอะไรให้ตรวจ จนกว่าจะเพิ่มไฟล์ชุดใหม่
