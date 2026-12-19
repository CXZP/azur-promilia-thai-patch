# Contributing

[ภาษาไทยอยู่ด้านล่าง](#ภาษาไทย)

Thanks for wanting to help!

This fork exists to help with Thai in Azur Promilia while staying synced and compatible with upstream [CPDD (Lani27/azur-promilia-english-patch)](https://github.com/Lani27/azur-promilia-english-patch). It's run in spare time, so replies can be slow and work may pause now and then.

## Upstream CPDD contributors

Indonesian contributors: **rukathebest (Discord)** and **[iotagumi-bit](https://github.com/iotagumi-bit)** ([#27](https://github.com/Lani27/azur-promilia-english-patch/issues/27)).
French contributors: **tonax. (Discord) / [TonySanchezD](https://github.com/TonySanchezD) (GitHub)** and **[pedrokarim](https://github.com/pedrokarim) (GitHub)**.
Brazilian Portuguese contributor: **reinhardwq**.
Spanish contributor: **[KarloZ7715](https://github.com/KarloZ7715)**.
New independent Thai translation: **[CXZP](https://github.com/CXZP)** ([#28](https://github.com/Lani27/azur-promilia-english-patch/issues/28), [#42](https://github.com/Lani27/azur-promilia-english-patch/issues/42)).
German translation: **[Y4mikuro](https://github.com/Y4mikuro)** and their assisting friend ([#4](https://github.com/Lani27/azur-promilia-english-patch/issues/4)).
Korean translation: **[jinhhyoun-ctrl](https://github.com/jinhhyoun-ctrl)** ([#20](https://github.com/Lani27/azur-promilia-english-patch/issues/20)).

## Download an editable kit

Current kit release: **[translator-files-20261212.1](https://github.com/Lani27/azur-promilia-english-patch/releases/tag/translator-files-20261212.1)**.
The eight kits use the English catalog from `news-20261211`. Each contains **72,244 entries**. Choose one of seven prefilled languages or start with the blank kit.

| Language | ZIP with instructions | Editable JSON | Kit coverage |
| --- | --- | --- | --- |
| Start a new language | [Blank kit](https://github.com/Lani27/azur-promilia-english-patch/releases/download/translator-files-20261212.1/translator-kit.zip) | [translations.json](https://github.com/Lani27/azur-promilia-english-patch/releases/download/translator-files-20261212.1/translations.json) | All 72,244 targets blank |
| Français | [ZIP](https://github.com/Lani27/azur-promilia-english-patch/releases/download/translator-files-20261212.1/translations.fr.zip) | [Editable JSON](https://github.com/Lani27/azur-promilia-english-patch/releases/download/translator-files-20261212.1/translations.fr.json) | 65,951 filled, 6,293 to translate/review |
| Bahasa Indonesia | [ZIP](https://github.com/Lani27/azur-promilia-english-patch/releases/download/translator-files-20261212.1/translations.id.zip) | [Editable JSON](https://github.com/Lani27/azur-promilia-english-patch/releases/download/translator-files-20261212.1/translations.id.json) | 63,594 filled, 8,650 to translate/review |
| Deutsch | [ZIP](https://github.com/Lani27/azur-promilia-english-patch/releases/download/translator-files-20261212.1/translations.de.zip) | [Editable JSON](https://github.com/Lani27/azur-promilia-english-patch/releases/download/translator-files-20261212.1/translations.de.json) | 60,592 filled, 11,652 to translate/review |
| ไทย | [ZIP](https://github.com/Lani27/azur-promilia-english-patch/releases/download/translator-files-20261212.1/translations.th.zip) | [Editable JSON](https://github.com/Lani27/azur-promilia-english-patch/releases/download/translator-files-20261212.1/translations.th.json) | 65,850 filled, 6,394 to translate/review |
| 한국어 | [ZIP](https://github.com/Lani27/azur-promilia-english-patch/releases/download/translator-files-20261212.1/translations.ko.zip) | [Editable JSON](https://github.com/Lani27/azur-promilia-english-patch/releases/download/translator-files-20261212.1/translations.ko.json) | 60,943 filled, 11,301 to translate/review |
| Español | [ZIP](https://github.com/Lani27/azur-promilia-english-patch/releases/download/translator-files-20261212.1/translations.es.zip) | [Editable JSON](https://github.com/Lani27/azur-promilia-english-patch/releases/download/translator-files-20261212.1/translations.es.json) | 62,518 filled, 9,726 to translate/review |
| Português (Brasil) | [ZIP](https://github.com/Lani27/azur-promilia-english-patch/releases/download/translator-files-20261212.1/translations.pt-BR.zip) | [Editable JSON](https://github.com/Lani27/azur-promilia-english-patch/releases/download/translator-files-20261212.1/translations.pt-BR.json) | 60,550 filled, 11,694 to translate/review |

Choose a prefilled kit when your language already exists. These large JSON files are hosted as release downloads. You can download them without a GitHub account; sign in to GitHub to submit an issue. The ZIP includes the full [translator instructions](https://github.com/Lani27/azur-promilia-english-patch/releases/download/translator-files-20261212.1/TRANSLATING.md).

The new Thai kit comes from **CXZP's contribution** ([#28](https://github.com/Lani27/azur-promilia-english-patch/issues/28), [#42](https://github.com/Lani27/azur-promilia-english-patch/issues/42)). The older withdrawn submission remains withdrawn ([#8](https://github.com/Lani27/azur-promilia-english-patch/issues/8#issuecomment-7229327535)); please leave its wording out. It helps to translate from the source by any method you like, and to use someone else's translation only with their permission.

## Two compatible versions of Thai

Both share the same Thai translation master (plain Unicode, no Private Use characters or `U+200B` in the source JSON):

- **CPDD's version (`language-th-20261212.1`):** hosted directly inside [CPDD](https://github.com/Lani27/azur-promilia-english-patch) (`v0.6.36+`): `65,850 / 72,244` entries matched; the other `6,394` still show English until CPDD's next Thai pack update.
- **This fork's version (`v0.6.36-th.2`):** covers all **72,513** entries on content `3538223` from the same master, and works on how Thai looks in game: vowels and tone marks in the right place, Thai line breaks by word, screens adjusted where Thai overflowed, and 39 Thai in-game news articles.

## Where to send your work

Either way is fine:

1. **Straight to CPDD:** download the prefilled **ไทย** kit from **[translator-files-20261212.1](https://github.com/Lani27/azur-promilia-english-patch/releases/tag/translator-files-20261212.1)** (every ZIP includes `REVIEW.html` and `review.json` with previous wording) and submit via **[Translation submission](https://github.com/Lani27/azur-promilia-english-patch/issues/new?template=translation.yml)**.
2. **Here first:** open a **Thai Translation** issue in this repository (screenshots + short notes welcome). Wording fixes are applied cleanly in plain Unicode so they work in both this fork and upstream CPDD.

## Thai UI graphics

CPDD's artwork so far is English, made by hobbyists, and nobody has made Thai graphics yet, so this fork takes them.

1. Find the image in [docs/THAI_UI_GRAPHICS.md](docs/THAI_UI_GRAPHICS.md). It lists every image this build keeps per language, with its size and the game file it's in.
2. The images are inside the game's encrypted files. If you don't have the one you need, just ask in an issue and we'll help.
3. Keep the same pixel size (`W × H`) and save as a transparent PNG (`RGBA`).
4. Send it with the **Thai UI Graphics** issue form.

## Patcher bugs

If the patcher crashes or has trouble restoring or recovering, please open an issue with the **Bug Report** form and include the journal from the **บันทึก** tab (feel free to remove personal paths).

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

fork นี้ทำไว้ช่วยดูแลฝั่งภาษาไทยของ Azur Promilia โดยซิงก์ตาม [CPDD (Lani27/azur-promilia-english-patch)](https://github.com/Lani27/azur-promilia-english-patch) และใช้ฐานคำแปลชุดเดียวกัน ทำตามเวลาว่าง อาจตอบช้าหรือพักไปเป็นช่วง ๆ

### ภาษาไทยสองฝั่งที่ใช้ฐานเดียวกัน

ทั้งสองฝั่งใช้ไฟล์คำแปลฐานเดียวกัน (Unicode ปกติ ไม่มี PUA หรือ `U+200B` ในไฟล์ JSON กลาง):

- **ฝั่ง CPDD (`language-th-20261212.1`):** โหลดใช้ตรงใน [CPDD](https://github.com/Lani27/azur-promilia-english-patch) ได้เลย (ตอนนี้ตรงแล้ว `65,850 / 72,244` รายการ อีก `6,394` รายการยังแสดงเป็นภาษาอังกฤษจนกว่า CPDD จะอัปเดตแพ็กไทยรอบถัดไป)
- **ฝั่ง fork นี้ (`v0.6.36-th.2`):** แปลครบทั้ง **72,513** รายการของ `content 3538223` ใช้คำแปลชุดเดียวกันแต่เกลาการแสดงผลในเกมเพิ่ม ทั้งวางสระและวรรณยุกต์ให้ถูกตำแหน่ง ตัดบรรทัดภาษาไทยตามคำ ปรับหน้าจอที่ข้อความไทยล้น และแปลข่าวในเกม 39 บทความ

### ส่งงานที่ไหนดี

ได้ทั้งสองทาง:

1. **ส่งตรงที่ CPDD:** โหลดชุด **ไทย** รุ่นล่าสุดจาก **[translator-files-20261212.1](https://github.com/Lani27/azur-promilia-english-patch/releases/tag/translator-files-20261212.1)** แล้วส่งผ่านฟอร์ม **[Translation submission](https://github.com/Lani27/azur-promilia-english-patch/issues/new?template=translation.yml)**
2. **ส่งที่นี่ก่อน:** เปิด issue แบบ **Thai Translation** ใน repo นี้ (ส่งภาพหน้าจอพร้อมโน้ตสั้น ๆ ได้เลย) คำแก้จะเก็บเป็น Unicode ปกติเพื่อให้ส่งต่อให้ CPDD และใช้กับ fork นี้ได้พร้อมกัน

คำแปลไทยชุดเก่ายังถูกถอนอยู่ ([issue #8](https://github.com/Lani27/azur-promilia-english-patch/issues/8)) รบกวนอย่าใช้ถ้อยคำจากชุดนั้น จะแปลจากต้นฉบับด้วยวิธีไหนก็ได้ ส่วนคำแปลของคนอื่นใช้ได้เมื่อเจ้าของอนุญาตแล้วเท่านั้น

### รูป UI ภาษาไทย

ตอนนี้พึ่งภาพภาษาอังกฤษของ CPDD ไปก่อน (ใช้คู่กับคำแปลไทยของ fork) ใครอยากมาช่วยแบกงานภาพ UI ภาษาไทย ส่งมาที่ fork นี้ได้เลย:

1. หารูปที่อยากทำใน [docs/THAI_UI_GRAPHICS.md](docs/THAI_UI_GRAPHICS.md) มีรายการรูปทุกรูปที่เกมแยกตามภาษา พร้อมขนาดและชื่อไฟล์เกม
2. รูปอยู่ในไฟล์เกมที่เข้ารหัสไว้ ถ้ายังไม่มีรูปต้นฉบับ เปิด issue มาถามได้เลย เดี๋ยวช่วยดึงให้
3. ใช้ขนาดพิกเซลเท่าเดิม (`W × H`) และเซฟเป็น PNG พื้นใส (`RGBA`)
4. ส่งผ่านฟอร์ม **Thai UI Graphics**

### แจ้งบั๊กของ patcher

ถ้า patcher ค้าง ติดตั้ง คืนค่า หรือกู้คืนไม่ได้ เปิด issue ด้วยฟอร์ม **Bug Report** แล้วแนบบันทึกจากแท็บ **บันทึก** มาด้วย (ลบ path ส่วนตัวออกได้ตามสบาย)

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
