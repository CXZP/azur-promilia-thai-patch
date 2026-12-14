# Thai UI graphics · รูป UI ภาษาไทย

Which in-game images contain Japanese text, what they say and the size to keep. Thai versions are welcome here through the **Thai UI Graphics** issue form, since CPDD's artwork is English only so far.

รายการรูปในเกมที่มีตัวหนังสือญี่ปุ่น ข้อความต้นฉบับ และขนาดที่ต้องคงไว้ งานภาพของ CPDD ตอนนี้มีแต่ภาษาอังกฤษ รูปภาษาไทยจึงส่งที่ fork นี้ได้เลย ผ่านฟอร์ม **Thai UI Graphics**

> [!NOTE]
> The images are inside the game's encrypted files. If you don't have the one you need, open an issue and ask; we'll help. Thai wording on the images should be translated fresh from the Japanese and English, to match the new translation.
>
> รูปอยู่ในไฟล์เกมที่เข้ารหัสไว้ ถ้ายังไม่มีรูปที่ต้องใช้ เปิด issue มาถามได้ เดี๋ยวช่วยหาให้ คำไทยบนรูปแปลใหม่จากต้นฉบับญี่ปุ่นและอังกฤษ ให้เข้ากับคำแปลชุดใหม่

## How many images? · มีรูปทั้งหมดกี่รูป

In Build `3421686` the game keeps **151** images separately per language under `Assets/ResourcesLang/jp/`: **120** single images and **31** sprite atlases (33 atlas pages). All of them are in `AzurPromiliaJP_Data/.res/default_package/BundleFiles/`. CPDD has made English versions of **74** so far (63 single images and 11 atlases), which leaves **77** with no English or Thai version yet. A few of these are plain backgrounds without text, and text painted into shared, non-language art isn't counted. The full list is in [section 4](#4-every-language-specific-image-in-build-3421686--รูปทุกรูปที่แยกตามภาษาใน-build-3421686).

ใน Build `3421686` เกมแยกรูปไว้ตามภาษา **151** รูป อยู่ใต้ `Assets/ResourcesLang/jp/` เป็นรูปเดี่ยว **120** รูป และ sprite atlas **31** ชุด (33 หน้า) ทั้งหมดอยู่ใน `AzurPromiliaJP_Data/.res/default_package/BundleFiles/` ตอนนี้ CPDD ทำเวอร์ชันอังกฤษไปแล้ว **74** รูป (รูปเดี่ยว 63 และ atlas 11) ยังเหลือ **77** รูปที่ยังไม่มีทั้งอังกฤษและไทย บางรูปเป็นพื้นหลังเปล่าไม่มีตัวหนังสือ และไม่ได้นับตัวหนังสือที่วาดติดอยู่ในภาพที่ใช้ร่วมกันทุกภาษา รายการเต็มอยู่ใน[หัวข้อ 4](#4-every-language-specific-image-in-build-3421686--รูปทุกรูปที่แยกตามภาษาใน-build-3421686)

---

## 1. Names kept in English · ชื่อเฉพาะที่คงเป็นภาษาอังกฤษ (ไม่ถอดเสียงเป็นไทย)
- `キボ` → **Kibo**
- `ソザンカ` → **Zuzanka**
- `スターボーン` → **Starborn**
- `スターリンク` → **Starlink**
- `フリス` → **Fleece**
- `ルミィ` → **Lumi**
- `アズールプロミリア` → **Azur Promilia** (คงโลโก้อังกฤษทางการ)
- `塗山小玉` → **Tushan Xiaoyu**
- `シャーマン` → **Shaman**

---

## 2. Original text in CPDD's images (Japanese / English) · ข้อความต้นฉบับในรูปที่ CPDD ทำแล้ว

### ป้ายระบบ & การต่อสู้ (SpriteAtlas / UI หลัก)
- `[14] tex_vx_herofavor_word_upgrade` (`絆アップ` / Bond Up)
- `[15] ActivityPropFollow` (Great Fairy Lumi's Guidance)
- `[16] BattleSettle` (`戦闘失敗` / Battle Failed)
- `[17] EntrustTask` (`依頼完了` / Commission Complete)
- `[18] Login` + `[66] tex_login_icon_logo2`
- `[19] MultipleTeam` (`行動開始` / `行動終了`)
- `[20] PetEvo` (`スキル変更！` / `スキル進化！`)
- `[21] PetGene` (Factor Mutation! / Factor Gained)
- `[22] PlayerCardPage` (`キャラ表示` / `キボ表示`)
- `[23] RecommendPage` (`新規乗りもの` / `煌めく夜の誓い`)
- `[24] Wishlist` (`達成` / Achieved)
- `[25] WorldLevelNew` (`現在の難易度`)
- `[44] tex_common_word_success02` (`スターリンク成功!!`)
- `[67] tex_pointexchange_bg_title_08` (`星灯り交換所`)
- `[26] tex_abyss_main_image_23` (`天道の余塵` / Celestial Residue)

### ชื่อบทเนื้อเรื่องหลัก (Main Quest Chapters)
- `[46] tex_dungeonentrust_chapter_logo_01` (`シャーマンの手記`)
- `[47] tex_dungeonentrust_chapter_logo_02` (`ソザンカ神話`)
- `[48] tex_dungeonentrust_chapter_logo_03` (`大狼伝説`)
- `[49] tex_dungeonentrust_chapter_logo_04` (`狂風来たりて`)

### อีเวนต์ & แบนเนอร์หลัก (Events & Banners)
- `[05, 06, 07, 08, 35, 36, 37, 38, 39, 82]` (`原初の星灯り` / Primal Starlight)
- `[09, 10, 27]` (`夕霞を追いかけて` / Chasing the Evening Haze)
- `[28] tex_rewards_guide_title` (`旅立ちの特典ガイド`)
- `[29] tex_gameevents_charactorplay_maintitle01` (`星影の予兆`)
- `[30] tex_activity_title` (`浮遊する夢幻`)
- `[31, 43]` (`星海の贈りもの` / Gift of the Starry Sea)
- `[32, 58]` (`小さな侠客育成` / Little Knight-Errant Training)
- `[33] tex_gameevents_zlzg_titleparts01` (`御霊の戦歌` / Spirit's War Song)
- `[34] tex_game_events_gift_350001_img_banner_image03` (`朝露の贈りもの`)
- `[40, 41, 61]` (`星降る旅行記` / Starfall Travelogue)
- `[42, 52, 59]` (`星旅の記録・旅立ち` / Star Journey Record: Departure)
- `[50, 60]` (`刃鳴散る！狩猟の祭典` / Blades Ring! The Hunting Festival)
- `[51, 81]` (`芽吹きの旅路` / Journey of Sprouting)
- `[53] tex_illustratedbook_readings_bg_bookbanner02_1` (`フリス街角ニュース`)
- `[68, 80]` (`花逢ひの縁契りて` / Pledging Ties Where Flowers Meet)
- `[69] tex_cul101010_endcolltion_bgtxt` (`花逢ひの縁`)
- `[79] tex_kibo_survey01_logo_01` (`キボ偵察隊`)

### แบนเนอร์กาชา & โหมดฝึกฝน (Gacha & Training)
- `[54] tex_main_banner_101` (`桃色うさぎの宴` / おすすめ)
- `[55] tex_main_banner_102` (`春還る花亭`)
- `[56] tex_main_banner_109` (Moon-Viewing Palace)
- `[57] tex_main_banner_110` (Scarlet Night Infiltration / Recommended)
- `[62] tex_main_banner_gacha_1001` (`桃花の契り`)
- `[63] tex_main_banner_gacha_1002` (Blade with a Hidden Flameheart)
- `[64] tex_main_banner_gacha_2001` (`花霞を胸に`)
- `[65] tex_main_banner_gacha_2002` (The Lone Sword Returns to Its Sheath)
- `[11] tex_vx_scenario_outer` (`邂逅` / Encounter)
- `[12] tex_vx_scenario_outer_cul104001` (`よき友`)
- `[13] tex_vx_scenario_star` (`縁起` / Omikuji)
- `[45] tex_cul101010_window_word_01` (`最終試験の日`)
- `[72] tex_cul101010_trial02_text_01` (Exam)
- `[73, 75]` (`修行` / Training)
- `[74] tex_cul104001_window_word_01` (`凱旋日`)
- `[70, 83, 71]` (Finding Your Way / Great Progress / Guided by Fate)
- `[76, 77, 78]` (Unyielding / Mastery Through Practice / Sword and Heart as One)
- `[00] tex_achievement_text_1` (`遥かな大地`)
- `[01] tex_achievement_text_2` (`星巡る旅路`)
- `[02] tex_achievement_text_3` (`星が刻む時`)
- `[03] tex_achievement_text_4` (`満天の星絆`)
- `[04] tex_achievement_text_5` (`歴戦の栄光`)

---

## 3. File names and sizes of CPDD's images · ชื่อไฟล์และขนาดภาพที่ CPDD ทำแล้ว (80 ไฟล์)

| # | Filename | Size (px) |
| :---: | :--- | :---: |
| `00` | `00_tex_achievement_text_1.png` | `244 × 124` |
| `01` | `01_tex_achievement_text_2.png` | `244 × 124` |
| `02` | `02_tex_achievement_text_3.png` | `244 × 124` |
| `03` | `03_tex_achievement_text_4.png` | `244 × 124` |
| `04` | `04_tex_achievement_text_5.png` | `244 × 124` |
| `05` | `05_tex_gameevents_starbornlevel_maintitle.png` | `740 × 380` |
| `08` | `08_tex_gameevents_starbornlevel_maintitle_glow.png` | `740 × 380` |
| `11` | `11_tex_vx_scenario_outer.png` | `256 × 512` |
| `12` | `12_tex_vx_scenario_outer_cul104001.png` | `256 × 512` |
| `13` | `13_tex_vx_scenario_star.png` | `256 × 512` |
| `14` | `14_tex_vx_herofavor_word_upgrade.png` | `256 × 128` |
| `15` | `15_activitypropfollow.png` | `512 × 1024` |
| `16` | `16_battlesettle.png` | `512 × 1024` |
| `17` | `17_entrusttask.png` | `2048 × 2048` |
| `18` | `18_login.png` | `512 × 1024` |
| `19` | `19_multipleteam.png` | `512 × 512` |
| `20` | `20_petevo.png` | `1024 × 2048` |
| `21` | `21_petgene.png` | `512 × 1024` |
| `22` | `22_playercardpage.png` | `2048 × 2048` |
| `23` | `23_recommendpage.png` | `2048 × 2048` |
| `24` | `24_wishlist.png` | `256 × 512` |
| `25` | `25_worldlevelnew.png` | `1024 × 1024` |
| `26` | `26_tex_abyss_main_image_23.png` | `716 × 220` |
| `27` | `27_tex_game_events_langstring_word_logo.png` | `612 × 260` |
| `28` | `28_tex_rewards_guide_title.png` | `620 × 164` |
| `29` | `29_tex_gameevents_charactorplay_maintitle01.png` | `640 × 200` |
| `30` | `30_tex_activity_title.png` | `760 × 460` |
| `31` | `31_tex_game_events_day_attendance_bg_btnrukou.png` | `516 × 252` |
| `32` | `32_tex_gameevents_seven_day_word_01.png` | `648 × 144` |
| `33` | `33_tex_gameevents_zlzg_titleparts01.png` | `400 × 140` |
| `34` | `34_tex_game_events_gift_350001_img_banner_image03.png` | `760 × 460` |
| `35` | `35_tex_gameevents_starbornlevel_maintitle.png` | `740 × 380` |
| `36` | `36_tex_gameevents_starbornlevel_maintitle_01.png` | `264 × 260` |
| `37` | `37_tex_gameevents_starbornlevel_maintitle_02.png` | `172 × 168` |
| `38` | `38_tex_gameevents_starbornlevel_maintitle_03.png` | `284 × 168` |
| `39` | `39_tex_gameevents_starbornlevel_maintitle_glow.png` | `740 × 380` |
| `40` | `40_tex_attendance2d_sign_logo_01.png` | `960 × 480` |
| `41` | `41_tex_attendance2d_sign_logotitle2.png` | `504 × 180` |
| `42` | `42_tex_activity_travellog_title_text.png` | `584 × 168` |
| `43` | `43_tex_ndaysigm_title_cn_words_01.png` | `490 × 219` |
| `44` | `44_tex_common_word_success02.png` | `780 × 276` |
| `45` | `45_tex_cul101010_window_word_01.png` | `600 × 120` |
| `46` | `46_tex_dungeonentrust_chapter_logo_01.png` | `484 × 200` |
| `47` | `47_tex_dungeonentrust_chapter_logo_02.png` | `484 × 200` |
| `48` | `48_tex_dungeonentrust_chapter_logo_03.png` | `484 × 200` |
| `49` | `49_tex_dungeonentrust_chapter_logo_04.png` | `484 × 200` |
| `50` | `50_tex_cul104001_cultivate_bg_story.png` | `760 × 460` |
| `51` | `51_tex_game_events_mainstory_worg_logo_text.png` | `516 × 268` |
| `52` | `52_tex_gameevents_starjourney_logo_01.png` | `736 × 312` |
| `53` | `53_tex_illustratedbook_readings_bg_bookbanner02_1.png` | `1028 × 136` |
| `54` | `54_tex_main_banner_101.png` | `524 × 86` |
| `55` | `55_tex_main_banner_102.png` | `524 × 86` |
| `56` | `56_tex_main_banner_109.png` | `524 × 86` |
| `57` | `57_tex_main_banner_110.png` | `524 × 86` |
| `58` | `58_tex_main_banner_209.png` | `524 × 86` |
| `59` | `59_tex_main_banner_210.png` | `524 × 86` |
| `60` | `60_tex_main_banner_216.png` | `524 × 86` |
| `61` | `61_tex_main_banner_218.png` | `524 × 86` |
| `62` | `62_tex_main_banner_gacha_1001.png` | `524 × 86` |
| `63` | `63_tex_main_banner_gacha_1002.png` | `524 × 86` |
| `64` | `64_tex_main_banner_gacha_2001.png` | `524 × 86` |
| `65` | `65_tex_main_banner_gacha_2002.png` | `524 × 86` |
| `66` | `66_tex_login_icon_logo2.png` | `932 × 704` |
| `67` | `67_tex_pointexchange_bg_title_08.png` | `240 × 92` |
| `68` | `68_tex_gameevents_huahuiyuanjie_title.png` | `660 × 180` |
| `69` | `69_tex_cul101010_endcolltion_bgtxt.png` | `812 × 656` |
| `70` | `70_tex_cul101010_trainshow_txt_bad.png` | `800 × 400` |
| `71` | `71_tex_cul101010_trainshow_txt_perfect.png` | `800 × 400` |
| `72` | `72_tex_cul101010_trial02_text_01.png` | `216 × 624` |
| `73` | `73_tex_cul101010_trial02_text_02.png` | `140 × 536` |
| `74` | `74_tex_cul104001_window_word_01.png` | `600 × 120` |
| `75` | `75_tex_cul104001_trial02_text_02.png` | `140 × 536` |
| `76` | `76_tex_104001_trainshow_txt_bad.png` | `800 × 400` |
| `77` | `77_tex_104001_trainshow_txt_good.png` | `800 × 400` |
| `78` | `78_tex_104001_trainshow_txt_perfect.png` | `800 × 400` |
| `79` | `79_tex_kibo_survey01_logo_01.png` | `724 × 248` |
| `80` | `80_tex_main_banner_208.png` | `524 × 86` |
| `81` | `81_tex_main_banner_212.png` | `524 × 86` |
| `82` | `82_tex_main_banner_213.png` | `524 × 86` |
| `83` | `83_tex_cul101010_trainshow_txt_good.png` | `800 × 400` |

---

## 4. Every language-specific image in Build 3421686 · รูปทุกรูปที่แยกตามภาษาใน Build 3421686

`✓ [NN]` means CPDD has an English version (the number matches sections 2 and 3); `–` means nobody has made one yet. Bundle files are in `AzurPromiliaJP_Data/.res/default_package/BundleFiles/`.

`✓ [NN]` คือ CPDD ทำเวอร์ชันอังกฤษแล้ว (เลขตรงกับหัวข้อ 2 และ 3) `–` คือยังไม่มีใครทำ ไฟล์ bundle อยู่ใน `AzurPromiliaJP_Data/.res/default_package/BundleFiles/`

### รูปเดี่ยว / Single images (120)

| In-game path (`Assets/ResourcesLang/jp/…`) | Size | Bundle file (`.res/default_package/BundleFiles/`) | CPDD EN |
| :--- | :---: | :--- | :---: |
| `Prefab/UI/ActivitySunSet/tex_game_events_langstring_word_logo.png` | `610 × 260` | `4n25nkm8tqka2wtfkygjng.r` | ✓ `[09]` |
| `Prefab/UI/ActivitySunSet/tex_game_events_mainstory_img_bg03.png` | `356 × 213` | `4n25nkm8tqka2wtfkygjng.r` | – |
| `Prefab/UI/ActivitySunSet/tex_game_events_mainstory_img_bg04.png` | `356 × 213` | `4n25nkm8tqka2wtfkygjng.r` | – |
| `Prefab/UI/ActivitySunSet/tex_game_events_mainstory_img_black.png` | `49 × 51` | `4n25nkm8tqka2wtfkygjng.r` | – |
| `Prefab/UI/ActivitySunSet/tex_game_events_mainstory_img_cloud.png` | `477 × 175` | `4n25nkm8tqka2wtfkygjng.r` | – |
| `Prefab/UI/ActivitySunSet/tex_game_events_mainstory_img_inverted01.png` | `430 × 42` | `4n25nkm8tqka2wtfkygjng.r` | – |
| `Prefab/UI/ActivitySunSet/tex_game_events_mainstory_img_line.png` | `455 × 3` | `4n25nkm8tqka2wtfkygjng.r` | – |
| `Prefab/UI/ActivitySunSet/tex_game_events_mainstory_img_text1.png` | `51 × 53` | `4n25nkm8tqka2wtfkygjng.r` | – |
| `Prefab/UI/ActivitySunSet/tex_game_events_mainstory_img_text2.png` | `51 × 53` | `4n25nkm8tqka2wtfkygjng.r` | – |
| `Prefab/UI/ActivitySunSet/tex_game_events_mainstory_img_text3.png` | `51 × 53` | `4n25nkm8tqka2wtfkygjng.r` | – |
| `Prefab/UI/ActivitySunSet/tex_game_events_mainstory_img_text4-1.png` | `51 × 53` | `4n25nkm8tqka2wtfkygjng.r` | – |
| `Prefab/UI/ActivitySunSet/tex_game_events_mainstory_img_text4.png` | `51 × 53` | `4n25nkm8tqka2wtfkygjng.r` | – |
| `Prefab/UI/ActivitySunSet/tex_game_events_mainstory_img_text5.png` | `389 × 151` | `4n25nkm8tqka2wtfkygjng.r` | ✓ `[10]` |
| `Prefab/UI/ActivitySunSet/tex_game_events_mainstory_img_text6.png` | `454 × 57` | `4n25nkm8tqka2wtfkygjng.r` | – |
| `Prefab/UI/ActivitySunSet/tex_mask_025.png` | `256 × 256` | `4n25nkm8tqka2wtfkygjng.r` | – |
| `Prefab/UI/ActivitySunSet/tex_noise_111.png` | `256 × 256` | `4n25nkm8tqka2wtfkygjng.r` | – |
| `Prefab/UI/ActivitySunSet/tex_noise_117.png` | `512 × 512` | `4n25nkm8tqka2wtfkygjng.r` | – |
| `Prefab/UI/ActivitySunSet/tex_noise_121.psd` | `512 × 512` | `4n25nkm8tqka2wtfkygjng.r` | – |
| `Prefab/UI/ActivitySunSet/tex_noise_207.png` | `232 × 232` | `4n25nkm8tqka2wtfkygjng.r` | – |
| `Prefab/UI/ActivitySunSet/tex_noise__w1.png` | `256 × 256` | `4n25nkm8tqka2wtfkygjng.r` | – |
| `Prefab/UI/ActivitySunSet/tex_star_galaxy_noise3__s0w0.png` | `512 × 512` | `4n25nkm8tqka2wtfkygjng.r` | – |
| `Prefab/UI/ActivitySunSet/tex_uifx_common_diss001.png` | `256 × 256` | `4n25nkm8tqka2wtfkygjng.r` | – |
| `Prefab/UI/ActivitySunSet/tex_uifx_common_noise_airflow.png` | `256 × 256` | `4n25nkm8tqka2wtfkygjng.r` | – |
| `Prefab/UI/ActivitySunSet/tex_uifx_mask006.png` | `1982 × 862` | `4n25nkm8tqka2wtfkygjng.r` | – |
| `Prefab/UI/ActivitySunSet/tex_uifx_smog_004.png` | `512 × 512` | `4n25nkm8tqka2wtfkygjng.r` | – |
| `Prefab/UI/ActivitySunSet/tex_uifx_smog_008.png` | `128 × 128` | `4n25nkm8tqka2wtfkygjng.r` | – |
| `Prefab/UI/ActivitySunSet/tex_vx_common_flare.png` | `512 × 512` | `4n25nkm8tqka2wtfkygjng.r` | – |
| `Prefab/UI/pageActivityScenarioMain/tex_vx_scenario_outer.png` | `256 × 512` | `4n25nkm8tqka2wtfkygjng.r` | ✓ `[11]` |
| `Prefab/UI/pageActivityScenarioMain/tex_vx_scenario_outer_cul104001.png` | `256 × 512` | `4n25nkm8tqka2wtfkygjng.r` | ✓ `[12]` |
| `Prefab/UI/pageActivityScenarioMain/tex_vx_scenario_star.png` | `256 × 512` | `4n25nkm8tqka2wtfkygjng.r` | ✓ `[13]` |
| `Prefab/UI/pageActivityScenarioMain/tex_vx_scenario_star_cul104001.png` | `256 × 512` | `4n25nkm8tqka2wtfkygjng.r` | – |
| `Prefab/UI/pageHeroGiveGift/tex_vx_herofavor_word_upgrade.png` | `256 × 128` | `4n25nkm8tqka2wtfkygjng.r` | ✓ `[14]` |
| `UI/Texture/AbyssMainInterface/tex_abyss_main_image_23.png` | `716 × 220` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[26]` |
| `UI/Texture/Achievement/tex_achievement_text_1.png` | `244 × 124` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[00]` |
| `UI/Texture/Achievement/tex_achievement_text_2.png` | `244 × 124` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[01]` |
| `UI/Texture/Achievement/tex_achievement_text_3.png` | `244 × 124` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[02]` |
| `UI/Texture/Achievement/tex_achievement_text_4.png` | `244 × 124` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[03]` |
| `UI/Texture/Achievement/tex_achievement_text_5.png` | `244 × 124` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[04]` |
| `UI/Texture/ActiveSunSet/tex_game_events_langstring_word_logo.png` | `612 × 260` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[27]` |
| `UI/Texture/ActivityBenefits/tex_rewards_guide_title.png` | `620 × 164` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[28]` |
| `UI/Texture/ActivityHeroTrial/tex_gameevents_charactorplay_maintitle01.png` | `640 × 200` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[29]` |
| `UI/Texture/ActivityHeroTrial/tex_gameevents_charactorplay_maintitle01_dark.png` | `640 × 200` | `qdfevq5hs3qgubrgdwoyua.r` | – |
| `UI/Texture/ActivityLinkVehicle/tex_activity_title.png` | `760 × 460` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[30]` |
| `UI/Texture/ActivityMain/tex_game_events_day_attendance_bg_btnrukou.png` | `516 × 252` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[31]` |
| `UI/Texture/ActivityNDayTask/tex_gameevents_seven_day_word_01.png` | `648 × 144` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[32]` |
| `UI/Texture/ActivityReDungeon/tex_gameevents_zlzg_titleparts01.png` | `400 × 140` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[33]` |
| `UI/Texture/ActivitySimpleSign/tex_game_events_gift_350001_img_banner_image03.png` | `760 × 460` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[34]` |
| `UI/Texture/ActivityStarLevel/tex_gameevents_starbornlevel_maintitle.png` | `740 × 380` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[35]` |
| `UI/Texture/ActivityStarLevel/tex_gameevents_starbornlevel_maintitle_01.png` | `264 × 260` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[36]` |
| `UI/Texture/ActivityStarLevel/tex_gameevents_starbornlevel_maintitle_02.png` | `172 × 168` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[37]` |
| `UI/Texture/ActivityStarLevel/tex_gameevents_starbornlevel_maintitle_03.png` | `284 × 168` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[38]` |
| `UI/Texture/ActivityStarLevel/tex_gameevents_starbornlevel_maintitle_glow.png` | `740 × 380` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[39]` |
| `UI/Texture/ActivitySurvey/tex_kibo_survey01_logo_01.png` | `724 × 248` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[79]` |
| `UI/Texture/ActivitySurvey/tex_kibo_survey01_logo_word_01.png` | `180 × 180` | `qdfevq5hs3qgubrgdwoyua.r` | – |
| `UI/Texture/ActivitySurvey/tex_kibo_survey01_logo_word_02.png` | `120 × 120` | `qdfevq5hs3qgubrgdwoyua.r` | – |
| `UI/Texture/ActivitySurvey/tex_kibo_survey01_logo_word_03.png` | `160 × 160` | `qdfevq5hs3qgubrgdwoyua.r` | – |
| `UI/Texture/ActivitySurvey/tex_kibo_survey01_logo_word_04.png` | `120 × 120` | `qdfevq5hs3qgubrgdwoyua.r` | – |
| `UI/Texture/ActivitySurvey/tex_kibo_survey01_logo_word_05.png` | `120 × 120` | `qdfevq5hs3qgubrgdwoyua.r` | – |
| `UI/Texture/ActivityVersionSign/tex_attendance2d_sign_logo_01.png` | `960 × 480` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[40]` |
| `UI/Texture/ActivityVersionSign/tex_attendance2d_sign_logotitle2.png` | `504 × 180` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[41]` |
| `UI/Texture/Bg/Activity/ActivityTravelLog/tex_activity_travellog_title_text.png` | `584 × 168` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[42]` |
| `UI/Texture/Bg/ActivitySevenDaySign/tex_Ndaysigm_Title_CN_Words_01.png` | `490 × 219` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[43]` |
| `UI/Texture/Bg/PetDuel/tex_common_word_success02.png` | `780 × 276` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[44]` |
| `UI/Texture/Bg/Scenario/tex_cul101010_window_word_01.png` | `600 × 120` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[45]` |
| `UI/Texture/Dungeon/tex_dungeon_btn_start.png` | `332 × 376` | `qdfevq5hs3qgubrgdwoyua.r` | – |
| `UI/Texture/EntrustMainBg/EntrustChapter/tex_dungeonentrust_chapter_logo_01.png` | `484 × 200` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[46]` |
| `UI/Texture/EntrustMainBg/EntrustChapter/tex_dungeonentrust_chapter_logo_02.png` | `484 × 200` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[47]` |
| `UI/Texture/EntrustMainBg/EntrustChapter/tex_dungeonentrust_chapter_logo_03.png` | `484 × 200` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[48]` |
| `UI/Texture/EntrustMainBg/EntrustChapter/tex_dungeonentrust_chapter_logo_04.png` | `484 × 200` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[49]` |
| `UI/Texture/GameActBg/tex_cul104001_cultivate_bg_story.png` | `760 × 460` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[50]` |
| `UI/Texture/GameActBg/tex_gachapreview_chiyo_title_word.png` | `760 × 460` | `n0qszohpziytdgnpnvjg.r` | – |
| `UI/Texture/GameActBg/tex_game_events_mainstory_worg_logo_text.png` | `516 × 268` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[51]` |
| `UI/Texture/GameActBg/tex_gameevents_starjourney_logo_01.png` | `736 × 312` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[52]` |
| `UI/Texture/IllustrationBook/tex_illustratedbook_readings_bg_bookbanner02_1.png` | `1028 × 136` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[53]` |
| `UI/Texture/MainBanner/tex_main_banner_101.png` | `524 × 86` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[54]` |
| `UI/Texture/MainBanner/tex_main_banner_102.png` | `524 × 86` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[55]` |
| `UI/Texture/MainBanner/tex_main_banner_109.png` | `524 × 86` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[56]` |
| `UI/Texture/MainBanner/tex_main_banner_110.png` | `524 × 86` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[57]` |
| `UI/Texture/MainBanner/tex_main_banner_208.png` | `524 × 86` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[80]` |
| `UI/Texture/MainBanner/tex_main_banner_209.png` | `524 × 86` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[58]` |
| `UI/Texture/MainBanner/tex_main_banner_210.png` | `524 × 86` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[59]` |
| `UI/Texture/MainBanner/tex_main_banner_212.png` | `524 × 86` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[81]` |
| `UI/Texture/MainBanner/tex_main_banner_213.png` | `524 × 86` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[82]` |
| `UI/Texture/MainBanner/tex_main_banner_216.png` | `524 × 86` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[60]` |
| `UI/Texture/MainBanner/tex_main_banner_218.png` | `524 × 86` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[61]` |
| `UI/Texture/MainBanner/tex_main_banner_gacha_1001.png` | `524 × 86` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[62]` |
| `UI/Texture/MainBanner/tex_main_banner_gacha_1002.png` | `524 × 86` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[63]` |
| `UI/Texture/MainBanner/tex_main_banner_gacha_2001.png` | `524 × 86` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[64]` |
| `UI/Texture/MainBanner/tex_main_banner_gacha_2002.png` | `524 × 86` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[65]` |
| `UI/Texture/PamiTalk/tex_pamiletter_word_mailbox_01.png` | `610 × 98` | `qdfevq5hs3qgubrgdwoyua.r` | – |
| `UI/Texture/Photo/tex_login_icon_logo2.png` | `932 × 704` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[66]` |
| `UI/Texture/PtShop/tex_pointexchange_bg_title_08.png` | `240 × 92` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[67]` |
| `UI/Texture/Scenario/ActivityEntrance/tex_gameevents_huahuiyuanjie_title.png` | `660 × 180` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[68]` |
| `UI/Texture/Scenario/EndCollection/tex_cul101010_endcolltion_bgtxt.png` | `812 × 656` | `elqxmtdnvdcizik2uxq5ng.r` | – |
| `UI/Texture/Scenario/RaisingMain/DayChange/tex_cul101010_transition_text_00.png` | `600 × 600` | `elqxmtdnvdcizik2uxq5ng.r` | – |
| `UI/Texture/Scenario/RaisingMain/DayChange/tex_cul101010_transition_text_01.png` | `600 × 600` | `elqxmtdnvdcizik2uxq5ng.r` | – |
| `UI/Texture/Scenario/RaisingMain/DayChange/tex_cul101010_transition_text_02.png` | `600 × 600` | `elqxmtdnvdcizik2uxq5ng.r` | – |
| `UI/Texture/Scenario/RaisingMain/DayChange/tex_cul101010_transition_text_03.png` | `600 × 600` | `elqxmtdnvdcizik2uxq5ng.r` | – |
| `UI/Texture/Scenario/RaisingMain/DayChange/tex_cul101010_transition_text_04.png` | `600 × 600` | `elqxmtdnvdcizik2uxq5ng.r` | – |
| `UI/Texture/Scenario/RaisingMain/DayChange/tex_cul101010_transition_text_05.png` | `600 × 600` | `elqxmtdnvdcizik2uxq5ng.r` | – |
| `UI/Texture/Scenario/RaisingMain/tex_cul101010_trainshow_txt_bad.png` | `800 × 400` | `elqxmtdnvdcizik2uxq5ng.r` | – |
| `UI/Texture/Scenario/RaisingMain/tex_cul101010_trainshow_txt_good.png` | `800 × 400` | `elqxmtdnvdcizik2uxq5ng.r` | – |
| `UI/Texture/Scenario/RaisingMain/tex_cul101010_trainshow_txt_perfect.png` | `800 × 400` | `elqxmtdnvdcizik2uxq5ng.r` | – |
| `UI/Texture/Scenario/RaisingMain/tex_cul101010_trial02_text_01.png` | `216 × 624` | `elqxmtdnvdcizik2uxq5ng.r` | – |
| `UI/Texture/Scenario/RaisingMain/tex_cul101010_trial02_text_02.png` | `140 × 536` | `elqxmtdnvdcizik2uxq5ng.r` | – |
| `UI/Texture/Scenario/Settlement/tex_cul101010_end_word_02.png` | `440 × 652` | `elqxmtdnvdcizik2uxq5ng.r` | – |
| `UI/Texture/Scenario_Cul104001/ChiyoWindows/tex_cul104001_window_word_01.png` | `600 × 120` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[74]` |
| `UI/Texture/Scenario_Cul104001/DayChange__Cul104001/tex_cul104001_transition_text_00.png` | `600 × 600` | `qdfevq5hs3qgubrgdwoyua.r` | – |
| `UI/Texture/Scenario_Cul104001/DayChange__Cul104001/tex_cul104001_transition_text_01.png` | `600 × 600` | `qdfevq5hs3qgubrgdwoyua.r` | – |
| `UI/Texture/Scenario_Cul104001/DayChange__Cul104001/tex_cul104001_transition_text_02.png` | `600 × 600` | `qdfevq5hs3qgubrgdwoyua.r` | – |
| `UI/Texture/Scenario_Cul104001/DayChange__Cul104001/tex_cul104001_transition_text_03.png` | `600 × 600` | `qdfevq5hs3qgubrgdwoyua.r` | – |
| `UI/Texture/Scenario_Cul104001/DayChange__Cul104001/tex_cul104001_transition_text_04.png` | `600 × 600` | `qdfevq5hs3qgubrgdwoyua.r` | – |
| `UI/Texture/Scenario_Cul104001/DayChange__Cul104001/tex_cul104001_transition_text_05.png` | `600 × 600` | `qdfevq5hs3qgubrgdwoyua.r` | – |
| `UI/Texture/Scenario_Cul104001/EndingsCollection_cul104001/tex_cul104001_endcolltion_biaoti.png` | `812 × 656` | `qdfevq5hs3qgubrgdwoyua.r` | – |
| `UI/Texture/Scenario_Cul104001/RaisingMain/tex_cul104001_trial02_text_01.png` | `216 × 624` | `qdfevq5hs3qgubrgdwoyua.r` | – |
| `UI/Texture/Scenario_Cul104001/RaisingMain/tex_cul104001_trial02_text_02.png` | `140 × 536` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[75]` |
| `UI/Texture/Scenario_Cul104001/Settlement_Cul104001/tex_cul104001_end_word_02.png` | `440 × 652` | `qdfevq5hs3qgubrgdwoyua.r` | – |
| `UI/Texture/Scenario_Cul104001/Tip/tex_104001_trainshow_txt_bad.png` | `800 × 400` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[76]` |
| `UI/Texture/Scenario_Cul104001/Tip/tex_104001_trainshow_txt_good.png` | `800 × 400` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[77]` |
| `UI/Texture/Scenario_Cul104001/Tip/tex_104001_trainshow_txt_perfect.png` | `800 × 400` | `qdfevq5hs3qgubrgdwoyua.r` | ✓ `[78]` |

### Sprite atlas (31 atlas, 33 pages)

| Atlas (`UI/Atlas/…`) | Page size | Bundle file | CPDD EN |
| :--- | :---: | :--- | :---: |
| `ActivityCommit.spriteatlas` | `1024 × 2048` | `4n25nkm8tqka2wtfkygjng.r` | – |
| `ActivityKiboBattle.spriteatlas` | `1024 × 2048` | `4n25nkm8tqka2wtfkygjng.r` | – |
| `ActivityMain.spriteatlas` | `1024 × 2048` | `4n25nkm8tqka2wtfkygjng.r` | – |
| `ActivityPropFollow.spriteatlas` | `512 × 1024` | `4n25nkm8tqka2wtfkygjng.r` | ✓ `[15]` |
| `BSBattle.spriteatlas` | `2048 × 2048` | `cef8kum8pdvnbr3kiotqgg.r` | – |
| `BattleCapture.spriteatlas` | `2048 × 1024` | `4n25nkm8tqka2wtfkygjng.r` | – |
| `BattleSettle.spriteatlas` | `512 × 1024` | `4n25nkm8tqka2wtfkygjng.r` | ✓ `[16]` |
| `Common.spriteatlas` | `4096 × 4096` | `cef8kum8pdvnbr3kiotqgg.r` | – |
| `EntrustTask.spriteatlas` | `512 × 256`, `2048 × 2048` | `cef8kum8pdvnbr3kiotqgg.r` | ✓ `[17]` |
| `Favorability.spriteatlas` | `1024 × 2048` | `cef8kum8pdvnbr3kiotqgg.r` | – |
| `HomeDormitory.spriteatlas` | `1024 × 2048` | `cef8kum8pdvnbr3kiotqgg.r` | – |
| `HomeExchange.spriteatlas` | `1024 × 2048` | `cef8kum8pdvnbr3kiotqgg.r` | – |
| `HomeProduct.spriteatlas` | `2048 × 2048` | `tprotnz6dm2qze3rcehea.r` | – |
| `HomeScience.spriteatlas` | `2048 × 4096` | `tprotnz6dm2qze3rcehea.r` | – |
| `Login.spriteatlas` | `512 × 1024` | `tprotnz6dm2qze3rcehea.r` | ✓ `[18]` |
| `MainCity.spriteatlas` | `2048 × 4096` | `tprotnz6dm2qze3rcehea.r` | – |
| `MultiCoopTask.spriteatlas` | `1024 × 2048` | `tprotnz6dm2qze3rcehea.r` | – |
| `MultipleTeam.spriteatlas` | `512 × 512` | `tprotnz6dm2qze3rcehea.r` | ✓ `[19]` |
| `PetBox.spriteatlas` | `2048 × 4096` | `y62lithgztdtinlijh6qbq.r` | – |
| `PetDuel.spriteatlas` | `4096 × 4096` | `y62lithgztdtinlijh6qbq.r` | – |
| `PetEvo.spriteatlas` | `1024 × 2048` | `vlzfm1frvfr4ik1qfdf4pq.r` | ✓ `[20]` |
| `PetGene.spriteatlas` | `512 × 1024` | `vlzfm1frvfr4ik1qfdf4pq.r` | ✓ `[21]` |
| `PetGet.spriteatlas` | `1024 × 2048` | `vlzfm1frvfr4ik1qfdf4pq.r` | – |
| `PlayerCardPage.spriteatlas` | `2048 × 2048` | `vlzfm1frvfr4ik1qfdf4pq.r` | ✓ `[22]` |
| `RecommendPage.spriteatlas` | `2048 × 2048`, `1024 × 1024` | `vlzfm1frvfr4ik1qfdf4pq.r` | ✓ `[23]` |
| `Satiety.spriteatlas` | `1024 × 1024` | `vlzfm1frvfr4ik1qfdf4pq.r` | – |
| `Scenario.spriteatlas` | `4096 × 4096` | `waqs7vmxzht4xiobwlcyw.r` | – |
| `Scenario_Cul104001.spriteatlas` | `4096 × 4096` | `h4l3orrhna7b5e97bzwq.r` | – |
| `Wishlist.spriteatlas` | `256 × 512` | `h4l3orrhna7b5e97bzwq.r` | ✓ `[24]` |
| `WorldLevel.spriteatlas` | `2048 × 2048` | `h4l3orrhna7b5e97bzwq.r` | – |
| `WorldLevelNew.spriteatlas` | `1024 × 1024` | `h4l3orrhna7b5e97bzwq.r` | ✓ `[25]` |
