using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class Belepteto
{
    struct Esemeny
    {
        public string Tanulo;
        public int    IdoPercben;
        public int    Kod;
    }

    static int TimeToMin(string s)
    {
        string[] parts = s.Split(':');
        return int.Parse(parts[0]) * 60 + int.Parse(parts[1]);
    }

    static string MinToTime(int minutes)
    {
        return $"{minutes / 60:D2}:{minutes % 60:D2}";
    }

    static void Main()
    {
        // 1. FELADAT
        var adatok = new List<Esemeny>();
        foreach (string sor in File.ReadAllLines("bedat.txt"))
        {
            string[] reszek = sor.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (reszek.Length != 3) continue;
            adatok.Add(new Esemeny
            {
                Tanulo     = reszek[0],
                IdoPercben = TimeToMin(reszek[1]),
                Kod        = int.Parse(reszek[2])
            });
        }

        // 2. FELADAT
        int elso  = adatok.Where(e => e.Kod == 1).Min(e => e.IdoPercben);
        int utols = adatok.Where(e => e.Kod == 2).Max(e => e.IdoPercben);
        Console.WriteLine("2. feladat");
        Console.WriteLine($"Az elso tanulo {MinToTime(elso)}-kor lepett be a fokapun.");
        Console.WriteLine($"Az utolso tanulo {MinToTime(utols)}-kor lepett ki a fokapun.");
        Console.WriteLine();

        // 3. FELADAT
        int also  = TimeToMin("07:50");
        int felso = TimeToMin("08:15");
        using (var fw = new StreamWriter("kesok.txt"))
            foreach (var e in adatok)
                if (e.Kod == 1 && e.IdoPercben > also && e.IdoPercben <= felso)
                    fw.WriteLine($"{MinToTime(e.IdoPercben)} {e.Tanulo}");

        // 4. FELADAT
        var menza = new HashSet<string>(adatok.Where(e => e.Kod == 3).Select(e => e.Tanulo));
        Console.WriteLine("4. feladat");
        Console.WriteLine($"A menzan aznap {menza.Count} tanulo ebedelt.");
        Console.WriteLine();

        // 5. FELADAT
        var konyvtar = new HashSet<string>(adatok.Where(e => e.Kod == 4).Select(e => e.Tanulo));
        Console.WriteLine("5. feladat");
        Console.WriteLine($"Aznap {konyvtar.Count} tanulo kolcsonzott a konyvtarban.");
        Console.WriteLine(konyvtar.Count > menza.Count
            ? "Tobben voltak, mint a menzan."
            : "Nem voltak tobben, mint a menzan.");
        Console.WriteLine();

        // 6. FELADAT
        const int SZUNETKEZD   = 645;
        const int HATSOKAPUZAR = 650;
        const int SZUNETVEG    = 660;

        var allapot = new Dictionary<string, bool>();
        foreach (var e in adatok)
        {
            if (e.IdoPercben >= SZUNETKEZD) break;
            if (e.Kod == 1) allapot[e.Tanulo] = true;
            else if (e.Kod == 2) allapot[e.Tanulo] = false;
        }
        var bentVolt     = new HashSet<string>(allapot.Where(kv => kv.Value).Select(kv => kv.Key));
        var szabKilepett = new HashSet<string>(
            adatok.Where(e => e.Kod == 2 && e.IdoPercben >= SZUNETKEZD && e.IdoPercben < HATSOKAPUZAR)
                  .Select(e => e.Tanulo));
        var jeloltek = new HashSet<string>(bentVolt.Except(szabKilepett));
        var erintett = new HashSet<string>(
            adatok.Where(e => e.Kod == 1 && e.IdoPercben >= HATSOKAPUZAR
                           && e.IdoPercben <= SZUNETVEG && jeloltek.Contains(e.Tanulo))
                  .Select(e => e.Tanulo));
        Console.WriteLine("6. feladat");
        Console.WriteLine("Az erintett tanulok:");
        Console.WriteLine(string.Join(" ", erintett.OrderBy(s => s)));
        Console.WriteLine();

        // 7. FELADAT
        Console.Write("Egy tanulo azonositoja=");
        string kid = Console.ReadLine()?.Trim() ?? "";
        Console.WriteLine("7. feladat");
        var esemenyek = adatok.Where(e => e.Tanulo == kid).ToList();
        var elsoB     = esemenyek.FirstOrDefault(e => e.Kod == 1);
        if (esemenyek.Count == 0 || elsoB.Tanulo == null)
        {
            Console.WriteLine("Ilyen azonositoju tanulo aznap nem volt az iskolaban.");
        }
        else
        {
            int utolsoK = esemenyek.Where(e => e.Kod == 2)
                                   .Select(e => e.IdoPercben)
                                   .DefaultIfEmpty(19 * 60).Max();
            int eltelt = utolsoK - elsoB.IdoPercben;
            Console.WriteLine($"A tanulo erkezese es tavozasa kozott {eltelt / 60} ora {eltelt % 60} perc telt el.");
        }
    }
}
