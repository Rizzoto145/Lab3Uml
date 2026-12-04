using System;

namespace Lab3Uml
{
    public class WineBottle
    {
        private string name;
        private string winery;
        private int vintage;
        private string color;
        private double price;
        private bool isOpened;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string Winery
        {
            get { return winery; }
            set { winery = value; }
        }

        public int Vintage
        {
            get { return vintage; }
            set
            {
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
        }

        public string Color
        {
            get { return color; }
            set { color = value; }
        }

        public double Price
        {
            get { return price; }
            set
            {
                price = value < 0 ? 0 : value;
            }
        }

        public bool IsOpened
        {
            get { return isOpened; }
        }

        public WineBottle()
        {
            name = "Unknown";
            winery = "Unknown";
            vintage = DateTime.Now.Year;
            color = "Red";
            price = 0.0;
            isOpened = false;
        }

        public WineBottle(string name, string winery, int vintage, string color, double price)
        {
            this.name = name;
            this.winery = winery;
            this.color = color;
            Vintage = vintage;
            Price = price;
            isOpened = false;
        }

        public int GetAge(int currentYear)
        {
            return currentYear - vintage;
        }

        public bool IsReadyToDrink(int currentYear)
        {
            int minimumAge = (color == "Red") ? 3 : 1;
            return GetAge(currentYear) >= minimumAge;
        }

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
        }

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
        }
    }
}
