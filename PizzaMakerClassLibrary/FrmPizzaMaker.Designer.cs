namespace PizzaMaker
{
    partial class FrmPizzaMaker
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.GroupBox grpIngredients;
        private System.Windows.Forms.CheckBox chbPepperoni;
        private System.Windows.Forms.CheckBox chbBacon;
        private System.Windows.Forms.CheckBox chbOlives;
        private System.Windows.Forms.CheckBox chbMushrooms;
        private System.Windows.Forms.CheckBox chbPineapple;
        private System.Windows.Forms.CheckBox chbSausage;
        private System.Windows.Forms.CheckBox chbPeppers;
        private System.Windows.Forms.CheckBox chbTomatoes;
        private System.Windows.Forms.Label lblStrangeAddOns;
        private System.Windows.Forms.ListBox lsbStrangeAddOns;
        private System.Windows.Forms.GroupBox grpCrust;
        private System.Windows.Forms.RadioButton rdoThinCrust;
        private System.Windows.Forms.RadioButton rdoDeepDish;
        private System.Windows.Forms.RadioButton rdoStuffedCrust;
        private System.Windows.Forms.RadioButton rdoGlutenFree;
        private System.Windows.Forms.GroupBox grpExtraGoodies;
        private System.Windows.Forms.HScrollBar hsbSauce;
        private System.Windows.Forms.HScrollBar hsbCheese;
        private System.Windows.Forms.Label lblSauceText;
        private System.Windows.Forms.Label lblCheeseText;
        private System.Windows.Forms.Label lblSauce;
        private System.Windows.Forms.Label lblCheese;
        private System.Windows.Forms.Label lblDeliveryTime;
        private System.Windows.Forms.DateTimePicker dtpDeliveryTime;
        private System.Windows.Forms.Label lblPizzaBoxColor;
        private System.Windows.Forms.PictureBox picPizzaBoxColor;
        private System.Windows.Forms.Label lblPizzaPriceText;
        private System.Windows.Forms.Label lblPizzaPrice;
        private System.Windows.Forms.Button btnCreatePizza;
        private System.Windows.Forms.Button btnResetForm;
        private System.Windows.Forms.Button btnSeeFullOrder;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.grpIngredients = new System.Windows.Forms.GroupBox();
            this.chbTomatoes = new System.Windows.Forms.CheckBox();
            this.chbPeppers = new System.Windows.Forms.CheckBox();
            this.chbSausage = new System.Windows.Forms.CheckBox();
            this.chbPineapple = new System.Windows.Forms.CheckBox();
            this.chbMushrooms = new System.Windows.Forms.CheckBox();
            this.chbOlives = new System.Windows.Forms.CheckBox();
            this.chbBacon = new System.Windows.Forms.CheckBox();
            this.chbPepperoni = new System.Windows.Forms.CheckBox();
            this.lblStrangeAddOns = new System.Windows.Forms.Label();
            this.lsbStrangeAddOns = new System.Windows.Forms.ListBox();
            this.grpCrust = new System.Windows.Forms.GroupBox();
            this.rdoGlutenFree = new System.Windows.Forms.RadioButton();
            this.rdoStuffedCrust = new System.Windows.Forms.RadioButton();
            this.rdoDeepDish = new System.Windows.Forms.RadioButton();
            this.rdoThinCrust = new System.Windows.Forms.RadioButton();
            this.grpExtraGoodies = new System.Windows.Forms.GroupBox();
            this.lblCheese = new System.Windows.Forms.Label();
            this.lblSauce = new System.Windows.Forms.Label();
            this.lblCheeseText = new System.Windows.Forms.Label();
            this.lblSauceText = new System.Windows.Forms.Label();
            this.hsbCheese = new System.Windows.Forms.HScrollBar();
            this.hsbSauce = new System.Windows.Forms.HScrollBar();
            this.lblDeliveryTime = new System.Windows.Forms.Label();
            this.dtpDeliveryTime = new System.Windows.Forms.DateTimePicker();
            this.lblPizzaBoxColor = new System.Windows.Forms.Label();
            this.picPizzaBoxColor = new System.Windows.Forms.PictureBox();
            this.lblPizzaPriceText = new System.Windows.Forms.Label();
            this.lblPizzaPrice = new System.Windows.Forms.Label();
            this.btnCreatePizza = new System.Windows.Forms.Button();
            this.btnResetForm = new System.Windows.Forms.Button();
            this.btnSeeFullOrder = new System.Windows.Forms.Button();
            this.grpIngredients.SuspendLayout();
            this.grpCrust.SuspendLayout();
            this.grpExtraGoodies.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPizzaBoxColor)).BeginInit();
            this.SuspendLayout();
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(14, 16);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(52, 20);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Name:";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(72, 13);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(218, 27);
            this.txtName.TabIndex = 1;
            this.txtName.Leave += new System.EventHandler(this.TxtNameLeaveEH);
            // 
            // grpIngredients
            // 
            this.grpIngredients.Controls.Add(this.chbTomatoes);
            this.grpIngredients.Controls.Add(this.chbPeppers);
            this.grpIngredients.Controls.Add(this.chbSausage);
            this.grpIngredients.Controls.Add(this.chbPineapple);
            this.grpIngredients.Controls.Add(this.chbMushrooms);
            this.grpIngredients.Controls.Add(this.chbOlives);
            this.grpIngredients.Controls.Add(this.chbBacon);
            this.grpIngredients.Controls.Add(this.chbPepperoni);
            this.grpIngredients.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.grpIngredients.Location = new System.Drawing.Point(14, 55);
            this.grpIngredients.Name = "grpIngredients";
            this.grpIngredients.Size = new System.Drawing.Size(276, 210);
            this.grpIngredients.TabIndex = 2;
            this.grpIngredients.TabStop = false;
            this.grpIngredients.Text = "Ingredients";
            // 
            // chbTomatoes
            // 
            this.chbTomatoes.AutoSize = true;
            this.chbTomatoes.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.chbTomatoes.Location = new System.Drawing.Point(140, 163);
            this.chbTomatoes.Name = "chbTomatoes";
            this.chbTomatoes.Size = new System.Drawing.Size(97, 24);
            this.chbTomatoes.TabIndex = 7;
            this.chbTomatoes.Text = "Tomatoes";
            this.chbTomatoes.UseVisualStyleBackColor = true;
            this.chbTomatoes.CheckedChanged += new System.EventHandler(this.ChbIngredientCheckedChangedEH);
            // 
            // chbPeppers
            // 
            this.chbPeppers.AutoSize = true;
            this.chbPeppers.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.chbPeppers.Location = new System.Drawing.Point(140, 133);
            this.chbPeppers.Name = "chbPeppers";
            this.chbPeppers.Size = new System.Drawing.Size(87, 24);
            this.chbPeppers.TabIndex = 6;
            this.chbPeppers.Text = "Peppers";
            this.chbPeppers.UseVisualStyleBackColor = true;
            this.chbPeppers.CheckedChanged += new System.EventHandler(this.ChbIngredientCheckedChangedEH);
            // 
            // chbSausage
            // 
            this.chbSausage.AutoSize = true;
            this.chbSausage.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.chbSausage.Location = new System.Drawing.Point(140, 103);
            this.chbSausage.Name = "chbSausage";
            this.chbSausage.Size = new System.Drawing.Size(87, 24);
            this.chbSausage.TabIndex = 5;
            this.chbSausage.Text = "Sausage";
            this.chbSausage.UseVisualStyleBackColor = true;
            this.chbSausage.CheckedChanged += new System.EventHandler(this.ChbIngredientCheckedChangedEH);
            // 
            // chbPineapple
            // 
            this.chbPineapple.AutoSize = true;
            this.chbPineapple.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.chbPineapple.Location = new System.Drawing.Point(140, 73);
            this.chbPineapple.Name = "chbPineapple";
            this.chbPineapple.Size = new System.Drawing.Size(99, 24);
            this.chbPineapple.TabIndex = 4;
            this.chbPineapple.Text = "Pineapple";
            this.chbPineapple.UseVisualStyleBackColor = true;
            this.chbPineapple.CheckedChanged += new System.EventHandler(this.ChbIngredientCheckedChangedEH);
            // 
            // chbMushrooms
            // 
            this.chbMushrooms.AutoSize = true;
            this.chbMushrooms.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.chbMushrooms.Location = new System.Drawing.Point(16, 163);
            this.chbMushrooms.Name = "chbMushrooms";
            this.chbMushrooms.Size = new System.Drawing.Size(109, 24);
            this.chbMushrooms.TabIndex = 3;
            this.chbMushrooms.Text = "Mushrooms";
            this.chbMushrooms.UseVisualStyleBackColor = true;
            this.chbMushrooms.CheckedChanged += new System.EventHandler(this.ChbIngredientCheckedChangedEH);
            // 
            // chbOlives
            // 
            this.chbOlives.AutoSize = true;
            this.chbOlives.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.chbOlives.Location = new System.Drawing.Point(16, 133);
            this.chbOlives.Name = "chbOlives";
            this.chbOlives.Size = new System.Drawing.Size(72, 24);
            this.chbOlives.TabIndex = 2;
            this.chbOlives.Text = "Olives";
            this.chbOlives.UseVisualStyleBackColor = true;
            this.chbOlives.CheckedChanged += new System.EventHandler(this.ChbIngredientCheckedChangedEH);
            // 
            // chbBacon
            // 
            this.chbBacon.AutoSize = true;
            this.chbBacon.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.chbBacon.Location = new System.Drawing.Point(16, 103);
            this.chbBacon.Name = "chbBacon";
            this.chbBacon.Size = new System.Drawing.Size(72, 24);
            this.chbBacon.TabIndex = 1;
            this.chbBacon.Text = "Bacon";
            this.chbBacon.UseVisualStyleBackColor = true;
            this.chbBacon.CheckedChanged += new System.EventHandler(this.ChbIngredientCheckedChangedEH);
            // 
            // chbPepperoni
            // 
            this.chbPepperoni.AutoSize = true;
            this.chbPepperoni.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.chbPepperoni.Location = new System.Drawing.Point(16, 73);
            this.chbPepperoni.Name = "chbPepperoni";
            this.chbPepperoni.Size = new System.Drawing.Size(101, 24);
            this.chbPepperoni.TabIndex = 0;
            this.chbPepperoni.Text = "Pepperoni";
            this.chbPepperoni.UseVisualStyleBackColor = true;
            this.chbPepperoni.CheckedChanged += new System.EventHandler(this.ChbIngredientCheckedChangedEH);
            // 
            // lblStrangeAddOns
            // 
            this.lblStrangeAddOns.AutoSize = true;
            this.lblStrangeAddOns.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblStrangeAddOns.Location = new System.Drawing.Point(310, 16);
            this.lblStrangeAddOns.Name = "lblStrangeAddOns";
            this.lblStrangeAddOns.Size = new System.Drawing.Size(128, 20);
            this.lblStrangeAddOns.TabIndex = 3;
            this.lblStrangeAddOns.Text = "Strange Add Ons";
            // 
            // lsbStrangeAddOns
            // 
            this.lsbStrangeAddOns.FormattingEnabled = true;
            this.lsbStrangeAddOns.ItemHeight = 20;
            this.lsbStrangeAddOns.Items.AddRange(new object[] {
            "Anchovies",
            "Pickles",
            "Chocolate Chips",
            "Sardines",
            "Marshmallows",
            "Hot Sauce",
            "Gummy Bears"});
            this.lsbStrangeAddOns.Location = new System.Drawing.Point(310, 39);
            this.lsbStrangeAddOns.Name = "lsbStrangeAddOns";
            this.lsbStrangeAddOns.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
            this.lsbStrangeAddOns.Size = new System.Drawing.Size(196, 144);
            this.lsbStrangeAddOns.TabIndex = 4;
            this.lsbStrangeAddOns.SelectedIndexChanged += new System.EventHandler(this.LsbStrangeAddOnsSelectedIndexChangedEH);
            // 
            // grpCrust
            // 
            this.grpCrust.Controls.Add(this.rdoGlutenFree);
            this.grpCrust.Controls.Add(this.rdoStuffedCrust);
            this.grpCrust.Controls.Add(this.rdoDeepDish);
            this.grpCrust.Controls.Add(this.rdoThinCrust);
            this.grpCrust.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.grpCrust.Location = new System.Drawing.Point(522, 39);
            this.grpCrust.Name = "grpCrust";
            this.grpCrust.Size = new System.Drawing.Size(196, 166);
            this.grpCrust.TabIndex = 5;
            this.grpCrust.TabStop = false;
            this.grpCrust.Text = "Crust";
            // 
            // rdoGlutenFree
            // 
            this.rdoGlutenFree.AutoSize = true;
            this.rdoGlutenFree.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.rdoGlutenFree.Location = new System.Drawing.Point(17, 132);
            this.rdoGlutenFree.Name = "rdoGlutenFree";
            this.rdoGlutenFree.Size = new System.Drawing.Size(104, 24);
            this.rdoGlutenFree.TabIndex = 3;
            this.rdoGlutenFree.TabStop = true;
            this.rdoGlutenFree.Text = "Gluten Free";
            this.rdoGlutenFree.UseVisualStyleBackColor = true;
            this.rdoGlutenFree.CheckedChanged += new System.EventHandler(this.RdoCrustCheckedChangedEH);
            // 
            // rdoStuffedCrust
            // 
            this.rdoStuffedCrust.AutoSize = true;
            this.rdoStuffedCrust.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.rdoStuffedCrust.Location = new System.Drawing.Point(17, 102);
            this.rdoStuffedCrust.Name = "rdoStuffedCrust";
            this.rdoStuffedCrust.Size = new System.Drawing.Size(119, 24);
            this.rdoStuffedCrust.TabIndex = 2;
            this.rdoStuffedCrust.TabStop = true;
            this.rdoStuffedCrust.Text = "Stuffed Crust";
            this.rdoStuffedCrust.UseVisualStyleBackColor = true;
            this.rdoStuffedCrust.CheckedChanged += new System.EventHandler(this.RdoCrustCheckedChangedEH);
            // 
            // rdoDeepDish
            // 
            this.rdoDeepDish.AutoSize = true;
            this.rdoDeepDish.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.rdoDeepDish.Location = new System.Drawing.Point(17, 72);
            this.rdoDeepDish.Name = "rdoDeepDish";
            this.rdoDeepDish.Size = new System.Drawing.Size(99, 24);
            this.rdoDeepDish.TabIndex = 1;
            this.rdoDeepDish.TabStop = true;
            this.rdoDeepDish.Text = "Deep Dish";
            this.rdoDeepDish.UseVisualStyleBackColor = true;
            this.rdoDeepDish.CheckedChanged += new System.EventHandler(this.RdoCrustCheckedChangedEH);
            // 
            // rdoThinCrust
            // 
            this.rdoThinCrust.AutoSize = true;
            this.rdoThinCrust.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.rdoThinCrust.Location = new System.Drawing.Point(17, 42);
            this.rdoThinCrust.Name = "rdoThinCrust";
            this.rdoThinCrust.Size = new System.Drawing.Size(99, 24);
            this.rdoThinCrust.TabIndex = 0;
            this.rdoThinCrust.TabStop = true;
            this.rdoThinCrust.Text = "Thin Crust";
            this.rdoThinCrust.UseVisualStyleBackColor = true;
            this.rdoThinCrust.CheckedChanged += new System.EventHandler(this.RdoCrustCheckedChangedEH);
            // 
            // grpExtraGoodies
            // 
            this.grpExtraGoodies.Controls.Add(this.lblCheese);
            this.grpExtraGoodies.Controls.Add(this.lblSauce);
            this.grpExtraGoodies.Controls.Add(this.lblCheeseText);
            this.grpExtraGoodies.Controls.Add(this.lblSauceText);
            this.grpExtraGoodies.Controls.Add(this.hsbCheese);
            this.grpExtraGoodies.Controls.Add(this.hsbSauce);
            this.grpExtraGoodies.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.grpExtraGoodies.Location = new System.Drawing.Point(310, 199);
            this.grpExtraGoodies.Name = "grpExtraGoodies";
            this.grpExtraGoodies.Size = new System.Drawing.Size(408, 123);
            this.grpExtraGoodies.TabIndex = 6;
            this.grpExtraGoodies.TabStop = false;
            this.grpExtraGoodies.Text = "Extra Goodies";
            // 
            // lblCheese
            // 
            this.lblCheese.AutoSize = true;
            this.lblCheese.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblCheese.Location = new System.Drawing.Point(346, 76);
            this.lblCheese.Name = "lblCheese";
            this.lblCheese.Size = new System.Drawing.Size(29, 20);
            this.lblCheese.TabIndex = 5;
            this.lblCheese.Text = "00";
            this.lblCheese.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSauce
            // 
            this.lblSauce.AutoSize = true;
            this.lblSauce.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblSauce.Location = new System.Drawing.Point(346, 36);
            this.lblSauce.Name = "lblSauce";
            this.lblSauce.Size = new System.Drawing.Size(29, 20);
            this.lblSauce.TabIndex = 4;
            this.lblSauce.Text = "00";
            this.lblSauce.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCheeseText
            // 
            this.lblCheeseText.AutoSize = true;
            this.lblCheeseText.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblCheeseText.Location = new System.Drawing.Point(15, 76);
            this.lblCheeseText.Name = "lblCheeseText";
            this.lblCheeseText.Size = new System.Drawing.Size(140, 20);
            this.lblCheeseText.TabIndex = 3;
            this.lblCheeseText.Text = "Amount of Cheese:";
            // 
            // lblSauceText
            // 
            this.lblSauceText.AutoSize = true;
            this.lblSauceText.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblSauceText.Location = new System.Drawing.Point(15, 36);
            this.lblSauceText.Name = "lblSauceText";
            this.lblSauceText.Size = new System.Drawing.Size(130, 20);
            this.lblSauceText.TabIndex = 2;
            this.lblSauceText.Text = "Amount of Sauce:";
            // 
            // hsbCheese
            // 
            this.hsbCheese.Location = new System.Drawing.Point(160, 76);
            this.hsbCheese.Maximum = 100;
            this.hsbCheese.Name = "hsbCheese";
            this.hsbCheese.Size = new System.Drawing.Size(180, 22);
            this.hsbCheese.TabIndex = 1;
            this.hsbCheese.ValueChanged += new System.EventHandler(this.HsbExtraGoodiesValueChangedEH);
            // 
            // hsbSauce
            // 
            this.hsbSauce.Location = new System.Drawing.Point(160, 36);
            this.hsbSauce.Maximum = 100;
            this.hsbSauce.Name = "hsbSauce";
            this.hsbSauce.Size = new System.Drawing.Size(180, 22);
            this.hsbSauce.TabIndex = 0;
            this.hsbSauce.ValueChanged += new System.EventHandler(this.HsbExtraGoodiesValueChangedEH);
            // 
            // lblDeliveryTime
            // 
            this.lblDeliveryTime.AutoSize = true;
            this.lblDeliveryTime.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblDeliveryTime.Location = new System.Drawing.Point(14, 281);
            this.lblDeliveryTime.Name = "lblDeliveryTime";
            this.lblDeliveryTime.Size = new System.Drawing.Size(106, 20);
            this.lblDeliveryTime.TabIndex = 7;
            this.lblDeliveryTime.Text = "Delivery Time";
            // 
            // dtpDeliveryTime
            // 
            this.dtpDeliveryTime.CustomFormat = "MM/dd/yyyy HH:mm";
            this.dtpDeliveryTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDeliveryTime.Location = new System.Drawing.Point(14, 304);
            this.dtpDeliveryTime.Name = "dtpDeliveryTime";
            this.dtpDeliveryTime.Size = new System.Drawing.Size(276, 27);
            this.dtpDeliveryTime.TabIndex = 8;
            this.dtpDeliveryTime.ValueChanged += new System.EventHandler(this.DtpDeliveryTimeValueChangedEH);
            // 
            // lblPizzaBoxColor
            // 
            this.lblPizzaBoxColor.AutoSize = true;
            this.lblPizzaBoxColor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblPizzaBoxColor.Location = new System.Drawing.Point(310, 334);
            this.lblPizzaBoxColor.Name = "lblPizzaBoxColor";
            this.lblPizzaBoxColor.Size = new System.Drawing.Size(119, 20);
            this.lblPizzaBoxColor.TabIndex = 9;
            this.lblPizzaBoxColor.Text = "Pizza Box Color";
            // 
            // picPizzaBoxColor
            // 
            this.picPizzaBoxColor.BackColor = System.Drawing.Color.White;
            this.picPizzaBoxColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picPizzaBoxColor.Location = new System.Drawing.Point(310, 357);
            this.picPizzaBoxColor.Name = "picPizzaBoxColor";
            this.picPizzaBoxColor.Size = new System.Drawing.Size(196, 51);
            this.picPizzaBoxColor.TabIndex = 10;
            this.picPizzaBoxColor.TabStop = false;
            this.picPizzaBoxColor.Click += new System.EventHandler(this.PicPizzaBoxColorClickEH);
            // 
            // lblPizzaPriceText
            // 
            this.lblPizzaPriceText.AutoSize = true;
            this.lblPizzaPriceText.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblPizzaPriceText.Location = new System.Drawing.Point(14, 349);
            this.lblPizzaPriceText.Name = "lblPizzaPriceText";
            this.lblPizzaPriceText.Size = new System.Drawing.Size(90, 20);
            this.lblPizzaPriceText.TabIndex = 11;
            this.lblPizzaPriceText.Text = "Pizza Price:";
            // 
            // lblPizzaPrice
            // 
            this.lblPizzaPrice.AutoSize = true;
            this.lblPizzaPrice.ForeColor = System.Drawing.Color.Red;
            this.lblPizzaPrice.Location = new System.Drawing.Point(110, 349);
            this.lblPizzaPrice.Name = "lblPizzaPrice";
            this.lblPizzaPrice.Size = new System.Drawing.Size(36, 20);
            this.lblPizzaPrice.TabIndex = 12;
            this.lblPizzaPrice.Text = "$0.0";
            // 
            // btnCreatePizza
            // 
            this.btnCreatePizza.Location = new System.Drawing.Point(14, 386);
            this.btnCreatePizza.Name = "btnCreatePizza";
            this.btnCreatePizza.Size = new System.Drawing.Size(124, 36);
            this.btnCreatePizza.TabIndex = 13;
            this.btnCreatePizza.Text = "Create Pizza";
            this.btnCreatePizza.UseVisualStyleBackColor = true;
            this.btnCreatePizza.Click += new System.EventHandler(this.BtnCreatePizzaClickEH);
            // 
            // btnResetForm
            // 
            this.btnResetForm.Location = new System.Drawing.Point(166, 386);
            this.btnResetForm.Name = "btnResetForm";
            this.btnResetForm.Size = new System.Drawing.Size(124, 36);
            this.btnResetForm.TabIndex = 14;
            this.btnResetForm.Text = "Reset Form";
            this.btnResetForm.UseVisualStyleBackColor = true;
            this.btnResetForm.Click += new System.EventHandler(this.BtnResetFormClickEH);
            // 
            // btnSeeFullOrder
            // 
            this.btnSeeFullOrder.Location = new System.Drawing.Point(522, 357);
            this.btnSeeFullOrder.Name = "btnSeeFullOrder";
            this.btnSeeFullOrder.Size = new System.Drawing.Size(196, 51);
            this.btnSeeFullOrder.TabIndex = 15;
            this.btnSeeFullOrder.Text = "See Full Order";
            this.btnSeeFullOrder.UseVisualStyleBackColor = true;
            this.btnSeeFullOrder.Click += new System.EventHandler(this.BtnSeeFullOrderClickEH);
            // 
            // FrmPizzaMaker
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(736, 435);
            this.Controls.Add(this.btnSeeFullOrder);
            this.Controls.Add(this.btnResetForm);
            this.Controls.Add(this.btnCreatePizza);
            this.Controls.Add(this.lblPizzaPrice);
            this.Controls.Add(this.lblPizzaPriceText);
            this.Controls.Add(this.picPizzaBoxColor);
            this.Controls.Add(this.lblPizzaBoxColor);
            this.Controls.Add(this.dtpDeliveryTime);
            this.Controls.Add(this.lblDeliveryTime);
            this.Controls.Add(this.grpExtraGoodies);
            this.Controls.Add(this.grpCrust);
            this.Controls.Add(this.lsbStrangeAddOns);
            this.Controls.Add(this.lblStrangeAddOns);
            this.Controls.Add(this.grpIngredients);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblName);
            this.Name = "FrmPizzaMaker";
            this.Text = "Pizza Maker";
            this.grpIngredients.ResumeLayout(false);
            this.grpIngredients.PerformLayout();
            this.grpCrust.ResumeLayout(false);
            this.grpCrust.PerformLayout();
            this.grpExtraGoodies.ResumeLayout(false);
            this.grpExtraGoodies.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPizzaBoxColor)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
