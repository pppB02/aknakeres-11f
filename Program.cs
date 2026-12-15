using System;

namespace AknaSemlegesitesB
{
    internal class Program
    {
        // 0 = üres, 1 = aktív akna, 2 = semlegesített akna, 3 = mellélövés
        static void Main(string[] args)
        {
            int oszlopok = SzamBekeresTartomanyban("Adja meg az oszlopok számát (5-70): ", 5, 70);
            int sorok = SzamBekeresTartomanyban("Adja meg a sorok számát (5-20): ", 5, 20);

            int minAknak = 1;
            int maxAknak = (sorok * oszlopok) / 10;
            if (maxAknak < minAknak)
            {
                maxAknak = minAknak;
            }

            Console.WriteLine($"A megengedett aknaszám tartomány: {minAknak}-{maxAknak}");
            int aknakSzama = SzamBekeresTartomanyban(
                $"Adja meg az aknák számát ({minAknak}-{maxAknak}): ",
                minAknak,
                maxAknak
            );

            int[,] terkep = new int[sorok, oszlopok];
            Random veletlen = new Random();

            int elhelyezettAknak = 0;
            while (elhelyezettAknak < aknakSzama)
            {
                int r = veletlen.Next(sorok);
                int c = veletlen.Next(oszlopok);
                if (terkep[r, c] == 0)
                {
                    terkep[r, c] = 1;
                    elhelyezettAknak++;
                }
            }

            int lovesekSzama = 0;
            int semlegesitettAknak = 0;
            int megmaradtAknak = aknakSzama;
            string utolsoUzenet = "Kezdődik a bevetés. Adj le lövést!";
            bool jatekVege = false;

            while (!jatekVege)
            {
                Console.Clear();
                AllapotKiiras(lovesekSzama, megmaradtAknak, semlegesitettAknak);
                Console.WriteLine(utolsoUzenet);
                Console.WriteLine();

                int lovesOszlop;
                if (!KoordinataVagyParancsBekeres("Lövés oszlopa: ", 1, oszlopok, terkep, out lovesOszlop))
                {
                    Console.WriteLine("Kilépett a játékból.");
                    return;
                }

                int lovesSor;
                if (!KoordinataVagyParancsBekeres("Lövés sora: ", 1, sorok, terkep, out lovesSor))
                {
                    Console.WriteLine("Kilépett a játékból.");
                    return;
                }

                int x = lovesOszlop - 1;
                int y = lovesSor - 1;
                lovesekSzama++;

                if (terkep[y, x] == 1)
                {
                    terkep[y, x] = 2;
                    semlegesitettAknak++;
                    megmaradtAknak--;

                    if (megmaradtAknak == 0)
                    {
                        utolsoUzenet = "Találat! Az akna semlegesítve. Gratulálok, minden aknát semlegesítettél, győztél!";
                        jatekVege = true;
                    }
                    else
                    {
                        utolsoUzenet = "Találat! Az akna semlegesítve.";
                    }
                }
                else if (terkep[y, x] == 2)
                {
                    utolsoUzenet = "Ezt az aknát már eltalálta!";
                }
                else
                {
                    if (terkep[y, x] == 0)
                    {
                        terkep[y, x] = 3;
                    }

                    string muszerJelzes = IranyEsTavolsagKereso(terkep, y, x);
                    utolsoUzenet = $"Üres mező.\n{muszerJelzes}";
                }
            }

            Console.Clear();
            AllapotKiiras(lovesekSzama, megmaradtAknak, semlegesitettAknak);
            Console.WriteLine(utolsoUzenet);
        }

        static int SzamBekeresTartomanyban(string uzenet, int min, int max)
        {
            int szam;
            do
            {
                Console.Write(uzenet);
                szam = int.Parse(Console.ReadLine()!);
            } while (szam < min || szam > max);

            return szam;
        }

        static bool KoordinataVagyParancsBekeres(
            string uzenet,
            int min,
            int max,
            int[,] terkep,
            out int ertek)
        {
            while (true)
            {
                Console.Write(uzenet);
                string bemenet = Console.ReadLine()!.Trim().ToLower();

                if (bemenet == "exit")
                {
                    ertek = 0;
                    return false;
                }

                if (bemenet == "map")
                {
                    Console.WriteLine();
                    TerkepKiiras(terkep);
                    Console.WriteLine();
                    continue;
                }

                int szam = int.Parse(bemenet);
                if (szam >= min && szam <= max)
                {
                    ertek = szam;
                    return true;
                }
            }
        }

        static void AllapotKiiras(int lovesekSzama, int megmaradtAknak, int semlegesitettAknak)
        {
            double hatekonysag = 0.0;
            if (lovesekSzama > 0)
            {
                hatekonysag = 100.0 * semlegesitettAknak / lovesekSzama;
            }

            Console.WriteLine("AKNA SEMLEGESÍTÉS");
            Console.WriteLine($"Lövések: {lovesekSzama} | Megmaradt aknák: {megmaradtAknak} | Hatékonyság: {hatekonysag:0.##}%");
        }

        static void TerkepKiiras(int[,] terkep)
        {
            int sorok = terkep.GetLength(0);
            int oszlopok = terkep.GetLength(1);

            Console.Write("   ");
            for (int c = 1; c <= oszlopok; c++)
            {
                Console.Write($"{c} ");
            }
            Console.WriteLine();

            for (int r = 0; r < sorok; r++)
            {
                Console.Write($"{r + 1,2} ");
                for (int c = 0; c < oszlopok; c++)
                {
                    char jel = '.';
                    if (terkep[r, c] == 2)
                    {
                        jel = 'X';
                    }
                    else if (terkep[r, c] == 3)
                    {
                        jel = 'o';
                    }
                    Console.Write($"{jel} ");
                }
                Console.WriteLine();
            }
        }

        static string IranyEsTavolsagKereso(int[,] terkep, int y, int x)
        {
            int sorok = terkep.GetLength(0);
            int oszlopok = terkep.GetLength(1);

            int[] dy = { -1, -1, 0, 1, 1, 1, 0, -1 };
            int[] dx = { 0, 1, 1, 1, 0, -1, -1, -1 };
            string[] iranyCimek =
            {
                "Északra",
                "Északkeletre",
                "Keletre",
                "Délkeletre",
                "Délre",
                "Délnyugatra",
                "Nyugatra",
                "Északnyugatra"
            };

            string eredmeny = "";

            for (int i = 0; i < 8; i++)
            {
                string tavolsagok = "";
                for (int tav = 1; tav <= 3; tav++)
                {
                    int celY = y + dy[i] * tav;
                    int celX = x + dx[i] * tav;

                    if (celY < 0 || celY >= sorok || celX < 0 || celX >= oszlopok)
                    {
                        break;
                    }

                    if (terkep[celY, celX] == 1)
                    {
                        if (tavolsagok.Length > 0)
                        {
                            tavolsagok += ", ";
                        }
                        tavolsagok += tav.ToString();
                    }
                }

                if (tavolsagok.Length > 0)
                {
                    int utolsoVesszo = tavolsagok.LastIndexOf(", ");
                    if (utolsoVesszo >= 0)
                    {
                        tavolsagok = tavolsagok.Remove(utolsoVesszo, 2).Insert(utolsoVesszo, " és ");
                    }

                    if (eredmeny.Length > 0)
                    {
                        eredmeny += "\n";
                    }
                    eredmeny += $"{iranyCimek[i]}: {tavolsagok} mezőre.";
                }
            }

            if (eredmeny == "")
            {
                return "A vizsgált mezőkön nincs akna.";
            }

            return eredmeny;
        }
    }
}