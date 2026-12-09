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

            // 1. 模拟一个棋盘 (12x16)
            int[,] board = new int[16, 12];

            // 2. 实例化一个测试方块 (I型)
            Block testBlock = new Block(BlockShapes.I_Shape[0], 1)
            {
                X = 3,
                Y = 2
            };

            // 3. 使用 Spectre 的 Live 模式进行防闪烁渲染
            // 这会让游戏一直保持在这个画面循环里，直到你按 Ctrl+C
            AnsiConsole.Live(BuildLayout(board, testBlock))
                .AutoClear(false)
                .Overflow(VerticalOverflow.Ellipsis)
                .Start(ctx =>
                {
                    while (true)
                    {
                        // 模拟方块自动下落
                        testBlock.Y++;

                        // 如果掉到底部了，就重置到顶部
                        if (testBlock.Y >= 14)
                        {
                            testBlock.Y = 0;
                        }

                        // 重新生成布局并更新画面
                        ctx.UpdateTarget(BuildLayout(board, testBlock));
                        ctx.Refresh();

                        // 控制下落速度（1秒下落一格）
                        Thread.Sleep(1000);
                    }
                });
        }

        // 核心渲染方法：把棋盘和方块组合成一个 Spectre 布局
        static Layout BuildLayout(int[,] board, Block currentBlock)
        {
            // 创建一个 12列 x 16行 的网格
            var grid = new Grid();
            for (int i = 0; i < 12; i++)
            {
                grid.AddColumn(new GridColumn().NoWrap().Padding(0, 0, 0, 0));
            }

            // 为了渲染，我们需要把方块的数据“合并”到一块临时棋盘上
            int[,] renderBoard = (int[,])board.Clone();

            // 将当前方块叠加到临时棋盘上
            for (int r = 0; r < currentBlock.Shape.GetLength(0); r++)
            {
                for (int c = 0; c < currentBlock.Shape.GetLength(1); c++)
                {
                    if (currentBlock.Shape[r, c] != 0)
                    {
                        int boardX = currentBlock.X + c;
                        int boardY = currentBlock.Y + r;

                        // 确保不越界
                        if (boardX >= 0 && boardX < 12 && boardY >= 0 && boardY < 16)
                        {
                            renderBoard[boardY, boardX] = currentBlock.Shape[r, c];
                        }
                    }
                }
            }

            // 遍历棋盘，转换成字符块
            for (int y = 0; y < 16; y++)
            {
                var rowCells = new List<Text>();
                for (int x = 0; x < 12; x++)
                {
                    int colorId = renderBoard[y, x];

                    // 根据颜色 ID 映射颜色
                    if (colorId == 0)
                    {
                        rowCells.Add(new Text("  ", new Style(Color.Black))); // 空白格
                    }
                    else
                    {
                        // 有颜色的格子
                        Color color = colorId switch
                        {
                            1 => Color.Cyan,      // I
                            2 => Color.Yellow,    // O
                            3 => Color.Purple,    // T
                            4 => Color.Green,     // S
                            5 => Color.Red,       // Z
                            6 => Color.Blue,      // J
                            7 => Color.Orange1,   // L
                            _ => Color.White
                        };
                        rowCells.Add(new Text("██", new Style(color)));
                    }
                }
                grid.AddRow(rowCells.ToArray());
            }

            // 右侧信息面板
            var infoPanel = new Panel("Score: 0\nLevel: 1\nLines: 0")
                .Header("INFO")
                .Border(BoxBorder.Rounded);

            // 将网格和信息面板组合成一个 Layout
            var layout = new Layout("Root")
                .SplitColumns(
                    new Layout("Game").Update(grid),
                    new Layout("Info").Update(infoPanel).Size(20)
                );

            return layout;
        }
    }
}