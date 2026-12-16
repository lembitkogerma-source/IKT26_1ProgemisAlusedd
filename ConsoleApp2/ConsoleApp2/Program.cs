using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("1 - Püramiid\n2 - Ristkülik\n3 - Ruut\n4 - Trapets");
        Console.Write("Valik: ");
        string valik = Console.ReadLine() ?? "";

        if (valik == "1") Pyramiid();
        else if (valik == "2") Ristkylik();
        else if (valik == "3") Ruut();
        else if (valik == "4") Trapets();
        else Console.WriteLine("Vale valik.");
    }

    static void Pyramiid()
    {
        Console.Write("Kõrgus (joonistamiseks): ");
        int hJoonis = int.Parse(Console.ReadLine()!);
        for (int i = 1; i <= hJoonis; i++)
            Console.WriteLine(new string(' ', hJoonis - i) + new string('*', 2 * i - 1));

        Console.Write("a, b, c, h (arvutusteks): ");
        double a = double.Parse(Console.ReadLine()!);
        double b = double.Parse(Console.ReadLine()!);
        double c = double.Parse(Console.ReadLine()!);
        double h = double.Parse(Console.ReadLine()!);

        Console.WriteLine($"P = {a + b + c}, S = {a * a + 2 * a * h}");
    }

    static void Ristkylik()
    {
        Console.Write("Laius ja kõrgus: ");
        int a = int.Parse(Console.ReadLine()!);
        int b = int.Parse(Console.ReadLine()!);

        for (int i = 0; i < b; i++)
            Console.WriteLine(new string('*', a));

        Console.WriteLine($"S = {a * b}, P = {2 * (a + b)}");
    }

    static void Ruut()
    {
        Console.Write("Külg a: ");
        int a = int.Parse(Console.ReadLine()!);

        for (int i = 0; i < a; i++)
            Console.WriteLine(new string('*', a));

        Console.WriteLine($"S = {a * a}, P = {4 * a}");
    }

    static void Trapets()
    {
        Console.Write("alus1, alus2, kõrgus: ");
        double alus1 = double.Parse(Console.ReadLine()!);
        double alus2 = double.Parse(Console.ReadLine()!);
        double korgus = double.Parse(Console.ReadLine()!);

        Console.Write("Küljed a, b, c, d: ");
        double a = double.Parse(Console.ReadLine()!);
        double b = double.Parse(Console.ReadLine()!);
        double c = double.Parse(Console.ReadLine()!);
        double d = double.Parse(Console.ReadLine()!);

        double pindala = ((alus1 + alus2) * korgus) / 2;
        double ymbermoot = a + b + c + d;
        Console.WriteLine($"S = {pindala}, P = {ymbermoot}");
    }
}