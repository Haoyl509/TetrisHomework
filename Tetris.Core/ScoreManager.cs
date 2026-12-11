using System;
using System.IO;
using System.Xml.Serialization;

namespace Tetris.Core
{
    /// <summary>
    /// 存档数据模型（用于 XML 序列化）
    /// </summary>
    public class SaveData
    {
        public int HighScore { get; set; }
    }

    /// <summary>
    /// 分数管理器：负责读取和保存最高分到本地 XML 文件
    /// </summary>
    public class ScoreManager
    {
        // 存档文件名，默认存在程序运行目录下
        private readonly string _saveFilePath;

        public ScoreManager(string fileName = "highscore.xml")
        {
            // 获取程序的当前运行目录，防止路径报错
            _saveFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
        }

        /// <summary>
        /// 读取最高分（极其健壮，防崩溃）
        /// </summary>
        public int LoadHighScore()
        {
            try
            {
                // 如果文件不存在，直接返回 0
                if (!File.Exists(_saveFilePath))
                    return 0;

                XmlSerializer serializer = new XmlSerializer(typeof(SaveData));
                using (FileStream fs = new FileStream(_saveFilePath, FileMode.Open, FileAccess.Read))
                {
                    SaveData data = (SaveData)serializer.Deserialize(fs);
                    return data?.HighScore ?? 0;
                }
            }
            catch (Exception ex)
            {
                // 如果文件损坏、被占用、权限不足导致读取失败，记录错误并返回 0
                // 遇到这种极端情况，程序绝对不会闪退
                Console.WriteLine($"[警告] 读取存档失败：{ex.Message}，将使用默认分数。");
                return 0;
            }
        }

        /// <summary>
        /// 保存最高分
        /// </summary>
        public void SaveHighScore(int score)
        {
            try
            {
                // 如果新分数还没以前高，就不存了（或者你也可以直接覆盖）
                int currentHigh = LoadHighScore();
                if (score <= currentHigh) return;

                SaveData data = new SaveData { HighScore = score };
                XmlSerializer serializer = new XmlSerializer(typeof(SaveData));

                using (FileStream fs = new FileStream(_saveFilePath, FileMode.Create, FileAccess.Write))
                {
                    serializer.Serialize(fs, data);
                }
            }
            catch (Exception ex)
            {
                // 如果保存失败（比如磁盘满了、没有写入权限），不要让程序崩溃，只提示
                Console.WriteLine($"[警告] 保存存档失败：{ex.Message}");
            }
        }
    }
}