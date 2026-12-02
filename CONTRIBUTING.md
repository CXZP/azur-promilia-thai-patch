# Contribute a translation

**[Submit a translation or correction on GitHub](https://github.com/Lani27/azur-promilia-english-patch/issues/new?template=translation.yml)**

English is the maintained base. The maintainer uploads English additions and corrections;
community translators use **Japanese → English → their language** to translate new
entries and review changed ones. Please report English errors in your submission
instead of editing the English reference yourself.

Indonesian contributors: **rukathebest (Discord)** and **[iotagumi-bit](https://github.com/iotagumi-bit)** ([#27](https://github.com/Lani27/azur-promilia-english-patch/issues/27)).
French contributors: **tonax. (Discord) / [TonySanchezD](https://github.com/TonySanchezD) (GitHub)** and **[pedrokarim](https://github.com/pedrokarim) (GitHub)**.
Brazilian Portuguese contributor: **reinhardwq**.
Spanish contributor: **[KarloZ7715](https://github.com/KarloZ7715)**.
New independent Thai translation: **[CXZP](https://github.com/CXZP)** ([#28](https://github.com/Lani27/azur-promilia-english-patch/issues/28)).
German translation: **[Y4mikuro](https://github.com/Y4mikuro)** and their assisting friend ([#4](https://github.com/Lani27/azur-promilia-english-patch/issues/4)).
Korean translation: **[jinhhyoun-ctrl](https://github.com/jinhhyoun-ctrl)** ([#20](https://github.com/Lani27/azur-promilia-english-patch/issues/20)).

## Download an editable kit

Current kit release: **[translator-files-20261202.5](https://github.com/Lani27/azur-promilia-english-patch/releases/tag/translator-files-20261202.5)**.
English base: `patcher-0.6.23-20261202`. Each file contains **72,213 entries**, including the current English corrections and Charlulu naming. There are eight kits: seven prefilled languages and a blank starting kit.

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

Choose a prefilled kit when your language already exists. These large JSON files
are hosted as release downloads. You can download them without a GitHub account;
sign in to GitHub to submit an issue. The ZIP includes the full [translator instructions](https://github.com/Lani27/azur-promilia-english-patch/releases/download/translator-files-20261202.5/TRANSLATING.md).

## Translate or correct text

1. Unzip the kit and open its JSON in a UTF-8 text editor.
2. For a new language, fill in `target_locale` and `target_name`. Keep an existing language's code and name.
3. Read `source` (Japanese), `english` (maintained reference) and `context`. Edit `target`; use `notes` for questions or explanations.
4. Keep every entry, ID, hash, Japanese/English reference and context unchanged. Preserve placeholders, numbers, tags and line breaks. Leave unfinished targets empty.
5. Save the whole JSON and ZIP it. Partial contributions and corrections to existing targets are welcome.

## Submit through GitHub

Open **[Translation submission](https://github.com/Lani27/azur-promilia-english-patch/issues/new?template=translation.yml)**.
Enter your language and the kit release version, then drag your ZIP into the
**Translation file or correction details** box and submit the issue. A fork or
pull request is not required. GitHub allows ZIP attachments up to 25 MB; if your
file exceeds that, share a download link in the same box. See [GitHub's attachment instructions](https://docs.github.com/en/get-started/writing-on-github/working-with-advanced-formatting/attaching-files).

For a small correction, a file is optional: include the entry ID, current wording,
suggested replacement and enough context to explain it. If you cannot find the ID,
include the exact text and where it appears in the game. A screenshot can help.

Submissions and attachments are public. Include only translation material and
relevant notes. The maintainer reviews and validates each contribution, merges it
against the exact kit version you used, and resolves conflicting edits before
publishing a language update. Submitting an issue does not automatically update
the patcher. Approved updates reach players through the patcher's normal language
downloads and update checks.

## When English changes

The maintainer refreshes kits against the latest English and publishes a new version. Existing translations carry over where Japanese and English references still match. Every prefilled language ZIP includes `REVIEW.html` and `review.json`; these preserve earlier wording and unresolved conflicts. Pending entries use English in the game until reviewed and published. Coverage above reflects this exact kit version.

Open `REVIEW.html` first; it shows the first 1,000 review entries, and `review.json`
contains the full list. Correct the target in the editable JSON, preserving
placeholders, numbers, tags and line breaks. Pending wording survives later kit refreshes.

The new Thai kit comes from **CXZP's independent clean-room contribution** ([#28](https://github.com/Lani27/azur-promilia-english-patch/issues/28)). The older withdrawn submission remains withdrawn ([#8](https://github.com/Lani27/azur-promilia-english-patch/issues/8#issuecomment-7229327535)); do not reintroduce its wording. Only submit work you created or have permission to share.

Thai shaping and Korean legacy interface rendering still need in-game visual checks. Report the affected screen and wording when submitting a problem.

If you have already started work, submit it with its original kit version first.
Do not replace reference fields or overwrite your work with a newer kit. Only your
edits are merged; unchanged entries do not replace other contributors' newer work.
Changed references or conflicting corrections are held for review. Then continue
with the refreshed kit. Missing or outdated target text uses English fallback in
the game until an updated translation is published.

