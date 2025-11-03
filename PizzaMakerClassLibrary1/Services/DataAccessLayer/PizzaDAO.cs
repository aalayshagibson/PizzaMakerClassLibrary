// Author: Aalaysha Gibson
// Course: CST-250
// Date: 11/03/2025
// Description: Handles storage and file writing of pizza orders.

using System;
using System.Collections.Generic;
using System.IO;
using PizzaMakerClassLibrary.Models;

namespace PizzaMakerClassLibrary.Services.DataAccessLayer
{
    public class PizzaDAO
    {
        private readonly List<PizzaModel> _pizzaOrder;

        public PizzaDAO()
        {
            _pizzaOrder = new List<PizzaModel>();
        }

        public int AddPizzaToOrder(PizzaModel newPizza)
        {
            _pizzaOrder.Add(newPizza);
            return _pizzaOrder.Count;
        }

        public List<PizzaModel> GetPizzaOrder()
        {
            return _pizzaOrder;
        }

        public bool WriteOrderToFile()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string dataDir = Path.Combine(baseDir, "App_Data");
            if (!Directory.Exists(dataDir))
                Directory.CreateDirectory(dataDir);

            string filePath = Path.Combine(dataDir, "PizzaOrder.txt");

            try
            {
                using StreamWriter writer = new StreamWriter(filePath, false);
                foreach (var pizza in _pizzaOrder)
                {
                    string ingredients = string.Join(", ", pizza.Ingredients);
                    string addOns = string.Join(", ", pizza.StrangeAddOns);

                    writer.WriteLine(
                        $"Name: {pizza.ClientName} | Crust: {pizza.CrustType} | " +
                        $"Ingredients: {ingredients} | AddOns: {addOns} | " +
                        $"Sauce: {pizza.SauceQuantity}% | Cheese: {pizza.CheeseQuantity}% | " +
                        $"Delivery: {pizza.DeliveryTime:MM/dd/yyyy HH:mm} | " +
                        $"BoxColor: {pizza.PizzaBoxColor.Name} | Total: {pizza.Price:C}");
                }
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}

