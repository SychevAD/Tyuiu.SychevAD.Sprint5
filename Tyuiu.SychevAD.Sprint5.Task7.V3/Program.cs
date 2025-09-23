using Tyuiu.SychevAD.Sprint5.Task7.V3.Lib;
using System;
using System.IO;
using System.Text;

namespace Tyuiu.SychevAD.Sprint5.Task7.V3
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
            Console.WriteLine("* Задание #7                                                              *");
            Console.WriteLine("* Вариант #3                                                              *");
            Console.WriteLine("* Выполнил: Сычев Александр Дмитриевич | АСОиУб-24-1                      *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Удалить все русские буквы из файла. Результат сохранить в файл.         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            string path = @"C:\DataSprint5\InPutDataFileTask7V3.txt";
            Console.WriteLine("Исходный файл: " + path);

            // Проверка существования файла
            if (!File.Exists(path))
            {
                Console.WriteLine("ОШИБКА: Файл не найден!");
                Console.WriteLine("Создайте папку C:\\DataSprint5\\ и поместите в нее файл InPutDataFileTask7V3.txt");
                Console.ReadKey();
                return;
            }

            // Вывод исходного содержимого
            string originalContent = File.ReadAllText(path, Encoding.UTF8);
            Console.WriteLine("Исходное содержимое:");
            Console.WriteLine(originalContent);
            Console.WriteLine();

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            try
            {
                string resultPath = ds.LoadDataAndSave(path);
                Console.WriteLine("Результирующий файл: " + resultPath);

                // Вывод результата
                string resultContent = File.ReadAllText(resultPath, Encoding.UTF8);
                Console.WriteLine("Результат (без русских букв):");
                Console.WriteLine(resultContent);

                Console.WriteLine("Файл успешно создан!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }

            Console.ReadKey();
        }
    }
}