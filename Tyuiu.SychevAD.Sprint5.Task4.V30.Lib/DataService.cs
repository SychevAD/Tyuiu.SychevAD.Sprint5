using tyuiu.cources.programming.interfaces.Sprint5;
using System;
using System.IO;

namespace Tyuiu.SychevAD.Sprint5.Task4.V30.Lib
{
    public class DataService : ISprint5Task4V30
    {
        public double LoadFromDataFile(string path)
        {
            // Чтение значения из файла
            string strX = File.ReadAllText(path);
            double x = Convert.ToDouble(strX);

            // Вычисление формулы: y = (x^3 - tg(x)) + 2.03x
            double y = (Math.Pow(x, 3) - Math.Tan(x)) + 2.03 * x;

            // Округление до трех знаков после запятой
            return Math.Round(y, 3);
        }
    }
}