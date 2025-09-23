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

            // Тестовые данные из ошибки
            string testData = "7 2,58 16,62 -3,36 14 3,09 -6 6,13 9,24 12 8 2,39 9,88 9 8,73 11 13 -4 18 20";
            File.WriteAllText(path, testData);

            double result = ds.LoadFromDataFile(path);
            double expected = -6.0; // Минимальное число в тестовых данных

            Assert.AreEqual(expected, result, 0.001);
        }

        [TestMethod]
        public void CheckWithDifferentFormats()
        {
            DataService ds = new DataService();

            string path = @"C:\DataSprint5\test_formats.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(path));

            // Тест с разными форматами чисел
            string testData = "1.5 2,7 -3.2 4,0 5.8";
            File.WriteAllText(path, testData);

            double result = ds.LoadFromDataFile(path);
            double expected = -3.2;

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
        [ExpectedException(typeof(Exception))]
        public void EmptyFileThrowsException()
        {
            DataService ds = new DataService();

            string path = @"C:\DataSprint5\empty.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, "");

            ds.LoadFromDataFile(path);
        }
    }
}