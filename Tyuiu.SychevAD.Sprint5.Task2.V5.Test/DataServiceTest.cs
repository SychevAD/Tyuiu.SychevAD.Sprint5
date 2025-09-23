using Tyuiu.SychevAD.Sprint5.Task2.V5.Lib;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Tyuiu.SychevAD.Sprint5.Task2.V5.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidSaveToFileTextData()
        {
            DataService ds = new DataService();

            int[,] matrix = {
                {9, 6, 6},
                {8, 7, 2},
                {1, 7, 8}
            };

            string path = ds.SaveToFileTextData(matrix);

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            Assert.IsTrue(fileExists);

            string[] lines = File.ReadAllLines(path);
            Assert.AreEqual(3, lines.Length);

            // Проверка содержимого (нечетные должны быть заменены на 0)
            Assert.AreEqual("0;6;6", lines[0]); // 9→0, 6, 6
            Assert.AreEqual("8;0;2", lines[1]); // 8, 7→0, 2
            Assert.AreEqual("0;0;8", lines[2]); // 1→0, 7→0, 8
        }
    }
}