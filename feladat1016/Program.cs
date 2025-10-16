using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace feladat1016
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Add meg a kódot");
            string kod = Console.ReadLine();
            

            string abc = "aábcdeéfghiíjklmnoóöőpqrstuúüűvwxyz";
            int hely = 0;

            Console.WriteLine("Adj meg egy szót");
            string szo = Console.ReadLine();
            List<string> list = new List<string>();
            for (int i = 0; i < abc.Length; i++)
            {
              hely = abc.IndexOf(szo[i]);
              list.Add(abc[hely + int.Parse(kod[i].ToString())].ToString());
            }
            Console.WriteLine(list);
        }
    }
}
