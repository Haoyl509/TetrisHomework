using System;
using System.Threading;

namespace Tetris.ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "俄罗斯方块 - 控制台测试";
            Console.CursorVisible = false;
            Console.Clear();

            Console.WriteLine("=====================================");
            Console.WriteLine("  俄罗斯方块项目初始化成功！");
            Console.WriteLine("  当前分支：main (或你的个人分支)");
            Console.WriteLine("  当前时间：" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            Console.WriteLine("=====================================");
            Console.WriteLine("\n按任意键退出测试...");

            // 这是一句占位符，用于测试你的界面渲染逻辑
            Console.WriteLine("【测试渲染】等下这里会变成 Spectre.Console 画出的 12x16 矩阵。");

            Console.ReadKey();
        }
    }
}