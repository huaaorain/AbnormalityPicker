<p align="center">
  <img src="docs/assets/readme-banner.svg" alt="异想体选择器：从档案卡中按编号选出血舞鞋本体" width="100%">
</p>

<h1 align="center">Abnormality Picker</h1>

<p align="center"><strong>在《脑叶公司》的抽取界面打开图鉴，点选这一天要测试的异想体。</strong></p>

<p align="center">
  <img src="docs/assets/badge-source.svg" alt="源码版本 v0.1.1">
  <img src="docs/assets/badge-runtime.svg" alt="Windows Steam 版，BaseMod 5.0">
</p>

<p align="center">
  <strong><a href="https://github.com/huaaorain/AbnormalityPicker/releases/latest">下载公开版</a></strong> ·
  <a href="#features">功能</a> ·
  <a href="#preview">实机图鉴</a> ·
  <a href="#quick-start">安装与使用</a> ·
  <a href="#all-releases">历史版本</a> ·
  <a href="https://github.com/huaaorain/AbnormalityPicker/issues">反馈</a>
</p>

> [!TIP]
> 调试异想体 Mod 时，可以在下一次抽取时搜索它的编号。看到对应的肖像卡片，就能确认它已进入本机的可抽取列表。

<a id="problems"></a>

## 💡 想测试的异想体没被抽到？

原版每轮随机给出三个候选。刚改好的异想体没有出现，怎么确认游戏已经把它加入抽取池？等三个候选可点时，打开右上角的「异想体库」，按名称或编号查找它。

<a id="features"></a>

## ✨ 图鉴能怎么用

- **按来源找。** 切换「原生异想体」和「Mod 异想体」两个分类，再按肖像和名字认出目标。每个分类都可以翻页。
- **按编号找。** 搜索框接受名称、编号、风险等级或来源。切换分类会保留搜索词，方便确认条目来自哪一边。
- **提交或返回。** 点肖像卡片，游戏按原有抽取流程接收选择。只想翻图鉴时，点「关闭」可返回本轮的三个候选。
- **\* 第三方异想体。** 安装并启用对应 Mod 后，可在「Mod 异想体」分类查找它提供的可抽取条目。

\* 表示可选内容。测试原生异想体只需游戏、BaseMod 和选择器。

✅ 在实机测试中，点选「血舞鞋」本体后，部门生成列表收到了它的编号 `11240715`，只收到一次。

<a id="preview"></a>

## 🖼️ 实机图鉴

![全屏原生图鉴，顶部是分类和搜索框，下方是带名字的肖像卡片，底部可翻页](docs/assets/native.png)

*原生页全景。金色的「当前」标出了正在浏览的分类，右上角可以搜索，底部显示匹配数量和页码。*

![Mod 分类的实机局部，当前分类下并列显示血舞鞋和妖精绅士](docs/assets/mods.png)

*切换到 Mod 页后，左边是「血舞鞋」，右边是「妖精绅士」。图中两个分类按钮采用源码版本的加粗样式。*

<a id="install"></a>
<a id="安装"></a>
<a id="quick-start"></a>

## 🚀 安装与第一次选取

### 1. 下载并安装选择器

先确认 Windows Steam 版游戏已安装 BaseMod 5.0，然后退出游戏。直接下载 [AbnormalityPicker-0.1.0.zip](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.0/AbnormalityPicker-0.1.0.zip)（13.5 KiB），或到[公开发布页](https://github.com/huaaorain/AbnormalityPicker/releases/latest)查看后续版本。

公开版和源码版的分类按钮字号不同。需要截图中的加粗样式时，可按下方的[构建步骤](#build)生成 `AbnormalityPicker-0.1.1.zip`。

解压后，将包内的 `AbnormalityPicker` 文件夹放进 `LobotomyCorp_Data/BaseMods/`。检查游戏目录下是否有 `LobotomyCorp_Data/BaseMods/AbnormalityPicker/AbnormalityPicker.dll`。升级时覆盖已有的选择器文件夹。

### 2. 在抽取阶段打开图鉴

启动游戏，进行到异想体抽取阶段。等三个候选出现后，点右上角「异想体库」，应能看到铺满屏幕的肖像卡片。

> [!IMPORTANT]
> 一天工作刚结束时，按钮还不会出现。要等抽取动画播放完、三个候选都能点击，选择器才会开放。

### 3. 用原生异想体验证安装

切到「原生异想体」，输入图中能看到的名称，例如「一罪与百善」。结果会收窄到匹配的卡片。点它的肖像，游戏接受后图鉴会关闭，本轮选择随即提交。

<a id="pick"></a>
<a id="找到自己的-mod-异想体"></a>

### 4. \* 测试第三方异想体

下次抽取时，切到「Mod 异想体」，搜索你已安装并启用的异想体。以「血舞鞋」为例，输入 `11240715`，结果中会出现本体卡片。点它的肖像即可提交，左右鞋由「血舞鞋」Mod 在游戏中生成。

<a id="兼容性与验证"></a>
<a id="compatibility"></a>

## 🔎 兼容性与反馈

已在 Windows Steam 版 `1.0.2.13f1` 和 BaseMod `5.0` 的独立游戏副本验证分类、搜索、翻页和选取。选择器读取本机的有效抽取池，第三方异想体需要另行安装并启用。

**选完又回到了抽取界面？** 其他 Mod 可以改变当天的抽取轮数。如果同一条目反复返回，或选完后在关卡中找不到，请附上游戏天数、条目编号、游戏及 BaseMod 版本，以及当时启用的相关 Mod。[反馈问题](https://github.com/huaaorain/AbnormalityPicker/issues)

<a id="从源码构建"></a>
<a id="build"></a>

## 🛠️ 从源码构建

Windows 上需要 .NET SDK 和已安装 BaseMod 的游戏程序集。在仓库根目录打开 PowerShell，把示例路径换成本机游戏的 `Managed` 目录。

```powershell
.\tools\build_picker.ps1 -GameManaged 'D:\SteamLibrary\steamapps\common\LobotomyCorp\LobotomyCorp_Data\Managed'
.\tools\package_picker.ps1
```

安装包输出到 `dist/`。验证时可先在原生页搜索 `100001`，再用已安装的 Mod 异想体做一次选取。

<a id="versions"></a>
<a id="发布记录"></a>
<a id="all-releases"></a>

## 📦 历史版本

<!-- release-catalog:start -->
最新: [Abnormality Picker v0.1.0](https://github.com/huaaorain/AbnormalityPicker/releases/tag/v0.1.0)

| 版本 | 发布日期 | 发布说明 |
| --- | --- | --- |
| `v0.1.0` | 2026-12-02 | [查看](https://github.com/huaaorain/AbnormalityPicker/releases/tag/v0.1.0) |

<details>
<summary><strong>下载</strong></summary>

### Abnormality Picker v0.1.0

发布说明: [查看](https://github.com/huaaorain/AbnormalityPicker/releases/tag/v0.1.0)

- [AbnormalityPicker-0.1.0.zip](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.0/AbnormalityPicker-0.1.0.zip) — 13.5 KB
- [FILE_MANIFEST.md](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.0/FILE_MANIFEST.md) — 515 B
- [release-manifest.json](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.0/release-manifest.json) — 782 B
- [SHA256SUMS.txt](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.0/SHA256SUMS.txt) — 94 B
- [源码 ZIP](https://github.com/huaaorain/AbnormalityPicker/archive/refs/tags/v0.1.0.zip)
- [源码 TAR.GZ](https://github.com/huaaorain/AbnormalityPicker/archive/refs/tags/v0.1.0.tar.gz)

</details>
<!-- release-catalog:end -->

<a id="许可证"></a>

## 📄 许可证

选择器代码采用 PolyForm Noncommercial 1.0.0，允许在许可条款规定的非商业用途下使用和修改。游戏与截图中的第三方 Mod 素材归各自权利人所有。[许可证全文](LICENSE)

## Star 趋势

<a href="https://www.star-history.com/huaaorain/AbnormalityPicker#history">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="https://api.star-history.com/chart?repos=huaaorain/AbnormalityPicker&amp;type=Date&amp;theme=dark">
    <source media="(prefers-color-scheme: light)" srcset="https://api.star-history.com/chart?repos=huaaorain/AbnormalityPicker&amp;type=Date">
    <img alt="Abnormality Picker 在 GitHub 上的 Star 趋势" src="https://api.star-history.com/chart?repos=huaaorain/AbnormalityPicker&amp;type=Date">
  </picture>
</a>
