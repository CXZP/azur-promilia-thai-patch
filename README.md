# Azur Promilia English — v0.6.40

CPDD community English patcher for the **Japanese PC client**. Community testers have successfully applied English and launched the game. Corrections and coverage updates will continue as the game updates.

## Download

Download **[AzurPromiliaEnglish.exe](https://github.com/Lani27/azur-promilia-english-patch/releases/download/patcher-v0.6.40/AzurPromiliaEnglish.exe)** from the [v0.6.40 release](https://github.com/Lani27/azur-promilia-english-patch/releases/tag/patcher-v0.6.40).

## Faster game updates and December 17 translations (0.6.40)

The patcher can download up to four game files at once, verify each file before installation and reuse completed downloads after cancellation. The progress display shows transfer speed.

English data for Japanese build **3510739** includes 4,402 new or re-reviewed entries. **Patcher 0.6.40 or newer is required** to verify Japanese numbers written with multiple place-value units.

Close the game and official launcher, choose **Check for updates** and accept the patcher update. Finish any pending game content update, then choose **Apply English**.

## Special Kibo indicator recovery (0.6.39)

Special Kibo indicators now refresh after loading and when combat ends. This applies to always-on indicators, the **9** toggle and active **V** scans. The patcher asks the game to check eligible targets again, with a second pass one second later if the HUD is still loading.

**Existing users need to reinstall the mod once.** Close the game and official launcher, open **Mods**, select **Special Kibo indicators**, keep your preferred hotkey setting and choose **Install selected**. Then restart the game.

The game still controls which Kibo are available. Nearby overhead markers and the five-second scan duration are unchanged. Automated checks covered simulated transitions and both modes. In-game recovery has not yet been verified.

## Kibo labels and English corrections (0.6.38)

This update revises 203 English entries and 34 glossary terms for the Japanese PC client.

- Kibo quests, filters and release warnings now use consistent **Chromatic**, **Stellar** and **Radiant** labels. Release prompts keep both modifiers when they apply.
- Mount filters now show whether you can bring a passenger. Farm screens use **Profession Rating** and **Kibo Grade**, with more room for both labels.
- Skill descriptions clarify who receives an effect. Other fixes cover quest objectives, hatch warnings, achievement titles and dialogue.

This December 14 data release supported patcher 0.6.32 or newer. For the current game build, follow the update instructions above.

## Storage cleanup and English corrections (0.6.37)

- **Storage cleanup** runs after you apply English or change mods. It removes unused snapshots and keeps cached game downloads for at least seven days. Each pass removes up to 128 files or 512 MiB, whichever comes first. The patcher keeps active recovery files, fonts, translations and settings.
- **Manual cleanup** is available under **Settings → Data location → Clean up…**. Review the estimated size before choosing **Remove unused files**. This can include recent downloads, so a future repair may need to download them again.
- **Smaller backups** use Windows file compression for new snapshots when the drive supports it and the space savings are worthwhile. Existing backups keep their original format.
- **English text** updates 480 entries, including character pronouns, dialogue, quest objectives and skill descriptions. The glossary now uses Lady Helwen.

Choose **Check for updates**, then **Apply English** to refresh your translations. If your patcher cannot update itself, close it and replace the old EXE with **AzurPromiliaEnglish.exe** from this release. Keep your patcher data and recovery files.

## Custom fonts, updates and game repair (0.6.36)

- **Custom fonts** now appear in the font list automatically. Under **Mods → Change Font**, click **Open fonts folder**, copy in your TTF or OTF files, then return to the patcher. You can also click **Refresh fonts**. Saved fonts stay available after **Remove all mods**.
- **Patcher updates** now retry interrupted downloads, use a fallback when the GitHub API is unavailable, and show clearer errors.
- **Game repair** checks verified local copies first. If the game servers return HTTP 404 for a built-in archive, the patcher can now retrieve it from the official JP launcher service and verify it before installation.

If your older patcher cannot update, close it and replace the old EXE with **AzurPromiliaEnglish.exe** from this release. Keep your patcher data and recovery files. If you hit the game archive error, close the game and launcher, then retry **Apply English** or **Apply translation**.

## Mod archive fix (0.6.35)

Fixed a mod installation error when the game keeps both a built-in and a downloaded copy of the same archive. This could affect **Disable Radial Blur**, **Disable Shared Camera Shake**, and other mods that use both copies.

- Mod changes and full rebuilds now track both copies separately and keep their recovery records.
- Mod error logs list the requested mods. Conflicting targets now report the stage and a safe file label.

Close the game and official launcher, update the patcher, then retry **Install selected**. Keep your existing recovery files. Translation data and community language packs are unchanged by this release.

## Faster patching and mod changes (0.6.34)

Close the game and official launcher, update the patcher, then choose **Apply English** or **Apply translation** once. The first run can take longer while it rebuilds your files.

- Faster startup and patching, especially when reusing a custom font.
- Repeat Apply can skip a rebuild when the installed files, settings, and translation data still match.
- Supported camera and combat mod changes can update just the affected files. Some combinations still need a full rebuild.
- The patch journal now shows a moving activity bar and elapsed time.
- Updated the Cutscene Skip helper. If you need to switch back to an older patcher, remove Cutscene Skip or restore the game with this version first.

This update is optional. Translation data and community language packs are unchanged.

## Zoom and FOV (0.6.33)

Adds **Zoom and FOV** as an optional mod. Tick it to show two separate sliders:

- **Zoom:** 3.5–10, in steps of 0.1. The lower endpoint preserves each camera's native distance; world, combat and mount cameras move toward distance 10 as the slider increases.
- **FOV:** 60–70 degrees, in steps of 1. The original FOV is 60 degrees.

The first selection uses **Zoom 10 / FOV 70**, matching the previous camera trial.
Close the game and official launcher, select the mod and adjust the sliders,
then choose **Install selected**. Repeat Install selected after changing either
slider. Uninstall restores the original settings while preserving translations
and other mods. The separate camera trial launcher is no longer needed for
these two settings; restore any session-only trial before using normal mod controls.

Works through the existing saved settings and transactional recovery flow,
including coexistence with No Camera Fade, Camera Smoothing and managed mods.
Translation data and community language releases are unchanged.

Automated verification covers source-bound camera fields, temporary-copy
installation, slider changes, reapplication, coexistence and exact restoration.
The bundled sliders have not yet received an in-game visual check.

## Earlier releases


Version 0.6.30 adds **Cutscene Skip** and optimizes Combat Comfort.

- **Cutscene Skip:** Enables the SKIP button in scenes that do not offer it natively. Clicking directly requests the active story's native skip routine, without a confirmation page. This is more invasive and higher risk than the other mods and may affect story progression. The ready_v9 behavior was confirmed working in an in-game test; this does not establish compatibility with every scene.
- **Combat Comfort:** Removes redundant radial/scan blur cleanup calls for each particle. Setup and native lifecycle cleanup remain intact, along with the existing shake/blur suppression. No in-game FPS improvement is claimed.

Close the game and official launcher, update the patcher, then select **Cutscene Skip** on Mods and choose **Install selected**. To update an existing Combat Comfort installation, select **Skill triggered shake and blur** and choose **Install selected**. Both use normal receipt-backed installation and removal. Restore any active session-only trial with its original launcher before using the patcher.

Translation data and other mod behavior are unchanged. No streaming-buffer, camera-distance, FOV, frame-cap or VSync change is included.

Validation: 448 Rust tests and two isolated game-copy install/reapply/restore tests passed. All 192 emitted helper combinations passed their runtime or lifecycle checks. The exact packaged executable passed read-only audit, UI startup, online updates and byte-exact English reapply/restoration. No in-game FPS improvement is claimed.

Version 0.6.29 reduces First Person and Hide HUD processing overhead and removes OptiScaler's dependency on Windows `tar.exe`. A pinned standalone extractor downloads automatically and is checked before use. Existing First Person/Hide HUD installations are recognized and can upgrade safely.

Close the game and official launcher, update the patcher, then tick your installed First Person and/or Hide HUD mods on **Mods** and choose **Install selected** to apply the performance update. **Z**, **8**, and **0** are unchanged; runtime toggles still start off and reset on logout/loading. New HUD elements may take up to 250 ms to hide. No FPS cap or VSync setting is changed.

Automated runtime, upgrade/restoration and real-archive extraction checks passed. Actual in-game FPS recovery and an actual Windows 10 run remain unverified.

Version 0.6.28 adds two independent experimental mods: **First Person** and **Hide HUD**. Close the game and official launcher, update the patcher, then select either or both on the **Mods** page and click **Install selected**. **Z** toggles first person, **8** toggles the world HUD, and **0** restores both. Both toggles start off and reset on logout/loading; menus remain available. In-game toggles do not change patcher settings or recovery files. These additions do not include the separate camera-distance or adjustable FOV experiments. **In-game visual verification is pending.**

Credit: **camera.firstperson 0.1.2 by horizon8964**, from [modulus-dot/azurpromilia-toolbox 1.5.6](https://github.com/modulus-dot/azurpromilia-toolbox). Adapted to the existing managed helper; no Lua host. The upstream MIT notice is included in the release's `FONT-LICENSES.txt`.

Version 0.6.27 bundles Korean/Thai patcher fonts, fixes the Korean startup-screen loading error, makes optional news-cache failures non-blocking with clearer diagnostics, and improves dialogue spacing, Kibo layouts, and terminology. Close the game and launcher, update the patcher, check for updates, then **Apply English / Apply translation**. Korean startup was confirmed in-game; English, Korean and Thai install/reapply/switch/restore checks passed. Specific dialogue/Kibo layouts and Thai live startup still need visual confirmation.

Version 0.6.26 adds the dorm-only NPC camera override to **No Camera Fade + Wider Pitch** and fixes the misleading update-check failure caused by deferred cache cleanup. Existing no-fade users: close the game and launcher, keep the option selected, click **Install selected**, then restart. The dorm override uses the existing managed helper with no Lua; masks are restored when leaving the dorm or changing cameras. **In-game dorm verification remains pending.**

Version 0.6.25 fixes the loading hang when Kibo hotkeys are installed, adds brief on-screen scan/toggle notices, and automatically cleans obsolete translation downloads. Keep **Special Kibo indicators** and **Use hotkeys** selected, close the game and launcher, then click **Install selected** to upgrade the old helper. Restart the game afterward.

Version 0.6.24 adds optional **Special Kibo indicators** with **V/9 hotkeys**, fixes equipment and farm layouts while retaining full English wording, corrects Xiangzi/Balni name inconsistencies, and automatically uses OpenGL under Wine/Proton to address the startup regression reported after 0.6.20.

For Kibo indicators, close the game, select **Mods → Special Kibo indicators**, optionally enable **Use hotkeys: V scan / 9 toggle**, and choose **Install selected**. Restart the game after installation or changing modes. **V** scans for five seconds and shows “Kibo scan started (5 seconds).” **9** toggles persistent indicators and shows “Special Kibo indicators: ON.” or “OFF.” V while persistent indicators are on confirms they are already on. Leave hotkeys unchecked for always-on extended indicators. Persistent hotkey mode resets on restart. The range setting changes from 35 m to 5,000 m and preserves nearby markers and rendering-distance settings. The game still controls which Kibo are available to display. The hotkeys use the existing managed helper, with no Lua added.

Game loading with hotkeys and the new on-screen notices were confirmed in-game on the tested setup. **Verification pending:** broader Kibo coverage, the revised layouts and Linux/Proton startup. Automated Windows renderer, updater and temporary-copy installation/restoration checks passed. Under Wine/Proton the patcher now avoids the DirectX shader-compiler path implicated in [#33](https://github.com/Lani27/azur-promilia-english-patch/issues/33); `--opengl` also selects this renderer explicitly. Windows retains DirectX and the existing `--software-rendering` option.

Version 0.6.23 adds German, Thai and Korean, integrates French and Indonesian updates, and supports the larger language packs. It keeps the performance and English fixes from 0.6.22.

Version 0.6.21 fixes the reproduced extra-download and repeat-scan loop after game updates, improves patcher responsiveness and black-window compatibility, corrects mod disabling/status, and adds approved English corrections and layout fixes. The new **Skill triggered shake and blur** option is in Mods.

Version 0.6.20 added an optional **Mob Rendering Distance** mod with a +0 to +250 slider. The recommended increase brings the highest original ground distance to 100, and the selected total applies to both ground and flying monsters.

Version 0.6.17 corrects the message shown when content versions match without a full file scan. An English data update also fixes repeated dialogue endings and a visible formatting tag.

1. Install any client/executable update through the official launcher, then close the game and official launcher. The patcher can download supported in-game content updates.
2. Open the patcher and select the folder containing `AzurPromiliaJP.exe`.
3. For English, select **Apply English**. For another language, choose **Settings → Game language**, wait for its download, then select **Apply translation**.
4. Apply automatically handles supported content downloads and repairs, restores recognized patches, then reapplies your language and mods. Select **Launch game**; it checks live game content again before starting and prompts if a content update is needed, alongside translation/news and patcher updates. It uses the game's normal graphics mode, or DX11 when an Upscaler Options setup is installed.

**Broken installation after an update or repair?** Update to the latest patcher, close the game and official launcher, then press **Apply English / Apply translation**. The patcher automatically repairs supported missing or damaged files, rebuilds verified Japanese backups when available and resumes recognized interrupted patches before continuing. Keep the patcher's recovery files; do not delete AppData. If something cannot be repaired safely, the patcher explains the problem and next step.

The [current English data](https://github.com/Lani27/azur-promilia-english-patch/releases/tag/data-jp-3510739-20261217) includes **76,094 entries** for Japanese build **3510739**, **97 graphics** and **39 news articles**. The [English base kit](https://github.com/Lani27/azur-promilia-english-patch/releases/download/translator-files-20261212.1/translator-kit.zip) still contains the earlier English wording.

The [December 4 English release](https://github.com/Lani27/azur-promilia-english-patch/releases/tag/data-spacing-duel-glossary-20261204) contains **72,213 supported game/interface translations**, **89 approved English graphics** and **32 news article bodies** for content **3330236**. It preserves earlier content, including Kibo gene corrections, and adds 289 reviewed text corrections, 117 glossary additions/corrections, and dialogue/Kibo layout improvements. Farm labels and equipment descriptions retain their full English wording. Later updates arrive through the patcher. Automated temporary-copy checks matched all 72,213 strings with no missing translations in that supported set. New or changed game text can remain Japanese until matching English is available. Unsupported image lettering and untested layouts are not covered by that count.

## Game languages

English and seven community languages use the same patcher. Select **Settings → Game language**, wait for the download, then **Apply translation**. The current English data requires **0.6.40 or newer**. No separate language-specific patcher is needed.

Indonesian contributors: **rukathebest (Discord)** and **[iotagumi-bit](https://github.com/iotagumi-bit)** ([#27](https://github.com/Lani27/azur-promilia-english-patch/issues/27)).
French contributors: **tonax. (Discord) / [TonySanchezD](https://github.com/TonySanchezD) (GitHub)** and **[pedrokarim](https://github.com/pedrokarim) (GitHub)**.
Brazilian Portuguese contributor: **reinhardwq**.
Spanish contributor: **[KarloZ7715](https://github.com/KarloZ7715)**.
New independent Thai translation: **[CXZP](https://github.com/CXZP)** ([#28](https://github.com/Lani27/azur-promilia-english-patch/issues/28)).
German translation: **[Y4mikuro](https://github.com/Y4mikuro)** and their assisting friend ([#4](https://github.com/Lani27/azur-promilia-english-patch/issues/4)).
Korean translation: **[jinhhyoun-ctrl](https://github.com/jinhhyoun-ctrl)** ([#20](https://github.com/Lani27/azur-promilia-english-patch/issues/20)).

The table shows exact matches against the **72,244 English entries** in `news-20261211`.

| Language | Translated | English fallback |
| --- | ---: | ---: |
| Français | 65,951 | 6,293 |
| Bahasa Indonesia | 63,594 | 8,650 |
| Deutsch | 60,877 | 11,367 |
| ไทย | 65,850 | 6,394 |
| 한국어 | 60,944 | 11,300 |
| Español | 63,138 | 9,106 |
| Português (Brasil) | 61,544 | 10,700 |

The patcher uses English for missing entries and changed references. The contributor review files preserve previous wording. The editable kits also flag formatting problems for review.

**Visual checks pending:** Thai shaping, combining marks, wrapping and legacy interface text, and Korean legacy interface text still need in-game confirmation. The new Thai pack is an independent clean-room contribution from CXZP; the previously withdrawn submission remains withdrawn ([#8](https://github.com/Lani27/azur-promilia-english-patch/issues/8#issuecomment-7229327535)).

News remains English. Community text uses its own compatible font and layout support; English-specific wording and artwork are not translated by selecting a community language.

Downloads verify size, SHA-256 and language identity. A previously verified compatible pack remains usable offline. Downloading does not install the language until **Apply translation** or an accepted pre-launch update. Select English and apply to switch back, or use **Restore Japanese** for exact originals.

**Import language pack** is available for local testing and pauses online updates for that language. **Use online language updates** resumes hosted releases.

These are Windows updates. Existing [Android data releases](https://github.com/Lani27/azur-promilia-english-patch/releases/tag/android-data-3273851-20261128.2) remain separate and use their own game references.

## Contribute translations

[Download the translation kits](CONTRIBUTING.md) for `translator-files-20261212.1`. The seven prefilled kits and the blank kit each contain **72,244 entries**. Edit only the target text. Keep Japanese, English, context and entry IDs unchanged.

The [20261202.5 contributor release](https://github.com/Lani27/azur-promilia-english-patch/releases/tag/translator-files-20261202.5) includes review reports that preserve previous and conflicting wording. Missing files in an older kit do not need to be recreated manually; use the current complete kit.

Submit a complete or partial ZIP through **[Translation submission](https://github.com/Lani27/azur-promilia-english-patch/issues/new?template=translation.yml)**, including the language and kit version. Submissions are reviewed before publication.

## Updates

**New in v0.6.27:**

- Bundled Korean and Thai patcher fonts to prevent missing-character boxes.
- Fixed the reproduced Korean startup-screen loading error by giving expanded font archives distinct cache filenames.
- Optional AP-NEWS failures now warn instead of blocking game launch, with clearer news-cache diagnostics.
- Improved dialogue-choice hover alignment, Kibo management labels, and Kibo Duel tag layouts.
- Fixed missing spaces in dialogue and standardized names such as Aeolian, Kibo eggs, fruits, seeds, and related descriptions.

**Previous v0.6.26 changes:**

- **No Camera Fade + Wider Pitch:** adds a dorm-only NPC camera override, with camera-mask restoration on exit and camera changes. Existing installations can upgrade through **Install selected** without toggling the option off. In-game dorm behavior remains unverified.
- **Update-check warning fixed:** deferred cache cleanup is recorded in the journal instead of incorrectly showing “Update check could not be completed.” Genuine online update failures still offer verified saved data.
- Keeps the existing cache retention policy, Kibo hotkeys and on-screen notices.

**Previous v0.6.25 changes:**

- Fixed the game-loading hang with Special Kibo indicator hotkeys enabled.
- Added brief on-screen confirmation for V scans and 9 on/off toggles.
- Automatically keeps the current translation download, one usable fallback, and any older versions still required by installed patches or recovery. Obsolete downloads are cleaned after successful update checks and completed patch/mod operations.
- Existing hotkey installations upgrade through **Install selected** or **Apply English / Apply translation** without first toggling the option off.

**Previous v0.6.24 changes:**

- Optional Special Kibo indicators: extended 5,000 m range and optional V scan / 9 toggle hotkeys.
- Equipment skill window: all ten levels fit, with space for full descriptions.
- Farm level-up window: wider labels and separate before/after values; no shortened wording.
- Xiangzi and Balni names corrected and protected by the glossary.
- Automatic OpenGL window renderer under Wine/Proton; Windows keeps DirectX.

**Previous v0.6.23 changes:**

- Added German, a new independent Thai translation from CXZP, and Korean.
- Integrated both French updates and the Indonesian update.
- Fixed loading larger language packs, including the Thai and Korean font support.
- Refreshed all eight contributor kits against the current 72,213-entry English catalog, with contributor credits and previous wording retained for review.
- Preserved the faster file checks, full-English exploration reward and dialogue layouts, scrolling quest titles, Charlulu corrections, 89 English graphics and 32 news articles from the current release.

Missing, conflicting or outdated community translations use matching English. **Thai shaping, combining marks and wrapping, and Korean legacy interface text still need in-game visual checks.** These checks are separate from automated installation and restoration tests.

**Included from v0.6.22:**

- Faster repeated integrity checks, fewer duplicate file reads, and progress during final verification. Warm-cache tests measured the final unchanged-file check at 0.51 seconds instead of 2.40 seconds; complete update times vary.
- Full-English exploration reward and dialogue-choice layouts, scrolling quest titles with a › indicator, and Charlulu naming corrections. In-game confirmation of the newest layout changes remains pending.

**New in v0.6.21:**

- Fixed the reproduced 313.71 MB extra download after a patcher-managed update. First launch and relaunch after restarting the patcher passed without another download or full scan.
- Reduced repeated file checks and disk reading; improved window dragging and input responsiveness.
- Added DirectX 12 window rendering with hardware preference and software fallback for black-window compatibility. If needed, close the patcher and run `AzurPromiliaEnglish.exe --software-rendering`.
- Improved English artwork/font installation for normal official-launcher Start, and reduced repeated artwork checks. Full Repair can still replace patched files.
- Added **Skill triggered shake and blur**; fixed async shader disabling, legacy disabled settings, mod status, TAA removal, and mod-removal recovery.
- Added 821 reviewed English corrections plus clue formatting, with improved dialogue choices, tooltips, chapter/Kibo Archive labels, skill/mutation descriptions, accessories, and event layouts.
- Added the TAA and async shader warnings shown below. Full file verification can still take time.

Update the patcher, close the game and official launcher, then select **Apply English / Apply translation**. Community language packs retain their existing releases and use matching English where needed. [Full changes and download](https://github.com/Lani27/azur-promilia-english-patch/releases/tag/patcher-v0.6.21).

English corrections, community translations, glossary changes, compatible new tables/IDs, supported interface locations, supported graphics and news articles can arrive as **data updates**, without downloading another executable. Each community language has independent releases. Updates are translated and prepared by maintainers; users apply them locally.

**New in v0.6.16:**

- **NVIDIA frame generation:** RTX 40/50 now offer **XeFG 2× only**. Native NVIDIA DLSS FG choices were removed after failed in-game tests. The original **DLSS 4 + OptiScaler + XeFG 2×** setup remains available.
- **Integrated Intel Arc detection:** fixes the requirements check for **130T, 140T, 130V and 140V**. The Intel preset remains experimental; this fixes GPU detection and does not establish in-game compatibility.
- **Existing native-FG setups:** choose XeFG 2× and use **Install selected** to replace the old setup, or use **Remove upscaler setup** to restore it. RTX 50 and integrated Intel Arc gameplay still need confirmation.

This is a PC executable update. English data, graphics, news and community language packs retain their existing releases.

**Included from v0.6.15:**

- **English terminology:** 2,010 translations normalized for Star Pole, Star Flash, Sigil, EX Intensity, Xiaoyu and Norfland. The class uses **Burst**, while prose keeps context-appropriate explosion wording. Seven additional spacing cases are fixed.
- **Observation Details / Trial:** widens the actual button background and separates Trial so the controls no longer overlap in the reviewed layouts.
- **English artwork coverage:** also patches verified bundled copies of approved graphics, including **Gift of the Starry Sea**, and restores them correctly when removed. The catalog still contains 89 approved images. Enable **English Graphic Replacement** in Mods; Apply English updates an existing selection.
- **More experimental GPU presets:** enables **RX 6000**, including **RX 6750 XT**, for FSR 4 + XeFG 2×, and adds **Intel Arc A/B-series XeSS + XeFG 2×**. Gameplay on these newly supported GPUs still needs confirmation. RTX 40 remains restricted to **XeFG 2×**.
- **Upscaler signing and recovery:** signing is checked by default; if a required signature is missing, unchecking it stops installation with instructions before changing the existing setup. Already trusted signatures are preserved. Recognized setups can be repaired or replaced automatically, while unknown DLLs are kept and identified in the error.

Update the patcher, close the game and official launcher, then select **Apply English / Apply translation**. Optional mods and upscalers have their own controls. Translation data remains a separate download; community packs and contributor kits retain their stated releases and baselines.

Validation: 359 Rust and 115 Python tests passed; 42 opt-in Rust tests were skipped. Graphics installer checks, bridge checks and ownership/signing checks passed. The exact release EXE passed temporary installation, reapplication, mod toggles and byte-exact Japanese restoration with all 72,190 strings and 89 graphics. No live game files or registry preferences were changed by those checks. Actual certificate prompts, the new GPU presets in gameplay, and in-game rendering of the button/banner fixes remain unverified.

**Included from v0.6.14:**

- **Upscaler Options:** a separate tab with install/remove controls, requirements checks, usage instructions and download progress. Selected components download once and remain cached. An installed setup uses DX11 through **Launch game**.
- **XeFG 2× frame generation:** current RTX 40/50 presets use XeFG 2× only. Native DLSS FG and broken DLSS Enabler 3×/4× choices are removed; existing installations remain removable. AMD stays on FSR 4 + XeFG 2×. DLSS 5 presets use **Runs: In game**.
- **Disable Camera Smoothing:** a new optional mod for the reviewed overworld and photo cameras. It removes their acceleration/deceleration while preserving sensitivity and pitch settings; it also affects controllers. It does not provide raw mouse input or cover every scripted camera.
- **Disable TAA reapplication:** detects changed saved AA settings or a different last-used profile and shows **Needs reapply**. Tick Disable TAA and select **Install selected** to refresh it.
- **Gacha Details:** fixes the blank Details list introduced by the preview and adds English descriptions for five reviewed drop-rate sources. Changed source descriptions remain Japanese until reviewed.
- **Text layouts:** wraps black-screen dialogue and quest narration, widens **Observation Details**, and puts **Star Track Exchange** on two lines.
- **Clearer tabs and startup diagnostics:** improves tab visibility and records renderer/first-frame details to help investigate black patcher windows. A general black-window fix is not confirmed.

Update the patcher, close the game and official launcher, then select **Apply English / Apply translation**. Optional mods and upscalers have their own controls. The English catalog, graphics and news remain a separate download; community packs and contributor kits retain their stated releases.

Validation: 355 Rust and 47 Python tests passed; 42 opt-in Rust tests and one Python test were skipped. Separate checks passed for the exact EXE, data upgrade/offline reuse, and temporary-copy installation, reapplication, mod toggles and byte-exact restoration with 72,190 strings and 89 graphics. No live game files or registry preferences were changed. In-game confirmation of the new layouts remains pending.

**Included from v0.6.13:**

- **Faster content updates:** compares official release manifests so unchanged archives need presence/size checks instead of a complete reread. This also covers fresh installations that still need their first in-game update. Changed archives, recorded patch files and invalidated saved checks still receive checksum verification.
- **No second full scan after an update:** verified downloads continue directly to applying English. Later Apply and Launch checks skip the full scan while content versions and recorded sources remain unchanged. Genuine repair, unfinished downloads or unavailable update history can still require broader verification.
- **Resumable checks and a quieter journal:** saves verified checks during scanning and on cancellation; progress counters update in place without filling the journal every second.
- **Five more English graphics:** all 89 approved images are supported, including the larger replacements previously excluded. Native image dimensions and approved artwork are preserved. Enable **English Graphic Replacement** in Mods; existing selections update when you apply English. Use **Launch game** in the patcher to preserve the selected language and mods.
- **English spacing fixes:** corrects missing spaces around glossary names and unusual apostrophe spacing in 388 entries, while preserving lore-link identifiers and formatting. Future English exports apply the same checks.

Update the patcher, close the game and official launcher, then select **Apply English / Apply translation**. The English catalog, graphics and news remain a separate data download; no translation catalog is bundled in the EXE. Community packs and contributor kits retain their stated releases.

Validation: 340 Rust tests and 74 Python tests passed; 41 opt-in Rust tests and two Python tests were skipped by those suites. Separate checks verified the exact executable, offline data upgrade, and temporary-copy installation, reapplication, mod toggles and byte-exact Japanese restoration for all 72,190 strings and 89 graphics. No live game or cache files were changed. In-game rendering of these changes has not yet been visually checked.

**Included from v0.6.12:**

Broken installation? Update the patcher, close the game and official launcher, then press **Apply English** (or **Apply translation** for your selected language). Supported repairs now run automatically and continue into patching. Keep your patcher recovery files; there is no need to delete AppData.

- **Automatic repair and recovery:** downloads checksum-verified official files for missing or damaged archives, including same-size corruption. Restores verified surviving patches after game updates and resumes recognized interrupted patches.
- **Japanese backup recovery:** rebuilds missing or damaged backups from verified local originals or the official CDN when the saved original is available. Restore Japanese and Recover use this recovery too.
- **Faster checks:** complete, up-to-date fresh installations and unchanged installations skip unnecessary full archive scans. Required repeat scans reuse verified unchanged files; changed files still receive checksum checks.
- **More efficient patch and mod archives:** preserves native archive blocks where possible and reuses unchanged compressed data. This reduces rebuilding and decompression work; gameplay FPS has not been measured.
- **Clearer operation feedback:** automatic download retries, specific file/permission/disk-space errors and a **Cancel operation** button. Optional news-cache failures no longer block game-file recovery.

**Launch game** still checks for content updates before starting and asks before downloading a new update. Client/executable updates use the official launcher. New or changed Japanese text stays untranslated until a matching translation is available.

Translation data remains a separate download. This patcher release does not replace the current English data, community language packs or translation kits.

Validation: 329 Rust tests and 39 publication/update Python tests passed. The exact 0.6.12 executable passed its read-only audit, temporary-copy installation/reapplication/exact restoration of 72,190 translations, and the 0.6.11 → 0.6.12 self-update restart check. Forty optional Rust tests were skipped in this release run; separate official-CDN recovery and process-guard checks passed during development. No live game files were changed by verification.

**Also included from v0.6.11:**

- Faster full archive verification with up to four readers, with progress showing bytes checked and scan speed. Checksum checks still catch same-size corruption.
- Mod checkboxes with **Install selected / Uninstall selected** buttons. Selected changes run together, preserving translated text and unselected mods.
- A fix for validating equivalent compound numeric quantities in translations.
- A separate English data update: **234 new and 2,122 changed translations**, all **72,190 supported strings** validated, and refreshed news. The executable contains no bundled translation catalog.

Use **Check for updates → Update and restart**, then **Apply English / Apply translation**. Version 0.6.12 handles supported repairs automatically.

Validation: 299 Rust tests and 69 Python tests passed; 36 optional Rust tests were skipped. The packaged executable passed its read-only audit and temporary-copy installation, batch mod changes, reapplication and exact restoration. These checks did not modify the live game.

**Also included from v0.6.10:**

- Recovers updates installed while English was still applied. Restore and recovery skip retired paths, restore verified surviving patches and preserve newer game files.
- **Apply English** and **Launch game** check the live public JP content service. Approved content updates restore recognized patches, download verified official files, then reapply the selected language and mods.
- Detects damaged archives by checksum, including corruption with the correct file size. The repair prompt downloads clean copies directly from the official CDN; repeating a size-only launcher repair is unnecessary.
- Interrupted downloads retain verified files and resume on the next Apply or Launch. Debug reports identify pending stages and individual file/checksum problems.
- Download and repair prompts appear inside the patcher above other controls, with explicit continue/cancel buttons. They cannot be hidden behind the patcher window.
- Missing translations and new or changed Japanese strings remain untranslated until matching translations are available. Unsupported file formats still stop with an error.

Use **Check for updates → Update and restart**, then **Apply English / Apply translation**. You do not need to restore manually before a content update handled by the patcher. If the game already updated while patched, use Apply; v0.6.12 handles supported repairs automatically. Client/executable updates still use the official launcher. This release contains recovery and update-handling fixes; translation coverage is unchanged.

Validation: 294 Rust tests and nine release checks passed, including prompt visibility and cancellation. Official-CDN repair of same-size corruption passed on a temporary copy; the rebuilt executable passed install/reapply/restore checks. The new automatic update-through-launch flow has not yet been tested in live gameplay.

**Also included from v0.6.8:**

- Fixes the missing-file error when reapplying translations after Restore Japanese and an official game update.
- Discovers the current archives without requiring retired files from a completed restore receipt. New, changed or missing translations keep the original Japanese text until exact source/context matches are available.
- Saves the updated Japanese originals for recovery. Temporary-copy apply, reapply and exact restoration passed; a local game launch in English was confirmed.

Use **Check for updates → Update and restart**, close the game and official launcher, then **Apply English / Apply translation**. This was a patcher compatibility update; no new translations were included.

**Also included from v0.6.7:**

- Interrupted-patch recovery accepts exact original game files already restored by the official launcher.
- Recovery logs and **Settings → Debug** identify the failing file, stage, expected/actual checksums and Windows error where available, without personal paths.
- Unrecognized files and recovery records are preserved; installation status is rechecked after recovery. The private recovery build resolved the reported issue on an affected user's PC.

Use **Check for updates → Update and restart**. If recovery is pending, close the game and official launcher and select **Apply English / Apply translation**. Version 0.6.12 resumes recognized interrupted patches automatically; **Recover interrupted patch** remains available separately. Keep recovery files; share **Copy log** or **Settings → Debug** if it still fails. Current languages, camera data and mod selections are retained.

**Also included from v0.6.6:**

- Thai font support was added in this version; the hosted Thai translation has since been withdrawn.
- Spanish is now hosted alongside French and Indonesian; French gains 1,104 interface translations.
- Refreshed contributor kits preserve pending translations and highlight formatting errors or changed English references. Submit fixes through the GitHub translation form.

Select **Check for updates → Update and restart**, then choose a supported language and **Apply translation**.

**Changes since v0.6.3:**

- Fixed startup and data-folder errors caused by a lone `GameAssembly.dll` above AppData, such as in a drive root or user-profile folder. The DLL does not need to be removed.
- Actual game folders remain blocked as patcher data locations. The private fix was confirmed working on an affected user's PC.

On v0.6.3, select **Check for updates → Update and restart**. If the error prevents startup, close the old patcher and open the current download above. This storage fix does not require reapplying translations; language packs, news, graphics and mods are unchanged.

**Changes since v0.6.2:**

- **Update and restart** downloads, verifies and replaces the patcher, then reopens it. Users on v0.6.2 or older download the current executable manually once; subsequent executable updates can use this button. Settings, recovery data and mods stay in place.
- **Apply** automatically refreshes missing or damaged translation data once before changing game files. Failed recovery reports a specific, sanitized data error.
- Missing patcher data folders are recreated automatically. **Change folder** and **Use default location** also work when the previous folder or drive is gone. Version 0.6.12 can rebuild missing Japanese backups when a valid recovery record identifies an exact verified original; keep those records.
- Recognized leftover CPDD full-text/UID helpers can be backed up and recreated without the old game folder or receipt; v0.6.12 handles this automatically during Apply. Unknown or official hotfix packages remain protected. Other game copies sharing the helper cache may need their patch reapplied.
- **291 reviewed dialogue corrections** preserve separate text variants, fixing repeated/merged dialogue in affected entries. Future scans check the same separators.
- **Français** is available under **Settings → Game language**. Missing or outdated French entries use current English.

For the v0.6.3 dialogue corrections, close the game and launcher, then select **Apply English** or **Apply translation**. These corrections also arrive as compatible data updates for v0.6.2. Existing mods, graphics and news are preserved. The corrected dialogue scene still needs in-game visual confirmation.

**Changes since v0.6.0:**

- 79 additional approved English graphics in **English Graphic Replacement**, for 84 total.
- A new **Hide HUD UID** method that keeps ping and signal bars visible. Applying English repairs the old method even when the option is now off, then retains the selected state.
- Better fitting gacha, gift and mission/dialogue-button text, with layout corrections across 26 interface assets.
- Clearer instructions for missing or empty resources: finish the remaining downloads using the **wrench-and-hammer icon on the title screen**, then close the game and launcher before applying again.

Select **Apply English** to update an existing installation. Enabled English graphics update automatically; otherwise, use **Mods → tick English Graphic Replacement → Install selected**. The v0.6.2 artwork support required an executable update once; later compatible artwork updates can be delivered as data.

**Changes since v0.5.3:** 3,551 corrected English entries, reviewed terminology and ruby annotations, layout corrections across 22 interface assets, six additional news bodies and five optional achievement-book title graphics. Layout changes cover comparison/recommendation buttons, Kibo labels and values, role badges, Journey tasks, event rewards and observation banners.

**Changes since v0.5.9:**

- Settings to change the patcher's data location, including downloads, recovery files and logs.
- Full dialogue choices, interaction names and HUD quest titles on the supported game build, removing their fixed-length truncation.
- Independent Disable Radial Blur and Disable Shared Camera Shake mods, grouped with the existing Motion Blur control.
- Camera-fade coverage extended to both photo-mode cameras and distance-based fading/hiding.
- Stronger source validation and independent restoration for mod assets.

**Changes since v0.5.12:**

- A large highlighted notice explains how to finish missing title-screen downloads, with a **Check game again** button.
- Missing or unverified optional camera content no longer blocks an otherwise valid English installation. The patcher explains when full dialogue/interaction/quest text could not be enabled. Required translation files and recovery conflicts still receive strict checks.
- Camera errors include the failing stage, asset identifier, expected/observed checksums and safe game-relative locations in the shared log.
- Recognizes the reviewed external **AzurPromiliaJP-NoCameraFade Direct 1.0.0** modification and explains how to restore it with the original tool. External files and backups are not removed automatically.
- Reviewed camera compatibility rules can arrive through data updates when the existing engine supports them.
- New optional **Hide HUD UID** mod, off by default, with independent Install/Uninstall controls.

Download the current patcher and apply the selected language to use these features. If full-text support is skipped, follow the reported recovery steps and apply again. Compatible future translation, news, layout and graphic changes remain data updates. English translation and news counts are unchanged from v0.5.9.

Automated checks cover archive readback, temporary-copy install/reapply, independent mod removal, byte-exact restoration and missing/modified camera scenarios. The new HUD UID option still needs an in-game check across scene changes; not every long title is guaranteed to fit every resolution.

Before launch, **Update and launch** applies changed translation data or refreshes news data. A newer executable offers **Update and restart**; a required compatibility/fix release blocks launch until updated. Saved translation data may be used after a failed translation check, but **Launch game** requires a successful live game-content check. Apply can use verified local content when the game service is unreachable and no game download is pending, with an explicit notice.

New binary formats or unsupported decoder changes may require another executable. Data packages cannot install executable code. Each translation must match the current Japanese source and context; old English is never selected by ID alone. News bodies are checked against fresh official article content before use.

**Restore Japanese** remains available for returning to native files. If an official update or repair already ran while patched, use **Apply English / Apply translation**; v0.6.12 handles supported repairs automatically. **Recover interrupted patch** handles interrupted patch transactions while preserving recovery records.

## Mods

Open the **Mods** tab, tick the features you want to change, then choose **Install selected** or **Uninstall selected** at the bottom. Checkboxes select the action's targets; installed status is shown separately. Selected changes run together while preserving translated text and unselected mods. Mods can be used before or after applying English and start off by default.

The **motion-sickness mods** group contains four independent options:

- **Disable Motion Blur:** disables the shared camera-motion-blur volume; separate combat blur can remain.
- **Disable Radial Blur:** disables radial and scan blur in the supported effect/story volumes; separate or runtime-controlled blur may remain.
- **Disable Shared Camera Shake:** disables the shared shake profile; other camera-shake effects may remain.
- **Skill triggered shake and blur:** experimental suppression of skill-triggered camera shake, radial blur and the brief double-image effect. Confirmed on all characters available to the tester; untested characters are not claimed. Users of the separate Combat Comfort trial must restore it with its own restore tool before normal patcher operations, then enable this integrated option.

The other mods remain separate:

- **English Graphic Replacement:** 89 English UI graphics, including the five achievement-book titles and five additional larger replacements. Uninstall restores the original graphics.
- **Disable TAA:** changes the last-used anti-aliasing profile, leaving DLSS/FSR/XeSS and FPS settings alone. Removing it restores the saved setting; if that was also disabled, it enables TAA. **Will break shadows in cutscenes and menus.**
- **Disable Camera Smoothing:** removes acceleration/deceleration from reviewed overworld and photo cameras. Sensitivity and pitch stay unchanged; controllers are affected too. It is optional and can be uninstalled independently.
- **Async shaders (DX11):** experimental. **Disable async shaders** explicitly turns it off; **Restore original** is separate and may restore an enabled setting. Status reads the actual setting, and older tracked disabled choices are corrected automatically. **May introduce stuttering or loading screen freeze/ crash.**
- **No Camera Fade + Wider Pitch:** disables angle and distance fading/hiding in reviewed overworld and photo cameras and adds a dorm-only NPC camera-mask override. Dorm masks are restored on exit and camera changes, preserving subsequent game/other-mod changes. Uses the existing managed helper without Lua. **In-game dorm verification remains pending; special runtime-controlled fades may remain.** Dorm behavior was referenced from [MODULUS’s Azur Promilia Toolbox](https://github.com/modulus-dot/azurpromilia-toolbox), specifically `camera.nofade/dorm.lua`.
- **Hide HUD UID:** hides the HUD identifier through opacity while preserving ping and signal bars. Apply English also repairs the previous method, including when the option is now off. This does not cover identifiers separately stamped into exported photos.

Mod actions update only affected files, preserving English and other mods. **Remove all mods / Restore defaults** removes optional mods and graphics while keeping English text. **Restore Japanese** also restores owned mod files and saved anti-aliasing values. Close the game and official launcher before installing or uninstalling mods.

## Upscaler Options

**DO NOT USE UNLESS YOU KNOW WHAT THESE ARE.** This experimental tab is separate from English and Mods and shows the same red warning when opened.

1. Select the matching GPU/preset and use **Check requirements**. AMD RX 6000/7000/9000 uses FSR 4 + XeFG 2×, including RX 6750 XT; dedicated Intel Arc A/B cards and integrated Arc 130T/140T/130V/140V have XeSS + XeFG 2×. RX 6000 and Intel Arc presets are experimental and still need gameplay confirmation. **RTX 40/50 use XeFG 2× only**; native NVIDIA DLSS FG is no longer offered. The original DLSS 4 + OptiScaler setup remains available. The DLSS 5 choices require Node.js 22.15 or newer and use **Runs: In game**.
2. Close the game and official launcher, leave **Sign unsigned upscaler DLLs** checked, then select **Install selected**. Signing is enabled by default; unsigned loaders cannot be installed with it off. Windows may ask to trust a local code-signing certificate for this setup. Already trusted signed loaders keep their signatures. Only selected components download, with percentage, MB and progress shown. Verified cached downloads are reused.
3. Use **Launch game** in the patcher. For FSR 4/DLSS 4/Intel XeSS, select **XeSS Quality** in the game and press **Insert** to check the active upscaler and FG. For DLSS 5, press **Home** and follow the Neural Rendering instructions. The tab includes a detailed guide.
4. To repair or switch, close the game and select **Install selected**. Recognized setups are recovered and replaced automatically after the new components are verified. To uninstall, select **Remove upscaler setup**. This restores the previous setup and preserves English, mods and downloaded components. **Restore Japanese** and **Remove all mods** do not remove upscalers.

If an older setup uses a removed Enabler mode or native NVIDIA DLSS FG, choose XeFG 2× and use **Install selected** to replace it, or **Remove upscaler setup** to restore the previous files.

Existing graphics files are checked against the installation record and verified component hashes. Missing owned files can be repaired, and recognized files without a record are backed up before replacement. An unrecognized DLL is preserved: the error names the file and explains how to remove its ReShade/Toolbox/mod before retrying. Keep the `.azur-graphics-setup` recovery folder and its backups.

### Graphics credits

Our DLSS 5 integration uses the component package and Azur Promilia integration reference from [Azur Promilia Graphics Toolbox](https://github.com/modulus-dot/azurpromilia-toolbox), made by **MODULUS (模序)**. Thank you to MODULUS and the upstream developers whose work makes these options possible:

- **DLSS 5 NR**, a RenoDX plugin, by **Lecram**.
- [ReShade](https://reshade.me/) — the framework that hosts the DLSS 5 add-on and its in-game interface.
- [OptiScaler](https://github.com/optiscaler/OptiScaler) — upscaler and frame-generation integration, licensed under [GPL-3.0](https://github.com/optiscaler/OptiScaler/blob/a1e0e193/LICENSE).
- [Intel XeSS](https://github.com/intel/xess) — XeSS upscaling, XeSS Frame Generation (XeFG) and Xe Low Latency (XeLL), by Intel.
- [NVIDIA DLSS](https://github.com/NVIDIA/DLSS) and [Streamline](https://github.com/NVIDIA-RTX/Streamline) — NVIDIA's rendering and frame-generation components.
- [AMD FidelityFX / FSR](https://github.com/GPUOpen-LibrariesAndSDKs/FidelityFX-SDK) — AMD's upscaling technology used by the FSR preset.
- **ShortFuse** and the [RHI compatibility package](https://github.com/RankFTW/rhi-repo/releases/tag/dlssnr-310.9.16) — the optional RTX 40 DLSS 5 compatibility runtime.

Earlier standalone graphics setups also used [Artur's DLSS Enabler](https://www.nexusmods.com/site/mods/757). Those Enabler modes are no longer offered by the patcher.

The patcher provides installation, configuration and removal for these components. Their rendering technologies and in-game interfaces remain the work of their respective authors. See the linked projects for their licenses and additional acknowledgements.

## Data location

Use **Settings → Change folder** to move the patcher's downloads, recovery files, preferences and logs to a dedicated folder on another local drive. **Use default location** moves them back. The default location is unchanged, and this setting does not move the game installation.

Translation download cleanup keeps the current version and one usable fallback, plus versions referenced by installed patches or recovery. Cleanup runs after successful update checks and completed patch/mod operations. Busy installations or unreadable recovery records defer cleanup; recovery backups and community-language caches are preserved.

## Help

If an error occurs, use **Copy log** or **Open log** and send the sanitized patcher log through **[Get help on Discord](https://discord.gg/yyds)**. Errors include a specific next step. Share the patcher's log, rather than the game's account or launcher logs.

The patcher verifies the Japanese client's identity before checking compatibility. Automatic discovery uses local fixed drives and skips network paths and junctions. The interface redraws on events and uses VSync without a blocking frame delay.

## Distribution

This repository contains player instructions, contribution instructions, the translation submission form, the update channel, the community-language index and the font license. Player releases contain the executable, checksums, English/mapping/news data and prepared community-language packs. Separate contributor releases contain editable Japanese/English/target JSON files, review reports and instructions. No complete game archives, maintainer source, API tools, credentials or translation memory are published. Original game files and recovery records stay on each user's computer.

Downloads use this repository's HTTPS channel and release assets with SHA-256 and size verification. The channel is not separately signed; the publishing GitHub account is the update trust boundary. Version 0.6.10 also checks the live public JP game-content service without an account login. Official manifest MD5 and archive size/CRC checks must pass before downloaded content is activated.
