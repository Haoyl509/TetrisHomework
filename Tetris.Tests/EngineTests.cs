using System;

namespace Tetris.Core
{
    /// <summary>
    /// 游戏状态类：包含所有需要前端渲染的数据
    /// </summary>
    public class GameState
    {
        public int[,] BoardData { get; set; } = new int[16, 12]; 
        public Block CurrentBlock { get; set; } 
        public Block NextBlock { get; set; } 
        public int Score { get; set; } 
        public int HighScore { get; set; } // 最高分属性
        public int Level { get; set; } = 1; 
        public int LinesCleared { get; set; } 
        public bool IsGameOver { get; set; } = false; 
        public bool IsPaused { get; set; } = false; 
    }

    /// <summary>
    /// 核心游戏引擎：所有游戏规则都在这里实现
    /// </summary>
    public class GameEngine
    {
        public GameState State { get; private set; }
        private Random _random = new Random();
        private ScoreManager _scoreManager = new ScoreManager(); // 接入存档管理器

        public GameEngine()
        {
            State = new GameState();
            StartNewGame();
        }

        public void StartNewGame()
        {
            // 清空棋盘
            for (int y = 0; y < 16; y++)
                for (int x = 0; x < 12; x++)
                    State.BoardData[y, x] = 0;

            State.Score = 0;
            State.Level = 1;
            State.LinesCleared = 0;
            State.IsGameOver = false;
            State.IsPaused = false;
            
            // 加载历史最高分
            State.HighScore = _scoreManager.LoadHighScore();

            State.CurrentBlock = CreateRandomBlock();
            State.NextBlock = CreateRandomBlock();
        }

        // ================= 玩家操作指令 =================

        public void MoveLeft()
        {
            if (State.IsPaused || State.IsGameOver) return;
            
            // 检查向左移一格是否会碰撞
            if (!CheckCollision(State.CurrentBlock.Shape, State.CurrentBlock.X - 1, State.CurrentBlock.Y))
            {
                State.CurrentBlock.X--;
            }
        }

        public void MoveRight()
        {
            if (State.IsPaused || State.IsGameOver) return;

            if (!CheckCollision(State.CurrentBlock.Shape, State.CurrentBlock.X + 1, State.CurrentBlock.Y))
            {
                State.CurrentBlock.X++;
            }
        }

        public void SoftDrop()
        {
            if (State.IsPaused || State.IsGameOver) return;

            if (!CheckCollision(State.CurrentBlock.Shape, State.CurrentBlock.X, State.CurrentBlock.Y + 1))
            {
                State.CurrentBlock.Y++;
                State.Score += 1; // 软降奖励 1 分
            }
            else
            {
                LockBlock();
            }
        }

        /// <summary>
        /// 旋转（顺时针），包含基础的墙踢（Wall Kick）逻辑
        /// </summary>
        public void Rotate()
        {
            if (State.IsPaused || State.IsGameOver) return;

            // 计算旋转后的矩阵
            int[,] rotatedShape = RotateMatrix(State.CurrentBlock.Shape);

            // 1. 尝试在原地旋转
            if (!CheckCollision(rotatedShape, State.CurrentBlock.X, State.CurrentBlock.Y))
            {
                State.CurrentBlock.Shape = rotatedShape;
                return;
            }

            // 2. 如果原地旋转失败（撞墙了），尝试向右踢一格
            if (!CheckCollision(rotatedShape, State.CurrentBlock.X + 1, State.CurrentBlock.Y))
            {
                State.CurrentBlock.Shape = rotatedShape;
                State.CurrentBlock.X += 1;
                return;
            }

            // 3. 如果向右不行，尝试向左踢一格
            if (!CheckCollision(rotatedShape, State.CurrentBlock.X - 1, State.CurrentBlock.Y))
            {
                State.CurrentBlock.Shape = rotatedShape;
                State.CurrentBlock.X -= 1;
                return;
            }

            // 4. 如果左右都不行，尝试向下踢一格（针对某些贴地的长条）
            if (!CheckCollision(rotatedShape, State.CurrentBlock.X, State.CurrentBlock.Y - 1))
            {
                State.CurrentBlock.Shape = rotatedShape;
                State.CurrentBlock.Y -= 1;
                return;
            }

            // 如果所有尝试都失败了，放弃旋转（保持原样）
        }

        public void HardDrop()
        {
            if (State.IsPaused || State.IsGameOver) return;

            // 一直往下掉，直到碰到东西
            while (!CheckCollision(State.CurrentBlock.Shape, State.CurrentBlock.X, State.CurrentBlock.Y + 1))
            {
                State.CurrentBlock.Y++;
                State.Score += 2; // 硬降奖励 2 分/格
            }
            
            LockBlock();
        }

        // ================= 核心循环与规则 =================

        /// <summary>
        /// 游戏心跳：前端定时器每隔一段时间调用此方法（重力下落）
        /// </summary>
        public void Tick()
        {
            if (State.IsPaused || State.IsGameOver) return;

            if (!CheckCollision(State.CurrentBlock.Shape, State.CurrentBlock.X, State.CurrentBlock.Y + 1))
            {
                State.CurrentBlock.Y++;
            }
            else
            {
                LockBlock();
            }
        }

        /// <summary>
        /// 检测碰撞（极其核心的方法）
        /// </summary>
        private bool CheckCollision(int[,] shape, int x, int y)
        {
            int rows = shape.GetLength(0);
            int cols = shape.GetLength(1);

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    if (shape[r, c] == 0) continue;

                    int boardX = x + c;
                    int boardY = y + r;

                    // 1. 检查是否超出左、右、下边界
                    if (boardX < 0 || boardX >= 12 || boardY >= 16)
                    {
                        return true;
                    }

                    // 2. 检查是否与棋盘上已有的方块重叠
                    if (boardY >= 0 && State.BoardData[boardY, boardX] != 0)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// 固定方块：把当前方块的数据写入棋盘，然后检查消行并生成新方块
        /// </summary>
        private void LockBlock()
        {
            int rows = State.CurrentBlock.Shape.GetLength(0);
            int cols = State.CurrentBlock.Shape.GetLength(1);

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    if (State.CurrentBlock.Shape[r, c] != 0)
                    {
                        int boardX = State.CurrentBlock.X + c;
                        int boardY = State.CurrentBlock.Y + r;

                        if (boardY >= 0 && boardY < 16 && boardX >= 0 && boardX < 12)
                        {
                            State.BoardData[boardY, boardX] = State.CurrentBlock.Shape[r, c];
                        }
                    }
                }
            }

            CheckLines();

            State.CurrentBlock = State.NextBlock;
            State.NextBlock = CreateRandomBlock();

            // 如果新生成的方块一出生就碰撞了，游戏结束
            if (CheckCollision(State.CurrentBlock.Shape, State.CurrentBlock.X, State.CurrentBlock.Y))
            {
                State.IsGameOver = true;
                // 游戏结束，保存最高分
                _scoreManager.SaveHighScore(State.Score); 
            }
        }

        /// <summary>
        /// 检查并消除满行，计算分数
        /// </summary>
        private void CheckLines()
        {
            int linesClearedThisTurn = 0;

            for (int y = 15; y >= 0; y--)
            {
                bool isFull = true;
                for (int x = 0; x < 12; x++)
                {
                    if (State.BoardData[y, x] == 0)
                    {
                        isFull = false;
                        break;
                    }
                }

                if (isFull)
                {
                    linesClearedThisTurn++;
                    for (int moveY = y; moveY > 0; moveY--)
                    {
                        for (int x = 0; x < 12; x++)
                        {
                            State.BoardData[moveY, x] = State.BoardData[moveY - 1, x];
                        }
                    }
                    
                    for (int x = 0; x < 12; x++)
                        State.BoardData[0, x] = 0;
                        
                    y++; 
                }
            }

            if (linesClearedThisTurn > 0)
            {
                State.LinesCleared += linesClearedThisTurn;
                
                switch (linesClearedThisTurn)
                {
                    case 1: State.Score += 100 * State.Level; break;
                    case 2: State.Score += 300 * State.Level; break;
                    case 3: State.Score += 500 * State.Level; break;
                    case 4: State.Score += 800 * State.Level; break;
                }

                State.Level = (State.LinesCleared / 10) + 1;
            }
        }

        /// <summary>
        /// 矩阵顺时针旋转 90 度
        /// </summary>
        private int[,] RotateMatrix(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int[,] rotated = new int[cols, rows];

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    rotated[c, rows - 1 - r] = matrix[r, c];
                }
            }
            return rotated;
        }

        /// <summary>
        /// 随机生成一个新的方块
        /// </summary>
        private Block CreateRandomBlock()
        {
            int shapeType = _random.Next(0, 7);
            int[,] shape;
            int colorId = shapeType + 1; 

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

            return new Block(shape, colorId) { X = 4, Y = 0 };
        }

        public void TogglePause() { State.IsPaused = !State.IsPaused; }
        
        // 直接返回 State 里的最高分即可
        public int GetHighScore() { return State.HighScore; }

        /// <summary>
        /// 获取当前等级的下落间隔（毫秒）
        /// 等级越高，间隔越短，下落越快
        /// </summary>
        public int GetDropInterval()
        {
            // 基础速度 800 毫秒，每升一级快 100 毫秒，最快不低于 100 毫秒
            int interval = 800 - (State.Level - 1) * 100;
            return Math.Max(100, interval);
        }
    }
}