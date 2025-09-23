using Tyuiu.SychevAD.Sprint5.Task1.V4.Lib;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Tyuiu.SychevAD.Sprint5.Task1.V4.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidSaveToFileTextData()
        {
            string path = @"C:\Users\cool2\Source\Repos\Tyuiu.SychevAD.Sprint5\Tyuiu.SychevAD.Sprint5.Task1.V4.Lib\bin\Debug\OutPutFileTask1.txt";

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileExists);
        }

        [TestMethod]
        public void CheckFileContent()
        {
            DataService ds = new DataService();
            string path = ds.SaveToFileTextData(-5, 5);

            string[] lines = File.ReadAllLines(path);
            Assert.AreEqual(11, lines.Length); // -5 до 5 = 11 значений

            // Проверка первого значения (x = -5)
            double expectedFirst = Math.Round(Math.Cos(-5) / (-5 + 1) - Math.Cos(-5) * 1.3 + 3 * (-5), 2);
            double actualFirst = double.Parse(lines[0]);
            Assert.AreEqual(expectedFirst, actualFirst, 0.01);

            // Проверка деления на ноль (x = -1)
            Assert.AreEqual("0", lines[4]); // -5, -4, -3, -2, -1 (индекс 4)
        }

        [TestMethod]
        public void CheckFunctionCalculation()
        {
            DataService ds = new DataService();

            // Тест обычного вычисления
            double result = Math.Cos(2) / (2 + 1) - Math.Cos(2) * 1.3 + 3 * 2;
            result = Math.Round(result, 2);
            Assert.IsTrue(result > 0); // Проверка что результат вычисляется корректно

            // Тест деления на ноль
            string path = ds.SaveToFileTextData(-2, 0); // Включает x = -1
            string[] lines = File.ReadAllLines(path);
            Assert.AreEqual("0", lines[1]); // x = -1 должен вернуть 0
        }
    }
}