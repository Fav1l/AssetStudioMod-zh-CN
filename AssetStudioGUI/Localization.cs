using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace AssetStudioGUI
{
    internal static class Localization
    {
        private static readonly Dictionary<string, string> Map = new Dictionary<string, string>
        {
            { "File", "文件" },
            { "Load file...", "加载文件..." },
            { "Load folder...", "加载文件夹..." },
            { "Extract file...", "解压文件..." },
            { "Extract folder...", "解压文件夹..." },
            { "Options", "选项" },
            { "Display all assets", "显示全部资源" },
            { "Parse assets using their typetree", "使用类型树解析资源" },
            { "Decompress bundles to disk", "将资源包解压到磁盘" },
            { "Build scene hierarchy", "构建场景层级" },
            { "More options...", "更多选项..." },
            { "Enable preview", "启用预览" },
            { "Display asset information", "显示资源信息" },
            { "Autoplay audio assets", "自动播放音频资源" },
            { "Use tree view to display dump", "使用树形视图显示转储" },
            { "Game-specific options", "游戏专用选项" },
            { "Custom Unity version", "自定义 Unity 版本" },
            { "Save current options to disk...", "将当前选项保存到磁盘..." },
            { "Export options...", "导出选项..." },
            { "Model", "模型" },
            { "Export all objects (split)", "导出全部对象（拆分）" },
            { "Export selected objects (split)", "导出选中对象（拆分）" },
            { "Export selected objects (split) + selected AnimationClips", "导出选中对象（拆分）+ 选中的动画片段" },
            { "Export selected objects (merge)", "导出选中对象（合并）" },
            { "Export selected objects (merge) + selected AnimationClips", "导出选中对象（合并）+ 选中的动画片段" },
            { "Export", "导出" },
            { "All assets", "全部资源" },
            { "Selected assets", "选中资源" },
            { "Filtered assets", "筛选结果" },
            { "Animator + selected AnimationClips", "动画控制器 + 选中的动画片段" },
            { "Raw", "原始数据" },
            { "Dump", "转储" },
            { "JSON Dump", "JSON 转储" },
            { "Live2D Cubism models", "Live2D Cubism 模型" },
            { "All models", "全部模型" },
            { "Selected models", "选中模型" },
            { "Model + selected Fade Motion List", "模型 + 选中的淡入淡出动作列表" },
            { "Model + selected Fade motions", "模型 + 选中的淡入淡出动作" },
            { "Model + selected AnimationClip motions", "模型 + 选中的动画片段动作" },
            { "Asset list to XML", "资源列表导出为 XML" },
            { "Filter Type", "筛选类型" },
            { "Include", "包含" },
            { "Exclude", "排除" },
            { "Regex (Name)", "正则（名称）" },
            { "Regex (Container)", "正则（容器）" },
            { "All", "全部" },
            { "Debug", "调试" },
            { "Show console logger", "显示控制台日志" },
            { "Show debug messages in console logger", "在控制台日志中显示调试信息" },
            { "Write log to file", "将日志写入文件" },
            { "Display asset debug info", "显示资源调试信息" },
            { "Export class structures...", "导出类结构..." },
            { "About", "关于" },
            { "Color Theme", "配色主题" },
            { "Use system setting", "跟随系统" },
            { "Light", "浅色" },
            { "Dark", "深色" },
            { "Scene Hierarchy", "场景层级" },
            { "Exact search", "精确搜索" },
            { "Asset List", "资源列表" },
            { "Name", "名称" },
            { "Container", "容器" },
            { "Type", "类型" },
            { "PathID", "路径 ID" },
            { "Size", "大小" },
            { "Asset Classes", "资源类别" },
            { "ID", "编号" },
            { "Preview", "预览" },
            { "Stereo", "立体声" },
            { "Mono", "单声道" },
            { "Audio Engine supplied by FMOD by Firelight Technologies.", "音频引擎由 Firelight Technologies 的 FMOD 提供。" },
            { "Stopped", "已停止" },
            { "Stopped ", "已停止 " },
            { "Playing", "播放中" },
            { "Playing ", "播放中 " },
            { "Paused", "已暂停" },
            { "Paused ", "已暂停 " },
            { "Loop", "循环" },
            { "Stop", "停止" },
            { "Pause", "暂停" },
            { "Play", "播放" },
            { "Ready to go", "就绪" },
            { "None", "无" },
            { "Related assets", "关联资源" },
            { "Select all", "全选" },
            { "Clear selection", "清除选择" },
            { "Expand all", "全部展开" },
            { "Collapse all", "全部折叠" },
            { "Copy text", "复制文本" },
            { "Export selected assets", "导出选中资源" },
            { "Dump selected assets", "转储选中资源" },
            { "Export Animator + selected AnimationClips", "导出动画控制器 + 选中的动画片段" },
            { "Export as Live2D model(s)", "导出为 Live2D 模型" },
            { "Export Live2D model + selected Fade Motion List", "导出 Live2D 模型 + 选中的淡入淡出动作列表" },
            { "Export Live2D model + selected Fade motions", "导出 Live2D 模型 + 选中的淡入淡出动作" },
            { "Export Live2D model + selected AnimationClips", "导出 Live2D 模型 + 选中的动画片段" },
            { "Show parent Texture2D asset", "显示上级 Texture2D 资源" },
            { "Go to scene hierarchy", "转到场景层级" },
            { "Show original file", "显示原始文件" },
            { "Copy name", "复制名称" },
            { "Copy value", "复制数值" },

            { "OK", "确定" },
            { "Cancel", "取消" },
            { "Export options", "导出选项" },
            { "General", "常规" },
            { "Images", "图像" },
            { "FBX", "FBX" },
            { "Cubism Live2D", "Cubism Live2D" },
            { "ExportRaw: Extract raw byte array from MonoBehaviour assets", "导出原始数据：从 MonoBehaviour 资源提取原始字节数组" },
            { "Overwrite existing files", "覆盖已有文件" },
            { "Max: ", "最大：" },
            { "Export in parallel with number of tasks", "按任务数并行导出" },
            { "File name format", "文件名格式" },
            { "Export sprites with alpha mask applied (if exists)", "导出精灵时应用透明遮罩（若存在）" },
            { "Open folder after export", "导出后打开文件夹" },
            { "Try to restore/Use original TextAsset extension name", "尝试恢复/使用原始 TextAsset 扩展名" },
            { "Group exported assets by", "资源分组方式" },
            { "Convert FMOD AudioClip to WAV(PCM)", "将 FMOD 音频转换为 WAV(PCM)" },
            { "Convert Texture2D", "转换 Texture2D" },
            { "Search for model-related Live2D assets by file name", "按文件名搜索模型相关的 Live2D 资源" },
            { "Group exported models by", "模型分组方式" },
            { "AnimationClip", "动画片段" },
            { "MonoBehaviour (Fade motion)", "MonoBehaviour（淡入淡出动作）" },
            { "Motion export method", "动作导出方式" },
            { "Smooth motions (calc Linear segments as Bezier segments)", "平滑动作（将线性段按贝塞尔段计算）" },
            { "Reset", "重置" },
            { "UV type bindings", "UV 类型绑定" },
            { "Export all UVs as diffuse maps", "将所有 UV 作为漫反射贴图导出" },
            { "Export blendshape", "导出混合形状" },
            { "Export animations", "导出动画" },
            { "ScaleFactor", "缩放系数" },
            { "FBXFormat", "FBX 格式" },
            { "FBXVersion", "FBX 版本" },
            { "BoneSize", "骨骼大小" },
            { "Export skins", "导出蒙皮" },
            { "FilterPrecision", "过滤精度" },
            { "All nodes cast to bone", "所有节点转为骨骼" },
            { "Export all nodes", "导出全部节点" },
            { "EulerFilter", "欧拉角过滤" },
            { "Filter textures by name", "按名称筛选贴图" },
            { "Keep original sprite sizes", "保留原始精灵尺寸" },
            { "Dump materials", "转储材质" },

            { "asset name", "资源名称" },
            { "asset name@pathID", "资源名称@路径ID" },
            { "pathID", "路径ID" },
            { "asset name@hash (images only)", "资源名称@哈希（仅图像）" },
            { "type name", "类型名称" },
            { "container path", "容器路径" },
            { "container path full (with name)", "容器完整路径（含名称）" },
            { "source file name", "源文件名" },
            { "scene hierarchy", "场景层级" },
            { "do not group", "不分组" },
            { "model name", "模型名称" },
            { "Binary", "二进制" },
            { "Ascii", "ASCII" },
            { "Diffuse", "漫反射" },
            { "NormalMap", "法线贴图" },
            { "Displacement", "置换" },
            { "Specular", "高光" },
            { "Bump", "凹凸" },
            { "Emissive", "自发光" },
            { "Ambient", "环境光" },
            { "Shininess", "光泽度" },
            { "Reflection", "反射" },
            { "Transparency", "透明" },

            { "GUI components", "界面组件" },
            { "Disk cache", "磁盘缓存" },
            { "Decompress asset bundles to disk (cache dir)", "将资源包解压到磁盘（缓存目录）" },
            { "Available space:", "可用空间：" },
            { "Cache directory: <program folder>", "缓存目录：<程序目录>" },
            { "Select", "选择" },
            { "Assets", "资源" },
            { "Asset parsing", "资源解析" },
            { "Pre-process Mesh assets during loading", "加载时预处理网格资源" },
            { "Studio options", "Studio 选项" },

            { "Unity version", "Unity 版本" },
            { "Custom legacy Unity version:", "自定义旧版 Unity 版本：" },
            { "Custom Unity version:", "自定义 Unity 版本：" },
            { "Decompression options", "解压选项" },
            { "Block compression type", "数据块压缩类型" },
            { "BlockInfo compression type", "块信息压缩类型" },
            { "Close", "关闭" },
            { "Save to disk", "保存到磁盘" },
            { "Apply", "应用" },
            { "Asset Bundles", "资源包" },
            { "Meshes", "网格" },
            { "Tuanjie engine", "团结引擎" },
            { "Unity mesh", "Unity 网格" },
            { "Tuanjie mesh", "团结网格" },
            { "Auto", "自动" },
            { "Parsing mode", "解析模式" },

            { "Info", "信息" },
            { "AssetStudio is a tool for exploring, extracting, and exporting assets and asset bundles.", "AssetStudio 是一个用于浏览、解包和导出 Unity 资源与资源包的工具。" },
            { "* Neither the repository, nor the tool, nor the author of the tool, nor the author of the modification is affiliated with, sponsored, or authorized by Unity Technologies or its affiliates.", "* 本仓库、本工具、工具作者以及修改版作者均与 Unity Technologies 及其关联公司无隶属、赞助或授权关系。" },
            { "Authors", "作者" },
            { "Version", "版本" },
            { "Original author:", "原作者：" },
            { "GitHub page", "GitHub 页面" },
            { "Author of mod:", "修改版作者：" },
            { "Product name:", "产品名称：" },
            { "Mod version:", "修改版版本号：" },
            { "Based on:", "基于：" },
            { "Check for Updates", "检查更新" },
            { "License", "许可证" },

            { "Only supported export.", "该资源仅支持导出。" },
            { "Can be exported to FBX file.", "可以导出为 FBX 文件。" },
            { "Can be exported with Animator or Objects", "可以随动画控制器或对象一起导出" },
            { "Unsupported image for preview", "该图像无法预览" },
            { "'Ctrl'+'R'/'G'/'B'/'A' for Channel Toggle", "按 Ctrl+R/G/B/A 切换通道" },
            { "Unsupported shader", "不支持的着色器" },
            { "Can be exported as Live2D Cubism model.", "可以导出为 Live2D Cubism 模型。" },
            { "Unsupported font for preview.", "该字体无法预览。" },
            { "Mesh can't be previewed.", "网格无法预览。" },
            { "Unable to preview this mesh", "无法预览该网格" },
            { "No Objects available for export", "没有可导出的对象" },
            { "No Object selected for export.", "未选择要导出的对象。" },
            { "No exportable assets loaded", "没有可导出的资源" },
            { "No related assets were found among the visible assets.", "在可见资源中没有找到关联资源。" },
            { "Unsupported version of FMOD sound. Try to export and convert with an external tool instead.", "不支持这个版本的 FMOD 音频。请尝试导出后用外部工具转换。" },
            { "Check this option will display all types assets. Not extractable assets can export the RAW file.", "选中后会显示所有类型的资源。不可提取的资源可以导出原始文件。" },
            { "(Will have an effect if an asset bundle contains typetree info)\r\nSlower but can parse modified assets.\r\nOnly for Texture2D, AnimationClip, Material and SkinnedMeshRenderer assets for now.", "(仅当资源包包含类型树信息时生效)\r\n速度较慢，但可以解析被修改过的资源。\r\n目前仅支持 Texture2D、AnimationClip、Material 和 SkinnedMeshRenderer 资源。" },
            { "If not selected, any bundles less than 2GB will be decompressed to RAM", "未选中时，小于 2GB 的资源包会解压到内存" },
            { "You can disable tree structure building if you don't use the Scene Hierarchy tab", "如果你不使用场景层级标签页，可以关闭树结构构建" },
            { "Toggle the loading and preview of readable assets, such as images, sounds, text, etc.\r\nDisable preview if you have performance or compatibility issues.", "控制可读资源（图像、声音、文本等）的加载与预览。\r\n如果遇到性能或兼容问题，可以关闭预览。" },
            { "Toggle the overlay that shows information about each asset, eg. image size, format, audio bitrate, etc.", "控制资源信息浮层的显示，例如图像尺寸、格式、音频码率等。" },
            { "Autoplay AudioClip assets when selected", "选中 AudioClip 资源时自动播放" },
            { "Specify full Unity version, including letters at the end\r\nExample: 2022.3.2f1", "填写完整的 Unity 版本号，包含末尾字母\r\n例如：2022.3.2f1" },
            { "Custom Unity version\r\n- Double click to reset", "自定义 Unity 版本\r\n- 双击可重置" },
            { "Unable to load object", "无法加载对象" },
            { "Unknown data was detected after the end of the bundle.", "在资源包末尾检测到未知数据。" },
            { "AudioData size shouldn't be 0", "音频数据大小不应为 0" },
            { "Error in export", "导出出错" },
            { "Specifying the assembly folder may be needed for proper extraction", "为了正确提取，可能需要指定程序集目录" },
            { "Finished", "完成" },
            { "Some Live2D models cannot be exported using containers\nTry to enable search by file name in the export options", "部分 Live2D 模型无法按容器导出。\n请尝试在导出选项中启用按文件名搜索" },
            { "The asset file name is too long.\n", "资源文件名过长。\n" },
            { "The export path is too long.\n", "导出路径过长。\n" },
            { "Too many elements.", "元素数量过多。" },
            { "Resetting program...", "正在重置程序..." },
        };

        private static readonly (string Prefix, string Replacement)[] Prefixes =
        {
            ("AssetStudioModGUI v", "AssetStudioMod 中文版 v"),
            ("Cache directory: ", "缓存目录："),
            ("Available space: ", "可用空间："),
            ("Max: ", "最大："),
            ("Using OpenGL Version: ", "OpenGL 版本："),
            ("Copy ", "复制"),
            ("Regex error: ", "正则表达式错误："),
            ("Preview not available, try to export instead. ", "无法预览，请尝试导出。"),
            ("Dependency wasn't found: ", "找不到依赖："),
            ("Error while reading assets file ", "读取资源文件出错："),
            ("Error while loading options file ", "加载选项文件出错："),
        };

        private static readonly (Regex Pattern, string Replacement)[] Rules =
        {
            (new Regex(@"^Selected (\d+) object\(s\)\.$"), "已选中 $1 个对象。"),
            (new Regex(@"^(\d+)-Channel$"), "$1 声道"),
            (new Regex(@"^Loading ""(.+)""$"), "正在加载 \"$1\""),
            (new Regex(@"^Read assets\.\.\.$"), "正在读取资源..."),
            (new Regex(@"^Process assets\.\.\.$"), "正在处理资源..."),
            (new Regex(@"^Building asset list\.\.\.$"), "正在构建资源列表..."),
            (new Regex(@"^Building tree structure\.\.\.$"), "正在构建树结构..."),
            (new Regex(@"^Building tree structure step is skipped$"), "已跳过构建树结构"),
            (new Regex(@"^Finished loading (\d+) file\(s\) with (\d+) exportable assets$"), "已加载 $1 个文件，可导出资源 $2 个"),
            (new Regex(@"^Finished loading (\d+) file\(s\) with (\d+) exportable assets and (\d+) assets failed to read$"), "已加载 $1 个文件，可导出资源 $2 个，$3 个资源读取失败"),
            (new Regex(@"^Finished extracting (\d+) files\.$"), "已解压 $1 个文件。"),
            (new Regex(@"^\[(\d+)/(\d+)\] Exported (.*)$"), "[$1/$2] 已导出 $3"),
            (new Regex(@"^Exporting (.+)\.fbx$"), "正在导出 $1.fbx"),
            (new Regex(@"^Finished exporting (.+)\.fbx$"), "已导出 $1.fbx"),
            (new Regex(@"^Finished exporting class structures$"), "已导出类结构"),
            (new Regex(@"^No Unity file can be loaded\.$"), "没有可以加载的 Unity 文件。"),
            (new Regex(@"^Decompressing (.+) \.\.\.$"), "正在解压 $1 ..."),
            (new Regex(@"^Model name: ""(.+)""$"), "模型名称：\"$1\""),
            (new Regex(@"^Reading (.+)$"), "正在读取 $1"),
            (new Regex(@"^Loading options file ""(.+)""$"), "正在加载选项文件 \"$1\""),
            (new Regex(@"^Skipping ""(.+)""$"), "正在跳过 \"$1\""),
            (new Regex(@"^Skipping ""(.+)"" \((.+)\)$"), "正在跳过 \"$1\"（$2）"),
            (new Regex(@"^Assets (.+)$", RegexOptions.Multiline), "文件 $1"),
            (new Regex(@"^Unable to load object$", RegexOptions.Multiline), "无法加载对象"),
            (new Regex(@"^Path[ \t]*$", RegexOptions.Multiline), "路径"),
            (new Regex(@"^Type (.+)$", RegexOptions.Multiline), "类型 $1"),
            (new Regex(@"^PathID (.+)$", RegexOptions.Multiline), "路径 ID $1"),
            (new Regex(@"^Failed to convert texture ""(.+)"" into image$"), "无法把纹理 \"$1\" 转换为图像"),
            (new Regex(@"^Failed to convert sprite ""(.+)"" into image$"), "无法把精灵 \"$1\" 转换为图像"),
            (new Regex(@"^Failed to export ""(.+)"": AudioData was not found$"), "无法导出 \"$1\"：没有找到音频数据"),
            (new Regex(@"^Failed to export ""(.+)"": Failed to convert audio to wav$"), "无法导出 \"$1\"：音频转换为 WAV 失败"),
            (new Regex(@"^Export failed\. File ""(.+)"" already exist$"), "导出失败，文件 \"$1\" 已存在"),
            (new Regex(@"^Error! You are using an old version of FMOD ([0-9A-Fa-f]+)\. This program requires ([0-9A-Fa-f]+)\.$"), "错误！当前 FMOD 版本过旧（$1），本程序需要 $2。"),
            (new Regex(@"^FMOD error! (.+) - (.+)$"), "FMOD 错误！$1 - $2"),
            (new Regex(@"^Filter mode: Point", RegexOptions.Multiline), "过滤模式：点采样"),
            (new Regex(@"^Filter mode: Bilinear", RegexOptions.Multiline), "过滤模式：双线性"),
            (new Regex(@"^Filter mode: Trilinear", RegexOptions.Multiline), "过滤模式：三线性"),
            (new Regex(@"^Filter mode: ", RegexOptions.Multiline), "过滤模式："),
            (new Regex(@"^Wrap mode: Repeat", RegexOptions.Multiline), "环绕模式：重复"),
            (new Regex(@"^Wrap mode: Clamp", RegexOptions.Multiline), "环绕模式：钳制"),
            (new Regex(@"^Wrap mode: ", RegexOptions.Multiline), "环绕模式："),
            (new Regex(@"^Channels: None", RegexOptions.Multiline), "通道：无"),
            (new Regex(@"^Channels: ", RegexOptions.Multiline), "通道："),
            (new Regex(@"^Uses texture swizzling: True", RegexOptions.Multiline), "使用纹理重排：是"),
            (new Regex(@"^Uses texture swizzling: False", RegexOptions.Multiline), "使用纹理重排：否"),
            (new Regex(@"^Uses texture swizzling: ", RegexOptions.Multiline), "使用纹理重排："),
            (new Regex(@"^Split alpha: True", RegexOptions.Multiline), "分离 Alpha：是"),
            (new Regex(@"^Split alpha: False", RegexOptions.Multiline), "分离 Alpha：否"),
            (new Regex(@"^Split alpha: ", RegexOptions.Multiline), "分离 Alpha："),
            (new Regex(@"^Keep original size: True", RegexOptions.Multiline), "保持原始尺寸：是"),
            (new Regex(@"^Keep original size: False", RegexOptions.Multiline), "保持原始尺寸：否"),
            (new Regex(@"^Keep original size: ", RegexOptions.Multiline), "保持原始尺寸："),
            (new Regex(@"^Show border: True", RegexOptions.Multiline), "显示边框：是"),
            (new Regex(@"^Show border: False", RegexOptions.Multiline), "显示边框：否"),
            (new Regex(@"^Show border: ", RegexOptions.Multiline), "显示边框："),
            (new Regex(@"^Alpha Mask: On", RegexOptions.Multiline), "Alpha 遮罩：开"),
            (new Regex(@"^Alpha Mask: Off", RegexOptions.Multiline), "Alpha 遮罩：关"),
            (new Regex(@"^Alpha Mask: ", RegexOptions.Multiline), "Alpha 遮罩："),
            (new Regex(@"^Width: ", RegexOptions.Multiline), "宽度："),
            (new Regex(@"^Height: ", RegexOptions.Multiline), "高度："),
            (new Regex(@"^Graphics format: ", RegexOptions.Multiline), "图形格式："),
            (new Regex(@"^Texture format: ", RegexOptions.Multiline), "纹理格式："),
            (new Regex(@"^Texture count: ", RegexOptions.Multiline), "纹理数量："),
            (new Regex(@"^Format: ", RegexOptions.Multiline), "格式："),
            (new Regex(@"^Anisotropic level: ", RegexOptions.Multiline), "各向异性级别："),
            (new Regex(@"^Mip map bias: ", RegexOptions.Multiline), "Mip 贴图偏移："),
            (new Regex(@"^Compression format: ", RegexOptions.Multiline), "压缩格式："),
            (new Regex(@"^Length: ", RegexOptions.Multiline), "长度："),
            (new Regex(@"^Sample rate: ", RegexOptions.Multiline), "采样率："),
            (new Regex(@"^Channel count: ", RegexOptions.Multiline), "声道数："),
            (new Regex(@"^Bit depth: ", RegexOptions.Multiline), "位深度："),
            (new Regex(@"^Loop Start: ", RegexOptions.Multiline), "循环起点："),
            (new Regex(@"^Loop End: ", RegexOptions.Multiline), "循环终点："),
            (new Regex(@"^Sound type: ", RegexOptions.Multiline), "声音类型："),
            (new Regex(@"^Sound format: ", RegexOptions.Multiline), "声音格式："),
            (new Regex(@"^Frame rate: ", RegexOptions.Multiline), "帧率："),
            (new Regex(@"^Model Name: ", RegexOptions.Multiline), "模型名称："),
            (new Regex(@"^SDK Version: ", RegexOptions.Multiline), "SDK 版本："),
            (new Regex(@"^Canvas Width: ", RegexOptions.Multiline), "画布宽度："),
            (new Regex(@"^Canvas Height: ", RegexOptions.Multiline), "画布高度："),
            (new Regex(@"^Center X: ", RegexOptions.Multiline), "中心 X："),
            (new Regex(@"^Center Y: ", RegexOptions.Multiline), "中心 Y："),
            (new Regex(@"^Pixel Per Unit: ", RegexOptions.Multiline), "每单位像素："),
            (new Regex(@"^Parameter Count: ", RegexOptions.Multiline), "参数数量："),
            (new Regex(@"^Part Count: ", RegexOptions.Multiline), "部件数量："),
            (new Regex(@"^Pre-linked AnimationClips: ", RegexOptions.Multiline), "预关联动画片段："),
        };

        private static readonly HashSet<string> SkipNames = new HashSet<string>
        {
            "topng", "tojpg", "tobmp", "totga", "towebp",
        };

        public static string Translate(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return text;
            }
            if (Map.TryGetValue(text, out var translated))
            {
                return translated;
            }
            foreach (var (pattern, replacement) in Rules)
            {
                if (pattern.IsMatch(text))
                {
                    text = pattern.Replace(text, replacement);
                }
            }
            foreach (var (prefix, replacement) in Prefixes)
            {
                if (text.StartsWith(prefix, StringComparison.Ordinal))
                {
                    return replacement + text.Substring(prefix.Length);
                }
            }
            return text;
        }

        public static void Apply(Form form)
        {
            var title = Translate(form.Text);
            if (title != form.Text)
            {
                form.Text = title;
            }
            TranslateControl(form);
            foreach (var field in form.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
            {
                if (field.GetValue(form) is ContextMenuStrip menu)
                {
                    TranslateToolStrip(menu);
                }
            }
        }

        public static void TranslateOpenForms()
        {
            foreach (Form form in Application.OpenForms)
            {
                Apply(form);
            }
        }

        private static void TranslateControl(Control control)
        {
            if (!SkipNames.Contains(control.Name))
            {
                var text = Translate(control.Text);
                if (text != control.Text)
                {
                    control.Text = text;
                }
            }
            if (control is ListView listView)
            {
                foreach (ColumnHeader column in listView.Columns)
                {
                    var text = Translate(column.Text);
                    if (text != column.Text)
                    {
                        column.Text = text;
                    }
                }
            }
            if (control is ComboBox comboBox)
            {
                TranslateItems(comboBox.Items);
            }
            if (control is ListBox listBox)
            {
                TranslateItems(listBox.Items);
            }
            if (control is ToolStrip toolStrip)
            {
                TranslateToolStrip(toolStrip);
            }
            foreach (Control child in control.Controls)
            {
                TranslateControl(child);
            }
        }

        private static void TranslateItems(IList items)
        {
            for (var i = 0; i < items.Count; i++)
            {
                if (items[i] is string value)
                {
                    var text = Translate(value);
                    if (text != value)
                    {
                        items[i] = text;
                    }
                }
            }
        }

        private static void TranslateToolStrip(ToolStrip toolStrip)
        {
            foreach (ToolStripItem item in toolStrip.Items)
            {
                TranslateItem(item);
            }
        }

        private static void TranslateItem(ToolStripItem item)
        {
            var text = Translate(item.Text);
            if (text != item.Text)
            {
                item.Text = text;
            }
            if (!string.IsNullOrEmpty(item.ToolTipText))
            {
                var toolTip = Translate(item.ToolTipText);
                if (toolTip != item.ToolTipText)
                {
                    item.ToolTipText = toolTip;
                }
            }
            if (item is ToolStripComboBox comboBox)
            {
                TranslateItems(comboBox.Items);
            }
            if (item is ToolStripDropDownItem dropDown)
            {
                foreach (ToolStripItem child in dropDown.DropDownItems)
                {
                    TranslateItem(child);
                }
            }
        }
    }
}
