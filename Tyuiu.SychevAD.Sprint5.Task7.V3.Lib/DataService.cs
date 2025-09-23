using tyuiu.cources.programming.interfaces.Sprint5;
using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace Tyuiu.SychevAD.Sprint5.Task7.V3.Lib
{
    public class DataService : ISprint5Task7V3
    {
        public string LoadDataAndSave(string path)
        {
            string outputPath = Path.Combine(Path.GetTempPath(), "OutPutDataFileTask7V3.txt");

            // Читаем содержимое файла
            string content = File.ReadAllText(path, Encoding.UTF8);

            // Удаляем все русские буквы с помощью регулярного выражения
            string result = Regex.Replace(content, "[а-яА-ЯёЁ]", "");

            // Сохраняем результат в новый файл
            File.WriteAllText(outputPath, result, Encoding.UTF8);

            return outputPath;
        }
    }
}