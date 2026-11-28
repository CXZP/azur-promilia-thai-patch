# Contributing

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

1. Find the image in [docs/THAI_UI_GRAPHICS.md](docs/THAI_UI_GRAPHICS.md). It lists each image's Japanese/English text and its size.
2. The original images are inside the game's encrypted files. If you don't have the one you need, just ask in an issue and we'll help.
3. Keep the same pixel size (`W × H`) and save as a transparent PNG (`RGBA`).
4. Send it with the **Thai UI Graphics** issue form.

## Patcher bugs

If the patcher crashes, has trouble restoring or recovering, or a mod misbehaves, please open an issue with the **Bug Report** template and include the journal from the **บันทึก** tab (feel free to remove personal paths).

## Code changes

1. Fork the repository and create a branch from `main`.
2. Make sure `dotnet build AzurPromiliaThaiPatcher\AzurPromiliaThaiPatcher.csproj -c Release` builds with zero warnings.
3. If you change `PatchEngine.cs`, backup/restore or payload handling, please test on a temporary copy of a clean JP installation rather than your live game.
4. Open a pull request that explains what changed and how you tested it.

## Please don't include

- Game executables, game archives (decrypted or not) or extracted game assets
- Translation text from other people who haven't agreed to share it
- Account data, tokens or personal files
