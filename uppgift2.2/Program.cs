using System;
namespace Uppgift2.2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hur långt hoppade Elin?");
            int elin = int.Parse(Console.ReadLine());
            Console.WriteLine("Hur långt hoppade Alma?");
            int alma = int.Parse(Console.ReadLine());
            int skillnad = elin - alma;
            Console.WriteLine("Elin hoppade " + skillnad + " meter längre än Alma.");
        }
    }
}