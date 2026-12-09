namespace Tetris.Core
{
    public class Block
    {
        public int[,] Shape { get; private set; }
        public int ColorId { get; private set; }
        public int RotationIndex { get; set; }
        public int X { get; set; }
        public int Y { get; set; }

        public Block(int[,] shape, int colorId)
        {
            Shape = shape;
            ColorId = colorId;
            RotationIndex = 0;
        }
    }
}