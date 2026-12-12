using System.Collections.Generic;
using Spectre.Console;
using Tetris.Core;

namespace Tetris.ConsoleApp
{
    public class ConsoleRenderer
    {
        // ⭐ 增加了 bool isAiMode 参数
        public static Layout BuildLayout(GameState state, int highScore, bool isAiMode)
        {
            // 1. 主游戏网格
            var grid = new Grid();
            for (int i = 0; i < 12; i++)
                grid.AddColumn(new GridColumn().NoWrap().Padding(0, 0, 0, 0));

            // 临时棋盘，用于叠加当前方块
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

            // 渲染到 Grid
            for (int y = 0; y < 16; y++)
            {
                var rowCells = new List<Text>();
                for (int x = 0; x < 12; x++)
                {
                    int colorId = renderBoard[y, x];
                    if (colorId == 0)
                        rowCells.Add(new Text("  ", new Style(Color.Black)));
                    else
                        rowCells.Add(new Text("██", new Style(ColorHelper.GetColorById(colorId))));
                }
                grid.AddRow(rowCells.ToArray());
            }

            var gamePanel = new Panel(grid)
                .Header("[bold cyan]游戏区域[/]")
                .Border(BoxBorder.Rounded)
                .Padding(0, 0, 0, 0);

            // 2. 右侧面板调用
            // 注意这里把 isAiMode 传给了 CreateInfoPanel
            var rightColumn = new Layout("Right")
                .SplitRows(
                    new Layout("Info").Update(GameUIComponents.CreateInfoPanel(state, highScore, isAiMode)),
                    new Layout("Next").Update(GameUIComponents.CreateNextPanel(state.NextBlock)),
                    new Layout("Help").Update(GameUIComponents.CreateHelpPanel())
                );

            // 3. 组合返回
            return new Layout("Root")
                .SplitColumns(
                    new Layout("Game").Update(gamePanel),
                    rightColumn.Size(22)
                );
        }
    }
}