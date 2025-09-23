using tyuiu.cources.programming.interfaces.Sprint5;
using System;
using System.IO;
using System.Text.RegularExpressions;

namespace Tyuiu.SychevAD.Sprint5.Task6.V11.Lib
{
    public class DataService : ISprint5Task6V11
    {
        public int LoadFromDataFile(string path)
        {
            int count = 0;

            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    // Используем регулярное выражение для более точного разделения на слова
                    string[] words = Regex.Split(line, @"\W+");

                    foreach (var word in words)
                    {
                        if (!string.IsNullOrEmpty(word) && word.Length == 6)
                        {
                            count++;
                        }
                    }
                }
            }
            return count;
        }
    }
}