using System;
using System.Collections.Generic;

namespace testDjidoda2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<double> brojevi = new List<double>();
            string unos;

            Console.WriteLine("Unosite pozitivne brojeve. Za kraj upišite 'stop'.\n");

            while (true)
            {
                Console.Write("Unos: ");
                unos = Console.ReadLine().Trim().ToLower();

                if (unos == "stop")
                    break;

                double broj;

               
                if (!double.TryParse(unos, out broj))
                {
                    Console.WriteLine("Pogrešan unos! Unesite pozitivan broj ili 'stop'.");
                    continue;
                }

               
                if (broj <= 0)
                {
                    Console.WriteLine("Možete unijeti samo pozitivne brojeve.");
                    continue;
                }

                brojevi.Add(broj);
            }

            Console.WriteLine("\n--- REZULTAT ---");

            if (brojevi.Count == 0)
            {
                Console.WriteLine("Nije unesen nijedan pozitivan broj.");
            }
            else
            {
                double prosjek = 0;
                foreach (double b in brojevi)
                    prosjek += b;

                prosjek /= brojevi.Count;

                Console.WriteLine("Prosjek unesenih brojeva: {0:F2}", prosjek);
            }
        }
    }
}
