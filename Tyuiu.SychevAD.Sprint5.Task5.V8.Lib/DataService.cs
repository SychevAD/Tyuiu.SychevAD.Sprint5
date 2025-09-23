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

            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    line = line.Trim();
                    if (string.IsNullOrEmpty(line)) continue;

                    if (double.TryParse(line, NumberStyles.Any, CultureInfo.InvariantCulture, out double number))
                    {
                        minValue = Math.Min(number, minValue);
                        found = true;
                    }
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