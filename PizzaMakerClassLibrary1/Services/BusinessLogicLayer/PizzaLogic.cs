// Author: Aalaysha Gibson
// Course: CST-250
// Date: 11/03/2025
// Description: Business logic layer with pizza validation.

using System.Collections.Generic;
using PizzaMakerClassLibrary.Models;
using PizzaMakerClassLibrary.Services.DataAccessLayer;

namespace PizzaMakerClassLibrary.Services.BusinessLogicLayer
{
    public class PizzaLogic
    {
        private readonly PizzaDAO _pizzaDAO;

        public PizzaLogic()
        {
            _pizzaDAO = new PizzaDAO();
        }

        /// <summary>
        /// Adds a pizza to the order after validating required fields.
        /// </summary>
        public (bool isValid, int count) AddPizzaToOrder(PizzaModel pizza)
        {
            bool isValid = ValidatePizza(pizza);
            int count = 0;

            if (isValid)
            {
                count = _pizzaDAO.AddPizzaToOrder(pizza);
            }

            return (isValid, count);
        }

        /// <summary>
        /// Checks if a pizza is valid based on name, crust, ingredients, and extras.
        /// </summary>
        private bool ValidatePizza(PizzaModel pizza)
        {
            if (pizza == null) return false;
            if (string.IsNullOrWhiteSpace(pizza.ClientName)) return false;
            if (string.IsNullOrWhiteSpace(pizza.CrustType)) return false;
            if (pizza.Ingredients == null || pizza.Ingredients.Count == 0) return false;
            if (pizza.CheeseQuantity <= 0) return false;
            if (pizza.SauceQuantity <= 0) return false;

            return true;
        }

        public List<PizzaModel> GetPizzaOrder() => _pizzaDAO.GetPizzaOrder();

        public bool WriteOrderToFile() => _pizzaDAO.WriteOrderToFile();
    }
}
