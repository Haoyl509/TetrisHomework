using System;

namespace Tetris.Core
{
    /// <summary>
    /// 游戏状态类：包含所有需要前端渲染的数据
    /// </summary>
    public class GameState
    {
        public int[,] BoardData { get; set; } = new int[16, 12]; 
        public Block CurrentBlock { get; set; } = null!;
        public Block NextBlock { get; set; } = null!;
        public int Score { get; set; } 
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

            State.CurrentBlock = CreateRandomBlock();
            State.NextBlock = CreateRandomBlock();
        }

        // ================= 玩家操作指令 =================

        /// <summary>
        /// 向左移动（如果左边有空位）
        /// </summary>
        public void MoveLeft()
        {
            if (State.IsPaused || State.IsGameOver) return;
            
            // 假设向左移一格，检查是否会碰撞
            if (!CheckCollision(State.CurrentBlock.Shape, State.CurrentBlock.X - 1, State.CurrentBlock.Y))
            {
                State.CurrentBlock.X--;
            }
        }

        /// <summary>
        /// 向右移动
        /// </summary>
        public void MoveRight()
        {
            if (State.IsPaused || State.IsGameOver) return;

            if (!CheckCollision(State.CurrentBlock.Shape, State.CurrentBlock.X + 1, State.CurrentBlock.Y))
            {
                State.CurrentBlock.X++;
            }
        }

        /// <summary>
        /// 软降（玩家按下方向键下）：往下移一格，加 1 分
        /// </summary>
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
                // 如果不能往下走了，说明触底了，直接固定方块
                LockBlock();
            }
        }

        /// <summary>
        /// 旋转（顺时针）
        /// </summary>
        public void Rotate()
        {
            if (State.IsPaused || State.IsGameOver) return;

            // 暂时简化处理：只处理是否越界，不考虑高级的“墙踢”逻辑
            int[,] rotatedShape = RotateMatrix(State.CurrentBlock.Shape);
            
            if (!CheckCollision(rotatedShape, State.CurrentBlock.X, State.CurrentBlock.Y))
            {
                State.CurrentBlock.Shape = rotatedShape;
            }
        }

        /// <summary>
        /// 硬降（玩家按空格）：直接落到底部，并固定
        /// </summary>
        public void HardDrop()
        {
            if (State.IsPaused || State.IsGameOver) return;

            // 一直往下掉，直到碰到东西
            while (!CheckCollision(State.CurrentBlock.Shape, State.CurrentBlock.X, State.CurrentBlock.Y + 1))
            {
                State.CurrentBlock.Y++;
                State.Score += 2; // 硬降奖励 2 分/格
            }
            
            // 掉到底了，固定方块
            LockBlock();
        }

        // ================= 核心循环与规则 =================

        /// <summary>
        /// 游戏心跳：前端定时器每隔一段时间调用此方法（重力下落）
        /// </summary>
        public void Tick()
        {
            if (State.IsPaused || State.IsGameOver) return;

            // 尝试往下移动一格
            if (!CheckCollision(State.CurrentBlock.Shape, State.CurrentBlock.X, State.CurrentBlock.Y + 1))
            {
                State.CurrentBlock.Y++;
            }
            else
            {
                // 碰到障碍物了，把方块固定到棋盘上
                LockBlock();
            }
        }

        /// <summary>
        /// 检测碰撞（极其核心的方法）
        /// </summary>
        /// <returns>true 表示发生碰撞，false 表示安全</returns>
        private bool CheckCollision(int[,] shape, int x, int y)
        {
            int rows = shape.GetLength(0);
            int cols = shape.GetLength(1);

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    // 如果这个格子是空的（0），就跳过
                    if (shape[r, c] == 0) continue;

                    // 计算该格子在实际棋盘上的坐标
                    int boardX = x + c;
                    int boardY = y + r;

                    // 1. 检查是否超出左、右、下边界
                    if (boardX < 0 || boardX >= 12 || boardY >= 16)
                    {
                        return true; // 撞墙了
                    }

                    // 2. 检查是否与棋盘上已有的方块重叠
                    // 注意：boardY 可能小于 0（方块刚生成在顶部时），此时不检测重叠
                    if (boardY >= 0 && State.BoardData[boardY, boardX] != 0)
                    {
                        return true; // 撞到别的方块了
                    }
                }
            }
            return false; // 没有碰撞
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
                            // 把方块的形状（颜色ID）写入棋盘
                            State.BoardData[boardY, boardX] = State.CurrentBlock.Shape[r, c];
                        }
                    }
                }
            }

            // 检查有没有满行可以消除
            CheckLines();

            // 将 NextBlock 变成 CurrentBlock，并生成新的 NextBlock
            State.CurrentBlock = State.NextBlock;
            State.NextBlock = CreateRandomBlock();

            // 如果新生成的方块一出生就碰撞了，游戏结束（Game Over）
            if (CheckCollision(State.CurrentBlock.Shape, State.CurrentBlock.X, State.CurrentBlock.Y))
            {
                State.IsGameOver = true;
                // 这里后续可以加上：保存最高分的逻辑
            }
        }

        /// <summary>
        /// 检查并消除满行，计算分数
        /// </summary>
        private void CheckLines()
        {
            int linesClearedThisTurn = 0;

            // 从下往上遍历每一行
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
                    // 把这行以上的所有行，全部往下挪一格
                    for (int moveY = y; moveY > 0; moveY--)
                    {
                        for (int x = 0; x < 12; x++)
                        {
                            State.BoardData[moveY, x] = State.BoardData[moveY - 1, x];
                        }
                    }
                    
                    // 最顶上的一行清空
                    for (int x = 0; x < 12; x++)
                        State.BoardData[0, x] = 0;

                    // 因为上面的行移下来了，所以当前的 y 坐标还需要再检查一次，y++ 抵消外面的 y--
                    y++; 
                }
            }

            if (linesClearedThisTurn > 0)
            {
                State.LinesCleared += linesClearedThisTurn;
                
                // 计分规则：一次消 1 行得 100，2 行得 300，3 行得 500，4 行得 800
                switch (linesClearedThisTurn)
                {
                    case 1: State.Score += 100 * State.Level; break;
                    case 2: State.Score += 300 * State.Level; break;
                    case 3: State.Score += 500 * State.Level; break;
                    case 4: State.Score += 800 * State.Level; break;
                }

                // 每消除 10 行升一级（简化处理）
                State.Level = (State.LinesCleared / 10) + 1;
            }
        }

        /// <summary>
        /// 矩阵顺时针旋转 90 度的数学算法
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
        
        public int GetHighScore() { return 0; /* 留待下一步实现 XML 存档 */ }
    }
}