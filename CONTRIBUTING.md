# Contributing

[ภาษาไทยอยู่ด้านล่าง](#ภาษาไทย)

Thanks for wanting to help!

This fork exists to help with Thai in Azur Promilia. It's run in spare time, so replies can be slow and work may pause now and then.

## Two versions of Thai

- **CPDD's version:** [CPDD](https://github.com/Lani27/azur-promilia-english-patch) takes issues from anyone, made by hand, machine translation or an LLM, as long as each line keeps the same spacing, line breaks, placeholders and tags as the English.
- **This fork's version:** the same translation, polished to *try* to look as good as possible in the game: no lines dropped, overflowing or cut off, text sized to fit, the right font, and wording that reads naturally rather than like raw machine translation. That's the aim, not a promise.

## Where to send your work

Either way is fine:

1. **Straight to CPDD:** start from the **blank kit** in [CPDD's contributor guide](https://github.com/Lani27/azur-promilia-english-patch/blob/main/CONTRIBUTING.md) and send it with the **[Translation submission](https://github.com/Lani27/azur-promilia-english-patch/issues/new?template=translation.yml)** form.
2. **Here first:** open a **Thai Translation** issue in this repository. Rough or unfinished work is welcome; it'll be polished here and can be passed on to CPDD too.

The earlier Thai translation was taken down because part of it was copied from someone else's translation ([issue #8](https://github.com/Lani27/azur-promilia-english-patch/issues/8)), so please don't paste in other people's translations.

## Thai UI graphics

CPDD's artwork so far is English, made by hobbyists, and nobody has made Thai graphics yet, so this fork takes them.

1. Find the image in [docs/THAI_UI_GRAPHICS.md](docs/THAI_UI_GRAPHICS.md). It lists every image this build keeps per language, with its size and the game file it's in.
2. The images are inside the game's encrypted files. If you don't have the one you need, just ask in an issue and we'll help.
3. Keep the same pixel size (`W × H`) and save as a transparent PNG (`RGBA`).
4. Send it with the **Thai UI Graphics** issue form.

## Patcher bugs

If the patcher crashes, has trouble restoring or recovering, or a mod misbehaves, please open an issue with the **Bug Report** form and include the journal from the **บันทึก** tab (feel free to remove personal paths).

## Code changes

1. Fork the repository and create a branch from `main`.
2. Make sure `dotnet build AzurPromiliaThaiPatcher\AzurPromiliaThaiPatcher.csproj -c Release` builds with zero warnings.
3. If you change `PatchEngine.cs`, backup/restore or payload handling, please test on a temporary copy of a clean JP installation rather than your live game.
4. Open a pull request that explains what changed and how you tested it.

## Please keep out of pull requests

- Game executables, or game archives (decrypted or not)
- Translation text from other people who haven't agreed to share it
- Account data, tokens or personal files

---

## ภาษาไทย

ขอบคุณที่อยากช่วย!

fork นี้ตั้งขึ้นมาช่วยงานภาษาไทยของ Azur Promilia ทำตามเวลาว่าง อาจตอบช้าหรือหยุดไปบ้างเป็นช่วงๆ

### Thai มีสองเวอร์ชัน

- **เวอร์ชันของ CPDD:** [CPDD](https://github.com/Lani27/azur-promilia-english-patch) รับ issue จากทุกคน จะแปลมือ ใช้ MTL หรือ LLM ก็ได้ ขอแค่แต่ละบรรทัดเว้นวรรค ตัดบรรทัด placeholder และแท็กตรงกับภาษาอังกฤษ
- **เวอร์ชันของ fork นี้:** คำแปลเดียวกัน แต่เกลาให้*พยายาม*แสดงผลในเกมได้ดีที่สุด ข้อความไม่ตก ไม่ล้น ไม่ขาด ขนาดพอดี ฟอนต์ถูก และอ่านแล้วเป็นธรรมชาติ ไม่ใช่ MTL ดิบๆ เป็นเป้าหมาย ไม่ใช่สัญญา

### ส่งงานที่ไหนดี

ได้ทั้งสองทาง:

1. **ส่งตรงที่ CPDD:** เริ่มจาก **blank kit** ใน[คู่มือของ CPDD](https://github.com/Lani27/azur-promilia-english-patch/blob/main/CONTRIBUTING.md) แล้วส่งผ่านฟอร์ม **[Translation submission](https://github.com/Lani27/azur-promilia-english-patch/issues/new?template=translation.yml)**
2. **ส่งที่นี่ก่อน:** เปิด issue แบบ **Thai Translation** ใน repo นี้ งานที่ยังหยาบหรือยังไม่เสร็จก็ส่งมาได้ เดี๋ยวช่วยเกลาให้ แล้วส่งต่อให้ CPDD ได้ด้วย

คำแปลไทยชุดเก่าถูกถอนเพราะส่วนหนึ่งคัดลอกมาจากคำแปลของคนอื่น ([issue #8](https://github.com/Lani27/azur-promilia-english-patch/issues/8)) เลยขอว่าอย่าเอาคำแปลของคนอื่นมาแปะนะ

### รูป UI ภาษาไทย

งานภาพของ CPDD ตอนนี้มีแต่ภาษาอังกฤษ ที่คนในคอมมูนิตี้ทำเป็นงานอดิเรก ยังไม่มีใครทำรูปภาษาไทย รูปไทยจึงส่งที่ fork นี้

1. หารูปที่อยากทำใน [docs/THAI_UI_GRAPHICS.md](docs/THAI_UI_GRAPHICS.md) ในนั้นมีรายการรูปทุกรูปที่เกมรุ่นนี้แยกไว้ตามภาษา พร้อมขนาดและไฟล์เกมที่เก็บรูปนั้น
2. รูปอยู่ในไฟล์เกมที่เข้ารหัสไว้ ถ้ายังไม่มีรูปที่ต้องใช้ เปิด issue มาถามได้เลย เดี๋ยวช่วยหาให้
3. ใช้ขนาดพิกเซลเท่าเดิม (`W × H`) และเซฟเป็น PNG พื้นใส (`RGBA`)
4. ส่งผ่านฟอร์ม **Thai UI Graphics**

### แจ้งบั๊กของ patcher

ถ้า patcher ค้าง คืนค่าหรือกู้คืนไม่ได้ หรือม็อดทำงานแปลกๆ เปิด issue ด้วยฟอร์ม **Bug Report** แล้วแนบบันทึกจากแท็บ **บันทึก** มาด้วย (ลบ path ส่วนตัวออกได้ตามสบาย)

### แก้โค้ด

1. fork repo แล้วแตก branch จาก `main`
2. เช็กว่า `dotnet build AzurPromiliaThaiPatcher\AzurPromiliaThaiPatcher.csproj -c Release` บิลด์ผ่านโดยไม่มี warning
3. ถ้าแก้ `PatchEngine.cs` ระบบสำรองและคืนค่า หรือส่วนที่จัดการ payload ลองกับสำเนาเกม JP ที่ยังไม่แก้อะไร แทนเกมที่เล่นอยู่จริง
4. เปิด pull request บอกว่าแก้อะไรและทดสอบยังไง

### ขอไม่ใส่สิ่งเหล่านี้ใน pull request

- ไฟล์ exe ของเกม หรือไฟล์ข้อมูลเกม (ถอดรหัสแล้วหรือยังก็ตาม)
- คำแปลของคนอื่นที่เจ้าของยังไม่ได้ตกลงให้ใช้
- ข้อมูลบัญชี token หรือไฟล์ส่วนตัว
