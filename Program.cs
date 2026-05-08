using System;
namespace ConsoleApp19
{
    

    class Program
    {
        static void Main()
        {
            // Liczba dni
            int liczbaDni = 7;

            // Tablica wydatków
            double[] wydatki = new double[liczbaDni];

            // Dodatkowa tablica kategorii (dla chętnych)
            string[] kategorie = new string[liczbaDni];

            double suma = 0;

            // Pobieranie danych od użytkownika
            for (int i = 0; i < liczbaDni; i++)
            {
                Console.Write($"Podaj wydatek dla dnia {i + 1}: ");
                wydatki[i] = Convert.ToDouble(Console.ReadLine());

                Console.Write("Podaj kategorię wydatku: ");
                kategorie[i] = Console.ReadLine();

                suma += wydatki[i];
            }

            // Obliczanie średniej
            double srednia = suma / liczbaDni;

            Console.WriteLine("\n--- Lista wydatków ---");

            int numerDnia = 1;

            // Wypisywanie wydatków za pomocą foreach
            foreach (double wydatek in wydatki)
            {
                Console.WriteLine($"Dzień {numerDnia}: {wydatek} zł, kategoria: {kategorie[numerDnia - 1]}");
                numerDnia++;
            }

            // Wyświetlenie sumy i średniej
            Console.WriteLine($"\nCałkowite wydatki: {suma} zł");
            Console.WriteLine($"Średni dzienny wydatek: {srednia:F2} zł");

            // Sprawdzanie wydatków większych od średniej
            int licznikWiekszych = 0;

            Console.WriteLine("\nDni z wydatkami większymi niż średnia:");

            for (int i = 0; i < liczbaDni; i++)
            {
                if (wydatki[i] > srednia)
                {
                    Console.WriteLine($"Dzień {i + 1}: {wydatki[i]} zł");
                    licznikWiekszych++;
                }
            }

            Console.WriteLine($"\nLiczba dni z wydatkami większymi od średniej: {licznikWiekszych}");

            // Komunikat o wysokich wydatkach
            if (suma > 1000)
            {
                Console.WriteLine("\nUwaga: wysokie wydatki!");
            }
            else
            {
                Console.WriteLine("\nWydatki w normie.");
            }

            // Znalezienie największego wydatku
            double maxWydatek = wydatki[0];
            int dzienMax = 0;

            for (int i = 1; i < liczbaDni; i++)
            {
                if (wydatki[i] > maxWydatek)
                {
                    maxWydatek = wydatki[i];
                    dzienMax = i;
                }
            }

            Console.WriteLine($"\nNajwiększy wydatek:");
            Console.WriteLine($"Dzień {dzienMax + 1}: {maxWydatek} zł");
        }
    }
}
