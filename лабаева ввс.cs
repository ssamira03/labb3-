using System;
using System.Diagnostics;

namespace Lab3Arrays
{
    class Program
    {
        static void Main(string[] args)
        {
            bool rabotaIdet = true;

            while (rabotaIdet)
            {
                Console.WriteLine("\n=== Меню ===");
                Console.WriteLine("1. Отгадай ответ");
                Console.WriteLine("2. Об авторе");
                Console.WriteLine("3. Сортировка массива");
                Console.WriteLine("4. Выход");
                Console.Write("Выберите пункт меню: ");

                int vyborMenyu = VvestiCeloeChislo();

                if (vyborMenyu == 1)
                {
                    ZapustitIgru();
                }
                else if (vyborMenyu == 2)
                {
                    PokazatAvtora();
                }
                else if (vyborMenyu == 3)
                {
                    ZapustitSortirovku();
                }
                else if (vyborMenyu == 4)
                {
                    rabotaIdet = !ZaprositVyhod();
                }
                else
                {
                    Console.WriteLine("Neverny punkt menyu.");
                }
            }
        }

        static int VvestiCeloeChislo()
        {
            int rezultat = 0;
            bool korrektno = false;
            while (!korrektno)
            {
                korrektno = int.TryParse(Console.ReadLine(), out rezultat);
                if (!korrektno)
                {
                    Console.Write("Oshibka vvoda. Vvedite celoe chislo: ");
                }
            }
            return rezultat;
        }

        static double VvestiDrobnoeChislo()
        {
            double rezultat = 0;
            bool korrektno = false;
            while (!korrektno)
            {
                korrektno = double.TryParse(Console.ReadLine(), out rezultat);
                if (!korrektno)
                {
                    Console.Write("Oshibka vvoda. Vvedite chislo: ");
                }
            }
            return rezultat;
        }

        static void ZapustitIgru()
        {
            Console.WriteLine("\n--- Igra 'Othaday otvet' ---");

            Console.Write("Vvedite znachenie alpha (v radianah): ");
            double znachenieAlpha = VvestiDrobnoeChislo();

            Console.Write("Vvedite znachenie beta (v radianah): ");
            double znachenieBeta = VvestiDrobnoeChislo();

            double pravilnyOtvet = VychislitFunkciyu(znachenieAlpha, znachenieBeta);

            if (double.IsNaN(pravilnyOtvet))
            {
                Console.WriteLine("Oshibka vychisleniya: delenie na nol ili koren iz otricatelnogo chisla.");
            }
            else
            {
                LogicIgraUgaday(pravilnyOtvet);
            }
        }

        static double VychislitFunkciyu(double a, double b)
        {
            double chislitel = Math.Pow(Math.Sin(a), 2) + Math.Pow(Math.Cos(b), 3);
            double znamenatel = Math.Pow(Math.Sin(a), 3) - Math.Pow(Math.Cos(b), 2);

            if (znamenatel == 0)
            {
                return double.NaN;
            }

            double podKornem = chislitel / znamenatel;

            if (podKornem < 0)
            {
                return double.NaN;
            }

            return Math.Round(Math.Sqrt(podKornem), 2);
        }

        static void LogicIgraUgaday(double pravilnyOtvet)
        {
            int popytokOstalos = 3;
            bool pobeda = false;
            bool igraOkonechena = false;

            while (!igraOkonechena)
            {
                Console.Write($"Vvedite vash otvet (ostalos popytok: {popytokOstalos}): ");
                double otvetPolzovatelya = VvestiDrobnoeChislo();
                double okruglennyOtvet = Math.Round(otvetPolzovatelya, 2);

                if (okruglennyOtvet == pravilnyOtvet)
                {
                    Console.WriteLine("Pozdravlyayu! Vy ugadali pravilny otvet!");
                    pobeda = true;
                    igraOkonechena = true;
                }
                else
                {
                    popytokOstalos--;
                    if (popytokOstalos > 0)
                    {
                        Console.WriteLine($"Otvet neverny. Ostalos popytok: {popytokOstalos}");
                    }
                    else
                    {
                        igraOkonechena = true;
                    }
                }
            }

            if (!pobeda)
            {
                Console.WriteLine($"Vy proigrali. Pravilny otvet byl: {pravilnyOtvet}");
            }
        }

        static void PokazatAvtora()
        {
            Console.WriteLine("\n--- Ob avtore ---");
            Console.WriteLine("Student: Ivanov Ivan Ivanovich");
            Console.WriteLine("Gruppa: IS-21");
            Console.WriteLine("Laboratornaya rabota No 3. Variant 9.");
        }

        static bool ZaprositVyhod()
        {
            Console.WriteLine("\nVy dejstvitelno hotite vyjti? (d/n)");
            bool podtverzhdeno = false;
            bool flagVyhoda = false;

            while (!podtverzhdeno)
            {
                string vybor = Console.ReadLine();
                if (vybor == "d" || vybor == "D")
                {
                    flagVyhoda = true;
                    podtverzhdeno = true;
                }
                else if (vybor == "n" || vybor == "N")
                {
                    flagVyhoda = false;
                    podtverzhdeno = true;
                }
                else
                {
                    Console.Write("Oshibka. Vvedite 'd' ili 'n': ");
                }
            }
            return flagVyhoda;
        }

        static void ZapustitSortirovku()
        {
            Console.WriteLine("\n--- Sortirovka massiva ---");

            int dlinaMassiva = VvestiDlinuMassiva();
            int[] ishodnyMassiv = SozdatIMnipovMassiv(dlinaMassiva);

            Console.WriteLine("\nIshodny massiv:");
            VyvestiMassivNaEkran(ishodnyMassiv);

            int[] massivDlyaShella = SdelatKopiyuMassiva(ishodnyMassiv);
            int[] massivDlyaVstavok = SdelatKopiyuMassiva(ishodnyMassiv);

            Stopwatch sekundomerShell = new Stopwatch();
            sekundomerShell.Start();
            massivDlyaShella = SortirovkaShell(massivDlyaShella);
            sekundomerShell.Stop();

            Stopwatch sekundomerVstavki = new Stopwatch();
            sekundomerVstavki.Start();
            massivDlyaVstavok = SortirovkaVstavkami(massivDlyaVstavok);
            sekundomerVstavki.Stop();

            Console.WriteLine("\nMassiv posle Sortirovki Shella:");
            VyvestiMassivNaEkran(massivDlyaShella);

            Console.WriteLine("\nMassiv posle Sortirovki vstavkami:");
            VyvestiMassivNaEkran(massivDlyaVstavok);

            Console.WriteLine("\n--- Sravnenie vremeni ---");
            Console.WriteLine($"Sortirovka Shella: {sekundomerShell.Elapsed.TotalMilliseconds} ms");
            Console.WriteLine($"Sortirovka vstavkami: {sekundomerVstavki.Elapsed.TotalMilliseconds} ms");
        }

        static int VvestiDlinuMassiva()
        {
            int dlina = 0;
            bool korrektno = false;
            while (!korrektno)
            {
                Console.Write("Vvedite razmer massiva (n > 0): ");
                dlina = VvestiCeloeChislo();
                if (dlina > 0)
                {
                    korrektno = true;
                }
                else
                {
                    Console.WriteLine("Razmer massiva dolzhen byt bolshe 0.");
                }
            }
            return dlina;
        }

        static int[] SozdatIMnipovMassiv(int dlina)
        {
            int[] massiv = new int[dlina];
            Random random = new Random();
            int i = 0;

            while (i < dlina)
            {
                massiv[i] = random.Next(1, 100);
                i++;
            }
            return massiv;
        }

        static int[] SdelatKopiyuMassiva(int[] ishodny)
        {
            int[] kopiya = new int[ishodny.Length];
            Array.Copy(ishodny, kopiya, ishodny.Length);
            return kopiya;
        }

        static void VyvestiMassivNaEkran(int[] massiv)
        {
            if (massiv.Length > 10)
            {
                Console.WriteLine("Massivy ne mogut byt vyvedeny na ekran, tak kak dlina massiva bolshe 10.");
            }
            else
            {
                Console.WriteLine(string.Join(" ", massiv));
            }
        }

        static int[] SortirovkaShell(int[] massiv)
        {
            int dlina = massiv.Length;
            int shag = dlina / 2;

            while (shag > 0)
            {
                int i = shag;
                while (i < dlina)
                {
                    int temp = massiv[i];
                    int j = i;
                    while (j >= shag && massiv[j - shag] > temp)
                    {
                        massiv[j] = massiv[j - shag];
                        j = j - shag;
                    }
                    massiv[j] = temp;
                    i++;
                }
                shag = shag / 2;
            }
            return massiv;
        }

        static int[] SortirovkaVstavkami(int[] massiv)
        {
            int dlina = massiv.Length;
            int i = 1;

            while (i < dlina)
            {
                int kluch = massiv[i];
                int j = i - 1;

                while (j >= 0 && massiv[j] > kluch)
                {
                    massiv[j + 1] = massiv[j];
                    j = j - 1;
                }
                massiv[j + 1] = kluch;
                i++;
            }
            return massiv;
        }
    }
}