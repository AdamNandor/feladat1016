using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        Console.WriteLine("Add meg a kódszámot (4 számjegy):");
        string kod = Console.ReadLine();

        if (kod.Length != 4)
        {
            Console.WriteLine("A kódszámnak pontosan 4 számjegyből kell állnia!");
            return;
        }

        Console.WriteLine("Add meg a titkosítandó szöveget:");
        string szoveg = Console.ReadLine();

        string titkos = Titkosit(szoveg, kod);

        Console.WriteLine("Titkosított szöveg: " + titkos);
    }

    static string Titkosit(string szoveg, string kod)
    {
        string abc = "aábcdeéfghiíjklmnoóöőpqrstuúüűvwxyz";
        string eredmeny = "";

        for (int i = 0; i < szoveg.Length; i++)
        {
            char karakter = szoveg[i];
            int index = abc.IndexOf(karakter);

            if (index == -1)
            {
                eredmeny += karakter;
            }
            else
            {
                int shift = int.Parse(kod[i % 4].ToString());
                int newIndex = (index + shift) % abc.Length;
                eredmeny += abc[newIndex];
            }
        }

        return eredmeny;
    }
}
