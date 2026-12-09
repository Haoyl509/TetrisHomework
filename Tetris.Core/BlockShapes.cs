namespace Tetris.Core
{
    public static class BlockShapes
    {
        // 使用二维数组定义 7 种形状 (1 表示有方块，0 表示空)
        // 坐标系统：x向右，y向下
        
        // I 型 (长条) - 用数字 1 表示颜色
        public static readonly int[][,] I_Shape = new int[][,]
        {
            new int[,] { { 1, 1, 1, 1 } },
            new int[,] { { 1 }, { 1 }, { 1 }, { 1 } }
        };

        // O 型 (正方形) - 用数字 2 表示颜色
        public static readonly int[][,] O_Shape = new int[][,]
        {
            new int[,] { { 2, 2 }, { 2, 2 } }
        };

        // T 型 - 用数字 3 表示
        public static readonly int[][,] T_Shape = new int[][,]
        {
            new int[,] { { 0, 3, 0 }, { 3, 3, 3 } },
            new int[,] { { 3, 0 }, { 3, 3 }, { 3, 0 } },
            new int[,] { { 3, 3, 3 }, { 0, 3, 0 } },
            new int[,] { { 0, 3 }, { 3, 3 }, { 0, 3 } }
        };

        // S 型 - 用数字 4 表示
        public static readonly int[][,] S_Shape = new int[][,]
        {
            new int[,] { { 0, 4, 4 }, { 4, 4, 0 } },
            new int[,] { { 4, 0 }, { 4, 4 }, { 0, 4 } }
        };

        // Z 型 - 用数字 5 表示
        public static readonly int[][,] Z_Shape = new int[][,]
        {
            new int[,] { { 5, 5, 0 }, { 0, 5, 5 } },
            new int[,] { { 0, 5 }, { 5, 5 }, { 5, 0 } }
        };

        // J 型 - 用数字 6 表示
        public static readonly int[][,] J_Shape = new int[][,]
        {
            new int[,] { { 6, 0, 0 }, { 6, 6, 6 } },
            new int[,] { { 6, 6 }, { 6, 0 }, { 6, 0 } },
            new int[,] { { 6, 6, 6 }, { 0, 0, 6 } },
            new int[,] { { 0, 6 }, { 0, 6 }, { 6, 6 } }
        };

        // L 型 - 用数字 7 表示
        public static readonly int[][,] L_Shape = new int[][,]
        {
            new int[,] { { 0, 0, 7 }, { 7, 7, 7 } },
            new int[,] { { 7, 0 }, { 7, 0 }, { 7, 7 } },
            new int[,] { { 7, 7, 7 }, { 7, 0, 0 } },
            new int[,] { { 7, 7 }, { 0, 7 }, { 0, 7 } }
        };
    }
}