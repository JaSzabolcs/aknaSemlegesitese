using System;

namespace aknaSemlegesitese
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int oszlopok = 0;
            int sorok = 0;

            while (true)
            {
                Console.Write("Kérem az oszlopok számát [5-70]: ");
                if (int.TryParse(Console.ReadLine(), out oszlopok) && oszlopok >= 5 && oszlopok <= 70)
                    break;
                Console.WriteLine("Az oszlopok száma 5 és 70 között kell legyen!");
            }

            while (true)
            {
                Console.Write("Kérem a sorok számát [5-20]: ");
                if (int.TryParse(Console.ReadLine(), out sorok) && sorok >= 5 && sorok <= 20)
                    break;
                Console.WriteLine("A sorok száma 5 és 20 között kell legyen!");
            }

            int aknaHatar = (sorok * oszlopok) / 10;
            Console.WriteLine($"A pályán 1-{aknaHatar} aknát helyezhet el.");

            int aknak;
            while (true)
            {
                Console.Write("Aknák száma: ");
                if (int.TryParse(Console.ReadLine(), out aknak) && aknak >= 1 && aknak <= aknaHatar)
                    break;
                Console.WriteLine($"Az aknák száma 1 és {aknaHatar} között kell legyen!");
            }

          
            int[,] terkep = new int[sorok, oszlopok];
            Random veletlen = new Random();
            int lerakott = 0;
            while (lerakott < aknak)
            {
                int sor = veletlen.Next(sorok);
                int oszlop = veletlen.Next(oszlopok);
                if (terkep[sor, oszlop] == 0)
                {
                    terkep[sor, oszlop] = 1;
                    lerakott++;
                }
            }

            int lovesek = 0;
            int talalatok = 0;

            
            Console.Clear();
            Console.WriteLine("AKNA SEMLEGESÍTÉS");
            Console.WriteLine("Lövések: 0   |   Megmaradt aknák: " + aknak + "   |   Hatékonyság: 0%");
            Console.WriteLine();

            while (true)
            {
                
                int lovesX = 0;
                int lovesY = 0;
                bool kilep = false;
                int lepes = 1;   

                while (lepes <= 2 && !kilep)
                {
                    if (lepes == 1)
                    {
                        Console.Write("Lövés oszlopa: ");
                    }
                    else
                    {
                        Console.Write("Lövés sora: ");
                    }
                    string valasz = Console.ReadLine();
                    valasz = valasz.Trim().ToLower();

                    if (valasz == "exit")
                    {
                        kilep = true;
                    }
                    else if (valasz == "map")
                    {
                        int szeles = oszlopok.ToString().Length + 1;

                        Console.Write("    ");
                        for (int o = 1; o <= oszlopok; o++)
                            Console.Write(o.ToString().PadRight(szeles));
                        Console.WriteLine();

                        for (int s = 0; s < sorok; s++)
                        {
                            Console.Write((s + 1).ToString().PadRight(4));
                            for (int o = 0; o < oszlopok; o++)
                            {
                                char jel = '.';
                                if (terkep[s, o] == 2) jel = 'X';
                                if (terkep[s, o] == 3) jel = 'o';
                                Console.Write(jel.ToString().PadRight(szeles));
                            }
                            Console.WriteLine();
                        }
                        Console.WriteLine(". érintetlen   o mellélövés   X találat");
                    }
                    else
                    {
                        int max;

                        if (lepes == 1)
                        {
                            max = oszlopok;
                        }
                        else
                        {
                            max = sorok;
                        }

                        if (int.TryParse(valasz, out int szam) && szam >= 1 && szam <= max)
                        {
                            if (lepes == 1) lovesX = szam;
                            else lovesY = szam;
                            lepes++;
                        }
                    }
                }

                if (kilep)
                {
                    Console.WriteLine("Kilépett a játékból.");
                    break;
                }

                
                int x = lovesX - 1;
                int y = lovesY - 1;

                lovesek++;
                bool ujTalalat = terkep[y, x] == 1;
                if (ujTalalat) talalatok++;

               
                double hatekonysag = 100.0 * talalatok / lovesek;
                Console.Clear();
                Console.WriteLine("AKNA SEMLEGESÍTÉS");
                Console.WriteLine($"Lövések: {lovesek}   |   Megmaradt aknák: {aknak - talalatok}   |   Hatékonyság: {hatekonysag:0.#}%");
                Console.WriteLine();
                Console.WriteLine($"Lövés oszlopa: {lovesX}");
                Console.WriteLine($"Lövés sora: {lovesY}");

                if (ujTalalat)
                {
                    terkep[y, x] = 2;
                    Console.WriteLine("Találat! Az akna semlegesítve.");
                }
                else if (terkep[y, x] == 2)
                {
                    Console.WriteLine("Ezt az aknát már eltalálta!");
                }
                else
                {
                    terkep[y, x] = 3;
                    Console.WriteLine("Üres mező.");

                    
                    bool vanAkna = false;

                  
                    {
                        int celY = y - 1;
                        int celX = x;
                        if (celY >= 0 && celY < sorok && celX >= 0 && celX < oszlopok)
                        {
                            if (terkep[celY, celX] == 1)
                            {
                                Console.WriteLine("Akna északra.");
                                vanAkna = true;
                            }
                        }
                    }

                  
                    {
                        int celY = y - 1;
                        int celX = x + 1;
                        if (celY >= 0 && celY < sorok && celX >= 0 && celX < oszlopok)
                        {
                            if (terkep[celY, celX] == 1)
                            {
                                Console.WriteLine("Akna északkeletre.");
                                vanAkna = true;
                            }
                        }
                    }

              
                    {
                        int celY = y;
                        int celX = x + 1;
                        if (celY >= 0 && celY < sorok && celX >= 0 && celX < oszlopok)
                        {
                            if (terkep[celY, celX] == 1)
                            {
                                Console.WriteLine("Akna keletre.");
                                vanAkna = true;
                            }
                        }
                    }

            
                    {
                        int celY = y + 1;
                        int celX = x + 1;
                        if (celY >= 0 && celY < sorok && celX >= 0 && celX < oszlopok)
                        {
                            if (terkep[celY, celX] == 1)
                            {
                                Console.WriteLine("Akna délkeletre.");
                                vanAkna = true;
                            }
                        }
                    }

                    {
                        int celY = y + 1;
                        int celX = x;
                        if (celY >= 0 && celY < sorok && celX >= 0 && celX < oszlopok)
                        {
                            if (terkep[celY, celX] == 1)
                            {
                                Console.WriteLine("Akna délre.");
                                vanAkna = true;
                            }
                        }
                    }

                    {
                        int celY = y + 1;
                        int celX = x - 1;
                        if (celY >= 0 && celY < sorok && celX >= 0 && celX < oszlopok)
                        {
                            if (terkep[celY, celX] == 1)
                            {
                                Console.WriteLine("Akna délnyugatra.");
                                vanAkna = true;
                            }
                        }
                    }

                 
                    {
                        int celY = y;
                        int celX = x - 1;
                        if (celY >= 0 && celY < sorok && celX >= 0 && celX < oszlopok)
                        {
                            if (terkep[celY, celX] == 1)
                            {
                                Console.WriteLine("Akna nyugatra.");
                                vanAkna = true;
                            }
                        }
                    }

                 
                    {
                        int celY = y - 1;
                        int celX = x - 1;
                        if (celY >= 0 && celY < sorok && celX >= 0 && celX < oszlopok)
                        {
                            if (terkep[celY, celX] == 1)
                            {
                                Console.WriteLine("Akna északnyugatra.");
                                vanAkna = true;
                            }
                        }
                    }

                    if (!vanAkna)
                        Console.WriteLine("A vizsgált mezőkön nincs akna.");
                }

                if (talalatok == aknak)
                {
                    Console.WriteLine("Gratulálok, győzött! Minden aknát semlegesített.");
                    break;
                }
            }
        }
    }
}