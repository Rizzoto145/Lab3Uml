using System;

namespace Lab3Uml
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== LAB 3 : MY WINE CELLAR =====\n");

            Console.WriteLine("*** Part 1: Data Types ***");

            string cellarName = "Lab3 Cellar";
            char section = 'A';
            int maxBottles = 120;
            double temperature = 12.5;
            float humidity = 70.5f;
            decimal budget = 1500.75m;
            bool isOpen = true;

            Console.WriteLine($"Cellar name : {cellarName} (string)");
            Console.WriteLine($"Section     : {section} (char)");
            Console.WriteLine($"Max bottles : {maxBottles} (int)");
            Console.WriteLine($"Temperature : {temperature} °C (double)");
            Console.WriteLine($"Humidity    : {humidity} % (float)");
            Console.WriteLine($"Budget      : {budget} $ (decimal)");
            Console.WriteLine($"Is open     : {isOpen} (bool)");

            var bottlesCount = 3;
            Console.WriteLine($"bottlesCount is a {bottlesCount.GetType()}");

            int roundedTemperature = (int)temperature;
            double maxAsDouble = maxBottles;
            int parsedYear = int.Parse("2019");
            Console.WriteLine($"Rounded temperature: {roundedTemperature}, max as double: {maxAsDouble}, parsed year: {parsedYear}");

            const int CurrentYear = 2026;
            Console.WriteLine();

            Console.WriteLine("*** Part 2: Methods ***");

            SayWelcome();
            GreetVisitor("Alex");
            double fahrenheit = CelsiusToFahrenheit(temperature);
            Console.WriteLine($"{temperature} °C = {fahrenheit} °F");
            double total = CalculateTotal(25.99, 6);
            Console.WriteLine($"Total for 6 bottles at 25.99$: {total}$");
            Console.WriteLine();

            Console.WriteLine("*** Part 3: Class WineBottle ***");

            WineBottle bottle1 = new WineBottle("Chateau Margaux", "Margaux", 2015, "Red", 650.00);

            WineBottle bottle2 = new WineBottle("Chablis Premier Cru", "Domaine William Fevre", 2024, "White", 45.50);

            WineBottle bottle3 = new WineBottle();
            bottle3.Name = "Cotes de Provence";
            bottle3.Winery = "Chateau d'Esclans";
            bottle3.Vintage = 2025;
            bottle3.Color = "Rose";
            bottle3.Price = -10;

            bottle1.DisplayInfo();
            Console.WriteLine($"Age: {bottle1.GetAge(CurrentYear)} years");
            Console.WriteLine($"Ready to drink? {bottle1.IsReadyToDrink(CurrentYear)}");
            bottle1.Open();
            bottle1.Open();

            bottle2.DisplayInfo();
            Console.WriteLine($"Age: {bottle2.GetAge(CurrentYear)} years");
            Console.WriteLine($"Ready to drink? {bottle2.IsReadyToDrink(CurrentYear)}");

            bottle3.DisplayInfo();
            Console.WriteLine($"Age: {bottle3.GetAge(CurrentYear)} years");
            Console.WriteLine($"Ready to drink? {bottle3.IsReadyToDrink(CurrentYear)}");

            bottle3.Vintage = 2099;

            Console.WriteLine("\n===== END OF LAB 3 =====");
        }

        static void SayWelcome()
        {
            Console.WriteLine("Welcome to my wine cellar application!");
        }

        static void GreetVisitor(string visitorName)
        {
            Console.WriteLine($"Hello {visitorName}, enjoy your visit!");
        }

        static double CelsiusToFahrenheit(double celsius)
        {
            return celsius * 9 / 5 + 32;
        }

        static double CalculateTotal(double unitPrice, int quantity)
        {
            return Math.Round(unitPrice * quantity, 2);
        }
    }
}
