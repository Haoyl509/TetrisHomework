using System;
using System.Collections.Generic;
using Spectre.Console;
using Tetris.Core;

namespace Tetris.ConsoleApp
{
    public class ConsoleRenderer
    {
        // 把之前的 BuildLayout 搬到这里，并设为 public static
        public static Layout BuildLayout(GameState state)
        {
            var grid = new Grid();
            for (int i = 0; i < 12; i++)
                grid.AddColumn(new GridColumn().NoWrap().Padding(0, 0, 0, 0));

            int[,] renderBoard = (int[,])state.BoardData.Clone();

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

            // 加上下一个方块预览的渲染
            var nextBlockGrid = new Grid();
            for (int i = 0; i < 4; i++)
                nextBlockGrid.AddColumn(new GridColumn().NoWrap().Padding(0, 0, 0, 0));

            if (state.NextBlock != null)
            {
                // 简单的 4x4 预览区
                for (int r = 0; r < 4; r++)
                {
                    var rowCells = new List<Text>();
                    for (int c = 0; c < 4; c++)
                    {
                        int shapeR = r;
                        int shapeC = c;
                        int colorId = 0;
                        if (shapeR < state.NextBlock.Shape.GetLength(0) && shapeC < state.NextBlock.Shape.GetLength(1))
                            colorId = state.NextBlock.Shape[shapeR, shapeC];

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

            string infoText = $"[yellow]分数(Hex):[/] {state.Score:X}\n" +
                              $"[yellow]分数(Dec):[/] {state.Score}\n" +
                              $"[yellow]等级:[/] {state.Level}\n" +
                              $"[yellow]消行:[/] {state.LinesCleared}\n" +
                              $"[yellow]状态:[/] {(state.IsPaused ? "[red]暂停[/]" : "[green]运行中[/]")}";

            var infoPanel = new Panel(infoText).Header("[bold]INFO[/]").Border(BoxBorder.Rounded);
            var nextPanel = new Panel(nextBlockGrid).Header("[bold]NEXT[/]").Border(BoxBorder.Rounded);

            var rightColumn = new Layout("Right")
                .SplitRows(
                    new Layout("Info").Update(infoPanel),
                    new Layout("Next").Update(nextPanel)
                );

            var layout = new Layout("Root")
                .SplitColumns(
                    new Layout("Game").Update(grid),
                    rightColumn.Size(20)
                );

            return layout;
        }
    }
}