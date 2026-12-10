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

            // 实例化队友写的核心引擎
            GameEngine engine = new GameEngine();
            engine.StartNewGame();

            int tickCounter = 0;

            // 游戏主循环
            AnsiConsole.Live(BuildLayout(engine.State))
                .AutoClear(false)
                .Overflow(VerticalOverflow.Ellipsis)
                .Start(ctx =>
                {
                    while (!engine.State.IsGameOver)
                    {
                        // 1. 处理键盘输入 (非阻塞)
                        while (Console.KeyAvailable)
                        {
                            var key = Console.ReadKey(true).Key;
                            switch (key)
                            {
                                case ConsoleKey.LeftArrow:
                                    engine.MoveLeft();
                                    break;
                                case ConsoleKey.RightArrow:
                                    engine.MoveRight();
                                    break;
                                case ConsoleKey.UpArrow:
                                    engine.Rotate();
                                    break;
                                case ConsoleKey.DownArrow:
                                    engine.SoftDrop();
                                    break;
                                case ConsoleKey.Spacebar:
                                    engine.HardDrop();
                                    break;
                                case ConsoleKey.P:
                                    engine.TogglePause();
                                    break;
                            }
                        }

                        // 2. 游戏逻辑更新 (如果没暂停)
                        if (!engine.State.IsPaused)
                        {
                            tickCounter++;
                            // 这里根据速度控制下落频率。假设 20 帧下落一次。
                            if (tickCounter >= 20)
                            {
                                engine.Tick();
                                tickCounter = 0;
                            }
                        }

                        // 3. 刷新画面
                        ctx.UpdateTarget(BuildLayout(engine.State));
                        ctx.Refresh();

                        // 控制帧率 (约 60 FPS)
                        Thread.Sleep(16);
                    }

                    // 游戏结束画面
                    // 游戏结束画面
                    string gameOverText = $"[bold red]GAME OVER![/]\n\n" +
                                          $"[yellow]最终分数 (十六进制):[/] [bold green]{engine.State.Score:X}[/]\n" +
                                          $"[yellow]最终分数 (十进制):[/] {engine.State.Score}\n" +
                                          $"[yellow]达到等级:[/] {engine.State.Level}\n" +
                                          $"[yellow]总共消除:[/] {engine.State.LinesCleared} 行\n\n" +
                                          $"[dim]按 Ctrl+C 退出游戏[/]";

                    // 使用 Panel 把文字包起来，看起来更像个结算界面
                    var gameOverPanel = new Panel(gameOverText)
                        .Header("[bold red]游戏结束[/]")
                        .Border(BoxBorder.Double)
                        .Padding(2, 1);

                    ctx.UpdateTarget(new Layout("GameOver").Update(gameOverPanel));
                    ctx.Refresh();
                });
        }

        // 核心渲染方法：从 GameState 提取数据渲染
        static Layout BuildLayout(GameState state)
        {
            var grid = new Grid();
            for (int i = 0; i < 12; i++)
            {
                grid.AddColumn(new GridColumn().NoWrap().Padding(0, 0, 0, 0));
            }

            // 克隆棋盘
            int[,] renderBoard = (int[,])state.BoardData.Clone();

            // 叠加当前方块
            if (state.CurrentBlock != null)
            {
                for (int r = 0; r < state.CurrentBlock.Shape.GetLength(0); r++)
                {
                    for (int c = 0; c < state.CurrentBlock.Shape.GetLength(1); c++)
                    {
                        if (state.CurrentBlock.Shape[r, c] != 0)
                        {
                            int boardX = state.CurrentBlock.X + c;
                            int boardY = state.CurrentBlock.Y + r;

                            if (boardX >= 0 && boardX < 12 && boardY >= 0 && boardY < 16)
                            {
                                renderBoard[boardY, boardX] = state.CurrentBlock.Shape[r, c];
                            }
                        }
                    }
                }
            }

            // 绘制网格
            for (int y = 0; y < 16; y++)
            {
                var rowCells = new List<Text>();
                for (int x = 0; x < 12; x++)
                {
                    int colorId = renderBoard[y, x];

                    if (colorId == 0)
                        rowCells.Add(new Text("  ", new Style(Color.Black)));
                    else
                    {
                        Color color = colorId switch
                        {
                            1 => Color.Cyan,
                            2 => Color.Yellow,
                            3 => Color.Purple,
                            4 => Color.Green,
                            5 => Color.Red,
                            6 => Color.Blue,
                            7 => Color.Orange1,
                            _ => Color.White
                        };
                        rowCells.Add(new Text("██", new Style(color)));
                    }
                }
                grid.AddRow(rowCells.ToArray());
            }

            // 右侧信息面板 (分数用十六进制)
            string infoText = $"[yellow]分数:[/] {state.Score:X}\n" +
                              $"[yellow]等级:[/] {state.Level}\n" +
                              $"[yellow]消行:[/] {state.LinesCleared}\n" +
                              $"[yellow]状态:[/] {(state.IsPaused ? "[red]暂停[/]" : "[green]运行中[/]")}";

            var infoPanel = new Panel(infoText)
                .Header("[bold]INFO[/]")
                .Border(BoxBorder.Rounded);

            // 组合布局
            var layout = new Layout("Root")
                .SplitColumns(
                    new Layout("Game").Update(grid),
                    new Layout("Info").Update(infoPanel).Size(20)
                );

            return layout;
        }
    }
}