using System;

namespace Tetris.Core
{
    // 游戏状态数据（B 负责读取它来画界面）
    public class GameState
    {
        // 12列 x 16行 的棋盘数据
        public int[,] BoardData { get; set; } = new int[16, 12]; 
        public int[,] CurrentBlock { get; set; } // 当前方块形状
        public int[,] NextBlock { get; set; } // 下一个方块形状
        public int CurrentX { get; set; } // 当前方块在棋盘的 X 坐标
        public int CurrentY { get; set; } // 当前方块在棋盘的 Y 坐标
        public int Score { get; set; } // 当前分数
        public int Level { get; set; } = 1; // 当前等级
        public int LinesCleared { get; set; } // 已消除行数
        public bool IsGameOver { get; set; } = false; // 游戏结束标志
        public bool IsPaused { get; set; } = false; // 暂停标志
    }

    // 核心引擎（A 负责实现里面的具体逻辑）
    public class GameEngine
    {
        public GameState State { get; private set; }

        public GameEngine()
        {
            State = new GameState();
            // TODO: 在这里初始化第一个方块
        }

        // ================= 游戏生命周期 =================
        public void StartNewGame()
        {
            // TODO: 重置数据，清空棋盘
        }

        public void TogglePause()
        {
            State.IsPaused = !State.IsPaused;
        }

        // ================= 玩家操作 =================
        public void MoveLeft()
        {
            // TODO: 检查左边是否有空间，有则 State.CurrentX--;
        }

        public void MoveRight()
        {
            // TODO: 检查右边是否有空间，有则 State.CurrentX++;
        }

        public void Rotate()
        {
            // TODO: 旋转矩阵，并检查旋转后是否碰撞
        }

        public void SoftDrop()
        {
            // TODO: 往下移动一格
        }

        public void HardDrop()
        {
            // TODO: 直接落到底部，并固定方块
        }

        // ================= 核心循环 =================
        public void Tick()
        {
            // TODO: 处理重力下落、触底固定、消行、计分
        }

        // ================= 数据持久化 =================
        public int GetHighScore()
        {
            // TODO: 读取 XML 存档，处理文件损坏异常
            return 0; 
        }
    }
}