<p align="center">
  <img src="docs/assets/readme-banner.svg" alt="Abnormality Picker · Blood Shoes 11240715" width="100%">
</p>

<h1 align="center">Abnormality Picker</h1>

<p align="center"><strong>Choose an Abnormality to test from the extraction screen in Lobotomy Corporation.</strong></p>

<p align="center">
  <img src="docs/assets/badge-source.svg" alt="Current version v0.1.4">
  <img src="docs/assets/badge-runtime.svg" alt="Windows Steam · BaseMod 5.0">
</p>

<p align="center"><a href="README.md">简体中文</a> · <a href="README.zh-TW.md">繁體中文</a> · <strong>English</strong></p>

<p align="center">
  <strong><a href="https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.4/AbnormalityPicker-0.1.4.zip">Download the mod</a></strong> ·
  <a href="#features">Features</a> ·
  <a href="#preview">Screenshots</a> ·
  <a href="#quick-start">Installation</a> ·
  <a href="#all-releases">All releases</a> ·
  <a href="https://github.com/huaaorain/AbnormalityPicker/issues">Report an issue</a>
</p>

> [!TIP]
> Testing a custom Abnormality? Search for its numeric ID at your next extraction. A matching card confirms that the game has added it to the current extraction pool.

<a id="problems"></a>

## 💡 Waiting for a particular Abnormality?

How can you test an entry when none of the three doors offers it? The game normally offers three random candidates. Once the doors accept clicks, open the gallery at the top right to find the Abnormality you edited by name or ID.

<a id="benefits"></a>

## ✅ Verified in game

- ✅ Hovering over Blood Shoes shows its code `O-04-08-EX` and the introduction supplied by the mod.
- ✅ One click on its main card delivered ID `11240715` to the department generation queue exactly once.

<a id="features"></a>

## ✨ Gallery features

| Feature | What you can do |
| --- | --- |
| Source tabs | Browse base-game and mod entries separately. The picker reads the running game's mod directory across different Steam library paths. |
| Search and paging | Filter by name, ID, risk level or source. Switching tabs keeps the search text. |
| Hover preview | Move over a card on the right to see its portrait, code, name and extraction text on the left. Scroll longer descriptions. |
| Facility badge | A green badge marks Abnormalities already in the facility. Marked cards remain selectable. Pending entries gain the badge when they enter the facility. |
| Selection | Click a card to submit it for the current extraction. Close the gallery to return to the original three candidates. |
| \* Third-party Abnormalities | Install and enable the corresponding mod to browse entries it adds to the extraction pool. |

\* marks an optional feature. The base-game catalog requires only the game, BaseMod and this picker.

<a id="preview"></a>

## 🖼️ In-game screenshots

![Base-game tab](docs/assets/native.png)

*Base-game tab. The left panel previews 1.76 MHz. The grid shows up to twelve cards per page and previews the first entry when you change pages.*

![Blood Shoes has a green facility badge on its card. Fairy Gentleman in the next slot has no badge.](docs/assets/mods.png)

*Blood Shoes is already in this facility. Hover to preview it on the left or click to select it again.*

<a id="install"></a>
<a id="安装"></a>
<a id="quick-start"></a>

## 🚀 Install and make your first selection

### 1. Download and install the picker

Install BaseMod 5.0 for the Windows Steam edition, exit the game and download [AbnormalityPicker-0.1.4.zip](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.4/AbnormalityPicker-0.1.4.zip). Extract the `AbnormalityPicker` folder into `LobotomyCorp_Data/BaseMods/`. To upgrade, overwrite the existing picker folder. Check that it contains `AbnormalityPicker.dll`.

### 2. Open the gallery during extraction

Launch the game and reach extraction. Hover over any candidate door to read its introduction below. If the door misses the hover event or the original text box fails to appear, the picker displays the candidate's text. Click the top-right button labeled 「异想体库」 to open the full-screen gallery.

> [!IMPORTANT]
> The gallery button appears after the extraction animation finishes and the candidates accept clicks.

### 3. Try a base-game Abnormality

Open the base-game tab labeled 「原生异想体」. Search for One Sin and Hundreds of Good Deeds by the name shown in your game, or by its code `O-03-03`. Hover to see its profile, then click its card. The gallery closes when the game accepts the selection.

<a id="pick"></a>
<a id="找到自己的-mod-异想体"></a>

### 4. \* Test a third-party Abnormality

With the Blood Shoes mod installed and enabled, select the mod tab at your next extraction and search for `11240715`. The result is the main Abnormality. Blood Shoes generates its left and right shoes during play.

<a id="兼容性与验证"></a>
<a id="compatibility"></a>

## 🔎 Compatibility and support

Tested in an isolated copy of Windows Steam build `1.0.2.13f1` with BaseMod `5.0`. Other mods can change the number of extractions in a day. When reporting a repeated selection or a missing Abnormality, include the day, entry ID, game and BaseMod versions, and relevant enabled mods. [Report an issue](https://github.com/huaaorain/AbnormalityPicker/issues)

<a id="从源码构建"></a>
<a id="build"></a>

## 🛠️ Build from source

On Windows, install the .NET SDK and use the assemblies from a game installation with BaseMod. Run these commands in PowerShell at the repository root and substitute your game's `Managed` path.

```powershell
.\tools\build_picker.ps1 -GameManaged 'D:\SteamLibrary\steamapps\common\LobotomyCorp\LobotomyCorp_Data\Managed'
.\tools\package_picker.ps1
```

The installable ZIP is written to `dist/`.

<a id="versions"></a>
<a id="发布记录"></a>
<a id="all-releases"></a>

## 📦 All releases

<!-- release-catalog:start -->
Latest: [Abnormality Picker v0.1.4](https://github.com/huaaorain/AbnormalityPicker/releases/tag/v0.1.4)

| Version | Published | Release notes |
| --- | --- | --- |
| `v0.1.4` | 2026-12-05 | [Open](https://github.com/huaaorain/AbnormalityPicker/releases/tag/v0.1.4) |
| `v0.1.3` | 2026-12-05 | [Open](https://github.com/huaaorain/AbnormalityPicker/releases/tag/v0.1.3) |
| `v0.1.0` | 2026-12-02 | [Open](https://github.com/huaaorain/AbnormalityPicker/releases/tag/v0.1.0) |

<details>
<summary><strong>All version downloads</strong></summary>

### Abnormality Picker v0.1.4

Release notes: [Open](https://github.com/huaaorain/AbnormalityPicker/releases/tag/v0.1.4)

- [AbnormalityPicker-0.1.4.zip](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.4/AbnormalityPicker-0.1.4.zip) — 16.5 KB
- [FILE_MANIFEST.md](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.4/FILE_MANIFEST.md) — 864 B
- [release-manifest.json](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.4/release-manifest.json) — 2.4 KB
- [SHA256SUMS.txt](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.4/SHA256SUMS.txt) — 94 B
- [Source code (zip)](https://github.com/huaaorain/AbnormalityPicker/archive/refs/tags/v0.1.4.zip)
- [Source code (tar.gz)](https://github.com/huaaorain/AbnormalityPicker/archive/refs/tags/v0.1.4.tar.gz)

### Abnormality Picker v0.1.3

Release notes: [Open](https://github.com/huaaorain/AbnormalityPicker/releases/tag/v0.1.3)

- [AbnormalityPicker-0.1.3.zip](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.3/AbnormalityPicker-0.1.3.zip) — 16.3 KB
- [FILE_MANIFEST.md](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.3/FILE_MANIFEST.md) — 864 B
- [release-manifest.json](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.3/release-manifest.json) — 2.4 KB
- [SHA256SUMS.txt](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.3/SHA256SUMS.txt) — 94 B
- [Source code (zip)](https://github.com/huaaorain/AbnormalityPicker/archive/refs/tags/v0.1.3.zip)
- [Source code (tar.gz)](https://github.com/huaaorain/AbnormalityPicker/archive/refs/tags/v0.1.3.tar.gz)

### Abnormality Picker v0.1.0

Release notes: [Open](https://github.com/huaaorain/AbnormalityPicker/releases/tag/v0.1.0)

- [AbnormalityPicker-0.1.0.zip](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.0/AbnormalityPicker-0.1.0.zip) — 13.5 KB
- [FILE_MANIFEST.md](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.0/FILE_MANIFEST.md) — 515 B
- [release-manifest.json](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.0/release-manifest.json) — 782 B
- [SHA256SUMS.txt](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.0/SHA256SUMS.txt) — 94 B
- [Source code (zip)](https://github.com/huaaorain/AbnormalityPicker/archive/refs/tags/v0.1.0.zip)
- [Source code (tar.gz)](https://github.com/huaaorain/AbnormalityPicker/archive/refs/tags/v0.1.0.tar.gz)

</details>
<!-- release-catalog:end -->

<a id="许可证"></a>

## 📄 License

PolyForm Noncommercial 1.0.0 permits noncommercial use and modification under its terms. Game and third-party mod assets belong to their respective rights holders. [Full license](LICENSE)

## Star history

<a href="https://www.star-history.com/huaaorain/AbnormalityPicker#history">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="https://api.star-history.com/chart?repos=huaaorain/AbnormalityPicker&amp;type=Date&amp;theme=dark">
    <source media="(prefers-color-scheme: light)" srcset="https://api.star-history.com/chart?repos=huaaorain/AbnormalityPicker&amp;type=Date">
    <img alt="Abnormality Picker · GitHub stars" src="https://api.star-history.com/chart?repos=huaaorain/AbnormalityPicker&amp;type=Date">
  </picture>
</a>
