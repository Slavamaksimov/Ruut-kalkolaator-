using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Tere! See on toa pindala kalkulaator.");
        Console.WriteLine("Kas tuba on kolmnurk, ristkulik või ring?");
        Console.Write("Sisesta kujund: ");
        string kujund = Console.ReadLine().ToLower();

        double pindala = 0;

        if (kujund == "kolmnurk")
        {
            Console.Write("Sisesta alus: ");
            double alus = double.Parse(Console.ReadLine());
            Console.Write("Sisesta kõrgus: ");
            double korgus = double.Parse(Console.ReadLine());
            pindala = (alus * korgus) / 2;
        }
        else if (kujund == "ristkulik")
        {
            Console.Write("Sisesta pikkus: ");
            double pikkus = double.Parse(Console.ReadLine());
            Console.Write("Sisesta laius: ");
            double laius = double.Parse(Console.ReadLine());
            pindala = pikkus * laius;
        }
        else if (kujund == "ring")
        {
            Console.Write("Sisesta raadius: ");
            double r = double.Parse(Console.ReadLine());
            double pi = Math.PI;
            pindala = pi * r * r;
        }
        else
        {
            Console.WriteLine("Tundmatu kujund!");
            return;
        }

        Console.WriteLine("Pindala on: " + pindala);
    }
}