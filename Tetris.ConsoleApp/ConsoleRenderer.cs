using System;
using System.Collections.Generic;
using Spectre.Console;
using Tetris.Core;

namespace Tetris.ConsoleApp
{
    public class ConsoleRenderer
    {
        public static Layout BuildLayout(GameState state)
        {
            // ================= 1. 绘制主网格 =================
            var grid = new Grid();
            for (int i = 0; i < 12; i++)
                grid.AddColumn(new GridColumn().NoWrap().Padding(0, 0, 0, 0));

            int[,] renderBoard = (int[,])state.BoardData.Clone();

            // 把当前方块叠加到临时棋盘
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
                                renderBoard[boardY, boardX] = state.CurrentBlock.Shape[r, c];
                        }
                    }
                }
            }

            // 遍历画格子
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

            // ⭐ 给主网格加边框
            var gamePanel = new Panel(grid)
                .Header("[bold cyan]游戏区域[/]")
                .Border(BoxBorder.Rounded)
                .Padding(0, 0, 0, 0);


            // ================= 2. 绘制 NEXT 预览区 =================
            var nextBlockGrid = new Grid();
            for (int i = 0; i < 4; i++)
                nextBlockGrid.AddColumn(new GridColumn().NoWrap().Padding(0, 0, 0, 0));

            if (state.NextBlock != null)
            {
                for (int r = 0; r < 4; r++)
                {
                    var rowCells = new List<Text>();
                    for (int c = 0; c < 4; c++)
                    {
                        int colorId = 0;
                        if (r < state.NextBlock.Shape.GetLength(0) && c < state.NextBlock.Shape.GetLength(1))
                            colorId = state.NextBlock.Shape[r, c];

                        if (colorId == 0) rowCells.Add(new Text("  "));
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
                    nextBlockGrid.AddRow(rowCells.ToArray());
                }
            }


            // ================= 3. 组装右侧面板 =================
            // 3.1 信息面板
            string infoText = $"[yellow]分数(Hex):[/] {state.Score:X}\n" +
                              $"[yellow]分数(Dec):[/] {state.Score}\n" +
                              $"[yellow]等级:[/] {state.Level}\n" +
                              $"[yellow]消行:[/] {state.LinesCleared}\n" +
                              $"[yellow]状态:[/] {(state.IsPaused ? "[red]暂停[/]" : "[green]运行中[/]")}";
            var infoPanel = new Panel(infoText).Header("[bold]INFO[/]").Border(BoxBorder.Rounded);

            // 3.2 预览面板
            var nextPanel = new Panel(nextBlockGrid).Header("[bold]NEXT[/]").Border(BoxBorder.Rounded);

            // 3.3 操作说明面板
            string helpText =
                "[yellow]← / →[/] : 左右移动\n" +
                "[yellow]↑[/]      : 旋转方块\n" +
                "[yellow]↓[/]      : 加速下落\n" +
                "[yellow]空格[/]   : 直接落底\n" +
                "[yellow]P[/]      : 暂停/继续";
            var helpPanel = new Panel(helpText).Header("[bold]操作说明[/]").Border(BoxBorder.Rounded).Padding(1, 0, 1, 0);


            // ================= 4. 最终布局 =================
            var rightColumn = new Layout("Right")
                .SplitRows(
                    new Layout("Info").Update(infoPanel),
                    new Layout("Next").Update(nextPanel),
                    new Layout("Help").Update(helpPanel)
                );

            var layout = new Layout("Root")
                .SplitColumns(
                    new Layout("Game").Update(gamePanel), // 左边用加了边框的 gamePanel
                    rightColumn.Size(20)                  // 右边固定宽度 20
                );

            return layout; // ⭐ 确保最后有 return
        }
    }
}