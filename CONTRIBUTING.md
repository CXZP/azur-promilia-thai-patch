# Contributing

[ภาษาไทยอยู่ด้านล่าง](#ภาษาไทย)

Thanks for wanting to help!

This fork exists to help with Thai in Azur Promilia while staying synced and compatible with upstream [CPDD (Lani27/azur-promilia-english-patch)](https://github.com/Lani27/azur-promilia-english-patch). It's run in spare time, so replies can be slow and work may pause now and then.

## Upstream CPDD contributor credits & kits (`patcher-0.6.23-20261202`)

Indonesian contributors: **rukathebest (Discord)** and **[iotagumi-bit](https://github.com/iotagumi-bit)** ([#27](https://github.com/Lani27/azur-promilia-english-patch/issues/27)).
French contributors: **tonax. (Discord) / [TonySanchezD](https://github.com/TonySanchezD) (GitHub)** and **[pedrokarim](https://github.com/pedrokarim) (GitHub)**.
Brazilian Portuguese contributor: **reinhardwq**.
Spanish contributor: **[KarloZ7715](https://github.com/KarloZ7715)**.
New independent Thai translation: **[CXZP](https://github.com/CXZP)** ([#28](https://github.com/Lani27/azur-promilia-english-patch/issues/28)).
German translation: **[Y4mikuro](https://github.com/Y4mikuro)** and their assisting friend ([#4](https://github.com/Lani27/azur-promilia-english-patch/issues/4)).
Korean translation: **[jinhhyoun-ctrl](https://github.com/jinhhyoun-ctrl)** ([#20](https://github.com/Lani27/azur-promilia-english-patch/issues/20)).

Current kit release: **[translator-files-20261202.5](https://github.com/Lani27/azur-promilia-english-patch/releases/tag/translator-files-20261202.5)**.
English base: `patcher-0.6.23-20261202`. Each file contains **72,213 entries**, including the current English corrections and Charlulu naming.

| Language | ZIP with instructions | Editable JSON | Kit coverage |
| --- | --- | --- | --- |
| Start a new language | [Blank kit](https://github.com/Lani27/azur-promilia-english-patch/releases/download/translator-files-20261202.5/translator-kit.zip) | [translations.json](https://github.com/Lani27/azur-promilia-english-patch/releases/download/translator-files-20261202.5/translations.json) | All 72,213 targets blank |
| Français | [ZIP](https://github.com/Lani27/azur-promilia-english-patch/releases/download/translator-files-20261202.5/translations.fr.zip) | [Editable JSON](https://github.com/Lani27/azur-promilia-english-patch/releases/download/translator-files-20261202.5/translations.fr.json) | 68,790 filled; 3,423 to translate/review |
| Bahasa Indonesia | [ZIP](https://github.com/Lani27/azur-promilia-english-patch/releases/download/translator-files-20261202.5/translations.id.zip) | [Editable JSON](https://github.com/Lani27/azur-promilia-english-patch/releases/download/translator-files-20261202.5/translations.id.json) | 69,184 filled; 3,029 to translate/review |
| Deutsch | [ZIP](https://github.com/Lani27/azur-promilia-english-patch/releases/download/translator-files-20261202.5/translations.de.zip) | [Editable JSON](https://github.com/Lani27/azur-promilia-english-patch/releases/download/translator-files-20261202.5/translations.de.json) | 65,553 filled; 6,660 to translate/review |
| ไทย | [ZIP](https://github.com/Lani27/azur-promilia-english-patch/releases/download/translator-files-20261202.5/translations.th.zip) | [Editable JSON](https://github.com/Lani27/azur-promilia-english-patch/releases/download/translator-files-20261202.5/translations.th.json) | 68,174 filled; 4,039 to translate/review |
| 한국어 | [ZIP](https://github.com/Lani27/azur-promilia-english-patch/releases/download/translator-files-20261202.5/translations.ko.zip) | [Editable JSON](https://github.com/Lani27/azur-promilia-english-patch/releases/download/translator-files-20261202.5/translations.ko.json) | 65,835 filled; 6,378 to translate/review |
| Español | [ZIP](https://github.com/Lani27/azur-promilia-english-patch/releases/download/translator-files-20261202.5/translations.es.zip) | [Editable JSON](https://github.com/Lani27/azur-promilia-english-patch/releases/download/translator-files-20261202.5/translations.es.json) | 68,440 filled; 3,773 to translate/review |
| Português (Brasil) | [ZIP](https://github.com/Lani27/azur-promilia-english-patch/releases/download/translator-files-20261202.5/translations.pt-BR.zip) | [Editable JSON](https://github.com/Lani27/azur-promilia-english-patch/releases/download/translator-files-20261202.5/translations.pt-BR.json) | 66,451 filled; 5,762 to translate/review |

The new Thai kit comes from **CXZP's independent clean-room contribution** ([#28](https://github.com/Lani27/azur-promilia-english-patch/issues/28)). The older withdrawn submission remains withdrawn ([#8](https://github.com/Lani27/azur-promilia-english-patch/issues/8#issuecomment-7229327535)); do not reintroduce its wording. Only submit work you created or have permission to share.

## Two compatible versions of Thai

Both share the same clean-room Thai translation master (plain Unicode, no Private Use characters or `U+200B` in the source JSON):

- **CPDD's version (`language-th-20261202-v0.6.23`):** hosted directly inside [CPDD](https://github.com/Lani27/azur-promilia-english-patch) (`v0.6.23+`, currently `68,174 / 72,213` matched with `4,039` English fallbacks while awaiting the `20261202.5` refresh).
- **This fork's version:** covers all **72,213 / 72,213 (100%)** entries on content `3330236` from the same clean-room master, adding HarfBuzz/PUA cluster shaping, `U+200B` Thai word-wrapping, news translated from CPDD's English news, and pairing with CPDD's English UI graphics while waiting for Thai UI graphics contributors.

## Where to send your work

Either way is fine:

1. **Straight to CPDD:** download the prefilled **ไทย** kit from **[translator-files-20261202.5](https://github.com/Lani27/azur-promilia-english-patch/releases/tag/translator-files-20261202.5)** (every ZIP includes `REVIEW.html` and `review.json` with previous wording) and submit via **[Translation submission](https://github.com/Lani27/azur-promilia-english-patch/issues/new?template=translation.yml)**.
2. **Here first:** open a **Thai Translation** issue in this repository (screenshots + short notes welcome). Wording fixes are applied cleanly in plain Unicode so they work in both this fork and upstream CPDD.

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
4. Keep upstream CPDD files (`channel.json`, `languages.json`, `android-channel.json`) untouched so upstream syncs stay clean.
5. Open a pull request that explains what changed and how you tested it.

## Please keep out of pull requests

- Game executables, or game archives (decrypted or not)
- Translation text from other people who haven't agreed to share it
- Private-use characters (`U+E000–U+F8FF`) or `U+200B` in shared translation JSON files
- Account data, tokens or personal files

---

## ภาษาไทย

ขอบคุณที่แวะมาช่วยกันนะ!

fork นี้ทำไว้ช่วยดูแลฝั่งภาษาไทยของ Azur Promilia โดยซิงก์ตาม [CPDD (Lani27/azur-promilia-english-patch)](https://github.com/Lani27/azur-promilia-english-patch) และใช้ฐานคำแปล clean-room ชุดเดียวกัน ทำตามเวลาว่าง อาจตอบช้าหรือพักไปเป็นช่วง ๆ

### ภาษาไทยสองฝั่งที่ใช้ฐานเดียวกัน

ทั้งสองฝั่งใช้ไฟล์คำแปล clean-room ฐานเดียวกัน (Unicode ปกติ ไม่มี PUA หรือ `U+200B` ในไฟล์ JSON กลาง):

- **ฝั่ง CPDD (`language-th-20261202-v0.6.23`):** โหลดใช้ตรงใน [CPDD](https://github.com/Lani27/azur-promilia-english-patch) ตั้งแต่รุ่น `v0.6.23` ขึ้นไป (ตอนนี้ตรงแล้ว `68,174 / 72,213` รายการ อีก `4,039` รายการ fallback เป็นอังกฤษรออัปโหลดชุด `20261202.5` รอบถัดไป)
- **ฝั่ง fork นี้:** ฐานคำแปลครอบคลุม `content 3330236` ครบ **72,213 / 72,213 (100%)** แล้ว ใช้คำแปลชุดเดียวกันแต่เกลาการแสดงผลเพิ่มให้สวยและอ่านรู้เรื่องที่สุดในเกม ทั้งจัดสระวรรณยุกต์ด้วย HarfBuzz/PUA, ตัดคำไทยด้วย `U+200B`, แปลข่าวเกมต่อจากอังกฤษของ CPDD และใช้ร่วมกับภาพ UI อังกฤษของ CPDD ไปก่อนระหว่างรอคนมาช่วยแบกภาพ UI ภาษาไทย

### ส่งงานที่ไหนดี

ได้ทั้งสองทาง:

1. **ส่งตรงที่ CPDD:** โหลดชุด **ไทย** รุ่นล่าสุดจาก **[translator-files-20261202.5](https://github.com/Lani27/azur-promilia-english-patch/releases/tag/translator-files-20261202.5)** แล้วส่งผ่านฟอร์ม **[Translation submission](https://github.com/Lani27/azur-promilia-english-patch/issues/new?template=translation.yml)**
2. **ส่งที่นี่ก่อน:** เปิด issue แบบ **Thai Translation** ใน repo นี้ (ส่งภาพหน้าจอพร้อมโน้ตสั้น ๆ ได้เลย) คำแก้จะเก็บเป็น Unicode ปกติเพื่อให้ส่งต่อให้ CPDD และใช้กับ fork นี้ได้พร้อมกัน

คำแปลไทยชุดเก่าถูกถอนเพราะบางส่วนคัดลอกมาจากของคนอื่น ([issue #8](https://github.com/Lani27/azur-promilia-english-patch/issues/8)) รบกวนอย่าเอาคำแปลของคนอื่นมาแปะซ้ำนะ

### รูป UI ภาษาไทย

ตอนนี้พึ่งภาพภาษาอังกฤษของ CPDD ไปก่อน (ใช้คู่กับคำแปลไทยของ fork) ใครอยากมาช่วยแบกงานภาพ UI ภาษาไทย ส่งมาที่ fork นี้ได้เลย:

1. หารูปที่อยากทำใน [docs/THAI_UI_GRAPHICS.md](docs/THAI_UI_GRAPHICS.md) มีรายการรูปทุกรูปที่เกมแยกตามภาษา พร้อมขนาดและชื่อไฟล์เกม
2. รูปอยู่ในไฟล์เกมที่เข้ารหัสไว้ ถ้ายังไม่มีรูปต้นฉบับ เปิด issue มาถามได้เลย เดี๋ยวช่วยดึงให้
3. ใช้ขนาดพิกเซลเท่าเดิม (`W × H`) และเซฟเป็น PNG พื้นใส (`RGBA`)
4. ส่งผ่านฟอร์ม **Thai UI Graphics**

### แจ้งบั๊กของ patcher

ถ้า patcher ค้าง คืนค่าหรือกู้คืนไม่ได้ หรือม็อดทำงานแปลก ๆ เปิด issue ด้วยฟอร์ม **Bug Report** แล้วแนบบันทึกจากแท็บ **บันทึก** มาด้วย (ลบ path ส่วนตัวออกได้ตามสบาย)

### แก้โค้ด

1. fork repo แล้วแตก branch จาก `main`
2. เช็กว่า `dotnet build AzurPromiliaThaiPatcher\AzurPromiliaThaiPatcher.csproj -c Release` บิลด์ผ่านโดยไม่มี warning
3. ถ้าแก้ `PatchEngine.cs` ระบบสำรอง/คืนค่า หรือส่วนจัดการ payload ลองกับสำเนาเกม JP เปล่าก่อน แทนเกมที่เล่นจริง
4. อย่าแก้ไฟล์ manifest ของ upstream (`channel.json`, `languages.json`, `android-channel.json`) เพื่อให้ซิงก์ตาม upstream ได้ตลอด
5. เปิด pull request บอกว่าแก้อะไรและทดสอบยังไง

### ขอไม่ใส่สิ่งเหล่านี้ใน pull request

- ไฟล์ exe ของเกม หรือไฟล์ข้อมูลเกม (ถอดรหัสแล้วหรือยังก็ตาม)
- คำแปลของคนอื่นที่เจ้าของยังไม่ได้ตกลงให้ใช้
- อักขระ PUA (`U+E000–U+F8FF`) หรือ `U+200B` ในไฟล์ JSON คำแปลกลาง
- ข้อมูลบัญชี token หรือไฟล์ส่วนตัว
