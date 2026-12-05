<p align="center">
  <img src="docs/assets/readme-banner.svg" alt="Abnormality Picker · Blood Shoes 11240715" width="100%">
</p>

<h1 align="center">Abnormality Picker</h1>

<p align="center"><strong>在《腦葉公司》的抽取畫面開啟圖鑑，挑選今天要測試的異想體。</strong></p>

<p align="center">
  <img src="docs/assets/badge-source.svg" alt="目前版本 v0.1.4">
  <img src="docs/assets/badge-runtime.svg" alt="Windows Steam · BaseMod 5.0">
</p>

<p align="center"><a href="README.md">简体中文</a> · <strong>繁體中文</strong> · <a href="README.en.md">English</a></p>

<p align="center">
  <strong><a href="https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.4/AbnormalityPicker-0.1.4.zip">下載安裝包</a></strong> ·
  <a href="#features">功能</a> ·
  <a href="#preview">遊戲畫面</a> ·
  <a href="#quick-start">安裝與使用</a> ·
  <a href="#all-releases">歷史版本</a> ·
  <a href="https://github.com/huaaorain/AbnormalityPicker/issues">回報問題</a>
</p>

> [!TIP]
> 測試異想體 Mod 時，可以在下一次抽取時搜尋它的編號。看到本體卡片，就表示遊戲已將它加入可抽取清單。

<a id="problems"></a>

## 💡 想測試的異想體一直抽不到？

三個候選都沒出現目標時，要怎麼測試剛加入的 Mod？ 遊戲每輪隨機提供三個候選。等候選開放點選後，從右上角的「异想体库」開啟圖鑑，依名稱或編號找到剛修改的異想體。

<a id="benefits"></a>

## ✅ 遊戲內驗證

- ✅ 將游標移到血舞鞋上，即可核對編號 `O-04-08-EX` 並閱讀它自帶的抽取簡介。
- ✅ 點選一次血舞鞋本體，部門生成佇列只收到一次 `11240715`。

<a id="features"></a>

## ✨ 圖鑑功能

| 功能 | 操作與結果 |
| --- | --- |
| 來&#8239;源&#8239;分&#8239;類 | 切換原生與 Mod 分類。選擇器會從執行中的遊戲目錄讀取 Mod 清單，可適應不同的 Steam 收藏庫路徑。 |
| 搜&#8239;尋&#8239;翻&#8239;頁 | 輸入名稱、編號、風險等級或來源來篩選卡片。切換分類後會保留搜尋文字。 |
| 懸&#8239;停&#8239;預&#8239;覽 | 將游標移到右側的卡片上，左側會顯示肖像、編號、名稱和抽取簡介。較長的簡介可用滾輪閱讀。 |
| 收&#8239;容&#8239;標&#8239;記 | 已收容的異想體會在卡片左上角顯示綠色「场上已存在」。已標記的卡片仍可點選，等待生成的條目會在入場後顯示標記。 |
| 提&#8239;交&#8239;選&#8239;擇 | 點選卡片提交本輪選擇。點「关闭」可返回原先的三個候選。 |
| \* 第三方異想體 | 安裝並啟用對應的 Mod 後，可在 Mod 分類看到它加入可抽取清單的條目。 |

\* 表示選用功能。測試原生異想體只需要遊戲、BaseMod 和選擇器。

<a id="preview"></a>

## 🖼️ 遊戲畫面

![原生分類左側預覽 1](docs/assets/native.png)

*原生分類左側預覽 1.76 兆赫，右側每頁最多顯示十二張卡片。翻頁時會預覽新頁的第一項。*

![血舞鞋卡片左上角顯示綠色收容標記，旁邊的妖精紳士沒有標記](docs/assets/mods.png)

*血舞鞋已在目前設施中。可以先查看左側簡介，也可以再次點選它。*

<a id="install"></a>
<a id="安装"></a>
<a id="quick-start"></a>

## 🚀 安裝與首次選取

### 1. 下載並安裝選擇器

先確認 Windows Steam 版遊戲已安裝 BaseMod 5.0，再結束遊戲並下載 [AbnormalityPicker-0.1.4.zip](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.4/AbnormalityPicker-0.1.4.zip)。解壓縮後，將 `AbnormalityPicker` 資料夾放進 `LobotomyCorp_Data/BaseMods/`。升級時覆蓋原選擇器資料夾，確認內含 `AbnormalityPicker.dll`。

### 2. 在抽取階段開啟圖鑑

啟動遊戲並進入抽取階段。將游標移到候選門上，即可在下方閱讀簡介。如果門未收到懸停事件或原版文字框未顯示，選擇器會補上該候選的原文。點右上角的「异想体库」開啟全螢幕圖鑑。

> [!IMPORTANT]
> 抽取動畫播放完畢、候選可以點選之後，右上角才會出現按鈕。

### 3. 用原生異想體驗證安裝

切到「原生异想体」，依遊戲顯示的名稱搜尋，例如簡體中文版的「一罪与百善」。將游標移到卡片上會顯示它的資料。點選卡片後，遊戲接受該次選擇就會關閉圖鑑。

<a id="pick"></a>
<a id="找到自己的-mod-异想体"></a>

### 4. \* 測試第三方異想體

安裝並啟用血舞鞋 Mod 後，在下一輪切到「Mod 异想体」，搜尋 `11240715`。結果會顯示本體卡片。左右鞋由血舞鞋 Mod 在遊戲中生成。

<a id="兼容性与验证"></a>
<a id="compatibility"></a>

## 🔎 相容性與問題回報

已在 Windows Steam 版 `1.0.2.13f1` 和 BaseMod `5.0` 的獨立副本驗證。其他 Mod 可變更每天的抽取輪數。如果選完後反覆返回或關卡裡找不到該異想體，請一併提供天數、條目編號、遊戲及 BaseMod 版本，以及啟用的相關 Mod。 [回報問題](https://github.com/huaaorain/AbnormalityPicker/issues)

<a id="从源码构建"></a>
<a id="build"></a>

## 🛠️ 從原始碼建置

Windows 需要 .NET SDK 和已安裝 BaseMod 的遊戲組件。在專案根目錄開啟 PowerShell，把範例路徑換成本機遊戲的 `Managed` 目錄。

```powershell
.\tools\build_picker.ps1 -GameManaged 'D:\SteamLibrary\steamapps\common\LobotomyCorp\LobotomyCorp_Data\Managed'
.\tools\package_picker.ps1
```

建置完成的安裝包位於 `dist/`。

<a id="versions"></a>
<a id="发布记录"></a>
<a id="all-releases"></a>

## 📦 歷史版本

<!-- release-catalog:start -->
最新版本: [Abnormality Picker v0.1.4](https://github.com/huaaorain/AbnormalityPicker/releases/tag/v0.1.4)

| 版本 | 發佈時間 | 發佈說明 |
| --- | --- | --- |
| `v0.1.4` | 2026-12-05 | [開啟](https://github.com/huaaorain/AbnormalityPicker/releases/tag/v0.1.4) |
| `v0.1.3` | 2026-12-05 | [開啟](https://github.com/huaaorain/AbnormalityPicker/releases/tag/v0.1.3) |
| `v0.1.0` | 2026-12-02 | [開啟](https://github.com/huaaorain/AbnormalityPicker/releases/tag/v0.1.0) |

<details>
<summary><strong>全部版本下載</strong></summary>

### Abnormality Picker v0.1.4

發佈說明: [開啟](https://github.com/huaaorain/AbnormalityPicker/releases/tag/v0.1.4)

- [AbnormalityPicker-0.1.4.zip](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.4/AbnormalityPicker-0.1.4.zip) — 16.5 KB
- [FILE_MANIFEST.md](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.4/FILE_MANIFEST.md) — 864 B
- [release-manifest.json](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.4/release-manifest.json) — 2.4 KB
- [SHA256SUMS.txt](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.4/SHA256SUMS.txt) — 94 B
- [原始碼（zip）](https://github.com/huaaorain/AbnormalityPicker/archive/refs/tags/v0.1.4.zip)
- [原始碼（tar.gz）](https://github.com/huaaorain/AbnormalityPicker/archive/refs/tags/v0.1.4.tar.gz)

### Abnormality Picker v0.1.3

發佈說明: [開啟](https://github.com/huaaorain/AbnormalityPicker/releases/tag/v0.1.3)

- [AbnormalityPicker-0.1.3.zip](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.3/AbnormalityPicker-0.1.3.zip) — 16.3 KB
- [FILE_MANIFEST.md](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.3/FILE_MANIFEST.md) — 864 B
- [release-manifest.json](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.3/release-manifest.json) — 2.4 KB
- [SHA256SUMS.txt](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.3/SHA256SUMS.txt) — 94 B
- [原始碼（zip）](https://github.com/huaaorain/AbnormalityPicker/archive/refs/tags/v0.1.3.zip)
- [原始碼（tar.gz）](https://github.com/huaaorain/AbnormalityPicker/archive/refs/tags/v0.1.3.tar.gz)

### Abnormality Picker v0.1.0

發佈說明: [開啟](https://github.com/huaaorain/AbnormalityPicker/releases/tag/v0.1.0)

- [AbnormalityPicker-0.1.0.zip](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.0/AbnormalityPicker-0.1.0.zip) — 13.5 KB
- [FILE_MANIFEST.md](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.0/FILE_MANIFEST.md) — 515 B
- [release-manifest.json](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.0/release-manifest.json) — 782 B
- [SHA256SUMS.txt](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.0/SHA256SUMS.txt) — 94 B
- [原始碼（zip）](https://github.com/huaaorain/AbnormalityPicker/archive/refs/tags/v0.1.0.zip)
- [原始碼（tar.gz）](https://github.com/huaaorain/AbnormalityPicker/archive/refs/tags/v0.1.0.tar.gz)

</details>
<!-- release-catalog:end -->

<a id="许可证"></a>

## 📄 授權條款

選擇器採用 PolyForm Noncommercial 1.0.0，允許依授權條款進行非商業使用與修改。遊戲與第三方 Mod 素材屬各自權利人所有。 [授權條款全文](LICENSE)

## Star 趨勢

<a href="https://www.star-history.com/huaaorain/AbnormalityPicker#history">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="https://api.star-history.com/chart?repos=huaaorain/AbnormalityPicker&amp;type=Date&amp;theme=dark">
    <source media="(prefers-color-scheme: light)" srcset="https://api.star-history.com/chart?repos=huaaorain/AbnormalityPicker&amp;type=Date">
    <img alt="Abnormality Picker · GitHub stars" src="https://api.star-history.com/chart?repos=huaaorain/AbnormalityPicker&amp;type=Date">
  </picture>
</a>
