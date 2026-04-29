using System;
using System.Collections.Generic;
using System.IO;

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
        int elso  = int.MaxValue;
        int utols = int.MinValue;
        foreach (var e in adatok)
        {
            if (e.Kod == 1 && e.IdoPercben < elso) elso = e.IdoPercben;
            if (e.Kod == 2 && e.IdoPercben > utols) utols = e.IdoPercben;
        }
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
        var menza = new HashSet<string>();
        foreach (var e in adatok)
            if (e.Kod == 3)
                menza.Add(e.Tanulo);
        Console.WriteLine("4. feladat");
        Console.WriteLine($"A menzan aznap {menza.Count} tanulo ebedelt.");
        Console.WriteLine();

        // 5. FELADAT
        var konyvtar = new HashSet<string>();
        foreach (var e in adatok)
            if (e.Kod == 4)
                konyvtar.Add(e.Tanulo);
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
        var bentVolt = new HashSet<string>();
        foreach (var kv in allapot)
            if (kv.Value)
                bentVolt.Add(kv.Key);

        var szabKilepett = new HashSet<string>();
        foreach (var e in adatok)
            if (e.Kod == 2 && e.IdoPercben >= SZUNETKEZD && e.IdoPercben < HATSOKAPUZAR)
                szabKilepett.Add(e.Tanulo);

        var jeloltek = new HashSet<string>();
        foreach (var tanulo in bentVolt)
            if (!szabKilepett.Contains(tanulo))
                jeloltek.Add(tanulo);

        var erintett = new HashSet<string>();
        foreach (var e in adatok)
            if (e.Kod == 1 && e.IdoPercben >= HATSOKAPUZAR
             && e.IdoPercben <= SZUNETVEG && jeloltek.Contains(e.Tanulo))
                erintett.Add(e.Tanulo);

        var rendezettErintett = new List<string>(erintett);
        rendezettErintett.Sort(StringComparer.Ordinal);
        Console.WriteLine("6. feladat");
        Console.WriteLine("Az erintett tanulok:");
        Console.WriteLine(string.Join(" ", rendezettErintett));
        Console.WriteLine();

        // 7. FELADAT
        Console.Write("Egy tanulo azonositoja=");
        string kid = Console.ReadLine()?.Trim() ?? "";
        Console.WriteLine("7. feladat");
        var esemenyek = new List<Esemeny>();
        foreach (var e in adatok)
            if (e.Tanulo == kid)
                esemenyek.Add(e);

        bool vanElsoBelepes = false;
        int elsoBelepesPerc = 0;
        foreach (var e in esemenyek)
        {
            if (e.Kod == 1)
            {
                vanElsoBelepes = true;
                elsoBelepesPerc = e.IdoPercben;
                break;
            }
        }

        if (esemenyek.Count == 0 || !vanElsoBelepes)
        {
            Console.WriteLine("Ilyen azonositoju tanulo aznap nem volt az iskolaban.");
        }
        else
        {
            int utolsoK = 19 * 60;
            foreach (var e in esemenyek)
                if (e.Kod == 2 && e.IdoPercben > utolsoK)
                    utolsoK = e.IdoPercben;

            int eltelt = utolsoK - elsoBelepesPerc;
            Console.WriteLine($"A tanulo erkezese es tavozasa kozott {eltelt / 60} ora {eltelt % 60} perc telt el.");
        }
    }
}
