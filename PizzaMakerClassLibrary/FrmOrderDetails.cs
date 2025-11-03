// Author: Aalaysha Gibson
// Course: CST-250
// Date: 11/03/2025
// Description: Displays order details and saves or returns.

using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using PizzaMakerClassLibrary.Models;
using PizzaMakerClassLibrary.Services.BusinessLogicLayer;

namespace PizzaMaker
{
    public partial class FrmOrderDetails : Form
    {
        private readonly List<PizzaModel> _pizzaOrders;
        private readonly PizzaLogic _pizzaLogic;

        public FrmOrderDetails(List<PizzaModel> pizzaOrders, PizzaLogic pizzaLogic)
        {
            InitializeComponent();
            _pizzaOrders = pizzaOrders;
            _pizzaLogic = pizzaLogic;
        }

        /// <summary>
        /// Fills the label with a formatted list of pizzas.
        /// </summary>
        public void DisplayPizzas()
        {
            lblOrderDetails.Text = string.Empty;

            if (_pizzaOrders == null || _pizzaOrders.Count == 0)
            {
                lblOrderDetails.Text = "No pizzas in order.";
                return;
            }

            StringBuilder sb = new StringBuilder();
            int count = 1;

            foreach (PizzaModel p in _pizzaOrders)
            {
                sb.AppendLine($"Pizza #{count++}");
                sb.AppendLine($"Name: {p.ClientName}");
                sb.AppendLine($"Crust: {p.CrustType}");
                sb.AppendLine($"Ingredients: {string.Join(", ", p.Ingredients)}");
                sb.AppendLine($"Add Ons: {string.Join(", ", p.StrangeAddOns)}");
                sb.AppendLine($"Sauce: {p.SauceQuantity}% | Cheese: {p.CheeseQuantity}%");
                sb.AppendLine($"Delivery: {p.DeliveryTime:MM/dd/yyyy HH:mm}");
                sb.AppendLine($"Box Color: {p.PizzaBoxColor.Name}");
                sb.AppendLine($"Price: {p.Price:C}");
                sb.AppendLine(new string('-', 50));
            }

            lblOrderDetails.Text = sb.ToString();
        }

        /// <summary>
        /// Saves the current order to a text file using the BLL.
        /// </summary>
        private void BtnSaveOrderClickEH(object sender, EventArgs e)
        {
            bool saved = _pizzaLogic.WriteOrderToFile();

            if (saved)
            {
                MessageBox.Show("Order saved successfully.", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Failed to save order.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Closes this form and returns to the Pizza Maker form.
        /// </summary>
        private void BtnBackClickEH(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
 
