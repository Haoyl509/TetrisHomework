using System.Collections.Generic;
using Spectre.Console;
using Tetris.Core;

namespace Tetris.ConsoleApp
{
    public static class GameUIComponents
    {
        // 画信息面板（⭐ 增加了 bool isAiMode 参数）
        public static Panel CreateInfoPanel(GameState state, int highScore, bool isAiMode)
        {
            string infoText = $"[yellow]分数(Hex):[/] 0x{state.Score:X}\n" +
                              $"[yellow]最高分:[/] [bold green]{highScore}[/]\n" +
                              $"[yellow]等级:[/] {state.Level}\n" +
                              $"[yellow]消行:[/] {state.LinesCleared}\n" +
                              $"[yellow]AI 模式:[/] {(isAiMode ? "[bold green]开启[/]" : "[dim]关闭[/]")}\n" + // ⭐ 新增
                              $"[yellow]状态:[/] {(state.IsPaused ? "[red]暂停[/]" : "[green]运行中[/]")}";

            return new Panel(infoText)
                .Header("[bold]INFO[/]")
                .Border(BoxBorder.Rounded);
        }

        // 画下一个方块预览
        public static Panel CreateNextPanel(Block nextBlock)
        {
            var nextBlockGrid = new Grid();
            for (int i = 0; i < 4; i++)
                nextBlockGrid.AddColumn(new GridColumn().NoWrap().Padding(0, 0, 0, 0));

            if (nextBlock != null)
            {
                for (int r = 0; r < 4; r++)
                {
                    var rowCells = new List<Text>();
                    for (int c = 0; c < 4; c++)
                    {
                        int colorId = 0;
                        if (r < nextBlock.Shape.GetLength(0) && c < nextBlock.Shape.GetLength(1))
                            colorId = nextBlock.Shape[r, c];

                        if (colorId == 0) rowCells.Add(new Text("  "));
                        else rowCells.Add(new Text("██", new Style(ColorHelper.GetColorById(colorId))));
                    }
                    nextBlockGrid.AddRow(rowCells.ToArray());
                }
            }

            return new Panel(nextBlockGrid)
                .Header("[bold]NEXT[/]")
                .Border(BoxBorder.Rounded);
        }

        // 画操作说明
        public static Panel CreateHelpPanel()
        {
            string helpText =
                "[yellow]← / →[/] : 左右移动\n" +
                "[yellow]↑[/]      : 旋转方块\n" +
                "[yellow]↓[/]      : 加速下落\n" +
                "[yellow]空格[/]   : 直接落底\n" +
                "[yellow]P[/]      : 暂停/继续\n" +
                "[yellow]A[/]      : 切换AI模式"; 

            return new Panel(helpText)
                .Header("[bold]操作说明[/]")
                .Border(BoxBorder.Rounded)
                .Padding(1, 0, 1, 0);
        }
    }
}