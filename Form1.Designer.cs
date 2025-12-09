namespace Pizza_Project
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblMakeYourPizzaLabel = new System.Windows.Forms.Label();
            this.btnPlaceOrder = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.grSize = new System.Windows.Forms.GroupBox();
            this.rbSmall = new System.Windows.Forms.RadioButton();
            this.rbMedium = new System.Windows.Forms.RadioButton();
            this.rbLarge = new System.Windows.Forms.RadioButton();
            this.grCrustType = new System.Windows.Forms.GroupBox();
            this.rbThinCrust = new System.Windows.Forms.RadioButton();
            this.rbThickCrust = new System.Windows.Forms.RadioButton();
            this.grWhereToEat = new System.Windows.Forms.GroupBox();
            this.rbDineIn = new System.Windows.Forms.RadioButton();
            this.rbTakeAway = new System.Windows.Forms.RadioButton();
            this.lblOrderSummery = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblFinalSize = new System.Windows.Forms.Label();
            this.lblFinalToppings = new System.Windows.Forms.Label();
            this.lblFinalCrustType = new System.Windows.Forms.Label();
            this.lblPlaceToEat = new System.Windows.Forms.Label();
            this.bxWholeProgram = new System.Windows.Forms.GroupBox();
            this.chExtraCheese = new System.Windows.Forms.CheckBox();
            this.chMashrooms = new System.Windows.Forms.CheckBox();
            this.chTomatoes = new System.Windows.Forms.CheckBox();
            this.chOnion = new System.Windows.Forms.CheckBox();
            this.chOlives = new System.Windows.Forms.CheckBox();
            this.chGreenPeppers = new System.Windows.Forms.CheckBox();
            this.grToppings = new System.Windows.Forms.GroupBox();
            this.grSize.SuspendLayout();
            this.grCrustType.SuspendLayout();
            this.grWhereToEat.SuspendLayout();
            this.bxWholeProgram.SuspendLayout();
            this.grToppings.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblMakeYourPizzaLabel
            // 
            this.lblMakeYourPizzaLabel.AutoSize = true;
            this.lblMakeYourPizzaLabel.Font = new System.Drawing.Font("Yoko", 25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMakeYourPizzaLabel.ForeColor = System.Drawing.Color.Red;
            this.lblMakeYourPizzaLabel.Location = new System.Drawing.Point(161, 9);
            this.lblMakeYourPizzaLabel.Name = "lblMakeYourPizzaLabel";
            this.lblMakeYourPizzaLabel.Size = new System.Drawing.Size(455, 47);
            this.lblMakeYourPizzaLabel.TabIndex = 4;
            this.lblMakeYourPizzaLabel.Text = "Make Your Own Pizza";
            this.lblMakeYourPizzaLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnPlaceOrder
            // 
            this.btnPlaceOrder.Location = new System.Drawing.Point(236, 343);
            this.btnPlaceOrder.Name = "btnPlaceOrder";
            this.btnPlaceOrder.Size = new System.Drawing.Size(118, 36);
            this.btnPlaceOrder.TabIndex = 16;
            this.btnPlaceOrder.Text = "Place Order";
            this.btnPlaceOrder.UseVisualStyleBackColor = true;
            this.btnPlaceOrder.Click += new System.EventHandler(this.btnPlaceOrder_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(380, 343);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(118, 36);
            this.btnReset.TabIndex = 17;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // grSize
            // 
            this.grSize.Controls.Add(this.rbLarge);
            this.grSize.Controls.Add(this.rbMedium);
            this.grSize.Controls.Add(this.rbSmall);
            this.grSize.Font = new System.Drawing.Font("Tahoma", 8F);
            this.grSize.ForeColor = System.Drawing.SystemColors.ControlText;
            this.grSize.Location = new System.Drawing.Point(25, 9);
            this.grSize.Name = "grSize";
            this.grSize.Size = new System.Drawing.Size(136, 94);
            this.grSize.TabIndex = 0;
            this.grSize.TabStop = false;
            this.grSize.Text = "Size";
            // 
            // rbSmall
            // 
            this.rbSmall.AutoSize = true;
            this.rbSmall.Location = new System.Drawing.Point(25, 19);
            this.rbSmall.Name = "rbSmall";
            this.rbSmall.Size = new System.Drawing.Size(49, 17);
            this.rbSmall.TabIndex = 0;
            this.rbSmall.Tag = "20";
            this.rbSmall.Text = "Small";
            this.rbSmall.UseVisualStyleBackColor = true;
            this.rbSmall.CheckedChanged += new System.EventHandler(this.rbSmall_CheckedChanged);
            // 
            // rbMedium
            // 
            this.rbMedium.AutoSize = true;
            this.rbMedium.Location = new System.Drawing.Point(25, 42);
            this.rbMedium.Name = "rbMedium";
            this.rbMedium.Size = new System.Drawing.Size(61, 17);
            this.rbMedium.TabIndex = 1;
            this.rbMedium.Tag = "30";
            this.rbMedium.Text = "Medium";
            this.rbMedium.UseVisualStyleBackColor = true;
            this.rbMedium.CheckedChanged += new System.EventHandler(this.rbMedium_CheckedChanged);
            // 
            // rbLarge
            // 
            this.rbLarge.AutoSize = true;
            this.rbLarge.Location = new System.Drawing.Point(25, 65);
            this.rbLarge.Name = "rbLarge";
            this.rbLarge.Size = new System.Drawing.Size(52, 17);
            this.rbLarge.TabIndex = 2;
            this.rbLarge.Tag = "40";
            this.rbLarge.Text = "Large";
            this.rbLarge.UseVisualStyleBackColor = true;
            this.rbLarge.CheckedChanged += new System.EventHandler(this.rbLarge_CheckedChanged);
            // 
            // grCrustType
            // 
            this.grCrustType.Controls.Add(this.rbThickCrust);
            this.grCrustType.Controls.Add(this.rbThinCrust);
            this.grCrustType.Location = new System.Drawing.Point(25, 134);
            this.grCrustType.Name = "grCrustType";
            this.grCrustType.Size = new System.Drawing.Size(136, 83);
            this.grCrustType.TabIndex = 2;
            this.grCrustType.TabStop = false;
            this.grCrustType.Text = "Crust Type";
            // 
            // rbThinCrust
            // 
            this.rbThinCrust.AutoSize = true;
            this.rbThinCrust.Location = new System.Drawing.Point(25, 28);
            this.rbThinCrust.Name = "rbThinCrust";
            this.rbThinCrust.Size = new System.Drawing.Size(74, 17);
            this.rbThinCrust.TabIndex = 3;
            this.rbThinCrust.TabStop = true;
            this.rbThinCrust.Tag = "0";
            this.rbThinCrust.Text = "Thin Crust";
            this.rbThinCrust.UseVisualStyleBackColor = true;
            this.rbThinCrust.CheckedChanged += new System.EventHandler(this.rbThinCrust_CheckedChanged);
            // 
            // rbThickCrust
            // 
            this.rbThickCrust.AutoSize = true;
            this.rbThickCrust.Location = new System.Drawing.Point(25, 51);
            this.rbThickCrust.Name = "rbThickCrust";
            this.rbThickCrust.Size = new System.Drawing.Size(78, 17);
            this.rbThickCrust.TabIndex = 4;
            this.rbThickCrust.TabStop = true;
            this.rbThickCrust.Tag = "10";
            this.rbThickCrust.Text = "Thick Crust";
            this.rbThickCrust.UseVisualStyleBackColor = true;
            this.rbThickCrust.CheckedChanged += new System.EventHandler(this.rbThickCrust_CheckedChanged);
            // 
            // grWhereToEat
            // 
            this.grWhereToEat.Controls.Add(this.rbTakeAway);
            this.grWhereToEat.Controls.Add(this.rbDineIn);
            this.grWhereToEat.Location = new System.Drawing.Point(180, 134);
            this.grWhereToEat.Name = "grWhereToEat";
            this.grWhereToEat.Size = new System.Drawing.Size(221, 83);
            this.grWhereToEat.TabIndex = 3;
            this.grWhereToEat.TabStop = false;
            this.grWhereToEat.Text = "Where To Eat";
            // 
            // rbDineIn
            // 
            this.rbDineIn.AutoSize = true;
            this.rbDineIn.Location = new System.Drawing.Point(24, 37);
            this.rbDineIn.Name = "rbDineIn";
            this.rbDineIn.Size = new System.Drawing.Size(59, 17);
            this.rbDineIn.TabIndex = 5;
            this.rbDineIn.TabStop = true;
            this.rbDineIn.Text = "Dine In";
            this.rbDineIn.UseVisualStyleBackColor = true;
            this.rbDineIn.CheckedChanged += new System.EventHandler(this.rbDineIn_CheckedChanged);
            // 
            // rbTakeAway
            // 
            this.rbTakeAway.AutoSize = true;
            this.rbTakeAway.Location = new System.Drawing.Point(120, 37);
            this.rbTakeAway.Name = "rbTakeAway";
            this.rbTakeAway.Size = new System.Drawing.Size(78, 17);
            this.rbTakeAway.TabIndex = 6;
            this.rbTakeAway.TabStop = true;
            this.rbTakeAway.Text = "Take Away";
            this.rbTakeAway.UseVisualStyleBackColor = true;
            this.rbTakeAway.CheckedChanged += new System.EventHandler(this.rbTakeAway_CheckedChanged);
            // 
            // lblOrderSummery
            // 
            this.lblOrderSummery.AutoSize = true;
            this.lblOrderSummery.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOrderSummery.ForeColor = System.Drawing.Color.Black;
            this.lblOrderSummery.Location = new System.Drawing.Point(435, 12);
            this.lblOrderSummery.Name = "lblOrderSummery";
            this.lblOrderSummery.Size = new System.Drawing.Size(82, 13);
            this.lblOrderSummery.TabIndex = 5;
            this.lblOrderSummery.Text = "Order Summery";
            this.lblOrderSummery.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(435, 36);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(33, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "Size:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(435, 55);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(61, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Toppings:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(435, 112);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(71, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "Crust Type:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(435, 150);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(85, 13);
            this.label5.TabIndex = 9;
            this.label5.Text = "Where To Eat:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(435, 188);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(70, 13);
            this.label6.TabIndex = 10;
            this.label6.Text = "Total Price:";
            this.label6.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new System.Drawing.Font("Yoko", 25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrice.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblPrice.Location = new System.Drawing.Point(528, 204);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(41, 47);
            this.lblPrice.TabIndex = 11;
            this.lblPrice.Text = "0";
            this.lblPrice.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblFinalSize
            // 
            this.lblFinalSize.AutoSize = true;
            this.lblFinalSize.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFinalSize.ForeColor = System.Drawing.Color.Black;
            this.lblFinalSize.Location = new System.Drawing.Point(468, 36);
            this.lblFinalSize.Name = "lblFinalSize";
            this.lblFinalSize.Size = new System.Drawing.Size(0, 13);
            this.lblFinalSize.TabIndex = 12;
            this.lblFinalSize.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblFinalToppings
            // 
            this.lblFinalToppings.AutoSize = true;
            this.lblFinalToppings.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFinalToppings.ForeColor = System.Drawing.Color.Black;
            this.lblFinalToppings.Location = new System.Drawing.Point(468, 76);
            this.lblFinalToppings.Name = "lblFinalToppings";
            this.lblFinalToppings.Size = new System.Drawing.Size(0, 13);
            this.lblFinalToppings.TabIndex = 13;
            // 
            // lblFinalCrustType
            // 
            this.lblFinalCrustType.AutoSize = true;
            this.lblFinalCrustType.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFinalCrustType.ForeColor = System.Drawing.Color.Black;
            this.lblFinalCrustType.Location = new System.Drawing.Point(468, 131);
            this.lblFinalCrustType.Name = "lblFinalCrustType";
            this.lblFinalCrustType.Size = new System.Drawing.Size(0, 13);
            this.lblFinalCrustType.TabIndex = 14;
            this.lblFinalCrustType.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblPlaceToEat
            // 
            this.lblPlaceToEat.AutoSize = true;
            this.lblPlaceToEat.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlaceToEat.ForeColor = System.Drawing.Color.Black;
            this.lblPlaceToEat.Location = new System.Drawing.Point(469, 169);
            this.lblPlaceToEat.Name = "lblPlaceToEat";
            this.lblPlaceToEat.Size = new System.Drawing.Size(0, 13);
            this.lblPlaceToEat.TabIndex = 15;
            this.lblPlaceToEat.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // bxWholeProgram
            // 
            this.bxWholeProgram.Controls.Add(this.grCrustType);
            this.bxWholeProgram.Controls.Add(this.lblPlaceToEat);
            this.bxWholeProgram.Controls.Add(this.lblFinalCrustType);
            this.bxWholeProgram.Controls.Add(this.lblFinalToppings);
            this.bxWholeProgram.Controls.Add(this.lblFinalSize);
            this.bxWholeProgram.Controls.Add(this.lblPrice);
            this.bxWholeProgram.Controls.Add(this.label6);
            this.bxWholeProgram.Controls.Add(this.label5);
            this.bxWholeProgram.Controls.Add(this.label4);
            this.bxWholeProgram.Controls.Add(this.label3);
            this.bxWholeProgram.Controls.Add(this.label2);
            this.bxWholeProgram.Controls.Add(this.lblOrderSummery);
            this.bxWholeProgram.Controls.Add(this.grWhereToEat);
            this.bxWholeProgram.Controls.Add(this.grToppings);
            this.bxWholeProgram.Controls.Add(this.grSize);
            this.bxWholeProgram.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.bxWholeProgram.Location = new System.Drawing.Point(-4, 60);
            this.bxWholeProgram.Name = "bxWholeProgram";
            this.bxWholeProgram.Padding = new System.Windows.Forms.Padding(0);
            this.bxWholeProgram.Size = new System.Drawing.Size(750, 267);
            this.bxWholeProgram.TabIndex = 18;
            this.bxWholeProgram.TabStop = false;
            // 
            // chExtraCheese
            // 
            this.chExtraCheese.AutoSize = true;
            this.chExtraCheese.Location = new System.Drawing.Point(19, 20);
            this.chExtraCheese.Name = "chExtraCheese";
            this.chExtraCheese.Size = new System.Drawing.Size(91, 17);
            this.chExtraCheese.TabIndex = 0;
            this.chExtraCheese.Tag = "7";
            this.chExtraCheese.Text = "Extra Cheese";
            this.chExtraCheese.UseVisualStyleBackColor = true;
            this.chExtraCheese.CheckedChanged += new System.EventHandler(this.chExtraCheese_CheckedChanged);
            // 
            // chMashrooms
            // 
            this.chMashrooms.AutoSize = true;
            this.chMashrooms.Location = new System.Drawing.Point(19, 43);
            this.chMashrooms.Name = "chMashrooms";
            this.chMashrooms.Size = new System.Drawing.Size(80, 17);
            this.chMashrooms.TabIndex = 1;
            this.chMashrooms.Tag = "5";
            this.chMashrooms.Text = "Mashrooms";
            this.chMashrooms.UseVisualStyleBackColor = true;
            this.chMashrooms.CheckedChanged += new System.EventHandler(this.chMashrooms_CheckedChanged);
            // 
            // chTomatoes
            // 
            this.chTomatoes.AutoSize = true;
            this.chTomatoes.Location = new System.Drawing.Point(19, 66);
            this.chTomatoes.Name = "chTomatoes";
            this.chTomatoes.Size = new System.Drawing.Size(73, 17);
            this.chTomatoes.TabIndex = 2;
            this.chTomatoes.Tag = "3";
            this.chTomatoes.Text = "Tomatoes";
            this.chTomatoes.UseVisualStyleBackColor = true;
            this.chTomatoes.CheckedChanged += new System.EventHandler(this.chTomatoes_CheckedChanged);
            // 
            // chOnion
            // 
            this.chOnion.AutoSize = true;
            this.chOnion.Location = new System.Drawing.Point(110, 19);
            this.chOnion.Name = "chOnion";
            this.chOnion.Size = new System.Drawing.Size(54, 17);
            this.chOnion.TabIndex = 3;
            this.chOnion.Tag = "6";
            this.chOnion.Text = "Onion";
            this.chOnion.UseVisualStyleBackColor = true;
            this.chOnion.CheckedChanged += new System.EventHandler(this.chOnion_CheckedChanged);
            // 
            // chOlives
            // 
            this.chOlives.AutoSize = true;
            this.chOlives.Location = new System.Drawing.Point(110, 41);
            this.chOlives.Name = "chOlives";
            this.chOlives.Size = new System.Drawing.Size(55, 17);
            this.chOlives.TabIndex = 4;
            this.chOlives.Tag = "4";
            this.chOlives.Text = "Olives";
            this.chOlives.UseVisualStyleBackColor = true;
            this.chOlives.CheckedChanged += new System.EventHandler(this.chOlives_CheckedChanged);
            // 
            // chGreenPeppers
            // 
            this.chGreenPeppers.AutoSize = true;
            this.chGreenPeppers.Location = new System.Drawing.Point(110, 64);
            this.chGreenPeppers.Name = "chGreenPeppers";
            this.chGreenPeppers.Size = new System.Drawing.Size(97, 17);
            this.chGreenPeppers.TabIndex = 5;
            this.chGreenPeppers.Tag = "2";
            this.chGreenPeppers.Text = "Green Peppers";
            this.chGreenPeppers.UseVisualStyleBackColor = true;
            this.chGreenPeppers.CheckedChanged += new System.EventHandler(this.chGreenPeppers_CheckedChanged);
            // 
            // grToppings
            // 
            this.grToppings.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.grToppings.Controls.Add(this.chGreenPeppers);
            this.grToppings.Controls.Add(this.chOlives);
            this.grToppings.Controls.Add(this.chOnion);
            this.grToppings.Controls.Add(this.chTomatoes);
            this.grToppings.Controls.Add(this.chMashrooms);
            this.grToppings.Controls.Add(this.chExtraCheese);
            this.grToppings.Cursor = System.Windows.Forms.Cursors.Default;
            this.grToppings.Location = new System.Drawing.Point(181, 9);
            this.grToppings.Name = "grToppings";
            this.grToppings.Size = new System.Drawing.Size(220, 94);
            this.grToppings.TabIndex = 1;
            this.grToppings.TabStop = false;
            this.grToppings.Text = "Toppings";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(776, 403);
            this.Controls.Add(this.bxWholeProgram);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnPlaceOrder);
            this.Controls.Add(this.lblMakeYourPizzaLabel);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.Name = "Form1";
            this.Text = "Order Pizza";
            this.grSize.ResumeLayout(false);
            this.grSize.PerformLayout();
            this.grCrustType.ResumeLayout(false);
            this.grCrustType.PerformLayout();
            this.grWhereToEat.ResumeLayout(false);
            this.grWhereToEat.PerformLayout();
            this.bxWholeProgram.ResumeLayout(false);
            this.bxWholeProgram.PerformLayout();
            this.grToppings.ResumeLayout(false);
            this.grToppings.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblMakeYourPizzaLabel;
        private System.Windows.Forms.Button btnPlaceOrder;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.GroupBox grSize;
        private System.Windows.Forms.RadioButton rbLarge;
        private System.Windows.Forms.RadioButton rbMedium;
        private System.Windows.Forms.RadioButton rbSmall;
        private System.Windows.Forms.GroupBox grCrustType;
        private System.Windows.Forms.RadioButton rbThickCrust;
        private System.Windows.Forms.RadioButton rbThinCrust;
        private System.Windows.Forms.GroupBox grWhereToEat;
        private System.Windows.Forms.RadioButton rbTakeAway;
        private System.Windows.Forms.RadioButton rbDineIn;
        private System.Windows.Forms.Label lblOrderSummery;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblFinalSize;
        private System.Windows.Forms.Label lblFinalToppings;
        private System.Windows.Forms.Label lblFinalCrustType;
        private System.Windows.Forms.Label lblPlaceToEat;
        private System.Windows.Forms.GroupBox bxWholeProgram;
        private System.Windows.Forms.GroupBox grToppings;
        private System.Windows.Forms.CheckBox chGreenPeppers;
        private System.Windows.Forms.CheckBox chOlives;
        private System.Windows.Forms.CheckBox chOnion;
        private System.Windows.Forms.CheckBox chTomatoes;
        private System.Windows.Forms.CheckBox chMashrooms;
        private System.Windows.Forms.CheckBox chExtraCheese;
    }
}

