// Author: Aalaysha Gibson
// Course: CST-250
// Date: 11/03/2025
// Description: Handles Pizza Maker form logic including pizza creation, pricing, and validation.

using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PizzaMakerClassLibrary.Models;
using PizzaMakerClassLibrary.Services.BusinessLogicLayer;

namespace PizzaMaker
{
    public partial class FrmPizzaMaker : Form
    {
        private PizzaModel _pizza;
        private PizzaLogic _pizzaLogic;

        public FrmPizzaMaker()
        {
            InitializeComponent();

            _pizza = new PizzaModel
            {
                Ingredients = new System.Collections.Generic.List<string>(),
                StrangeAddOns = new System.Collections.Generic.List<string>()
            };

            _pizzaLogic = new PizzaLogic();

            // Disable buttons until name is entered
            btnCreatePizza.Enabled = false;
            btnResetForm.Enabled = false;
            btnSeeFullOrder.Enabled = false;

            // Let scrollbars actually reach 100
            hsbSauce.Maximum = 100 + hsbSauce.LargeChange - 1;
            hsbCheese.Maximum = 100 + hsbCheese.LargeChange - 1;

            UpdatePrice();
        }

        private void EnablePizzaCreation()
        {
            btnCreatePizza.Enabled = true;
            btnResetForm.Enabled = true;
        }

        // Fires when user leaves the name box
        private void TxtNameLeaveEH(object? sender, EventArgs e)
        {
            _pizza.ClientName = (txtName.Text ?? string.Empty).Trim();

            if (!string.IsNullOrEmpty(_pizza.ClientName))
            {
                EnablePizzaCreation();
            }
        }

        // Recalculates label + model
        private void UpdatePrice()
        {
            decimal total = 15.00m; // Base price
            total += _pizza.Ingredients.Count * 0.50m;
            total += _pizza.StrangeAddOns.Count * 0.50m;

            if (_pizza.CrustType == "Gluten Free")
            {
                total += 1.00m;
            }

            _pizza.Price = total;
            lblPizzaPrice!.Text = "$" + total.ToString("F2");
        }

        // One handler for all ingredient checkboxes
        private void ChbIngredientCheckedChangedEH(object? sender, EventArgs e)
        {
            CheckBox? chb = sender as CheckBox;
            if (chb == null) return;

            string ingredient = chb.Text;

            if (chb.Checked)
            {
                if (!_pizza.Ingredients.Contains(ingredient))
                    _pizza.Ingredients.Add(ingredient);
            }
            else
            {
                _pizza.Ingredients.Remove(ingredient);
            }

            UpdatePrice();
        }

        private void LsbStrangeAddOnsSelectedIndexChangedEH(object? sender, EventArgs e)
        {
            _pizza.StrangeAddOns = lsbStrangeAddOns!
                .SelectedItems
                .Cast<string>()
                .ToList();

            UpdatePrice();
        }

        // One handler for all crust radio buttons
        private void RdoCrustCheckedChangedEH(object? sender, EventArgs e)
        {
            RadioButton? rdo = sender as RadioButton;
            if (rdo == null) return;
            if (!rdo.Checked) return;

            _pizza.CrustType = rdo.Text;
            UpdatePrice();
        }

        // One handler for both scrollbars
        private void HsbExtraGoodiesValueChangedEH(object? sender, EventArgs e)
        {
            HScrollBar? bar = sender as HScrollBar;
            if (bar == null) return;

            if (bar.Name == "hsbSauce")
            {
                _pizza.SauceQuantity = bar.Value;
                lblSauce!.Text = bar.Value.ToString();
            }
            else if (bar.Name == "hsbCheese")
            {
                _pizza.CheeseQuantity = bar.Value;
                lblCheese!.Text = bar.Value.ToString();
            }
        }

        private void DtpDeliveryTimeValueChangedEH(object? sender, EventArgs e)
        {
            _pizza.DeliveryTime = dtpDeliveryTime!.Value;
        }

        private void PicPizzaBoxColorClickEH(object? sender, EventArgs e)
        {
            // Classic using block for compatibility
            using (ColorDialog picker = new ColorDialog())
            {
                DialogResult result = picker.ShowDialog();
                if (result == DialogResult.OK)
                {
                    _pizza.PizzaBoxColor = picker.Color;
                    picPizzaBoxColor!.BackColor = picker.Color;
                }
            }
        }

        private void BtnResetFormClickEH(object? sender, EventArgs e)
        {
            ResetForm();
        }

        private void ResetForm()
        {
            // Start a fresh pizza
            _pizza = new PizzaModel
            {
                Ingredients = new System.Collections.Generic.List<string>(),
                StrangeAddOns = new System.Collections.Generic.List<string>()
            };

            // Reset all controls on the form
            ResetControls(this);

            // Show base price again
            UpdatePrice();

            // User must re-enter name
            btnCreatePizza.Enabled = false;
            btnResetForm.Enabled = false;
        }

        // Recursive reset for all controls
        private void ResetControls(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is TextBox)
                {
                    ((TextBox)ctrl).Clear();
                }
                else if (ctrl is CheckBox)
                {
                    ((CheckBox)ctrl).Checked = false;
                }
                else if (ctrl is RadioButton)
                {
                    ((RadioButton)ctrl).Checked = false;
                }
                else if (ctrl is ListBox)
                {
                    ((ListBox)ctrl).ClearSelected();
                }
                else if (ctrl is HScrollBar)
                {
                    ((HScrollBar)ctrl).Value = 0;
                }
                else if (ctrl is DateTimePicker)
                {
                    ((DateTimePicker)ctrl).Value = DateTime.Now;
                }
                else if (ctrl is PictureBox)
                {
                    ((PictureBox)ctrl).BackColor = Color.White;
                }
                else if (ctrl is Label)
                {
                    Label lbl = (Label)ctrl;
                    if (lbl.Name == "lblSauce" || lbl.Name == "lblCheese")
                    {
                        lbl.Text = "00";
                    }
                    else if (lbl.Name == "lblPizzaPrice")
                    {
                        lbl.Text = "$0.00";
                    }
                }

                // Recurse for containers like group boxes
                if (ctrl.HasChildren)
                {
                    ResetControls(ctrl);
                }
            }
        }

        private void BtnCreatePizzaClickEH(object? sender, EventArgs e)
        {
            var result = _pizzaLogic.AddPizzaToOrder(_pizza);
            bool isValid = result.isValid;
            int count = result.count;

            if (isValid)
            {
                btnSeeFullOrder.Enabled = true;

                MessageBox.Show(
                    "Pizza #" + count + " added to order.",
                    "Added",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ResetForm();
            }
            else
            {
                MessageBox.Show(
                    "Invalid pizza! Make sure you entered a name, picked a crust, selected at least one ingredient, and set sauce/cheese above 0.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BtnSeeFullOrderClickEH(object? sender, EventArgs e)
        {
            var pizzas = _pizzaLogic.GetPizzaOrder();

            FrmOrderDetails frm = new FrmOrderDetails(pizzas, _pizzaLogic);
            frm.DisplayPizzas();
            frm.ShowDialog();
            frm.Dispose(); // Ensure cleanup
        }
    }
}
