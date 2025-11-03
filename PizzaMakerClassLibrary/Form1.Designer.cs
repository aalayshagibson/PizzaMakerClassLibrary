namespace PizzaMakerClassLibrary
{
    partial class FrmPizzaMaker
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            textBox1 = new TextBox();
            groupBox1 = new GroupBox();
            checkBox1 = new CheckBox();
            checkBox2 = new CheckBox();
            checkBox3 = new CheckBox();
            checkBox4 = new CheckBox();
            checkBox5 = new CheckBox();
            checkBox6 = new CheckBox();
            checkBox7 = new CheckBox();
            checkBox8 = new CheckBox();
            label2 = new Label();
            listBox1 = new ListBox();
            grpCrust = new GroupBox();
            rdoStuffedCrust = new RadioButton();
            rdoGlutenFree = new RadioButton();
            rdoDeepDish = new RadioButton();
            rdoThinCrust = new RadioButton();
            grpExtraGoodies = new GroupBox();
            hScrollBar1 = new HScrollBar();
            hScrollBar2 = new HScrollBar();
            lblSauce = new Label();
            lblCheese = new Label();
            dtpDeliveryTime = new Label();
            lblPizzaPrice = new Label();
            picPizzaBoxColor = new Label();
            pictureBox1 = new PictureBox();
            dateTimePicker1 = new DateTimePicker();
            PizzaPrice = new Label();
            btnResetForm = new Button();
            btnCreatePizza = new Button();
            btnSeeFullOrder = new Button();
            groupBox1.SuspendLayout();
            grpCrust.SuspendLayout();
            grpExtraGoodies.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(52, 21);
            label1.TabIndex = 0;
            label1.Text = "Name";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(70, 6);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 29);
            textBox1.TabIndex = 1;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(checkBox8);
            groupBox1.Controls.Add(checkBox7);
            groupBox1.Controls.Add(checkBox6);
            groupBox1.Controls.Add(checkBox5);
            groupBox1.Controls.Add(checkBox4);
            groupBox1.Controls.Add(checkBox3);
            groupBox1.Controls.Add(checkBox2);
            groupBox1.Controls.Add(checkBox1);
            groupBox1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(41, 61);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(226, 184);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Ingredients";
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            checkBox1.Location = new Point(6, 28);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(99, 25);
            checkBox1.TabIndex = 0;
            checkBox1.Text = "Pepperoni";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            checkBox2.Location = new Point(6, 54);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(71, 25);
            checkBox2.TabIndex = 1;
            checkBox2.Text = "Bacon";
            checkBox2.UseVisualStyleBackColor = true;
            checkBox2.CheckedChanged += checkBox2_CheckedChanged;
            // 
            // checkBox3
            // 
            checkBox3.AutoSize = true;
            checkBox3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            checkBox3.Location = new Point(6, 78);
            checkBox3.Name = "checkBox3";
            checkBox3.Size = new Size(72, 25);
            checkBox3.TabIndex = 2;
            checkBox3.Text = "Olives";
            checkBox3.UseVisualStyleBackColor = true;
            // 
            // checkBox4
            // 
            checkBox4.AutoSize = true;
            checkBox4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            checkBox4.Location = new Point(119, 28);
            checkBox4.Name = "checkBox4";
            checkBox4.Size = new Size(97, 25);
            checkBox4.TabIndex = 3;
            checkBox4.Text = "Pineapple";
            checkBox4.UseVisualStyleBackColor = true;
            // 
            // checkBox5
            // 
            checkBox5.AutoSize = true;
            checkBox5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            checkBox5.Location = new Point(129, 47);
            checkBox5.Name = "checkBox5";
            checkBox5.Size = new Size(87, 25);
            checkBox5.TabIndex = 4;
            checkBox5.Text = "Sausage";
            checkBox5.UseVisualStyleBackColor = true;
            // 
            // checkBox6
            // 
            checkBox6.AutoSize = true;
            checkBox6.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            checkBox6.Location = new Point(132, 78);
            checkBox6.Name = "checkBox6";
            checkBox6.Size = new Size(95, 25);
            checkBox6.TabIndex = 5;
            checkBox6.Text = "Tomatoes";
            checkBox6.UseVisualStyleBackColor = true;
            // 
            // checkBox7
            // 
            checkBox7.AutoSize = true;
            checkBox7.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            checkBox7.Location = new Point(6, 109);
            checkBox7.Name = "checkBox7";
            checkBox7.Size = new Size(113, 25);
            checkBox7.TabIndex = 6;
            checkBox7.Text = "Mushrooms";
            checkBox7.UseVisualStyleBackColor = true;
            // 
            // checkBox8
            // 
            checkBox8.AutoSize = true;
            checkBox8.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            checkBox8.Location = new Point(132, 109);
            checkBox8.Name = "checkBox8";
            checkBox8.Size = new Size(84, 25);
            checkBox8.TabIndex = 7;
            checkBox8.Text = "Peppers";
            checkBox8.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(71, 252);
            label2.Name = "label2";
            label2.Size = new Size(137, 21);
            label2.TabIndex = 3;
            label2.Text = "Strange Add Ons";
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 21;
            listBox1.Items.AddRange(new object[] { "Banana Curry Pizza", "Kangaroo Pizza", "mac and cheese ", "anchovies ", "sardines", "apples ", "gummyworms " });
            listBox1.Location = new Point(71, 276);
            listBox1.Name = "listBox1";
            listBox1.SelectionMode = SelectionMode.MultiSimple;
            listBox1.Size = new Size(137, 88);
            listBox1.TabIndex = 4;
            // 
            // grpCrust
            // 
            grpCrust.Controls.Add(rdoThinCrust);
            grpCrust.Controls.Add(rdoDeepDish);
            grpCrust.Controls.Add(rdoGlutenFree);
            grpCrust.Controls.Add(rdoStuffedCrust);
            grpCrust.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpCrust.Location = new Point(295, 75);
            grpCrust.Name = "grpCrust";
            grpCrust.Size = new Size(200, 170);
            grpCrust.TabIndex = 5;
            grpCrust.TabStop = false;
            grpCrust.Text = "Crust";
            // 
            // rdoStuffedCrust
            // 
            rdoStuffedCrust.AutoSize = true;
            rdoStuffedCrust.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdoStuffedCrust.Location = new Point(6, 86);
            rdoStuffedCrust.Name = "rdoStuffedCrust";
            rdoStuffedCrust.Size = new Size(118, 25);
            rdoStuffedCrust.TabIndex = 0;
            rdoStuffedCrust.TabStop = true;
            rdoStuffedCrust.Text = "Stuffed Crust";
            rdoStuffedCrust.UseVisualStyleBackColor = true;
            // 
            // rdoGlutenFree
            // 
            rdoGlutenFree.AutoSize = true;
            rdoGlutenFree.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdoGlutenFree.Location = new Point(6, 117);
            rdoGlutenFree.Name = "rdoGlutenFree";
            rdoGlutenFree.Size = new Size(108, 25);
            rdoGlutenFree.TabIndex = 1;
            rdoGlutenFree.TabStop = true;
            rdoGlutenFree.Text = "Gluten Free";
            rdoGlutenFree.UseVisualStyleBackColor = true;
            rdoGlutenFree.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // rdoDeepDish
            // 
            rdoDeepDish.AutoSize = true;
            rdoDeepDish.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdoDeepDish.Location = new Point(6, 55);
            rdoDeepDish.Name = "rdoDeepDish";
            rdoDeepDish.Size = new Size(99, 25);
            rdoDeepDish.TabIndex = 2;
            rdoDeepDish.TabStop = true;
            rdoDeepDish.Text = "Deep Dish";
            rdoDeepDish.UseVisualStyleBackColor = true;
            // 
            // rdoThinCrust
            // 
            rdoThinCrust.AutoSize = true;
            rdoThinCrust.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdoThinCrust.Location = new Point(6, 24);
            rdoThinCrust.Name = "rdoThinCrust";
            rdoThinCrust.Size = new Size(99, 25);
            rdoThinCrust.TabIndex = 3;
            rdoThinCrust.TabStop = true;
            rdoThinCrust.Text = "Thin Crust";
            rdoThinCrust.UseVisualStyleBackColor = true;
            // 
            // grpExtraGoodies
            // 
            grpExtraGoodies.Controls.Add(lblCheese);
            grpExtraGoodies.Controls.Add(lblSauce);
            grpExtraGoodies.Controls.Add(hScrollBar2);
            grpExtraGoodies.Controls.Add(hScrollBar1);
            grpExtraGoodies.Location = new Point(295, 264);
            grpExtraGoodies.Name = "grpExtraGoodies";
            grpExtraGoodies.Size = new Size(200, 113);
            grpExtraGoodies.TabIndex = 6;
            grpExtraGoodies.TabStop = false;
            grpExtraGoodies.Text = "Extra Goodies";
            // 
            // hScrollBar1
            // 
            hScrollBar1.Location = new Point(25, 39);
            hScrollBar1.Name = "hScrollBar1";
            hScrollBar1.Size = new Size(80, 17);
            hScrollBar1.TabIndex = 0;
            // 
            // hScrollBar2
            // 
            hScrollBar2.Location = new Point(25, 93);
            hScrollBar2.Name = "hScrollBar2";
            hScrollBar2.Size = new Size(80, 17);
            hScrollBar2.TabIndex = 1;
            // 
            // lblSauce
            // 
            lblSauce.AutoSize = true;
            lblSauce.Location = new Point(16, 72);
            lblSauce.Name = "lblSauce";
            lblSauce.Size = new Size(133, 21);
            lblSauce.TabIndex = 2;
            lblSauce.Text = "Amount of Sauce ";
            // 
            // lblCheese
            // 
            lblCheese.AutoSize = true;
            lblCheese.Location = new Point(6, 18);
            lblCheese.Name = "lblCheese";
            lblCheese.Size = new Size(135, 21);
            lblCheese.TabIndex = 3;
            lblCheese.Text = "Amount of cheese";
            // 
            // dtpDeliveryTime
            // 
            dtpDeliveryTime.AutoSize = true;
            dtpDeliveryTime.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dtpDeliveryTime.Location = new Point(508, 75);
            dtpDeliveryTime.Name = "dtpDeliveryTime";
            dtpDeliveryTime.Size = new Size(117, 21);
            dtpDeliveryTime.TabIndex = 7;
            dtpDeliveryTime.Text = "Delivery Time";
            dtpDeliveryTime.Click += dtpDeliveryTime_Click;
            // 
            // lblPizzaPrice
            // 
            lblPizzaPrice.AutoSize = true;
            lblPizzaPrice.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPizzaPrice.Location = new Point(509, 252);
            lblPizzaPrice.Name = "lblPizzaPrice";
            lblPizzaPrice.Size = new Size(92, 21);
            lblPizzaPrice.TabIndex = 8;
            lblPizzaPrice.Text = "Pizza Price";
            // 
            // picPizzaBoxColor
            // 
            picPizzaBoxColor.AutoSize = true;
            picPizzaBoxColor.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            picPizzaBoxColor.Location = new Point(509, 127);
            picPizzaBoxColor.Name = "picPizzaBoxColor";
            picPizzaBoxColor.Size = new Size(128, 21);
            picPizzaBoxColor.TabIndex = 9;
            picPizzaBoxColor.Text = "Pizza Box Color";
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Location = new Point(508, 151);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(136, 87);
            pictureBox1.TabIndex = 10;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(501, 95);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 29);
            dateTimePicker1.TabIndex = 11;
            // 
            // PizzaPrice
            // 
            PizzaPrice.AutoSize = true;
            PizzaPrice.BackColor = Color.White;
            PizzaPrice.ForeColor = Color.Red;
            PizzaPrice.Location = new Point(635, 252);
            PizzaPrice.Name = "PizzaPrice";
            PizzaPrice.Size = new Size(28, 21);
            PizzaPrice.TabIndex = 12;
            PizzaPrice.Text = "$0";
            // 
            // btnResetForm
            // 
            btnResetForm.Location = new Point(621, 288);
            btnResetForm.Name = "btnResetForm";
            btnResetForm.Size = new Size(106, 36);
            btnResetForm.TabIndex = 13;
            btnResetForm.Text = "Reset Form";
            btnResetForm.UseVisualStyleBackColor = true;
            // 
            // btnCreatePizza
            // 
            btnCreatePizza.Location = new Point(509, 288);
            btnCreatePizza.Name = "btnCreatePizza";
            btnCreatePizza.Size = new Size(106, 36);
            btnCreatePizza.TabIndex = 14;
            btnCreatePizza.Text = "Create Pizza";
            btnCreatePizza.UseVisualStyleBackColor = true;
            // 
            // btnSeeFullOrder
            // 
            btnSeeFullOrder.Location = new Point(561, 330);
            btnSeeFullOrder.Name = "btnSeeFullOrder";
            btnSeeFullOrder.Size = new Size(117, 37);
            btnSeeFullOrder.TabIndex = 15;
            btnSeeFullOrder.Text = "See Full Order";
            btnSeeFullOrder.UseVisualStyleBackColor = true;
            // 
            // FrmPizzaMaker
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1029, 630);
            Controls.Add(btnSeeFullOrder);
            Controls.Add(btnCreatePizza);
            Controls.Add(btnResetForm);
            Controls.Add(PizzaPrice);
            Controls.Add(dateTimePicker1);
            Controls.Add(pictureBox1);
            Controls.Add(picPizzaBoxColor);
            Controls.Add(lblPizzaPrice);
            Controls.Add(dtpDeliveryTime);
            Controls.Add(grpExtraGoodies);
            Controls.Add(grpCrust);
            Controls.Add(listBox1);
            Controls.Add(label2);
            Controls.Add(groupBox1);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 4, 4, 4);
            Name = "FrmPizzaMaker";
            Text = "Pizza Maker";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            grpCrust.ResumeLayout(false);
            grpCrust.PerformLayout();
            grpExtraGoodies.ResumeLayout(false);
            grpExtraGoodies.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBox1;
        private GroupBox groupBox1;
        private CheckBox checkBox3;
        private CheckBox checkBox2;
        private CheckBox checkBox1;
        private CheckBox checkBox7;
        private CheckBox checkBox6;
        private CheckBox checkBox5;
        private CheckBox checkBox4;
        private CheckBox checkBox8;
        private Label label2;
        private ListBox listBox1;
        private GroupBox grpCrust;
        private RadioButton rdoThinCrust;
        private RadioButton rdoDeepDish;
        private RadioButton rdoGlutenFree;
        private RadioButton rdoStuffedCrust;
        private GroupBox grpExtraGoodies;
        private Label lblCheese;
        private Label lblSauce;
        private HScrollBar hScrollBar2;
        private HScrollBar hScrollBar1;
        private Label dtpDeliveryTime;
        private Label lblPizzaPrice;
        private Label picPizzaBoxColor;
        private PictureBox pictureBox1;
        private DateTimePicker dateTimePicker1;
        private Label PizzaPrice;
        private Button btnResetForm;
        private Button btnCreatePizza;
        private Button btnSeeFullOrder;
    }
}
