using Tyuiu.SychevAD.Sprint5.Task4.V30.Lib;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Tyuiu.SychevAD.Sprint5.Task4.V30.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void FileExists()
        {
            string path = @"C:\DataSprint5\InPutDataFileTask4V30.txt";
            FileInfo fileInfo = new FileInfo(path);
            bool exists = fileInfo.Exists;
            Assert.IsTrue(exists);
        }

        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();

            // Создаем тестовый файл если его нет
            string path = @"C:\DataSprint5\InPutDataFileTask4V30.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, "2.5");

            double result = ds.LoadFromDataFile(path);
            double expected = Math.Round((Math.Pow(2.5, 3) - Math.Tan(2.5)) + 2.03 * 2.5, 3);

            Assert.AreEqual(expected, result, 0.001);
        }

        [TestMethod]
        public void CheckCalculationWithDifferentValues()
        {
            DataService ds = new DataService();

            string path = @"C:\DataSprint5\test_calc.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(path));

            // Тест 1: x = 1.0
            File.WriteAllText(path, "1.0");
            double result1 = ds.LoadFromDataFile(path);
            double expected1 = Math.Round((1 - Math.Tan(1.0)) + 2.03 * 1.0, 3);
            Assert.AreEqual(expected1, result1, 0.001);

            // Тест 2: x = 0.5
            File.WriteAllText(path, "0.5");
            double result2 = ds.LoadFromDataFile(path);
            double expected2 = Math.Round((0.125 - Math.Tan(0.5)) + 2.03 * 0.5, 3);
            Assert.AreEqual(expected2, result2, 0.001);
        }

        [TestMethod]
        [ExpectedException(typeof(FileNotFoundException))]
        public void FileNotFoundThrowsException()
        {
            DataService ds = new DataService();
            ds.LoadFromDataFile(@"C:\NonExistentFolder\nonexistent.txt");
        }
    }
}