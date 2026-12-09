namespace Tetris.Core
{
    /// <summary>
    /// 静态类：存储俄罗斯方块 7 种经典形状的二维数组模板
    /// 数组中的数字对应不同的颜色（0表示空白，1-7表示不同方块颜色）
    /// </summary>
    public static class BlockShapes
    {
        // I 型 (长条)
        public static readonly int[][,] I_Shape = new int[][,]
        {
            new int[,] { { 1, 1, 1, 1 } },
            new int[,] { { 1 }, { 1 }, { 1 }, { 1 } }
        };

        // O 型 (正方形)
        public static readonly int[][,] O_Shape = new int[][,]
        {
            new int[,] { { 2, 2 }, { 2, 2 } }
        };

        // T 型
        public static readonly int[][,] T_Shape = new int[][,]
        {
            new int[,] { { 0, 3, 0 }, { 3, 3, 3 } },
            new int[,] { { 3, 0 }, { 3, 3 }, { 3, 0 } },
            new int[,] { { 3, 3, 3 }, { 0, 3, 0 } },
            new int[,] { { 0, 3 }, { 3, 3 }, { 0, 3 } }
        };

        // S 型
        public static readonly int[][,] S_Shape = new int[][,]
        {
            new int[,] { { 0, 4, 4 }, { 4, 4, 0 } },
            new int[,] { { 4, 0 }, { 4, 4 }, { 0, 4 } }
        };

        // Z 型
        public static readonly int[][,] Z_Shape = new int[][,]
        {
            new int[,] { { 5, 5, 0 }, { 0, 5, 5 } },
            new int[,] { { 0, 5 }, { 5, 5 }, { 5, 0 } }
        };

        // J 型
        public static readonly int[][,] J_Shape = new int[][,]
        {
            new int[,] { { 6, 0, 0 }, { 6, 6, 6 } },
            new int[,] { { 6, 6 }, { 6, 0 }, { 6, 0 } },
            new int[,] { { 6, 6, 6 }, { 0, 0, 6 } },
            new int[,] { { 0, 6 }, { 0, 6 }, { 6, 6 } }
        };

        // L 型
        public static readonly int[][,] L_Shape = new int[][,]
        {
            new int[,] { { 0, 0, 7 }, { 7, 7, 7 } },
            new int[,] { { 7, 0 }, { 7, 0 }, { 7, 7 } },
            new int[,] { { 7, 7, 7 }, { 7, 0, 0 } },
            new int[,] { { 7, 7 }, { 0, 7 }, { 0, 7 } }
        };
    }
}