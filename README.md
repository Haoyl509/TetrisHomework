# 俄罗斯方块 (Tetris) - C# 课程设计大作业
本项目基于 C# 与 .NET 10 (LTS) 环境，开发了一款具有高可玩性与高健壮性的终端俄罗斯方块游戏。项目严格遵循“逻辑与渲染分离”的架构思想，在实现全部必做功能的基础上，额外完成了带“墙踢”机制的丝滑旋转、XML 最高分防崩溃持久化，以及基于启发式评估算法的 AI 自动玩家扩展功能。
## 1. 环境要求 (Environment)
*   **操作系统**: Windows 10 / 11, macOS, 或 Linux
*   **运行环境**: [.NET 10 (LTS) SDK](https://dotnet.microsoft.com/download) 或更高版本
*   **终端要求**: 推荐使用 **Windows Terminal** 或 **PowerShell**。为了保证 12×16 的游戏主网格和右侧信息面板能完整显示，请在运行前**将终端窗口拉大**（建议全屏或最大化）。
*   **第三方依赖**: `Spectre.Console` (在构建时会通过 NuGet 自动还原)
## 2. 构建与运行命令 (Build & Run)
在项目根目录（包含 `TetrisGame.sln` 的目录）下，打开命令行终端，执行以下命令：
```bash
# 1. 还原 NuGet 依赖包
dotnet restore
# 2. 编译项目
dotnet build -c Release
# 3. 运行游戏
dotnet run --project Tetris.ConsoleApp
## 3. 操作说明 (Controls)
游戏启动后，使用键盘进行控制：
← / → (左右方向键): 控制方块左右移动
↑ (上方向键): 顺时针旋转方块（包含基础墙踢机制）
↓ (下方向键): 软降（加速下落，每格奖励 1 分）
空格 (Space): 硬降（方块直接瞬间落底，每格奖励 2 分）
P: 暂停 / 继续游戏
A: 切换 AI 模式（开启后 AI 将接管棋盘，演示观战模式）
R: 游戏结束后（GAME OVER 界面），按 R 键重新开始新一局
Ctrl + C: 随时强制退出程序
