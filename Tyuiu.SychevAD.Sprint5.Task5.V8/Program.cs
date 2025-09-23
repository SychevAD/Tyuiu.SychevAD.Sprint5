using Tyuiu.SychevAD.Sprint5.Task5.V8.Lib;
using System;
using System.IO;

namespace Tyuiu.SychevAD.Sprint5.Task5.V8
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Сычев А.Д. | АСОиУб-24-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Чтение набора данных из текстового файла                          *");
            Console.WriteLine("* Задание #5                                                              *");
            Console.WriteLine("* Вариант #8                                                              *");
            Console.WriteLine("* Выполнил: Сычев Александр Дмитриевич | АСОиУб-24-1                      *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Создать папку в ручную С:\\DataSprint5\\ и скопировать в неё файл)      *");
            Console.WriteLine("* в котором есть набор значений. Найти минимальное вещественное число     *");
            Console.WriteLine("* в файле. Полученный результат вывести на консоль.                       *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            string path = @"C:\DataSprint5\InPutDataFileTask5V8.txt";
            Console.WriteLine("Данные находятся в файле: " + path);

            // Проверка существования файла
            if (!File.Exists(path))
            {
                Console.WriteLine("ОШИБКА: Файл не найден!");
                Console.WriteLine("Создайте папку C:\\DataSprint5\\ и поместите в нее файл InPutDataFileTask5V8.txt");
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
                double res = ds.LoadFromDataFile(path);
                Console.WriteLine("Минимальное число в файле = " + res);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }

            Console.ReadKey();
        }
    }
}