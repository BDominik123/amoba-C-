namespace Amoba
{
    using System;
    using System.IO;
    using System.Text.Json;

    class Amoba
    {
        static char[,] tabla;
        static int meret = 0;
        static char aktualisJatekos = 'X';
        static int xNyeresek = 0;
        static int oNyeresek = 0;
        static int dontetlen = 0;
        static int osszesLepes = 0;
        static int xLepes = 0;
        static int oLepes = 0;
        static bool jatekbanVagyunk = false;

        const string MENTES_FAJL = "amoba_mentes.json";

        static void Main()
        {
            while (true)
                FoMenu();
        }

        static void FoMenu()
        {
            Console.Clear();
            Console.WriteLine();
            Console.WriteLine("  AMOBA JATEK");
            Console.WriteLine("  " + new string('-', 24));
            Console.WriteLine("  1. Uj jatek");
            Console.WriteLine("  2. Jatek betoltese");
            Console.WriteLine("  3. Statisztika");
            Console.WriteLine("  0. Kilepes");
            Console.WriteLine("  " + new string('-', 24));
            Console.Write("  Valasszon: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1": UjJatek(); break;
                case "2": JatekBetoltese(); break;
                case "3": Statisztika(); break;
                case "0": Kilepes(); break;
                default:
                    Console.WriteLine("  ! Ervenytelen valasztas.");
                    Console.ReadLine();
                    break;
            }
        }

        static void UjJatek()
        {
            Console.Clear();
            Console.WriteLine();
            Console.WriteLine("  UJ JATEK");
            Console.WriteLine("  " + new string('-', 24));

            int n = 0;
            while (true)
            {
                Console.Write("  Tabla merete (3-20): N = ");
                if (int.TryParse(Console.ReadLine(), out n) && n >= 3 && n <= 20)
                    break;
                Console.WriteLine("  ! Kerjen 3 es 20 kozotti szamot.");
            }

            meret = n;
            tabla = new char[meret, meret];
            for (int i = 0; i < meret; i++)
                for (int j = 0; j < meret; j++)
                    tabla[i, j] = '.';

            aktualisJatekos = 'X';
            xLepes = 0;
            oLepes = 0;
            osszesLepes = 0;
            jatekbanVagyunk = true;

            Console.WriteLine($"  {meret}x{meret}-es tabla letrehozva. X kezd.");
            JatekHurok();
        }

        static void JatekBetoltese()
        {
            Console.Clear();
            Console.WriteLine();
            Console.WriteLine("  JATEK BETOLTESE");
            Console.WriteLine("  " + new string('-', 24));

            if (!File.Exists(MENTES_FAJL))
            {
                Console.WriteLine("  ! Nincs mentett jatek.");
                Console.ReadLine();
                return;
            }

            try
            {
                string json = File.ReadAllText(MENTES_FAJL);
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                meret = root.GetProperty("Meret").GetInt32();
                string tablaStr = root.GetProperty("Tabla").GetString();
                aktualisJatekos = root.GetProperty("AktualisJatekos").GetString()[0];
                xNyeresek = root.GetProperty("XNyeresek").GetInt32();
                oNyeresek = root.GetProperty("ONyeresek").GetInt32();
                dontetlen = root.GetProperty("Dontetlen").GetInt32();
                osszesLepes = root.GetProperty("OsszesLepes").GetInt32();
                xLepes = root.GetProperty("XLepes").GetInt32();
                oLepes = root.GetProperty("OLepes").GetInt32();
                string datum = root.GetProperty("MentesDatuma").GetString();

                tabla = new char[meret, meret];
                for (int i = 0; i < meret; i++)
                    for (int j = 0; j < meret; j++)
                        tabla[i, j] = tablaStr[i * meret + j];

                jatekbanVagyunk = true;
                Console.WriteLine($"  Betoltve. (mentve: {datum})");
                Console.WriteLine($"  Tabla: {meret}x{meret}  |  Kovetkezo: {aktualisJatekos}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  ! Betoltesi hiba: {ex.Message}");
                Console.ReadLine();
                return;
            }

            JatekHurok();
        }

        static void JatekHurok()
        {
            int nyeroSzam = Math.Min(meret, 5);

            while (jatekbanVagyunk)
            {
                Console.Clear();
                Console.WriteLine();
                TablaKirajzolas();
                JatekMiniMenu();

                if (!jatekbanVagyunk) break;

                char elozo = aktualisJatekos == 'X' ? 'X' : 'O';

                if (GyozelemEllenorzes(elozo, nyeroSzam))
                {
                    Console.Clear();
                    Console.WriteLine();
                    TablaKirajzolas();
                    Console.WriteLine($"  {elozo} JATEKOS NYERT!");
                    if (elozo == 'X') xNyeresek++;
                    else oNyeresek++;
                    jatekbanVagyunk = false;
                    Console.Write("  [ENTER] Fomenu...");
                    Console.ReadLine();
                    return;
                }

                if (TablaTele())
                {
                    Console.Clear();
                    Console.WriteLine();
                    TablaKirajzolas();
                    Console.WriteLine("  DONTETLEN. A tabla megtelt.");
                    dontetlen++;
                    jatekbanVagyunk = false;
                    Console.Write("  [ENTER] Fomenu...");
                    Console.ReadLine();
                    return;
                }
            }
        }

        static void JatekMiniMenu()
        {
            Console.WriteLine($"  Kovetkezik: [{aktualisJatekos}]");
            Console.WriteLine("  " + new string('-', 24));
            Console.WriteLine("  L  - Lepes");
            Console.WriteLine("  M  - Mentes");
            Console.WriteLine("  F  - Fomenu");
            Console.WriteLine("  " + new string('-', 24));

            while (true)
            {
                Console.Write("  Valasztas (L/M/F): ");
                string v = Console.ReadLine()?.Trim().ToUpper();

                if (v == "L") { EgyLepes(); return; }
                if (v == "M") { JatekMentese(); return; }
                if (v == "F") { jatekbanVagyunk = false; return; }

                Console.WriteLine("  ! L, M vagy F legyen.");
            }
        }

        static void EgyLepes()
        {
            char jel = aktualisJatekos;
            int sor, oszlop;

            while (true)
            {
                Console.Write($"  [{jel}] Sor (1-{meret}): ");
                if (!int.TryParse(Console.ReadLine(), out sor) || sor < 1 || sor > meret)
                {
                    Console.WriteLine($"  ! Ervenytelen sor. (1-{meret})");
                    continue;
                }
                Console.Write($"  [{jel}] Oszlop (1-{meret}): ");
                if (!int.TryParse(Console.ReadLine(), out oszlop) || oszlop < 1 || oszlop > meret)
                {
                    Console.WriteLine($"  ! Ervenytelen oszlop. (1-{meret})");
                    continue;
                }
                if (tabla[sor - 1, oszlop - 1] != '.')
                {
                    Console.WriteLine("  ! Ez a mezo mar foglalt.");
                    continue;
                }
                break;
            }

            tabla[sor - 1, oszlop - 1] = jel;
            osszesLepes++;
            if (jel == 'X') xLepes++;
            else oLepes++;
            aktualisJatekos = (jel == 'X') ? 'O' : 'X';
        }

        static void JatekMentese()
        {
            try
            {
                char[] arr = new char[meret * meret];
                for (int i = 0; i < meret; i++)
                    for (int j = 0; j < meret; j++)
                        arr[i * meret + j] = tabla[i, j];

                var mentes = new
                {
                    Meret = meret,
                    Tabla = new string(arr),
                    AktualisJatekos = aktualisJatekos.ToString(),
                    XNyeresek = xNyeresek,
                    ONyeresek = oNyeresek,
                    Dontetlen = dontetlen,
                    OsszesLepes = osszesLepes,
                    XLepes = xLepes,
                    OLepes = oLepes,
                    MentesDatuma = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                };

                File.WriteAllText(MENTES_FAJL,
                    JsonSerializer.Serialize(mentes, new JsonSerializerOptions { WriteIndented = true }));

                Console.WriteLine($"  Mentve: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  ! Mentesi hiba: {ex.Message}");
            }

            Console.Write("  [ENTER] Folytat...");
            Console.ReadLine();
        }

        static void Statisztika()
        {
            Console.Clear();
            Console.WriteLine();
            Console.WriteLine("  STATISZTIKA");
            Console.WriteLine("  " + new string('-', 30));

            if (tabla != null)
            {
                Console.WriteLine($"  Tabla merete    : {meret}x{meret}");
                Console.WriteLine($"  Aktiv jatekos   : {aktualisJatekos}");
                Console.WriteLine($"  X lepesek       : {xLepes}");
                Console.WriteLine($"  O lepesek       : {oLepes}");
                Console.WriteLine($"  Osszes lepes    : {osszesLepes}");
                Console.WriteLine($"  Szabad mezok    : {SzabadMezok()}");
                Console.WriteLine("  " + new string('-', 30));
            }

            int ossz = xNyeresek + oNyeresek + dontetlen;
            Console.WriteLine($"  X gyozelmei     : {xNyeresek}");
            Console.WriteLine($"  O gyozelmei     : {oNyeresek}");
            Console.WriteLine($"  Dontetlen       : {dontetlen}");
            Console.WriteLine($"  Osszes parti    : {ossz}");

            if (ossz > 0)
            {
                Console.WriteLine("  " + new string('-', 30));
                Console.WriteLine($"  X nyeresi arany : {(double)xNyeresek / ossz * 100:F1}%");
                Console.WriteLine($"  O nyeresi arany : {(double)oNyeresek / ossz * 100:F1}%");
            }

            Console.WriteLine("  " + new string('-', 30));
            if (File.Exists(MENTES_FAJL))
                Console.WriteLine("  Van mentett jatek a lemezen.");

            Console.Write("\n  [ENTER] Fomenu...");
            Console.ReadLine();
        }

        static void TablaKirajzolas()
        {
            if (tabla == null) return;

            Console.Write("     ");
            for (int j = 0; j < meret; j++)
                Console.Write($"{j + 1,3}");
            Console.WriteLine();

            Console.Write("    +");
            for (int j = 0; j < meret; j++)
                Console.Write("---+");
            Console.WriteLine();

            for (int i = 0; i < meret; i++)
            {
                Console.Write($" {i + 1,2} |");
                for (int j = 0; j < meret; j++)
                {
                    char c = tabla[i, j];
                    Console.Write($" {(c == '.' ? ' ' : c)} |");
                }
                Console.WriteLine();

                Console.Write("    +");
                for (int j = 0; j < meret; j++)
                    Console.Write("---+");
                Console.WriteLine();
            }
            Console.WriteLine();
        }

        static bool GyozelemEllenorzes(char jel, int szukseges)
        {
            for (int i = 0; i < meret; i++)
                for (int j = 0; j <= meret - szukseges; j++)
                {
                    bool ok = true;
                    for (int k = 0; k < szukseges; k++)
                        if (tabla[i, j + k] != jel) { ok = false; break; }
                    if (ok) return true;
                }
            for (int i = 0; i <= meret - szukseges; i++)
                for (int j = 0; j < meret; j++)
                {
                    bool ok = true;
                    for (int k = 0; k < szukseges; k++)
                        if (tabla[i + k, j] != jel) { ok = false; break; }
                    if (ok) return true;
                }
            for (int i = 0; i <= meret - szukseges; i++)
                for (int j = 0; j <= meret - szukseges; j++)
                {
                    bool ok = true;
                    for (int k = 0; k < szukseges; k++)
                        if (tabla[i + k, j + k] != jel) { ok = false; break; }
                    if (ok) return true;
                }
            for (int i = 0; i <= meret - szukseges; i++)
                for (int j = szukseges - 1; j < meret; j++)
                {
                    bool ok = true;
                    for (int k = 0; k < szukseges; k++)
                        if (tabla[i + k, j - k] != jel) { ok = false; break; }
                    if (ok) return true;
                }
            return false;
        }

        static bool TablaTele()
        {
            for (int i = 0; i < meret; i++)
                for (int j = 0; j < meret; j++)
                    if (tabla[i, j] == '.') return false;
            return true;
        }

        static int SzabadMezok()
        {
            int db = 0;
            for (int i = 0; i < meret; i++)
                for (int j = 0; j < meret; j++)
                    if (tabla[i, j] == '.') db++;
            return db;
        }

        static void Kilepes()
        {
            Console.Clear();
            Console.WriteLine("\n  Viszontlatasra!");
            Environment.Exit(0);
        }
    }
}
