# Contributing

Help is welcome with the new Thai translation, Thai UI graphics and the patcher code.

## Thai translation

The previous Thai translation was withdrawn because part of it came from another team's work without permission ([Lani27/azur-promilia-english-patch#8](https://github.com/Lani27/azur-promilia-english-patch/issues/8)). The new translation starts from nothing, so these rules apply to every contribution:

1. Start from the **blank kit** in [CPDD's contributor guide](https://github.com/Lani27/azur-promilia-english-patch/blob/main/CONTRIBUTING.md). Translate from the Japanese source, using the English reference to check meaning.
2. Submit only text you translated yourself, or text whose owner has given written permission to share it here.
3. Do not copy from earlier Thai patches (including old releases of this project), other fan translations or the withdrawn Thai files, even partly or as a starting point.
4. Keep every placeholder (`{0}`, `{playerName}`, `%s`, `%d`), Unity rich-text tag (`<color>`, `<size>`, `<ruby>`, `<link>`), gender separator (`|`), line break and number exactly as in the source.
5. Proper names stay in English inside Thai text, with one space on each side, for example `Kibo`, `Starlink`, `Fleece`, `Lumi`.

When you submit, say which kit version you started from and confirm that the text is your own.

## Thai UI graphics

1. Find the image in [docs/THAI_UI_GRAPHICS.md](docs/THAI_UI_GRAPHICS.md). It lists each file's original Japanese/English text and its exact size.
2. Take the original image from your own game installation. The old `ui-graphics-kit` download is not republished here.
3. Keep the exact pixel size (`W × H`), the file name and a transparent PNG (`RGBA`).
4. Thai wording on images must come from the new translation, or be your own translation of the Japanese text. Do not reuse wording from the withdrawn Thai patch.
5. Open an issue with the **Thai UI Graphics Contribution** template and attach the PNG files or a ZIP.

## Reporting a problem

- **Patcher bugs** (crashes, restore or recovery problems, mod errors): use the **Bug Report** template and include the journal from the **บันทึก** tab. Remove personal paths if you like.
- **Thai text problems** (once the new translation is available): use the **Translation Fix** template with a screenshot or the exact text, where it appears and your suggested wording.

## Code changes

1. Fork the repository and create a branch from `main`.
2. `dotnet build AzurPromiliaThaiPatcher\AzurPromiliaThaiPatcher.csproj -c Release` must succeed with zero warnings.
3. If you change `PatchEngine.cs`, backup/restore or payload handling, test against a temporary copy of a clean JP installation, never your live game.
4. Open a pull request that explains what changed and how you tested it.

## Never commit

- Game executables, game archives (decrypted or not) or extracted game assets
- Translation text you do not have the right to share
- Account data, tokens or personal files
