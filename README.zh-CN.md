# 汴京行会 · Bianjing Guild

作者 **Qingxuan**　·　版本 1.0　·　Windows x64　·　2–4 人同屏或局域网联机

从柳陌田庄到虹桥市集，玩家在六个昼夜里合作供货，达标后到宣德楼前争夺三份官契。营造师出售店铺后仍能分润，行商可以买铺并亲自跑单。每笔交易都可能让几位对手同时获益。

## 正式对局说明书

[阅读 16 页图解说明书（PDF）](docs/rulebook-zh-CN.pdf) · [下载双面折页版（PDF）](docs/booklet-zh-CN.pdf)

第 2 页是可点击的目录，第 4 页列出十种职业专长，第 7 至 10 页说明怎样开店、接单和分账。对局中可直接翻到第 16 页查行动费用和快捷键。

打印时选 A4 横向、双面、短边翻转。折页版已经排好顺序，按原页序打印到 4 张纸上，整叠对折即可。

## 全城交货目标

| 席位数 | 常规局 | 严限局 | 全桌行动次数 |
| --- | ---: | ---: | ---: |
| 2 人 | 12 单 | 16 单 | 24 次 |
| 3 人 | 18 单 | 20 单 | 36 次 |
| 4 人 | 22 单 | 24 单 | 48 次 |

交货数由全桌合计，提前达标仍要完成六个游戏日。联机时请使用同一版本。读取存档会保留开局时的交货目标。

## 打开工程

1. 在 Unity Hub 中添加仓库根目录。原工程版本为 **Unity 2022.3.50f1c1**，构建 Windows 版需对应的 Windows Build Support。
2. 等待资源导入完成，打开 [Assets/Street.unity](Assets/Street.unity) 并点击播放。选择人数和交货目标，再选择「独自入京」「同屏轮流」或「局域网联机」。
3. 局域网联机时，房主选择人数并建房，其他玩家在同一网络内输入房主的局域网 IPv4 地址。游戏使用 TCP 29862。

## 构建 Windows 版

关闭正在编辑同一工程的 Unity 窗口。在仓库根目录打开 PowerShell，将第一行改为实际的编辑器路径。构建入口会重建入口场景，修改过场景时请先提交更改。

```powershell
$unity = 'C:\Program Files\Unity\Hub\Editor\2022.3.50f1c1\Editor\Unity.exe'
$env:BIAN_BUILD = Join-Path $PWD.Path 'Build'
$proc = Start-Process -FilePath $unity -WindowStyle Hidden -ArgumentList '-batchmode -nographics -quit -projectPath "." -executeMethod Build.Make -logFile "Build.log"' -Wait -PassThru
if ($proc.ExitCode -ne 0) { throw '请检查根目录的 Build.log' }
```

运行 `Build/Play/Guild.exe` 即可开始游戏。分发时需要完整的 Play 目录。构建脚本保留早期的原型开关，若上级目录存在名为 `lite` 的文件，会生成原型版本。

生成安装包时，先安装 NSIS 3 并将 `makensis.exe` 加入 PATH，再用 PowerShell 7 运行 `./Tools/Windows/BuildInstaller.ps1`。中文安装程序输出在 `Tools/Windows` 下，默认未签名。

## 代码与资源

| 路径 | 内容 |
| --- | --- |
| [Guild.cs](Assets/Guild.cs) | 职业、交易、昼夜轮转、竞标和计分 |
| [Connection.cs](Assets/Connection.cs) · [Session.cs](Assets/Session.cs) | 局域网通信、会话和本地进度 |
| [Town.cs](Assets/Town.cs) · [Market](Assets/Market) | 街区场景和模型 |
| [Resources](Assets/Resources) | 贴图、头像、音频、字体与着色器 |
| [Build.cs](Assets/Editor/Build.cs) | Unity 构建入口 |
| [Simulation.cs](Tests/Simulation.cs) | 2–4 人常规及严限模式的 600 局规则模拟 |

在仓库根目录使用支持 C# 7 的编译器和 Mono 执行规则测试。

```powershell
csc -nologo -out:Tests/Simulation.exe Tests/Simulation.cs Assets/Guild.cs
mono Tests/Simulation.exe
```

结果写入 `Tests/results.csv`。模拟用于核对规则，不代表真人试玩结果。

执行 `mono Tests/Simulation.exe 101 1000` 可复测六组设置，每组使用开局编号 101 至 1100。两人、三人、四人常规局的模拟达标率依次为 73.0%、71.8%、69.7%，严限局依次为 55.0%、53.9%、53.6%。

字体许可见 [Fonts-OFL.txt](Assets/StreamingAssets/Fonts-OFL.txt)。部分材质取自 [Poly Haven](https://polyhaven.com/)。仓库不包含已编译游戏、录制视频或本机存档。
