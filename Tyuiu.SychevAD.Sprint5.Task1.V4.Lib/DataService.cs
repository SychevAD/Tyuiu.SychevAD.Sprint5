using tyuiu.cources.programming.interfaces.Sprint5;
using System;
using System.IO;

namespace Tyuiu.SychevAD.Sprint5.Task1.V4.Lib
{
    public class DataService : ISprint5Task1V4
    {
        public string SaveToFileTextData(int startValue, int stopValue)
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask1.txt");

            using (StreamWriter writer = new StreamWriter(path))
            {
                for (int x = startValue; x <= stopValue; x++)
                {
                    double result;

                    // Проверка деления на ноль (x + 1 не должно быть равно 0)
                    if (x + 1 == 0)
                    {
                        result = 0;
                    }
                    else
                    {
                        // Вычисление функции: F(x) = cos(x)/(x+1) - cos(x)*1.3 + 3x
                        result = Math.Cos(x) / (x + 1) - Math.Cos(x) * 1.3 + 3 * x;
                        result = Math.Round(result, 2);
                    }

                    writer.WriteLine(result);
                }
            }

            return path;
        }
    }
}