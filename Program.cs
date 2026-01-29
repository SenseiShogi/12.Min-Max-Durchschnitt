using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Min_Max_Durchschnitt
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> zahlen = new List<int>();

            while (true)
            {
                Console.WriteLine("Geben Sie eine Zahl ein (oder drücken Sie Enter zum Beednen):");
                string input = Console.ReadLine();

                if (string.IsNullOrEmpty(input))
                    break;

                int zahl = int.Parse(input);
                zahlen.Add(zahl);
            }

            if (zahlen.Count > 0)
            {
                int min = zahlen.Min();
                int max = zahlen.Max();
                double durchschnitt = zahlen.Average();

                Console.WriteLine($"Min: {min}");
                Console.WriteLine($"Max: {max}");
                Console.WriteLine($"Durchschnitt: {durchschnitt}");
            }
            else
            {
                Console.WriteLine("Keine Zahlen eingegeben.");
            }
        }
    }
}
