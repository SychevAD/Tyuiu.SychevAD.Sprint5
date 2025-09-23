using tyuiu.cources.programming.interfaces.Sprint5;
using System;
using System.IO;

namespace Tyuiu.SychevAD.Sprint5.Task2.V5.Lib
{
    public class DataService : ISprint5Task2V5
    {
        public string SaveToFileTextData(int[,] matrix)
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask2.csv");

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            // Создаем копию массива для модификации
            int[,] resultMatrix = (int[,])matrix.Clone();

            // Заменяем нечетные элементы на 0
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (resultMatrix[i, j] % 2 != 0) // если элемент нечетный
                    {
                        resultMatrix[i, j] = 0;
                    }
                }
            }

            // Записываем результат в CSV файл
            using (StreamWriter writer = new StreamWriter(path))
            {
                for (int i = 0; i < rows; i++)
                {
                    string line = "";
                    for (int j = 0; j < cols; j++)
                    {
                        line += resultMatrix[i, j];
                        if (j < cols - 1)
                        {
                            line += ";";
                        }
                    }
                    writer.WriteLine(line);
                }
            }

            return path;
        }
    }
}