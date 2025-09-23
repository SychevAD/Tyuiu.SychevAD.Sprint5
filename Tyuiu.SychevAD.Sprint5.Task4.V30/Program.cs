using Tyuiu.SychevAD.Sprint5.Task4.V30.Lib;
using System;
using System.IO;

namespace Tyuiu.SychevAD.Sprint5.Task4.V30
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Сычев А. Д. | АСОиУб-24-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Чтение данных из текстового файла                                 *");
            Console.WriteLine("* Задание #4                                                              *");
            Console.WriteLine("* Вариант #30                                                             *");
            Console.WriteLine("* Выполнил: Сычев Александр Дмитриевич | АСОиУб-24-1                      *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан файл с вещественным значением. Прочитать значение и подставить     *");
            Console.WriteLine("* в формулу y = (x^3 - tg(x)) + 2.03x. Результат округлить до 3 знаков.   *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            string path = @"C:\DataSprint5\InPutDataFileTask4V30.txt";
            Console.WriteLine("Файл находится по пути: " + path);

            // Проверка существования файла
            if (!File.Exists(path))
            {
                Console.WriteLine("ОШИБКА: Файл не найден!");
                Console.WriteLine("Создайте папку C:\\DataSprint5\\ и поместите в нее файл InPutDataFileTask4V30.txt");
                Console.ReadKey();
                return;
            }

            // Чтение и вывод значения из файла
            string fileContent = File.ReadAllText(path).Trim();
            Console.WriteLine("Значение X из файла: " + fileContent);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            try
            {
                double result = ds.LoadFromDataFile(path);
                Console.WriteLine("y = " + result);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка при вычислении: " + ex.Message);
            }

            Console.ReadKey();
        }
    }
}