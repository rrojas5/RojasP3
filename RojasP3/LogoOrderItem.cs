// =======================================================
// Name: Randall Rojas
// Email: rrojas5@student.cnm.edu
// File: LogoOrderItem.cs
// Assignment: RojasP3
// Purpose: Represents a logo store order item and calculates
// the total order price.
// =======================================================

namespace RojasP3
{
    internal class LogoOrderItem
    {
        // Fields
        private bool hasLogo;
        private string itemType;
        private int numColors;
        private int numItems;
        private string itemText;

        // Auto Property
        public int ItemID { get; set; }

        // Read-only property
        public decimal TotalPrice { get; private set; }

        // Properties with backing fields will go here
        public bool HasLogo
        {
            get { return hasLogo; }
            set
            {
                hasLogo = value;
                Calc();
            }
        }

        public string ItemType
        {
            get { return itemType; }
            set
            {
                itemType = value;
                Calc();
            }
        }

        public int NumColors
        {
            get { return numColors; }
            set
            {
                numColors = value;
                Calc();
            }
        }

        public int NumItems
        {
            get { return numItems; }
            set
            {
                numItems = value;
                Calc();
            }
        }

        public string ItemText
        {
            get { return itemText; }
            set
            {
                itemText = value;
                Calc();
            }
        }
        // Constructors will go here
        // Full constructor
        public LogoOrderItem(int id, string type, int colors, int items, bool logo, string text)
        {
            ItemID = id;
            ItemType = type;
            NumColors = colors;
            NumItems = items;
            HasLogo = logo;
            ItemText = text;
        }

        // Two-parameter constructor
        public LogoOrderItem(string text, bool logo)
            : this(-1, "mug", 0, 0, logo, text)
        {
        }

        // Parameterless constructor
        public LogoOrderItem()
            : this(-1, "mug", 0, 0, false, "")
        {
        }
        // Calc method will go here
        private void Calc()
        {
            decimal basePrice = 0m;

            if (ItemType == "pen")
            {
                basePrice = 1.00m;
            }
            else if (ItemType == "mug")
            {
                basePrice = 3.50m;
            }
            else if (ItemType == "usb")
            {
                basePrice = 4.00m;
            }

            decimal logoPrice = 0m;

            if (HasLogo)
            {
                logoPrice = 0.10m + (0.03m * NumColors);
            }

            decimal textPrice = 0m;

            if (!string.IsNullOrWhiteSpace(ItemText))
            {
                textPrice = 0.05m;
            }

            TotalPrice = (basePrice + logoPrice + textPrice) * NumItems;
        }

        // GetOrderSummary method will go here
        public string GetOrderSummary()
        {
            string logoDescription;

            if (HasLogo)
            {
                logoDescription = NumColors + " color logo";
            }
            else
            {
                logoDescription = "no graphic logo";
            }

            return "Order num " + ItemID + ": "
                + NumItems + " " + ItemType + "(s) with "
                + logoDescription
                + " with the following text: " + ItemText
                + " Price: " + TotalPrice.ToString("C");
        }
    }
}