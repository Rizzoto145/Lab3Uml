using System;

/*
Lab 3 - UML / C# Console Application
Topics covered:
1) Data Types
2) Methods
3) Class (WineBottle.cs) with properties and methods

Note: the namespace "MyApp" from the classic template was renamed
to "Lab3Uml" to match the project/folder name.
*/
namespace Lab3Uml
{
    internal class Program
    {
        /*
        Main() is the entry point of every C# console application:
        - static: it belongs to the class, no object is needed to call it
        - void: it returns nothing
        - string[] args: optional command-line arguments
        */
        static void Main(string[] args)
        {
            Console.WriteLine("===== LAB 3 : MY WINE CELLAR =====\n");

            // ==================================================
            // PART 1: DATA TYPES
            // ==================================================
            Console.WriteLine("*** Part 1: Data Types ***");

            string cellarName = "Lab3 Cellar";   // text
            char section = 'A';                   // one single character
            int maxBottles = 120;                 // whole number
            double temperature = 12.5;            // decimal number (double precision)
            float humidity = 70.5f;               // decimal number (needs the "f" suffix)
            decimal budget = 1500.75m;            // money/precise decimal (needs the "m" suffix)
            bool isOpen = true;                   // true or false

            Console.WriteLine($"Cellar name : {cellarName} (string)");
            Console.WriteLine($"Section     : {section} (char)");
            Console.WriteLine($"Max bottles : {maxBottles} (int)");
            Console.WriteLine($"Temperature : {temperature} °C (double)");
            Console.WriteLine($"Humidity    : {humidity} % (float)");
            Console.WriteLine($"Budget      : {budget} $ (decimal)");
            Console.WriteLine($"Is open     : {isOpen} (bool)");

            // "var": the compiler infers the type from the value
            var bottlesCount = 3;  // inferred as int
            Console.WriteLine($"bottlesCount is a {bottlesCount.GetType()}");

            // Type conversion (casting)
            int roundedTemperature = (int)temperature;              // explicit cast: 12.5 => 12
            double maxAsDouble = maxBottles;                        // implicit cast: int => double
            int parsedYear = int.Parse("2019");                     // string => int
            Console.WriteLine($"Rounded temperature: {roundedTemperature}, max as double: {maxAsDouble}, parsed year: {parsedYear}");

            // Constant: value cannot be changed later
            const int CurrentYear = 2026;
            Console.WriteLine();

            // ==================================================
            // PART 2: METHODS
            // ==================================================
            Console.WriteLine("*** Part 2: Methods ***");

            SayWelcome();                                   // no parameter, no return
            GreetVisitor("Alex");                           // parameter, no return
            double fahrenheit = CelsiusToFahrenheit(temperature);   // parameter + return value
            Console.WriteLine($"{temperature} °C = {fahrenheit} °F");
            double total = CalculateTotal(25.99, 6);        // 2 parameters + return value
            Console.WriteLine($"Total for 6 bottles at 25.99$: {total}$");
            Console.WriteLine();

            // ==================================================
            // PART 3: CLASS & OBJECTS
            // ==================================================
            Console.WriteLine("*** Part 3: Class WineBottle ***");

            // Object #1 created with the parameterized constructor
            WineBottle bottle1 = new WineBottle("Chateau Margaux", "Margaux", 2015, "Red", 650.00);

            // Object #2 created with the parameterized constructor
            WineBottle bottle2 = new WineBottle("Chablis Premier Cru", "Domaine William Fevre", 2024, "White", 45.50);

            // Object #3 created with the default constructor, then filled with properties
            WineBottle bottle3 = new WineBottle();
            bottle3.Name = "Cotes de Provence";
            bottle3.Winery = "Chateau d'Esclans";
            bottle3.Vintage = 2025;
            bottle3.Color = "Rose";
            bottle3.Price = -10;   // invalid => the setter will set it to 0

            // Calling the methods of each object
            bottle1.DisplayInfo();
            Console.WriteLine($"Age: {bottle1.GetAge(CurrentYear)} years");
            Console.WriteLine($"Ready to drink? {bottle1.IsReadyToDrink(CurrentYear)}");
            bottle1.Open();
            bottle1.Open();   // second call => already opened

            bottle2.DisplayInfo();
            Console.WriteLine($"Age: {bottle2.GetAge(CurrentYear)} years");
            Console.WriteLine($"Ready to drink? {bottle2.IsReadyToDrink(CurrentYear)}");

            bottle3.DisplayInfo();
            Console.WriteLine($"Age: {bottle3.GetAge(CurrentYear)} years");
            Console.WriteLine($"Ready to drink? {bottle3.IsReadyToDrink(CurrentYear)}");

            // Validation demo: a vintage in the future is rejected
            bottle3.Vintage = 2099;

            // bottle1.IsOpened = false;
            // Error: Property or indexer 'WineBottle.IsOpened' cannot be assigned to -- it is read only

            Console.WriteLine("\n===== END OF LAB 3 =====");
        } // Main()

        // ===== Static methods used in Part 2 =====

        // 1) No parameter, no return value
        static void SayWelcome()
        {
            Console.WriteLine("Welcome to my wine cellar application!");
        } // SayWelcome()

        // 2) One parameter, no return value
        static void GreetVisitor(string visitorName)
        {
            Console.WriteLine($"Hello {visitorName}, enjoy your visit!");
        } // GreetVisitor()

        // 3) One parameter, returns a double
        // Formula: F = C * 9 / 5 + 32
        static double CelsiusToFahrenheit(double celsius)
        {
            return celsius * 9 / 5 + 32;
        } // CelsiusToFahrenheit()

        // 4) Two parameters, returns a double (rounded to 2 decimals)
        static double CalculateTotal(double unitPrice, int quantity)
        {
            return Math.Round(unitPrice * quantity, 2);
        } // CalculateTotal()

    } // class
} // namespace
