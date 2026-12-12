using System;
using Tetris.Core;

namespace Tetris.ConsoleApp
{
    public class TetrisAI
    {
        private const double W_LINES = 0.760666;
        private const double W_HOLES = 0.35663;
        private const double W_HEIGHT = 0.510066;
        private const double W_BUMPINESS = 0.184483;

        public (int targetX, int targetRotations) GetBestMove(GameState state)
        {
            int bestX = state.CurrentBlock.X;
            int bestRotations = 0;
            double bestScore = double.MinValue;

            // 深拷贝方块形状，防止被 AI 模拟破坏
            int[,] shapeCopy = (int[,])state.CurrentBlock.Shape.Clone();
            int currentX = state.CurrentBlock.X;

            // 遍历 4 种旋转
            for (int rot = 0; rot < 4; rot++)
            {
                int cols = shapeCopy.GetLength(1);
                for (int x = 0; x <= 12 - cols; x++)
                {
                    // 找降落底点
                    int dropY = 0;
                    while (!IsCollision(state, shapeCopy, x, dropY + 1))
                    {
                        dropY++;
                    }

                    if (dropY == 0 && IsCollision(state, shapeCopy, x, dropY))
                        continue;

                    // 模拟落底，得到新棋盘
                    int[,] simulatedBoard = (int[,])state.BoardData.Clone();
                    for (int r = 0; r < shapeCopy.GetLength(0); r++)
                    {
                        for (int c = 0; c < cols; c++)
                        {
                            if (shapeCopy[r, c] != 0)
                            {
                                simulatedBoard[dropY + r, x + c] = shapeCopy[r, c];
                            }
                        }
                    }

                    // 评估得分
                    double score = EvaluateBoard(simulatedBoard);
                    if (score > bestScore)
                    {
                        bestScore = score;
                        bestX = x;
                        bestRotations = rot;
                    }
                }

                // 旋转形状，用于下一次迭代（不会影响真实的 state）
                shapeCopy = RotateMatrix(shapeCopy);
            }

            return (bestX, bestRotations);
        }

        private int[,] RotateMatrix(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int[,] rotated = new int[cols, rows];
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    rotated[c, rows - 1 - r] = matrix[r, c];
            return rotated;
        }

        private bool IsCollision(GameState state, int[,] shape, int x, int y)
        {
            int rows = shape.GetLength(0);
            int cols = shape.GetLength(1);
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    if (shape[r, c] != 0)
                    {
                        int boardX = x + c;
                        int boardY = y + r;
                        if (boardX < 0 || boardX >= 12 || boardY >= 16) return true;
                        if (boardY >= 0 && state.BoardData[boardY, boardX] != 0) return true;
                    }
                }
            }
            return false;
        }

        private double EvaluateBoard(int[,] board)
        {
            int linesCleared = 0;
            int holes = 0;
            int aggregateHeight = 0;
            int bumpiness = 0;
            int[] columnHeights = new int[12];

            for (int x = 0; x < 12; x++)
            {
                bool hasBlock = false;
                for (int y = 0; y < 16; y++)
                {
                    if (board[y, x] != 0)
                    {
                        if (!hasBlock)
                        {
                            columnHeights[x] = 16 - y;
                            hasBlock = true;
                        }
                    }
                    else if (hasBlock)
                    {
                        holes++;
                    }
                }
                aggregateHeight += columnHeights[x];
            }

            for (int y = 0; y < 16; y++)
            {
                bool isFull = true;
                for (int x = 0; x < 12; x++)
                {
                    if (board[y, x] == 0) { isFull = false; break; }
                }
                if (isFull) linesCleared++;
            }

            for (int x = 0; x < 11; x++)
            {
                bumpiness += Math.Abs(columnHeights[x] - columnHeights[x + 1]);
            }

            return (W_LINES * linesCleared)
                 - (W_HOLES * holes)
                 - (W_HEIGHT * aggregateHeight)
                 - (W_BUMPINESS * bumpiness);
        }
    }
}