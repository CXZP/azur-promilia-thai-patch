# Security Policy

[ภาษาไทยอยู่ด้านล่าง](#ภาษาไทย)

## What the patcher does

- **Small network surface:** patching runs offline. The patcher contacts `api.github.com` and `github.com` only to check for, or download, a newer release of this repository. It collects no telemetry and no account details.
- **No runtime injection:** it never attaches to the running game. It changes files only while the game is closed: localization files, and a hotfix file the game loads to show quest and interaction names in full (skipped if another tool's hotfix is already there).
- **Open Wiki:** reads the game's files (never writes them) to extract the wiki's pictures, and loads the game's own `Live2DCubismCore.dll` inside the patcher to draw Soul Essence scenes.
- **Checked writes:** every file it writes is checked against its expected SHA-256 digest, and the original is backed up first.

## Reporting a vulnerability

If you find a file-handling bug, a recovery flaw or another security issue, please open a private security advisory on this repository (**Security → Report a vulnerability**) with steps to reproduce. It'd help a lot if exploit details stay out of public issues.

---

## ภาษาไทย

### patcher ทำอะไรบ้าง

- **ใช้เน็ตน้อยมาก:** ตอนติดตั้งแพตช์ทำงานแบบออฟไลน์ patcher ติดต่อ `api.github.com` กับ `github.com` แค่ตอนเช็กหรือโหลดรุ่นใหม่ของ repo นี้ ไม่เก็บสถิติการใช้งานและไม่เก็บข้อมูลบัญชี
- **ไม่ฉีดโค้ดเข้าเกม:** ไม่ยุ่งกับเกมตอนเปิดอยู่ แก้ไฟล์ตอนปิดเกมเท่านั้น คือไฟล์ภาษา และไฟล์ hotfix ที่เกมโหลดเพื่อแสดงชื่อเควสต์และชื่อจุดโต้ตอบแบบเต็ม (ข้ามถ้ามี hotfix ของเครื่องมืออื่นอยู่แล้ว)
- **ปุ่มเปิด Wiki:** อ่านไฟล์เกม (ไม่เขียน) เพื่อดึงรูปมาใช้ใน Wiki และโหลด `Live2DCubismCore.dll` ของเกมเข้าตัว patcher เพื่อวาดฉาก Soul Essence
- **ตรวจทุกไฟล์ที่เขียน:** ทุกไฟล์ที่เขียนลงไปจะตรวจกับค่า SHA-256 ที่ควรเป็น และสำรองไฟล์ต้นฉบับไว้ก่อนเสมอ

### แจ้งช่องโหว่

ถ้าเจอบั๊กเรื่องการจัดการไฟล์ ปัญหาตอนกู้คืน หรือเรื่องความปลอดภัยอื่นๆ แจ้งแบบส่วนตัวได้ที่ **Security → Report a vulnerability** ใน repo นี้ พร้อมขั้นตอนที่ทำให้เกิดปัญหา และขอให้ไม่โพสต์วิธีโจมตีใน issue สาธารณะ
