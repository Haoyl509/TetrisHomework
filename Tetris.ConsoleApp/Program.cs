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

            GameEngine engine = new GameEngine();
            engine.StartNewGame();

            int tickCounter = 0;

            AnsiConsole.Live(ConsoleRenderer.BuildLayout(engine.State))
                .AutoClear(false)
                .Start(ctx =>
                {
                    while (!engine.State.IsGameOver)
                    {
                        // 处理键盘输入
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
                            }
                        }

                        // 更新逻辑
                        if (!engine.State.IsPaused)
                        {
                            tickCounter++;
                            // 根据等级加速下落
                            int speedThreshold = Math.Max(3, 20 - engine.State.Level * 2);
                            if (tickCounter >= speedThreshold)
                            {
                                engine.Tick();
                                tickCounter = 0;
                            }
                        }

                        // 刷新画面
                        ctx.UpdateTarget(ConsoleRenderer.BuildLayout(engine.State));
                        ctx.Refresh();

                        Thread.Sleep(16); // 60 FPS
                    }

                    // 结算画面
                    string gameOverText = $"[bold red]GAME OVER![/]\n\n" +
                                          $"[yellow]最终分数 (十六进制):[/] [bold green]{engine.State.Score:X}[/]\n" +
                                          $"[yellow]达到等级:[/] {engine.State.Level}\n" +
                                          $"[yellow]总共消除:[/] {engine.State.LinesCleared} 行\n\n" +
                                          $"[dim]按 Ctrl+C 退出游戏[/]";
                    ctx.UpdateTarget(new Layout("GameOver").Update(new Panel(gameOverText).Border(BoxBorder.Double)));
                    ctx.Refresh();
                });
        }
    }
}