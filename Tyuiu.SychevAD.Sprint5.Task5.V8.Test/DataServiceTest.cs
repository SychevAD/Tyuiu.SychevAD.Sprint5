using Tyuiu.SychevAD.Sprint5.Task5.V8.Lib;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Tyuiu.SychevAD.Sprint5.Task5.V8.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();

            string path = @"C:\DataSprint5\InPutDataFileTask5V8.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(path));

            // Создаем тестовый файл с числами
            string[] testData = { "3.5", "1.2", "4.8", "0.7", "2.9" };
            File.WriteAllLines(path, testData);

            double result = ds.LoadFromDataFile(path);
            double expected = 0.7; // Минимальное число

            Assert.AreEqual(expected, result, 0.001);
        }

        [TestMethod]
        public void FileExists()
        {
            string path = @"C:\DataSprint5\InPutDataFileTask5V8.txt";
            FileInfo fileInfo = new FileInfo(path);
            bool exists = fileInfo.Exists;
            Assert.IsTrue(exists);
        }

        [TestMethod]
        public void CheckWithNegativeNumbers()
        {
            DataService ds = new DataService();

            string path = @"C:\DataSprint5\test_negative.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(path));

            string[] testData = { "-3.5", "1.2", "-4.8", "0.7", "2.9" };
            File.WriteAllLines(path, testData);

            double result = ds.LoadFromDataFile(path);
            double expected = -4.8; // Минимальное число (отрицательное)

            Assert.AreEqual(expected, result, 0.001);
        }
    }
}