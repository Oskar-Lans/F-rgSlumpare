using System;

namespace färgSlump
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] färg = { "Röd", "Blå","Grön","Gul","Lila","Rosa","Turkos","Orange","Vit","Svart" };
            Random rnd = new Random();
            int x = 0;
            Console.WriteLine("Hur många färger vill du ha?");
            try
            {
                int mängd = Int32.Parse(Console.ReadLine());
                for (int i = 0; i < mängd; i++)
                {
                    x = rnd.Next(0, 10);
                    Console.WriteLine(färg[x]);
                }
            }
            catch
            {
                Console.WriteLine("Du srkev in mängden på fel sätt");
            }
           
        }
    }
}