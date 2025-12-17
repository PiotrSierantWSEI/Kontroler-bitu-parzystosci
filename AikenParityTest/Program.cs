/* 5 wejść binarnych (a,b,c,d,p) => każde 0 lub 1 => 2⁵ = 32 testy */
using System;
using System.Collections.Generic;

class Program
{
    // jeśli liczba jedynek w a,b,c,d jest parzysta => p=1, inaczej p=0.
    static bool ParityOk(bool a, bool b, bool c, bool d, bool p)
    {
        return a ^ b ^ c ^ d ^ p;
    }

    // Sprawdzenie czy a,b,c,d to dopuszczalny kod Aikena (2421) dla cyfr 0-9.
    static bool ValidAiken(bool a, bool b, bool c, bool d)
    {
        bool V0 = (!a) && !(b && (c || d));
        bool V1 = a && (b || (c && d));
        return V0 || V1;
    }

    // poprawny Aiken AND poprawna parzystość
    static bool Controller(bool a, bool b, bool c, bool d, bool p)
    {
        return ValidAiken(a, b, c, d) && ParityOk(a, b, c, d, p);
    }

    static void Main()
    {
        // 10 dopuszczalnych słów kodowych (a b c d p) -> wynik powinien być 1 (Z tabeli)
        var ok = new HashSet<string>
        {
            "00001", // 0
            "00010", // 1
            "00100", // 2
            "00111", // 3
            "01000", // 4
            "10110", // 5
            "11001", // 6
            "11010", // 7
            "11100", // 8
            "11111"  // 9
        };

        int total = 0;
        int passed = 0;

        Console.WriteLine("Test wszystkich kombinacji 2^5 = 32:\n");

        for (int x = 0; x < 32; x++)
        {
            bool a = (x & 16) != 0;
            bool b = (x & 8) != 0;
            bool c = (x & 4) != 0;
            bool d = (x & 2) != 0;
            bool p = (x & 1) != 0;

            string bits = $"{(a ? 1 : 0)}{(b ? 1 : 0)}{(c ? 1 : 0)}{(d ? 1 : 0)}{(p ? 1 : 0)}";

            bool expected = ok.Contains(bits);
            bool got = Controller(a, b, c, d, p);

            total++;

            if (expected == got)
            {
                passed++;
            }
            else
            {
                Console.WriteLine($"BLAD: {bits}  expected={(expected ? 1 : 0)}  got={(got ? 1 : 0)}");
            }
        }

        Console.WriteLine($"\nWynik: {passed}/{total} testow OK.");
        Console.WriteLine(passed == total ? "Wszystkie testy przeszly poprawnie." : "Sa bledy - sprawdz uklad/funkcje.");
    }
}
