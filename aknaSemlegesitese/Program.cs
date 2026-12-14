namespace aknaSemlegesitese
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int oszlopBekeres = 0;
            int sorBekeres = 0;

            while (true)
            {
                Console.WriteLine("Kérem az oszlopok számát [5-70]: ");

                if (int.TryParse(Console.ReadLine(), out oszlopBekeres) &&
                    oszlopBekeres >= 5 && oszlopBekeres <= 70)
                {
                    break;
                }

                Console.WriteLine("Az oszlopok száma 5 és 70 között kell legyen!");
            }

            while (true)
            {
                Console.WriteLine("Kérem a sorok számát [5-20]: ");

                if (int.TryParse(Console.ReadLine(), out sorBekeres) &&
                    sorBekeres >= 5 && sorBekeres <= 20)
                {
                    break;
                }

                Console.WriteLine("A sorok száma 5 és 20 között kell legyen!");
            }

            int aknaHatar = (sorBekeres * oszlopBekeres) / 10;
            Console.WriteLine($"A pályán 1-{aknaHatar} aknát helyezhet el.");

            int aknak;   // a cikluson kívül, hogy később is használható legyen
            while (true)
            {
                Console.Write("Aknák száma: ");
                aknak = int.Parse(Console.ReadLine());
                if (aknak >= 1 && aknak <= aknaHatar)
                {
                    break;
                }

                Console.WriteLine($"Az aknák száma 1 és {aknaHatar} között kell legyen!");
            }

            // --- Pálya és aknák ---
            int[,] terkep = new int[sorBekeres, oszlopBekeres];
            Random veletlen = new Random();
            int lerakott = 0;

            while (lerakott < aknak)
            {
                int sor = veletlen.Next(sorBekeres);
                int oszlop = veletlen.Next(oszlopBekeres);

                if (terkep[sor, oszlop] == 0)
                {
                    terkep[sor, oszlop] = 1;
                    lerakott++;
                }
            }

            // --- Térkép kiírása ---
            void TerkepKiir()
            {
                Console.Write("   ");
                for (int o = 1; o <= oszlopBekeres; o++) Console.Write($"{o,3}");
                Console.WriteLine();

                for (int s = 0; s < sorBekeres; s++)
                {
                    Console.Write($"{s + 1,3}");
                    for (int o = 0; o < oszlopBekeres; o++)
                    {
                        char jel = '.';
                        if (terkep[s, o] == 2) jel = 'X';
                        if (terkep[s, o] == 3) jel = 'o';
                        Console.Write($"{jel,3}");
                    }
                    Console.WriteLine();
                }
            }

            // --- Koordináta bekérése ---
            int Bekeres(string kerdes, int max)
            {
                while (true)
                {
                    Console.Write(kerdes);
                    string valasz = Console.ReadLine().ToLower();

                    if (valasz == "exit") return -1;
                    if (valasz == "map")
                    {
                        TerkepKiir();
                        continue;
                    }

                    int szam = int.Parse(valasz);
                    if (szam >= 1 && szam <= max) return szam;
                }
            }

           
            while (true)
            {
                int lovesX = Bekeres("Lövés oszlopa: ", oszlopBekeres);
                if (lovesX == -1) break;

                int lovesY = Bekeres("Lövés sora: ", sorBekeres);
                if (lovesY == -1) break;

                int x = lovesX - 1;
                int y = lovesY - 1;

                
            }

            Console.WriteLine("Kilépett a játékból.");
        }
    }
}