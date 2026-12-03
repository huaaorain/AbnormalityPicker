# Abnormality Picker

在《脑叶公司》的抽取界面直接挑选原生或已导入的 Mod 异想体，测试时可以按编号找到指定目标。

当前版本 **v0.1.1** · Windows Steam 版 · BaseMod 5.0

[**下载 Windows 安装包（ZIP）**](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.1/AbnormalityPicker-0.1.1.zip) · [安装方法](#安装) · [历史版本](#发布记录)

![原生异想体图鉴，上方是两个分类按钮和搜索框，下方是可点选的肖像卡片](docs/assets/native.png)

*点顶部按钮切换分类，点肖像卡片提交选择。金色文字与「当前」标记指示正在浏览的分类。*

## 安装

1. 在已装 BaseMod 5.0 的游戏上使用。退出游戏，下载上方的选择器 ZIP。
2. 解压，将 `AbnormalityPicker` 文件夹放入游戏目录的 `LobotomyCorp_Data/BaseMods/`。安装后应能找到 `BaseMods/AbnormalityPicker/AbnormalityPicker.dll`。升级旧版时，把文件覆盖到已有的选择器目录，只保留一份加载副本。
3. 启动游戏，等到抽取动画结束、三个候选可点击时，再打开右上角「异想体库」。第三方异想体需要另行安装和启用。

## 找到自己的 Mod 异想体

点「Mod 异想体」，输入名称或编号，再点结果卡片。以「血舞鞋」为例，搜索 `11240715` 即可选择本体；左右鞋由该 Mod 在游戏中生成。切换分类时会保留搜索词，点「关闭」可返回当轮候选。

![Mod 分类选中时的实机局部，可见加粗的分类标签和两张异想体卡片](docs/assets/mods.png)

*两个分类按钮均使用 26 号粗体。在 1360 × 768 分辨率下，「Mod 异想体 · 当前」可以完整显示在一行。*

## 兼容性与验证

已在 Windows Steam 版 1.0.2.13f1、BaseMod 5.0 的独立游戏副本验证分类、搜索、翻页和选择。测试中，部门生成列表收到一次血舞鞋本体编号 `11240715`。其他 Mod 可以改变每天的抽取轮数。选择器读取本地游戏数据，选中的异想体通过游戏原有流程入队。

## 从源码构建

在 Windows 安装 .NET SDK，以本机已装 BaseMod 的游戏提供程序集。打开 PowerShell，在仓库根目录运行以下命令，并将路径换成游戏的实际 Managed 目录。

```powershell
.\tools\build_picker.ps1 -GameManaged 'D:\SteamLibrary\steamapps\common\LobotomyCorp\LobotomyCorp_Data\Managed'
.\tools\package_picker.ps1
```

安装包输出到 `dist/`。验证构建时，可先在原生页搜索 `100001`，再到 Mod 页搜索已安装的异想体。反馈问题时，请附上游戏和 BaseMod 的版本、已启用的相关 Mod，以及问题发生在哪一步。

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
