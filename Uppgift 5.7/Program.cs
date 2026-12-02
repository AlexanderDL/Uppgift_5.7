using System;

namespace Uppgift_5._7
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] länder =
            {
                "Kina",
                "Indien",
                "USA",
                "Indonesien",
                "Pakistan"
            };

            for (int i = 0; i < länder.Length; i++)
            {
                Console.WriteLine((i + 1) + ". " + länder[i]);
            }

            Console.WriteLine("Skriv numren på länderna du vill visa igen:");
            string text = Console.ReadLine();

            string[] val = text.Split(' ');

            foreach (string nummer in val)
            {
                int index = int.Parse(nummer) - 1;

                if (index >= 0 && index < länder.Length)
                {
                    Console.WriteLine((index + 1) + ". " + länder[index]);
                }
            }
        }
    }
}