using Tyuiu.SychevAD.Sprint5.Task1.V4.Lib;
using System;

namespace Tyuiu.SychevAD.Sprint5.Task1.V4
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Сычев А. Д. | АСОиУб-24-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Табулирование функции                                             *");
            Console.WriteLine("* Задание #1                                                              *");
            Console.WriteLine("* Вариант #4                                                              *");
            Console.WriteLine("* Выполнил: Сычев Александр Дмитриевич | АСОиУб-24-1                      *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дана функция F(x) = cos(x)/(x+1) - cos(x)*1.3 + 3x. Произвести          *");
            Console.WriteLine("* табулирование на диапазоне [-5; 5] с шагом 1. Проверить деление на ноль.*");
            Console.WriteLine("* Результат сохранить в файл OutPutFileTask1.txt                          *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            int startValue = -5;
            int stopValue = 5;
            Console.WriteLine($"Старт шага = {startValue}");
            Console.WriteLine($"Конец шага = {stopValue}");

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            string res = ds.SaveToFileTextData(startValue, stopValue);
            Console.WriteLine($"Файл: {res}");
            Console.WriteLine("Успешно создан!");

            // Вывод таблицы на консоль
            Console.WriteLine("Таблица значений функции:");
            Console.WriteLine("-----------------------");
            Console.WriteLine("|   x   |   F(x)   |");
            Console.WriteLine("-----------------------");

            for (int x = startValue; x <= stopValue; x++)
            {
                double result;
                if (x + 1 == 0)
                {
                    result = 0;
                }
                else
                {
                    result = Math.Cos(x) / (x + 1) - Math.Cos(x) * 1.3 + 3 * x;
                    result = Math.Round(result, 2);
                }
                Console.WriteLine($"| {x,5} | {result,8} |");
            }
            Console.WriteLine("-----------------------");

            Console.ReadKey();
        }
    }
}