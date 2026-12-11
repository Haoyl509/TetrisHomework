using Spectre.Console;

namespace Tetris.ConsoleApp
{
    public static class ColorHelper
    {
        public static Color GetColorById(int colorId)
        {
            return colorId switch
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
        }
    }
}