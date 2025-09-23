using Tyuiu.SychevAD.Sprint5.Task4.V30.Lib;
using System;
using System.IO;

namespace Tyuiu.SychevAD.Sprint5.Task4.V30
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Сычев А. Д. | АСОиУб-24-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Чтение данных из файла                                            *");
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

            string path = @"C:\DataSprint5\InPutDataFileTask4V0.txt";

            // Проверка существования файла
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл не существует: " + path);
                Console.WriteLine("Создайте папку C:\\DataSprint5\\ и поместите в нее файл InPutDataFileTask4V0.txt");
                Console.ReadLine();
                return;
            }

            // Чтение значения из файла
            string fileContent = File.ReadAllText(path);
            Console.WriteLine("Данные из файла: " + fileContent);
            double x = Convert.ToDouble(fileContent);
            Console.WriteLine("X = " + x);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            double result = ds.LoadFromDataFile(path);
            Console.WriteLine("y = " + result);

            Console.ReadLine();
        }
    }
}