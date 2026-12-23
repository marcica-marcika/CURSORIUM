# CURSORIUM

给 Windows 换一套好看的鼠标指针。64 款都摆在一个窗口里，点一下就换上，不想要了一键换回原来的。

![CURSORIUM 主窗口，深色](docs/images/v2.6/window-dark.png)

## 有什么

**64 款指针，每款都画齐 15 个状态。** 正常、链接、文本、忙、帮助、移动、调整大小等，忙和后台忙是动画。

| 一类 | 款式 |
| --- | --- |
| 简单几何 | 表针、一折、浮影、月食、边光（各有六种颜色） |
| 一个想法画到底 | 宋刻（墨、白）、铁丝、大头针、一比特、拼板、燕（墨、白） |
| 身边的东西 | 剪刀、折扇、笔尖、鱼骨、海魂、年轮、取景、换乘、钥匙、厚切 |
| 代码和 AI | 代码、终端、神经网、对话、芯片、Bug |
| 小物件 | 纸飞机、箭、指南针、圆规、回旋镖、落叶、小旗、墨滴、邮票、孔条、火箭、火柴 |
| 换个做法 | 包豪斯、剪纸、缝线、蓝图、铅笔稿、彩窗、针织、胶带、竹节、波点 |
| 天上来的 | 闪电、雪花、羽毛 |
| 二次元 | 猫耳、魔法棒、心动、史莱姆、饭团、漫画、闪亮、幽灵、樱花、小恶魔、天使、肉球 |

**拖尾和点击效果跟着款式走。** 拖尾长短、停留时间、点击效果和指针大小都能在窗口底部直接调。

**窗口大小随便拉。** 四边和四角都能拖，双击空白处全屏。每行放几款、画多大会跟着变，尽量一屏放下全部款式；窗口很小时改为上下滚动。下次打开还是上次的大小。

| 竖着放 | 横着放 |
| --- | --- |
| ![窄而高的窗口](docs/images/v2.6/size-narrow.png) | ![宽而扁的窗口](docs/images/v2.6/size-flat.png) |

窗口的深浅跟随 Windows 的设置：

![CURSORIUM 主窗口，浅色](docs/images/v2.6/window-light.png)

## 怎么用

1. 鼠标移到一款上，指针在窗口里先变成它给你试；点一下，或者把玻璃拖到那一款上松手，整个 Windows 才换上。
2. 有多种颜色的款式，在左上角点颜色。
3. 鼠标移到下面那排小图标上，可以在玻璃里看清每个状态。
4. 底部可以调拖尾、停留、点击效果、大小和开机启动。
5. 点「还原 Windows 指针」换回最初的那套。

也可以用键盘：方向键换款式，Tab 在各组之间移动。

关掉窗口后程序留在托盘里，拖尾和点击效果继续工作。托盘菜单里可以暂停动画、还原指针或退出；退出以后指针仍然保留，只是没有拖尾和点击效果。

「导入和更多设置（旧界面）」里可以导入自己的 `.cur` / `.ani` 文件和保存配置。旧界面里的在线资源库目前没有上线。

## 安装

到[下载页](https://github.com/marcica-marcika/CURSORIUM/releases)选一个：

- **安装版** `CURSORIUM-Setup-2.6.0-Release.exe`：双击安装，开始菜单里会有 CURSORIUM，可以在 Windows 设置里卸载，卸载时会换回原来的指针。
- **免安装版** `CURSORIUM-2.6.0-win-x64.zip`：解压整个文件夹，运行 `FrostWhiteComet.exe`。

两种都不需要管理员权限，也不用另外安装 .NET。程序没有买代码签名证书，Windows 可能提示「已保护你的电脑」，点「更多信息」再点「仍要运行」即可；不放心可以先用下载页的 `CURSORIUM-SHA256SUMS.txt` 核对文件。

### 自己编译

需要 Windows x64 和 [.NET 10 SDK](https://dotnet.microsoft.com/download)：

```powershell
git clone https://github.com/marcica-marcika/CURSORIUM.git
cd CURSORIUM
dotnet publish src/Frost.App -c Release -r win-x64 --self-contained true -p:CursoriumChannel=Community -o artifacts/app
.\artifacts\app\FrostWhiteComet.exe
```

### 测过的环境

目前只在 Windows 11 x64、单个 2560×1440 屏幕、100% 缩放下实际测过。Windows 10、多屏和不同缩放混用还没有测。

## 会改动什么

- 第一次换指针之前，会先备份你原来的指针设置，还原时用的就是这份备份。
- 只改当前用户的指针设置，不注入其他程序。打开「开机启动」时会加一条当前用户的启动项。
- 设置、备份和日志都放在 `%LOCALAPPDATA%\FrostWhiteComet`，没有账号。

## 自己加一款

新款式只需要图片和两个说明文件，不用改程序：

- `assets/themes/<id>/`：15 个状态的 `.cur` / `.ani` 和 `theme.json`
- `assets/catalog/skins/<id>/`：窗口里显示的图和 `skin.json`

照着现有的一款改最快，比如 `assets/catalog/skins/scissors` 和 `assets/themes/scissors-coral`。现有款式由 [tools/Frost.CursorGen](tools/Frost.CursorGen) 画出来。

## 开发

C#、WPF 和 Win32，主窗口的画面是一个 Direct3D 11 着色器。

| 位置 | 内容 |
| --- | --- |
| `src/Frost.App` | 主程序，主窗口在 `Glass` 里 |
| `src/Frost.Core` | 指针的读写、备份和还原，以及各款的画法 |
| `tools/Frost.CursorGen` | 生成指针文件，编译着色器 |
| `tests/Frost.Verify` | 指针文件和核心功能的检查 |

```powershell
dotnet build Frost.sln -c Release
# 检查主窗口：在各种尺寸下截图，不改动系统指针
src\Frost.App\bin\Release\net10.0-windows\FrostWhiteComet.exe --isolated-test --glass-review artifacts\review
# 改过 Scene.hlsl 以后重新编译着色器
dotnet run -c Release --project tools/Frost.CursorGen -- --shader src/Frost.App/Glass/Scene.hlsl
```

更多细节见[架构说明](docs/CURSORIUM-ARCHITECTURE.md)和[验证记录](VALIDATION.md)，它们主要写于 1.x 版本。程序文件名 `FrostWhiteComet` 沿用自项目最早的名字 FROST / WHITE COMET。

## 许可

代码和原创指针使用 [MIT 许可](LICENSE)。`assets/themes/cute-*` 来自其他作者，各自的来源和许可写在文件夹里的 `NOTICE.md`，见[第三方说明](THIRD-PARTY-NOTICES.md)。
