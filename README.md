# Abnormality Picker

Abnormality Picker 是《脑叶公司》的异想体选择器。测试自己制作的异想体时，点抽取界面右上角的「异想体库」，打开「Mod 异想体」，按名称或编号搜索，再点卡片提交给游戏。

当前版本 **v0.1.0**。适用于 Windows Steam 版《脑叶公司》及 BaseMod 5.0。

[下载选择器 ZIP](https://github.com/huaaorain/AbnormalityPicker/releases/download/v0.1.0/AbnormalityPicker-0.1.0.zip) · [安装](#安装) · [反馈问题](https://github.com/huaaorain/AbnormalityPicker/issues)

## 在图鉴里选择

![Mod 页签显示血舞鞋和妖精绅士的肖像卡片](docs/assets/mods.png)

图中安装了「血舞鞋」和「妖精绅士」。选择器只列出已启用 Mod 加入游戏抽取池的异想体。选「血舞鞋」会将本体交给游戏，左右鞋由该 Mod 自行生成。

![原生页签显示原版异想体卡片和翻页按钮](docs/assets/native.png)

打开图鉴时默认显示「原生异想体」。每页最多 18 张卡，可以按名称、编号、风险等级或来源搜索。切换页签会保留搜索词，并回到该分类的第一页。点「关闭」即可返回当轮候选。

## 安装

1. 在已装 BaseMod 5.0 的游戏上使用。退出游戏，下载上方的选择器 ZIP。
2. 解压，将 `AbnormalityPicker` 文件夹放入游戏目录的 `LobotomyCorp_Data/BaseMods/`。安装后应能找到 `BaseMods/AbnormalityPicker/AbnormalityPicker.dll`。升级旧版时，把文件覆盖到已有的选择器目录，只保留一份加载副本。
3. 启动游戏，等到抽取动画结束、三个候选可点击时，再打开右上角「异想体库」。第三方异想体需要另行安装和启用。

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
