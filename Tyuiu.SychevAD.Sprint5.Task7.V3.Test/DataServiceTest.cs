using Tyuiu.SychevAD.Sprint5.Task7.V3.Lib;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using System.Text;

namespace Tyuiu.SychevAD.Sprint5.Task7.V3.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadDataAndSave()
        {
            DataService ds = new DataService();

            string inputPath = @"C:\DataSprint5\InPutDataFileTask7V3.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(inputPath));

            // Тестовый текст с русскими и английскими буквами
            string testText = "Hello мир! This is тест. Русские буквы: абвгд ABCDEF";
            File.WriteAllText(inputPath, testText, Encoding.UTF8);

            string resultPath = ds.LoadDataAndSave(inputPath);

            FileInfo fileInfo = new FileInfo(resultPath);
            Assert.IsTrue(fileInfo.Exists);

            string resultContent = File.ReadAllText(resultPath, Encoding.UTF8);
            string expected = "Hello ! This is .  :  ABCDEF";

            Assert.AreEqual(expected, resultContent);
        }

        [TestMethod]
        public void FileWithOnlyRussianLetters()
        {
            DataService ds = new DataService();

            string inputPath = @"C:\DataSprint5\test_russian.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(inputPath));

            string testText = "Привет мир это тест русского текста";
            File.WriteAllText(inputPath, testText, Encoding.UTF8);

            string resultPath = ds.LoadDataAndSave(inputPath);
            string resultContent = File.ReadAllText(resultPath, Encoding.UTF8);

            Assert.AreEqual("   ", resultContent.Trim()); // Останутся только пробелы
        }

        [TestMethod]
        public void FileWithOnlyEnglishLetters()
        {
            DataService ds = new DataService();

            string inputPath = @"C:\DataSprint5\test_english.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(inputPath));

            string testText = "Hello world this is test of english text";
            File.WriteAllText(inputPath, testText, Encoding.UTF8);

            string resultPath = ds.LoadDataAndSave(inputPath);
            string resultContent = File.ReadAllText(resultPath, Encoding.UTF8);

            Assert.AreEqual(testText, resultContent); // Текст должен остаться неизменным
        }

        [TestMethod]
        public void FileExists()
        {
            string path = @"C:\DataSprint5\InPutDataFileTask7V3.txt";
            FileInfo fileInfo = new FileInfo(path);
            bool exists = fileInfo.Exists;
            Assert.IsTrue(exists);
        }
    }
}