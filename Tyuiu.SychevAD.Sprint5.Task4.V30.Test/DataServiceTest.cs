using Tyuiu.SychevAD.Sprint5.Task4.V30.Lib;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Tyuiu.SychevAD.Sprint5.Task4.V30.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();

            // Создаем временный файл с тестовыми данными
            string path = @"C:\Users\cool2\Source\Repos\Tyuiu.SychevAD.Sprint5\Tyuiu.SychevAD.Sprint5.Task4.V30.Lib\bin\Debug\InPutDataFileTask4V0.txt";

            // Если папка не существует - создаем
            Directory.CreateDirectory(Path.GetDirectoryName(path));

            // Записываем тестовое значение в файл
            File.WriteAllText(path, "3.5");

            double result = ds.LoadFromDataFile(path);
            double wait = Math.Round((Math.Pow(3.5, 3) - Math.Tan(3.5)) + 2.03 * 3.5, 3);

            Assert.AreEqual(wait, result);
        }

        [TestMethod]
        public void CheckCalculation()
        {
            DataService ds = new DataService();

            string path = @"C:\Users\cool2\Source\Repos\Tyuiu.SychevAD.Sprint5\Tyuiu.SychevAD.Sprint5.Task4.V30.Lib\bin\Debug\DataSprint5\test.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, "2.0");

            double result = ds.LoadFromDataFile(path);
            double expected = Math.Round((8 - Math.Tan(2.0)) + 2.03 * 2.0, 3);

            Assert.AreEqual(expected, result, 0.001);
        }
    }
}