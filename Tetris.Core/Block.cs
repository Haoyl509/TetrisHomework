namespace Tetris.Core
{
    /// <summary>
    /// 方块类：代表游戏中的一个独立方块（包含形状、颜色、坐标等）
    /// </summary>
    public class Block
    {
        /// <summary>
        /// 方块当前的形状矩阵（由 0 和 颜色ID 组成的二维数组）
        /// </summary>
        public int[,] Shape { get; private set; }

        /// <summary>
        /// 方块的颜色 ID（1-7，前端根据此 ID 渲染不同颜色）
        /// </summary>
        public int ColorId { get; private set; }

        /// <summary>
        /// 当前旋转状态（0-3，对应 0度、90度、180度、270度）
        /// </summary>
        public int RotationIndex { get; set; }

        /// <summary>
        /// 方块在棋盘上的左上角 X 坐标
        /// </summary>
        public int X { get; set; }

        /// <summary>
        /// 方块在棋盘上的左上角 Y 坐标
        /// </summary>
        public int Y { get; set; }

        // 构造函数：初始化方块形状和颜色
        public Block(int[,] shape, int colorId)
        {
            Shape = shape;
            ColorId = colorId;
            RotationIndex = 0;
        }
    }
}