using System;
using Xunit;
using Tetris.Core;

namespace Tetris.Tests
{
    public class EngineTests
    {
        // 辅助方法：判断两个二维数组是否完全一样（用于测试旋转）
        private bool AreArraysEqual(int[,] a, int[,] b)
        {
            if (a.GetLength(0) != b.GetLength(0) || a.GetLength(1) != b.GetLength(1)) return false;
            for (int i = 0; i < a.GetLength(0); i++)
                for (int j = 0; j < a.GetLength(1); j++)
                    if (a[i, j] != b[i, j]) return false;
            return true;
        }

        [Fact]
        public void Test_MoveLeft_ShouldNotExceedBoundary()
        {
            // 测试：碰撞检测 - 左边界
            var engine = new GameEngine();
            // 强行把方块移到最左边 (X=0)
            engine.State.CurrentBlock.X = 0;
            
            // 尝试再向左移动一次
            engine.MoveLeft();

            // 断言：X 坐标应该还是 0，没有变成 -1
            Assert.Equal(0, engine.State.CurrentBlock.X);
        }

        [Fact]
        public void Test_MoveRight_ShouldNotExceedBoundary()
        {
            // 测试：碰撞检测 - 右边界
            var engine = new GameEngine();
            // 强行把方块移到右边靠墙位置
            int blockWidth = engine.State.CurrentBlock.Shape.GetLength(1);
            engine.State.CurrentBlock.X = 12 - blockWidth; 
            
            engine.MoveRight();

            // 断言：X 坐标不变
            Assert.Equal(12 - blockWidth, engine.State.CurrentBlock.X);
        }

        [Fact]
        public void Test_Rotate_ShouldChangeShapeMatrix()
        {
            // 测试：矩阵旋转
            var engine = new GameEngine();
            // 强制生成一个 I 型方块（长条），确保能测出旋转变化
            engine.State.CurrentBlock.Shape = (int[,])BlockShapes.I_Shape[0].Clone();
            
            // 记录旋转前的形状
            int[,] oldShape = (int[,])engine.State.CurrentBlock.Shape.Clone();
            
            // 执行旋转
            engine.Rotate();
            
            // 断言：旋转后的形状应该和之前不一样了
            Assert.False(AreArraysEqual(oldShape, engine.State.CurrentBlock.Shape));
        }

        [Fact]
        public void Test_Tick_ShouldMoveBlockDown()
        {
            // 测试：重力下落
            var engine = new GameEngine();
            int initialY = engine.State.CurrentBlock.Y;
            
            // 调用一次 Tick
            engine.Tick();
            
            // 断言：Y 坐标应该增加了 1
            Assert.Equal(initialY + 1, engine.State.CurrentBlock.Y);
        }

        [Fact]
        public void Test_ClearLine_ShouldIncreaseScore()
        {
            // 测试：消行与计分
            var engine = new GameEngine();
            
            // 我们手动把棋盘的最后一行填满
            int bottomRow = 15;
            for (int x = 0; x < 12; x++)
            {
                engine.State.BoardData[bottomRow, x] = 1; // 1代表方块
            }

            // 强行让当前方块落到底部触发锁定（为了触发消行）
            engine.State.CurrentBlock.Y = 14; 
            // 调用硬降，方块直接落底，触发 LockBlock 和 CheckLines
            engine.HardDrop();

            // 断言：底部满行被消除了，并且分数增加了（基础消 1 行得 100 分）
            // 注意：硬降本身也会加分，所以分数肯定大于 100
            Assert.True(engine.State.Score >= 100);
            
            // 断言：底部那一行现在应该有方块，因为新的方块生成了，但旧的满行已经没了
            // 最准的验证是看已消除行数是不是 1
            Assert.Equal(1, engine.State.LinesCleared);
        }

               [Fact]
        public void Test_GameOver_WhenBlocksReachTop()
        {
            var engine = new GameEngine();

            // 1. 把中间和左边的格子填满（填前 6 列），故意留出右边的空隙（防止触发消行）
            for (int y = 1; y < 16; y++)
            {
                for (int x = 0; x < 6; x++)
                {
                    engine.State.BoardData[y, x] = 1;
                }
            }

            // 2. 强行把当前方块放到最顶上，且必定会和下方障碍物重叠的位置
            engine.State.CurrentBlock.Y = -1; 

            // 3. 调用硬降，逼迫它立刻锁定并生成下一个方块
            engine.HardDrop();

            // 4. 断言：新生成的方块在出生点（中间）无处可放，直接触发 GameOver
            Assert.True(engine.State.IsGameOver);
        }
    }
}