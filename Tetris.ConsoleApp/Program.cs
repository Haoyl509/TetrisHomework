using System;
using System.Threading;
using Spectre.Console;
using Tetris.Core;

namespace Tetris.ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.CursorVisible = false;
            AnsiConsole.Clear();

            ScoreManager scoreManager = new ScoreManager();
            int highScore = scoreManager.LoadHighScore();

            GameEngine engine = new GameEngine();

            TetrisAI ai = new TetrisAI();
            bool isAiMode = false;

            while (true) // 最外层循环，用于游戏结束后重开
            {
                engine.StartNewGame();
                int tickCounter = 0;
                bool isNewRecord = false;

                AnsiConsole.Live(ConsoleRenderer.BuildLayout(engine.State, highScore, isAiMode))
                    .AutoClear(false)
                    .Start(ctx =>
                    {
                        while (!engine.State.IsGameOver)
                        {
                            // 1. 处理键盘输入
                            while (Console.KeyAvailable)
                            {
                                var key = Console.ReadKey(true).Key;
                                switch (key)
                                {
                                    case ConsoleKey.LeftArrow: engine.MoveLeft(); break;
                                    case ConsoleKey.RightArrow: engine.MoveRight(); break;
                                    case ConsoleKey.UpArrow: engine.Rotate(); break;
                                    case ConsoleKey.DownArrow: engine.SoftDrop(); break;
                                    case ConsoleKey.Spacebar: engine.HardDrop(); break;
                                    case ConsoleKey.P: engine.TogglePause(); break;
                                    case ConsoleKey.A: isAiMode = !isAiMode; break; // 切换 AI 模式
                                    case ConsoleKey.R: engine.State.IsGameOver = true; break; // 游戏中按 R 直接结束
                                }
                            }

                            // 2. AI 自动控制逻辑
                            if (isAiMode && !engine.State.IsPaused && !engine.State.IsGameOver)
                            {
                                var (targetX, targetRotations) = ai.GetBestMove(engine.State);

                                // 智能旋转：尽量通过移动来配合旋转
                                if (engine.State.CurrentBlock.RotationIndex != targetRotations)
                                {
                                    engine.Rotate();
                                    // 因为 Rotate() 方法里会修改 Shape，所以旋转后要跳过本帧的移动，等下一帧再判断
                                }
                                else
                                {
                                    if (engine.State.CurrentBlock.X < targetX)
                                        engine.MoveRight();
                                    else if (engine.State.CurrentBlock.X > targetX)
                                        engine.MoveLeft();
                                    else
                                        engine.HardDrop(); // 位置和形状都对上了，直接落地
                                }
                            }

                            // 3. 更新逻辑 (带等级加速)
                            if (!engine.State.IsPaused)
                            {
                                tickCounter++;
                                int speedThreshold = Math.Max(3, 20 - engine.State.Level * 2);
                                if (tickCounter >= speedThreshold)
                                {
                                    engine.Tick();
                                    tickCounter = 0;
                                }
                            }

                            // 4. 刷新画面
                            try
                            {
                                ctx.UpdateTarget(ConsoleRenderer.BuildLayout(engine.State, highScore, isAiMode));
                                ctx.Refresh();
                            }
                            catch
                            {
                                // 忽略窗口缩放或终端尺寸不够引发的渲染异常
                            }

                            Thread.Sleep(16); // 约 60 FPS
                        }

                        // ========== 游戏结束结算 ==========
                        if (engine.State.Score > highScore)
                        {
                            highScore = engine.State.Score;
                            scoreManager.SaveHighScore(highScore);
                            isNewRecord = true;
                        }

                        string recordText = isNewRecord ? "\n[bold yellow]恭喜打破最高分记录！[/]\n" : "";

                        string gameOverText = $"[bold red]GAME OVER![/]\n{recordText}\n" +
                                              $"[yellow]最终分数 (Hex):[/] [bold green]0x{engine.State.Score:X}[/]\n" +
                                              $"[yellow]最终分数 (Dec):[/] {engine.State.Score}\n" +
                                              $"[yellow]历史最高分:[/] {highScore}\n" +
                                              $"[yellow]达到等级:[/] {engine.State.Level}\n" +
                                              $"[yellow]总共消除:[/] {engine.State.LinesCleared} 行\n\n" +
                                              $"[bold cyan]按 [[R]] 键重新开始游戏，按 [[Ctrl+C]] 退出[/]";

                        ctx.UpdateTarget(new Layout("GameOver").Update(new Panel(gameOverText).Border(BoxBorder.Double)));
                        ctx.Refresh();
                    });

                // ========== 结算后等待玩家按键 ==========
                bool waitForRestart = true;
                while (waitForRestart)
                {
                    if (Console.KeyAvailable)
                    {
                        var key = Console.ReadKey(true).Key;
                        if (key == ConsoleKey.R)
                        {
                            waitForRestart = false;
                        }
                        else if (key == ConsoleKey.Q)
                        {
                            return;
                        }
                    }
                    Thread.Sleep(50);
                }

                AnsiConsole.Clear(); // 清屏，准备重开
            }
        }
    }
}