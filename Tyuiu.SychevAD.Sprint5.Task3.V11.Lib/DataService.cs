using System;
using System.IO;
using System.Text;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.SychevAD.Sprint5.Task3.V11.Lib
{
    public class DataService : ISprint5Task3V11
    {
        public string SaveToFileTextData(int x)
        {
            string path = $"{Path.GetTempPath()}OutPutFileTask3.txt";
            double y = Math.Round((4 - Math.Pow(x, 3)) / (Math.Pow(x, 2)), 3);

            using (StreamWriter writer = new StreamWriter(path, false, Encoding.UTF8))
            {
                writer.WriteLine(y);
            }

            return path;
        }
    }
}