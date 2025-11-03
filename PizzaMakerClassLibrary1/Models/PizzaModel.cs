// Author: Aalaysha Gibson
// Course: CST-250
// Date: 11/03/2025
// Description: Model class representing a pizza order.

using System;
using System.Collections.Generic;
using System.Drawing;

namespace PizzaMakerClassLibrary.Models
{
    public class PizzaModel
    {
        public string ClientName { get; set; }
        public List<string> Ingredients { get; set; }
        public List<string> StrangeAddOns { get; set; }
        public string CrustType { get; set; }
        public int SauceQuantity { get; set; }
        public int CheeseQuantity { get; set; }
        public DateTime DeliveryTime { get; set; }
        public Color PizzaBoxColor { get; set; }
        public decimal Price { get; set; }

        public PizzaModel()
        {
            ClientName = string.Empty;
            Ingredients = new List<string>();
            StrangeAddOns = new List<string>();
            CrustType = string.Empty;
            SauceQuantity = 0;
            CheeseQuantity = 0;
            DeliveryTime = DateTime.Now;
            PizzaBoxColor = Color.White;
            Price = 15.00m; // base price
        }
    }
}
