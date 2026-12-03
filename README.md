<h1 align="center">Abnormality Picker</h1>

<p align="center"><strong>《脑叶公司》异想体选择器</strong><br>在抽取阶段从图鉴里点选指定异想体，测试自己的 Mod 时无需等它随机出现。</p>

<p align="center">Windows Steam 版 · BaseMod 5.0 · 源码版本 <strong>v0.1.1</strong></p>

<p align="center">
  <a href="https://github.com/huaaorain/AbnormalityPicker/releases/latest"><strong>下载公开版</strong></a> ·
  <a href="#install">安装</a> ·
  <a href="#pick">选择示例</a> ·
  <a href="#versions">历史版本</a> ·
  <a href="https://github.com/huaaorain/AbnormalityPicker/issues">反馈问题</a>
</p>

![原生异想体图鉴，上方是两个分类按钮和搜索框，下方是可点选的肖像卡片](docs/assets/native.png)

*源码版本的实机画面。上方可切换「原生异想体」与「Mod 异想体」，金色文字和「当前」标记指示所在分类。点下方任一肖像卡片即可提交当轮选择。*

<a id="install"></a>

## 安装

1. 确认游戏已装 BaseMod 5.0，然后退出游戏。在[公开版下载页](https://github.com/huaaorain/AbnormalityPicker/releases/latest)展开 **Assets**，下载文件名以 `AbnormalityPicker-` 开头的版本 ZIP。
2. 解压，将包内的 `AbnormalityPicker` 文件夹放进游戏的 `LobotomyCorp_Data/BaseMods/`。升级时覆盖原选择器文件夹。安装正确后能找到 `BaseMods/AbnormalityPicker/AbnormalityPicker.dll`。
3. 启动游戏，进入异想体抽取阶段。等抽取动画结束、三个候选都可点击时，打开右上角「异想体库」。

<a id="pick"></a>

## 找到自己的 Mod 异想体

以「血舞鞋」为例，先在游戏中安装并启用提供它的 Mod。打开图鉴，切到 **Mod 异想体**，输入 `11240715`，再点「血舞鞋」的肖像。这样选择的是本体，左右鞋由该 Mod 在游戏中生成。

![Mod 分类选中时的实机局部，可见加粗的分类标签和两张异想体卡片](docs/assets/mods.png)

*实机局部。右侧分类已选中，下方可见「血舞鞋」和「妖精绅士」。两个分类按钮在 1360 × 768 下均可单行显示。*

也可以先在 **原生异想体** 页搜索 `100001` 检查安装。搜索接受名称、编号、风险等级或来源，切换分类时会保留搜索词。想回到游戏给出的三个候选，点「关闭」即可。

## 兼容性与验证

选择器读取本地游戏的有效抽取池，并让所选异想体通过游戏原有流程入队。在 Windows Steam 版 `1.0.2.13f1`、BaseMod `5.0` 的独立游戏副本中，已验证分类、搜索、翻页和选择，部门生成列表收到一次「血舞鞋」本体编号 `11240715`。

**为什么选完又回到抽取界面？** 其他 Mod 可以改变当天的抽取轮数。若同一条目反复返回，或进关后没有出现，请在 [Issues](https://github.com/huaaorain/AbnormalityPicker/issues) 附上游戏天数、条目编号、游戏和 BaseMod 版本，以及当时启用的相关 Mod。

## 从源码构建

在 Windows 安装 .NET SDK，以本机已装 BaseMod 的游戏提供程序集。打开 PowerShell，在仓库根目录运行以下命令，并将路径换成游戏的实际 Managed 目录。

```powershell
.\tools\build_picker.ps1 -GameManaged 'D:\SteamLibrary\steamapps\common\LobotomyCorp\LobotomyCorp_Data\Managed'
.\tools\package_picker.ps1
```

安装包输出到 `dist/`。可用上方的原生编号和已安装的 Mod 异想体各做一次选取，验证构建结果。

<a id="versions"></a>

## 发布记录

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

## 许可证

选择器代码采用 PolyForm Noncommercial 1.0.0，允许在许可条款规定的非商业用途下使用和修改。游戏与截图中的第三方 Mod 素材归各自权利人所有。[许可证全文](LICENSE)

## Star 趋势

<a href="https://www.star-history.com/huaaorain/AbnormalityPicker#history">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="https://api.star-history.com/chart?repos=huaaorain/AbnormalityPicker&amp;type=Date&amp;theme=dark">
    <source media="(prefers-color-scheme: light)" srcset="https://api.star-history.com/chart?repos=huaaorain/AbnormalityPicker&amp;type=Date">
    <img alt="Abnormality Picker 在 GitHub 上的 Star 趋势" src="https://api.star-history.com/chart?repos=huaaorain/AbnormalityPicker&amp;type=Date">
  </picture>
</a>
