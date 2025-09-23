using Tyuiu.SychevAD.Sprint5.Task6.V11.Lib;
using System;
using System.IO;

namespace Tyuiu.SychevAD.Sprint5.Task6.V11
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Сычев А. Д. | АСОиУб-24-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Обработка текстовых файлов                                        *");
            Console.WriteLine("* Задание #6                                                              *");
            Console.WriteLine("* Вариант #11                                                             *");
            Console.WriteLine("* Выполнил: Сычев Александр Дмитриевич | АСОиУб-24-1                      *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Подсчитать количество слов длиной 6 символов в заданной строке          *");
            Console.WriteLine("* из файла.                                                               *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            string path = @"C:\DataSprint5\InPutDataFileTask6V11.txt";
            Console.WriteLine("Файл находится по пути: " + path);

            // Проверка существования файла
            if (!File.Exists(path))
            {
                Console.WriteLine("ОШИБКА: Файл не найден!");
                Console.WriteLine("Создайте папку C:\\DataSprint5\\ и поместите в нее файл InPutDataFileTask6V11.txt");
                Console.ReadKey();
                return;
            }

            // Вывод содержимого файла
            Console.WriteLine("Содержимое файла:");
            string content = File.ReadAllText(path);
            Console.WriteLine(content);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            try
            {
                int result = ds.LoadFromDataFile(path);
                Console.WriteLine("Количество слов длиной 6 символов: " + result);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }

            Console.ReadKey();
        }
    }
}