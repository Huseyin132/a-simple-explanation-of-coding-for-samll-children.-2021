using System;

namespace ConsoleApp2_verdiğim_ders
{
    class Program
    {
        static void toplama(int sayiözel,int sayiözel2)
        {
            Console.WriteLine(sayiözel2 + sayiözel);
        }
        static void Main(string[] args)
        {
            int b = 12;  string a = "12";
            int sayi = 0; string kelime = "asd"; 
            
            b = Convert.ToInt32(Console.ReadLine());
        //    a = Console.ReadLine();
            sayi = Convert.ToInt32(Console.ReadLine());
          //  kelime = Console.ReadLine();
            toplama(sayi,b);
        }

    }
}