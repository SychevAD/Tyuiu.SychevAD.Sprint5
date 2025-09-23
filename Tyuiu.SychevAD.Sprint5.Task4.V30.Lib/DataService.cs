using tyuiu.cources.programming.interfaces.Sprint5;
using System;
using System.IO;
using System.Globalization;

namespace Tyuiu.SychevAD.Sprint5.Task4.V30.Lib
{
    public class DataService : ISprint5Task4V30
    {
        public double LoadFromDataFile(string path)
        {
            string strValue = File.ReadAllText(path);
            double x = double.Parse(strValue, CultureInfo.InvariantCulture);
            double y = (Math.Pow(x, 3) - Math.Tan(x)) + 2.03 * x;
            return Math.Round(y, 3);
        }
    }
}