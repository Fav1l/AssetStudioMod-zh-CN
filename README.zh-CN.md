# AssetStudioMod 简体中文版

基于 [aelurum/AssetStudioMod](https://github.com/aelurum/AssetStudio/tree/AssetStudioMod) v0.20.0.0 的界面汉化构建。核心的 Unity 资源解析与导出功能来自上游，本仓库负责简体中文界面、控制台常用消息的翻译和 Windows 构建。

## 与上游的关系

- 上游：`aelurum/AssetStudio` 的 `AssetStudioMod` 分支
- 上游的上游：Perfare 的 `AssetStudio`
- 许可证：MIT，保留上游的版权声明，详见 [LICENSE](LICENSE) 与 [NOTICE.md](NOTICE.md)

## 下载与运行

在 Releases 中下载 Windows x64 压缩包，解压后运行 `AssetStudioModGUI.exe`。需要安装 [.NET Desktop Runtime 10](https://dotnet.microsoft.com/download/dotnet/10.0)。

## 功能

- 浏览与导出 Unity 资源：Texture2D、Sprite、Mesh、Material、AudioClip、Font、TextAsset、AnimationClip、Animator 等
- 以 GameObject 为单位导出 FBX，保留骨骼、蒙皮与顶点色
- 简体中文界面：菜单、右键菜单、标签页、列标题、对话框、选项页、提示文本、状态栏、资源信息栏、常用消息框
- 控制台常用日志与控制台级别标记中文化

## 汉化范围

已翻译：菜单、右键菜单、标签页、列标题、对话框、选项页、按钮、提示文本、状态栏（含加载与导出进度）、资源信息栏、常用消息框、窗口标题、关于窗口的说明与免责声明。

保持英文：

- 控制台日志中的异常类名、异常消息与堆栈
- 没有收录的核心日志正文
- 资源名称、资源类型名、格式枚举值、FBX 版本号、压缩算法名等技术内容
- 产品名、作者名与 MIT 许可证原文

## 从源码构建

需要 .NET 10 SDK。上游的 `AssetStudioFBXNative` 与 `Texture2DDecoderNative` 需要原生库；完整构建步骤请参考上游 README。使用官方发布版本中的原生 DLL 也可以完成本地构建。

```
dotnet build AssetStudioGUI/AssetStudioGUI.csproj -f net10.0-windows -c Release
```

本仓库的汉化改动集中在：

- `AssetStudioGUI/Localization.cs`：英文到中文的映射、前缀规则、正则规则与控件遍历
- 各窗体构造函数中的 `Localization.Apply(this)`
- `GUILogger.cs`：控制台消息与控制台级别标记的翻译
- 部分 Designer 文件中的提示文本与关于窗口说明

另外修复了一处筛选类型菜单按显示文本解析枚举的问题，改为按控件名解析，避免翻译后点击筛选报错。

## 免责声明

本仓库不包含任何游戏资源、APK、资源包、解包密钥或提取出的模型与贴图。工具仅用于处理用户合法拥有的资源。本项目与 Unity Technologies、腾讯及上游作者均无隶属、赞助或授权关系。
