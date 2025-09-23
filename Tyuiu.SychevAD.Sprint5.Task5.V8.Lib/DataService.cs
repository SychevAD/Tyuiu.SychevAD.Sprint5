using tyuiu.cources.programming.interfaces.Sprint5;
using System;
using System.IO;
using System.Globalization;

namespace Tyuiu.SychevAD.Sprint5.Task5.V8.Lib
{
    public class DataService : ISprint5Task5V8
    {
        public double LoadFromDataFile(string path)
        {
            double minValue = double.MaxValue;
            bool found = false;

            string content = File.ReadAllText(path);

            // Разделяем содержимое файла по пробелам
            string[] numbers = content.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string numberStr in numbers)
            {
                string trimmedNumber = numberStr.Trim();
                if (string.IsNullOrEmpty(trimmedNumber)) continue;

                // Корректный парсинг чисел
                if (double.TryParse(trimmedNumber, NumberStyles.Any, CultureInfo.InvariantCulture, out double number))
                {
                    minValue = Math.Min(number, minValue);
                    found = true;
                }
            }

            if (!found)
            {
                throw new Exception("Файл не содержит вещественных чисел");
            }

            return Math.Round(minValue, 3);
        }
    }
}