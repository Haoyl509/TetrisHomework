using System;

namespace Tetris.Core
{
    /// <summary>
    /// 游戏状态类：包含棋盘数据、当前方块、下一个方块、分数等所有需要前端读取的数据
    /// </summary>
    public class GameState
    {
        // 棋盘数据：16行 x 12列。0表示空，1-7表示不同颜色的方块占据
        public int[,] BoardData { get; set; } = new int[16, 12]; 
        
        // 当前正在下落的方块
        public Block CurrentBlock { get; set; } 
        
        // 下一个将要生成的方块（用于预览）
        public Block NextBlock { get; set; } 
        
        public int Score { get; set; } 
        public int Level { get; set; } = 1; 
        public int LinesCleared { get; set; } 
        public bool IsGameOver { get; set; } = false; 
        public bool IsPaused { get; set; } = false; 
    }

    /// <summary>
    /// 核心游戏引擎：负责处理所有逻辑（移动、旋转、消行、计分等）
    /// 不包含任何界面渲染代码，完全与 UI 分离
    /// </summary>
    public class GameEngine
    {
        // 对外暴露的只读状态
        public GameState State { get; private set; }
        // 随机数生成器（用于生成随机方块）
        private Random _random = new Random();
        public GameEngine()
        {
            State = new GameState();
            StartNewGame();
        }
        /// <summary>
        /// 开始新游戏：重置棋盘、分数、并生成初始方块
        /// </summary>
        public void StartNewGame()
        {
            // 清空棋盘（全部置为 0）
            for (int y = 0; y < 16; y++)
                for (int x = 0; x < 12; x++)
                    State.BoardData[y, x] = 0;
            // 重置分数和状态
            State.Score = 0;
            State.Level = 1;
            State.LinesCleared = 0;
            State.IsGameOver = false;
            State.IsPaused = false;
            // 生成第一个方块和下一个方块
            State.CurrentBlock = CreateRandomBlock();
            State.NextBlock = CreateRandomBlock();
        }

        /// <summary>
        /// 根据随机数生成一个随机的方块对象
        /// </summary>
        private Block CreateRandomBlock()
        {
            int shapeType = _random.Next(0, 7);
            int[,] shape;
            int colorId = shapeType + 1; // 颜色 ID 从 1 到 7

            // 使用 Clone() 深拷贝，防止修改形状时污染原始静态模板
            switch (shapeType)
            {
                case 0: shape = (int[,])BlockShapes.I_Shape[0].Clone(); break;
                case 1: shape = (int[,])BlockShapes.O_Shape[0].Clone(); break;
                case 2: shape = (int[,])BlockShapes.T_Shape[0].Clone(); break;
                case 3: shape = (int[,])BlockShapes.S_Shape[0].Clone(); break;
                case 4: shape = (int[,])BlockShapes.Z_Shape[0].Clone(); break;
                case 5: shape = (int[,])BlockShapes.J_Shape[0].Clone(); break;
                default: shape = (int[,])BlockShapes.L_Shape[0].Clone(); break;
            }

            // 方块默认从顶部中间出生（X=4, Y=0）
            return new Block(shape, colorId) { X = 4, Y = 0 };
        }

        // ================= 游戏操作接口（供前端调用，目前留空待实现） =================
        
        public void TogglePause() { State.IsPaused = !State.IsPaused; }
        
        public void MoveLeft() { /* 待实现：向左移动 */ }
        
        public void MoveRight() { /* 待实现：向右移动 */ }
        
        public void Rotate() { /* 待实现：顺时针旋转 */ }
        
        public void SoftDrop() { /* 待实现：软降（玩家按方向键下） */ }
        
        public void HardDrop() { /* 待实现：硬降（玩家按空格直接落底） */ }
        
        public void Tick() { /* 待实现：每帧驱动游戏逻辑（重力下落等） */ }
        
        public int GetHighScore() { return 0; /* 待实现：读取最高分存档 */ }
    }
}