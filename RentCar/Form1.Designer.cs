namespace RentCar
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            lblDolar = new Label();
            lblPrice = new Label();
            lblDayTimeEnd = new Label();
            lblDayTimeStart = new Label();
            pickerDTend = new DateTimePicker();
            pickerDTstart = new DateTimePicker();
            btnRemoveCar = new Button();
            btnAddToCart = new Button();
            lblCart = new Label();
            lbxCart = new ListBox();
            lblCars = new Label();
            lbxCars = new ListBox();
            SuspendLayout();
            // 
            // lblDolar
            // 
            lblDolar.AutoSize = true;
            lblDolar.BackColor = Color.FromArgb(46, 69, 90);
            lblDolar.Location = new Point(329, 212);
            lblDolar.Name = "lblDolar";
            lblDolar.Size = new Size(50, 15);
            lblDolar.TabIndex = 23;
            lblDolar.Text = "Price ($)";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(329, 227);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(0, 15);
            lblPrice.TabIndex = 22;
            // 
            // lblDayTimeEnd
            // 
            lblDayTimeEnd.AutoSize = true;
            lblDayTimeEnd.BackColor = Color.FromArgb(46, 69, 90);
            lblDayTimeEnd.Location = new Point(329, 166);
            lblDayTimeEnd.Name = "lblDayTimeEnd";
            lblDayTimeEnd.Size = new Size(38, 15);
            lblDayTimeEnd.TabIndex = 21;
            lblDayTimeEnd.Text = "label1";
            // 
            // lblDayTimeStart
            // 
            lblDayTimeStart.AutoSize = true;
            lblDayTimeStart.BackColor = Color.FromArgb(46, 69, 90);
            lblDayTimeStart.Location = new Point(329, 109);
            lblDayTimeStart.Name = "lblDayTimeStart";
            lblDayTimeStart.Size = new Size(38, 15);
            lblDayTimeStart.TabIndex = 20;
            lblDayTimeStart.Text = "label1";
            // 
            // pickerDTend
            // 
            pickerDTend.Location = new Point(329, 190);
            pickerDTend.Margin = new Padding(3, 2, 3, 2);
            pickerDTend.Name = "pickerDTend";
            pickerDTend.Size = new Size(219, 23);
            pickerDTend.TabIndex = 19;
            // 
            // pickerDTstart
            // 
            pickerDTstart.CalendarForeColor = SystemColors.ButtonFace;
            pickerDTstart.CalendarMonthBackground = Color.FromArgb(46, 69, 90);
            pickerDTstart.Location = new Point(329, 133);
            pickerDTstart.Margin = new Padding(3, 2, 3, 2);
            pickerDTstart.Name = "pickerDTstart";
            pickerDTstart.Size = new Size(219, 23);
            pickerDTstart.TabIndex = 18;
            // 
            // btnRemoveCar
            // 
            btnRemoveCar.BackColor = Color.Transparent;
            btnRemoveCar.BackgroundImage = (Image)resources.GetObject("btnRemoveCar.BackgroundImage");
            btnRemoveCar.Location = new Point(396, 320);
            btnRemoveCar.Margin = new Padding(3, 2, 3, 2);
            btnRemoveCar.Name = "btnRemoveCar";
            btnRemoveCar.Size = new Size(33, 32);
            btnRemoveCar.TabIndex = 17;
            btnRemoveCar.UseVisualStyleBackColor = false;
            btnRemoveCar.Click += btnRemoveCar_Click;
            // 
            // btnAddToCart
            // 
            btnAddToCart.Location = new Point(308, 320);
            btnAddToCart.Margin = new Padding(3, 2, 3, 2);
            btnAddToCart.Name = "btnAddToCart";
            btnAddToCart.Size = new Size(82, 22);
            btnAddToCart.TabIndex = 16;
            btnAddToCart.Text = "button1";
            btnAddToCart.UseVisualStyleBackColor = true;
            btnAddToCart.Click += btnAddToCart_Click;
            // 
            // lblCart
            // 
            lblCart.AutoSize = true;
            lblCart.BackColor = Color.FromArgb(46, 69, 90);
            lblCart.Font = new Font("Segoe UI", 12F);
            lblCart.Location = new Point(570, 73);
            lblCart.Name = "lblCart";
            lblCart.Size = new Size(52, 21);
            lblCart.TabIndex = 15;
            lblCart.Text = "label1";
            // 
            // lbxCart
            // 
            lbxCart.BackColor = Color.FromArgb(46, 69, 90);
            lbxCart.Font = new Font("Segoe UI", 12F);
            lbxCart.FormattingEnabled = true;
            lbxCart.ItemHeight = 21;
            lbxCart.Location = new Point(570, 109);
            lbxCart.Margin = new Padding(3, 2, 3, 2);
            lbxCart.Name = "lbxCart";
            lbxCart.Size = new Size(276, 235);
            lbxCart.TabIndex = 14;
            // 
            // lblCars
            // 
            lblCars.AutoSize = true;
            lblCars.BackColor = Color.FromArgb(46, 69, 90);
            lblCars.Font = new Font("Segoe UI", 12F);
            lblCars.Location = new Point(27, 73);
            lblCars.Name = "lblCars";
            lblCars.Size = new Size(0, 21);
            lblCars.TabIndex = 13;
            // 
            // lbxCars
            // 
            lbxCars.BackColor = Color.FromArgb(46, 69, 90);
            lbxCars.Font = new Font("Segoe UI", 12F);
            lbxCars.FormattingEnabled = true;
            lbxCars.ItemHeight = 21;
            lbxCars.Location = new Point(27, 109);
            lbxCars.Margin = new Padding(3, 2, 3, 2);
            lbxCars.Name = "lbxCars";
            lbxCars.Size = new Size(276, 235);
            lbxCars.TabIndex = 12;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(867, 433);
            Controls.Add(lblDolar);
            Controls.Add(lblPrice);
            Controls.Add(lblDayTimeEnd);
            Controls.Add(lblDayTimeStart);
            Controls.Add(pickerDTend);
            Controls.Add(pickerDTstart);
            Controls.Add(btnRemoveCar);
            Controls.Add(btnAddToCart);
            Controls.Add(lblCart);
            Controls.Add(lbxCart);
            Controls.Add(lblCars);
            Controls.Add(lbxCars);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDolar;
        private Label lblPrice;
        private Label lblDayTimeEnd;
        private Label lblDayTimeStart;
        private DateTimePicker pickerDTend;
        private DateTimePicker pickerDTstart;
        private Button btnRemoveCar;
        private Button btnAddToCart;
        private Label lblCart;
        private ListBox lbxCart;
        private Label lblCars;
        private ListBox lbxCars;
    }
}
