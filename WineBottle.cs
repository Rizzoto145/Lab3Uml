using System;

namespace Lab3Uml
{
    /*
    Class: WineBottle
    -----------------
    A class is a blueprint (template) used to create objects.
    Each WineBottle object represents one bottle stored in a wine cellar.

    UML overview:
    +---------------------------------------------+
    |                 WineBottle                  |
    +---------------------------------------------+
    | - name : string                             |
    | - winery : string                           |
    | - vintage : int                             |
    | - color : string                            |
    | - price : double                            |
    | - isOpened : bool                           |
    +---------------------------------------------+
    | + Name : string        {get; set;}          |
    | + Winery : string      {get; set;}          |
    | + Vintage : int        {get; set;}          |
    | + Color : string       {get; set;}          |
    | + Price : double       {get; set;}          |
    | + IsOpened : bool      {get;}               |
    +---------------------------------------------+
    | + WineBottle()                              |
    | + WineBottle(name, winery, vintage,         |
    |              color, price)                  |
    | + GetAge(currentYear : int) : int           |
    | + IsReadyToDrink(currentYear : int) : bool  |
    | + Open() : void                             |
    | + DisplayInfo() : void                      |
    +---------------------------------------------+
    */
    public class WineBottle
    {
        // ===== Fields (private => encapsulation) =====
        private string name;
        private string winery;
        private int vintage;
        private string color;
        private double price;
        private bool isOpened;

        // ===== Properties =====
        // A property gives controlled access to a private field (get / set)
        public string Name
        {
            get { return name; }
            set { name = value; }
        } // Name

        public string Winery
        {
            get { return winery; }
            set { winery = value; }
        } // Winery

        public int Vintage
        {
            get { return vintage; }
            set
            {
                // Validation: a vintage cannot be before 1900 or in the future
                if (value >= 1900 && value <= DateTime.Now.Year)
                {
                    vintage = value;
                }
                else
                {
                    Console.WriteLine($"Invalid vintage ({value}), set to {DateTime.Now.Year}.");
                    vintage = DateTime.Now.Year;
                }
            }
        } // Vintage

        public string Color
        {
            get { return color; }
            set { color = value; }
        } // Color

        public double Price
        {
            get { return price; }
            set
            {
                // Validation: a price cannot be negative
                price = value < 0 ? 0 : value;
            }
        } // Price

        // Read-only property: can only be changed from inside the class (by Open())
        public bool IsOpened
        {
            get { return isOpened; }
        } // IsOpened

        // ===== Constructors =====
        /*
        A constructor is a special method:
        - It has the same name as the class
        - It has no return type (not even void)
        - It runs automatically when we create an object with "new"
        */

        // 1) Default constructor (no parameters)
        public WineBottle()
        {
            name = "Unknown";
            winery = "Unknown";
            vintage = DateTime.Now.Year;
            color = "Red";
            price = 0.0;
            isOpened = false;
        } // WineBottle()

        // 2) Parameterized constructor
        // We use the properties (not the fields) so the validation rules apply
        public WineBottle(string name, string winery, int vintage, string color, double price)
        {
            this.name = name;     // "this" refers to the current object
            this.winery = winery;
            this.color = color;
            Vintage = vintage;    // goes through the validation in the setter
            Price = price;        // goes through the validation in the setter
            isOpened = false;
        } // WineBottle(...)

        // ===== Methods =====

        // Method with a parameter AND a return value
        public int GetAge(int currentYear)
        {
            return currentYear - vintage;
        } // GetAge()

        // Method that reuses another method of the same class
        // Rule (simplified): red wines need 3+ years, other wines 1+ year
        public bool IsReadyToDrink(int currentYear)
        {
            int minimumAge = (color == "Red") ? 3 : 1;
            return GetAge(currentYear) >= minimumAge;
        } // IsReadyToDrink()

        // Method with no parameter and no return value (void): changes the object state
        public void Open()
        {
            if (isOpened)
            {
                Console.WriteLine($"\"{name}\" is already opened!");
            }
            else
            {
                isOpened = true;
                Console.WriteLine($"Pop! \"{name}\" is now opened. Cheers!");
            }
        } // Open()

        // Method that prints all the information of the object
        public void DisplayInfo()
        {
            Console.WriteLine("----------------------------------");
            Console.WriteLine($"Name    : {name}");
            Console.WriteLine($"Winery  : {winery}");
            Console.WriteLine($"Vintage : {vintage}");
            Console.WriteLine($"Color   : {color}");
            Console.WriteLine($"Price   : {price:C}");
            Console.WriteLine($"Opened  : {(isOpened ? "Yes" : "No")}");
            Console.WriteLine("----------------------------------");
        } // DisplayInfo()

    } // class
} // namespace
