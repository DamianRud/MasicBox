using System;
using System.Collections.Generic;

namespace MusicBox
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== MusicBox — uue artisti lisamine ===\n");

            List<Artist> platvorm = new List<Artist>();

            // Заранее добавляем готовых артистов
            platvorm.Add(new SoloArtist("Taylor", 33, 85000000, "pop"));
            platvorm.Add(new Bandiliige("Jüri", 28, 4000000, "Metallica", 4));
            platvorm.Add(new Podcaster("Karin", 41, 120000, 95));
            platvorm.Add(new DJ("DJ Mart", 26, 300000, "Pioneer DDJ-1000"));

            // Спрашиваем сколько артистов хочет добавить
            int kogus = 0;
            Console.Write("Mitu artisti soovid lisada? ");
            string kogusStr = Console.ReadLine();
            while (!int.TryParse(kogusStr, out kogus) || kogus < 1)
            {
                Console.WriteLine("  Viga! Sisesta positiivne arv:");
                kogusStr = Console.ReadLine();
            }

            // Цикл — повторяется столько раз сколько ввёл пользователь
            for (int i = 1; i <= kogus; i++)
            {
                Console.WriteLine($"\n--- Artist {i} ---");

                Console.Write("Sisesta artisti nimi: ");
                string nimi = Console.ReadLine();

                int vanus = 0;
                Console.Write("Sisesta vanus: ");
                string vanusStr = Console.ReadLine();
                while (!int.TryParse(vanusStr, out vanus) || vanus < 0 || vanus > 120)
                {
                    Console.WriteLine("  Viga! Sisesta korrektne vanus (0–120):");
                    vanusStr = Console.ReadLine();
                }

                int kuulajaid = 0;
                Console.Write("Sisesta kuulajate arv: ");
                string kuulStr = Console.ReadLine();
                while (!int.TryParse(kuulStr, out kuulajaid) || kuulajaid < 0)
                {
                    Console.WriteLine("  Viga! Kuulajate arv ei saa olla negatiivne:");
                    kuulStr = Console.ReadLine();
                }

                Console.Write("Sisesta žanr: ");
                string zanr = Console.ReadLine();

                SoloArtist uus = new SoloArtist(nimi, vanus, kuulajaid, zanr);
                uus.Avalda("Minu esimene lugu");
                platvorm.Add(uus);
            }

            // Выводим всех артистов
            Console.WriteLine("\n=== Platvormi artistid ===\n");
            foreach (Artist a in platvorm)
            {
                a.TutvustaEnd();
                a.ArvutaStatistika();
                a.TeenaTulu();
                Console.WriteLine();
            }

            // Тест валидации
            Console.WriteLine("=== Valideerimise test ===\n");
            try
            {
                Artist vigane = new SoloArtist("Test", -5, 100, "rock");
            }
            catch (Exception e)
            {
                Console.WriteLine("  Püütud viga: " + e.Message);
            }
            try
            {
                Artist vigane2 = new SoloArtist("Test2", 25, -999, "jazz");
            }
            catch (Exception e)
            {
                Console.WriteLine("  Püütud viga: " + e.Message);
            }

            Console.WriteLine("\nProgramm lõpetatud. Vajuta Enter...");
            Console.ReadLine();
        }
    }
}