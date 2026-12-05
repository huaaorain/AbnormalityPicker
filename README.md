<p align="center">
  <img src="docs/assets/readme-banner.svg" alt="Abnormality Picker · Blood Shoes 11240715" width="100%">
</p>

<h1 align="center">Abnormality Picker</h1>

<p align="center"><strong>在《脑叶公司》的抽取界面打开图鉴，点选这一天要测试的异想体。</strong></p>

<p align="center">
  <img src="docs/assets/badge-source.svg" alt="当前版本 v0.1.4">
  <img src="docs/assets/badge-runtime.svg" alt="Windows Steam · BaseMod 5.0">
</p>

<p align="center"><strong>简体中文</strong> · <a href="README.zh-TW.md">繁體中文</a> · <a href="README.en.md">English</a></p>

<p align="center">
  <strong><a href="https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.4/AbnormalityPicker-0.1.4.zip">下载安装包</a></strong> ·
  <a href="#features">功能</a> ·
  <a href="#preview">实机图鉴</a> ·
  <a href="#quick-start">安装与使用</a> ·
  <a href="#all-releases">历史版本</a> ·
  <a href="https://github.com/huaaorain/AbnormalityPicker/issues">反馈</a>
</p>

> [!TIP]
> 调试异想体 Mod 时，可以在下一次抽取中搜索它的编号。看到本体卡片，就能确认它已进入当前游戏的有效抽取池。

<a id="problems"></a>

## 💡 想测试的异想体没被抽到？

这三个候选中没有目标时，怎样测试刚加入的 Mod？ 原版每轮随机给出三个候选。等三个候选可点时，打开右上角的「异想体库」，按名称或编号查找你刚修改的异想体。

<a id="benefits"></a>

## ✅ 实机验证

- ✅ 鼠标移到「血舞鞋」上，就能核对编号 `O-04-08-EX` 和它自带的抽取简介。
- ✅ 点击一次「血舞鞋」本体，部门生成队列只收到一次 `11240715`。

<a id="features"></a>

## ✨ 图鉴能怎么用

| 功能 | 操作与结果 |
| --- | --- |
| 来&#8239;源&#8239;分&#8239;类 | 在「原生异想体」和「Mod 异想体」之间切换。选择器从当前游戏目录读取 Mod 清单，可适应不同的 Steam 库路径。 |
| 搜&#8239;索&#8239;翻&#8239;页 | 输入名称、编号、风险等级或来源以筛选卡片。切换分类会保留搜索词。 |
| 悬&#8239;停&#8239;预&#8239;览 | 移到右侧卡片上，左侧显示肖像、编号、名称和抽取简介。较长的简介可用滚轮阅读。 |
| 收&#8239;容&#8239;标&#8239;识 | 设施中已有的异想体会在卡片左上角显示绿色「场上已存在」。带标记的卡片仍可点击，待生成的条目会在入场后显示标记。 |
| 提&#8239;交&#8239;选&#8239;择 | 点击卡片提交本轮选择。点「关闭」可回到原先的三个候选。 |
| \* 第三方异想体 | 安装并启用相应 Mod 后，可在 Mod 分类中找到它加入有效抽取池的条目。 |

\* 表示可选内容。测试原生异想体只需游戏、BaseMod 和选择器。

<a id="preview"></a>

## 🖼️ 实机图鉴

![原生页的左栏预览 1](docs/assets/native.png)

*原生页的左栏预览 1.76 兆赫，右栏每页最多显示十二张卡片，翻页时左栏显示新页第一项。*

![血舞鞋的卡片左上角显示绿色「场上已存在」，旁边的妖精绅士没有标记](docs/assets/mods.png)

*血舞鞋已在当前设施中。可以先查看左侧简介，也可以再次点选它。*

<a id="install"></a>
<a id="安装"></a>
<a id="quick-start"></a>

## 🚀 安装与第一次选取

### 1. 下载并安装选择器

在已安装 BaseMod 5.0 的 Windows Steam 版游戏中退出到桌面，下载 [AbnormalityPicker-0.1.4.zip](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.4/AbnormalityPicker-0.1.4.zip)。解压后，将 `AbnormalityPicker` 文件夹放进 `LobotomyCorp_Data/BaseMods/`。升级时覆盖原选择器文件夹，确认其中有 `AbnormalityPicker.dll`。

### 2. 在抽取阶段打开图鉴

启动游戏，进入抽取阶段。将鼠标放在任一候选门上，可在下方阅读简介。如果门漏收悬停事件或文字框未显示，选择器会补显该候选的原文。点右上角「异想体库」打开全屏图鉴。

> [!IMPORTANT]
> 等抽取动画结束、候选可点击时，右上角按钮才会出现。

### 3. 用原生异想体验证安装

切到「原生异想体」，搜索「一罪与百善」。将鼠标移到结果卡片上，左侧会显示它的资料。点击卡片提交，游戏接受后图鉴会关闭。

<a id="pick"></a>
<a id="找到自己的-mod-异想体"></a>

### 4. \* 测试第三方异想体

安装并启用「血舞鞋」Mod 后，在下一轮切到「Mod 异想体」，搜索 `11240715`。结果中会出现本体卡片。左右鞋由血舞鞋 Mod 在游戏中生成。

<a id="兼容性与验证"></a>
<a id="compatibility"></a>

## 🔎 兼容性与反馈

已在 Windows Steam 版 `1.0.2.13f1` 和 BaseMod `5.0` 的独立游戏副本验证。其他 Mod 可以改变当天的抽取轮数。若选择后反复返回或关卡中找不到该异想体，请提供游戏天数、条目编号、游戏及 BaseMod 版本，以及当时启用的相关 Mod。 [反馈](https://github.com/huaaorain/AbnormalityPicker/issues)

<a id="从源码构建"></a>
<a id="build"></a>

## 🛠️ 从源码构建

Windows 上需要 .NET SDK 和已安装 BaseMod 的游戏程序集。在仓库根目录打开 PowerShell，把示例路径换成本机游戏的 `Managed` 目录。

```powershell
.\tools\build_picker.ps1 -GameManaged 'D:\SteamLibrary\steamapps\common\LobotomyCorp\LobotomyCorp_Data\Managed'
.\tools\package_picker.ps1
```

安装包输出到 `dist/`。

<a id="versions"></a>
<a id="发布记录"></a>
<a id="all-releases"></a>

## 📦 历史版本

<!-- release-catalog:start -->
最新: [Abnormality Picker v0.1.4](https://github.com/huaaorain/AbnormalityPicker/releases/tag/v0.1.4)

| 版本 | 发布日期 | 发布说明 |
| --- | --- | --- |
| `v0.1.4` | 2026-12-05 | [查看](https://github.com/huaaorain/AbnormalityPicker/releases/tag/v0.1.4) |
| `v0.1.3` | 2026-12-05 | [查看](https://github.com/huaaorain/AbnormalityPicker/releases/tag/v0.1.3) |
| `v0.1.0` | 2026-12-02 | [查看](https://github.com/huaaorain/AbnormalityPicker/releases/tag/v0.1.0) |

<details>
<summary><strong>下载</strong></summary>

### Abnormality Picker v0.1.4

发布说明: [查看](https://github.com/huaaorain/AbnormalityPicker/releases/tag/v0.1.4)

- [AbnormalityPicker-0.1.4.zip](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.4/AbnormalityPicker-0.1.4.zip) — 16.5 KB
- [FILE_MANIFEST.md](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.4/FILE_MANIFEST.md) — 864 B
- [release-manifest.json](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.4/release-manifest.json) — 2.4 KB
- [SHA256SUMS.txt](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.4/SHA256SUMS.txt) — 94 B
- [源码 ZIP](https://github.com/huaaorain/AbnormalityPicker/archive/refs/tags/v0.1.4.zip)
- [源码 TAR.GZ](https://github.com/huaaorain/AbnormalityPicker/archive/refs/tags/v0.1.4.tar.gz)

### Abnormality Picker v0.1.3

发布说明: [查看](https://github.com/huaaorain/AbnormalityPicker/releases/tag/v0.1.3)

- [AbnormalityPicker-0.1.3.zip](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.3/AbnormalityPicker-0.1.3.zip) — 16.3 KB
- [FILE_MANIFEST.md](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.3/FILE_MANIFEST.md) — 864 B
- [release-manifest.json](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.3/release-manifest.json) — 2.4 KB
- [SHA256SUMS.txt](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.3/SHA256SUMS.txt) — 94 B
- [源码 ZIP](https://github.com/huaaorain/AbnormalityPicker/archive/refs/tags/v0.1.3.zip)
- [源码 TAR.GZ](https://github.com/huaaorain/AbnormalityPicker/archive/refs/tags/v0.1.3.tar.gz)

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

选择器采用 PolyForm Noncommercial 1.0.0，允许许可条款规定的非商业使用和修改。游戏与第三方 Mod 素材归各自权利人所有。 [许可证全文](LICENSE)

## Star 趋势

<a href="https://www.star-history.com/huaaorain/AbnormalityPicker#history">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="https://api.star-history.com/chart?repos=huaaorain/AbnormalityPicker&amp;type=Date&amp;theme=dark">
    <source media="(prefers-color-scheme: light)" srcset="https://api.star-history.com/chart?repos=huaaorain/AbnormalityPicker&amp;type=Date">
    <img alt="Abnormality Picker · GitHub stars" src="https://api.star-history.com/chart?repos=huaaorain/AbnormalityPicker&amp;type=Date">
  </picture>
</a>
