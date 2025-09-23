using Tyuiu.SychevAD.Sprint5.Task6.V11.Lib;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Tyuiu.SychevAD.Sprint5.Task6V11.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();

            string path = @"C:\DataSprint5\InPutDataFileTask6V11.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(path));

            // Тестовый текст с словами разной длины
            string testText = "Hello world programming test string example words";
            File.WriteAllText(path, testText);

            int result = ds.LoadFromDataFile(path);
            // Слова длиной 6 символов: "Hello ", "world ", "string", "words" - 4 слова
            int expected = 4;

            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void CheckWithPunctuation()
        {
            DataService ds = new DataService();

            string path = @"C:\DataSprint5\test_punctuation.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(path));

            string testText = "Hello, world! Programming? Test; string: example-words.";
            File.WriteAllText(path, testText);

            int result = ds.LoadFromDataFile(path);
            // Слова длиной 6 символов: "Hello", "world", "string", "words" - 4 слова
            int expected = 4;

            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void FileExists()
        {
            string path = @"C:\DataSprint5\InPutDataFileTask6V11.txt";
            FileInfo fileInfo = new FileInfo(path);
            bool exists = fileInfo.Exists;
            Assert.IsTrue(exists);
        }
    }
}