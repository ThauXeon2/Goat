using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class FileManager
    {
        public static List<Goat> ReadFile(string fileName)
        {
            List<Goat> goats = new();
            try
            {
                foreach (string item in File.ReadAllLines(fileName, Encoding.UTF8).Skip(1))
                {
                    goats.Add(new Goat(item.Replace('.', ',').Split(';')));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return goats;
        }
}
