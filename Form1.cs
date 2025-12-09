using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pizza_Project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        float CalculateSizePrice()
        {
            if (rbSmall.Checked)
                return Convert.ToSingle(rbSmall.Tag);
            if (rbMedium.Checked)
                return Convert.ToSingle(rbMedium.Tag);
            else
                return Convert.ToSingle(rbLarge.Tag);
        }
        float CalculateToppingsPrice()
        {
            float Toppings = 0;
            if(chExtraCheese.Checked)
            {
                Toppings += Convert.ToSingle(chExtraCheese.Tag);
            }
            if(chMashrooms.Checked)
            {
                Toppings += Convert.ToSingle(chMashrooms.Tag);
            }
            if(chTomatoes.Checked)
            {
                Toppings += Convert.ToSingle(chTomatoes.Tag);
            }
            if(chOnion.Checked)
            {
                Toppings += Convert.ToSingle(chOnion.Tag);
            }
            if(chOlives.Checked)
            {
                Toppings += Convert.ToSingle(chOlives.Tag);
            }
            if(chGreenPeppers.Checked)
            {
                Toppings += Convert.ToSingle(chGreenPeppers.Tag);
            }
            return Toppings;

        }
        float CalculateCrustTypePrice()
        {
            if (rbThickCrust.Checked)
                return Convert.ToSingle(rbThickCrust.Tag);
            else
                return Convert.ToSingle(rbThinCrust.Tag);
        }
        float CalculateTotalPrice()
        {
            return CalculateSizePrice() + CalculateToppingsPrice() + CalculateCrustTypePrice();
        }
        void UpdateTotalPrice()
        {
            lblPrice.Text = "$" + CalculateTotalPrice().ToString();
        }
        void UpdateSize()
        {
            UpdateTotalPrice();
            if(rbSmall.Checked)
            {
                lblFinalSize.Text = "Small";
                return;
            }
            if(rbMedium.Checked)
            {
                lblFinalSize.Text = "Medium";
                return;
            }
            if(rbLarge.Checked)
            {
                lblFinalSize.Text = "Large";
            }
        }
        void UpdateCrustType()
        {
            UpdateTotalPrice();
            if (rbThickCrust.Checked)
                lblFinalCrustType.Text = "Thick Crust";
            else
                lblFinalCrustType.Text = "Thin Crust";
        }
        private void rbSmall_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }
        private void rbMedium_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }
        private void rbLarge_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }
        private void rbThinCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrustType();
        }
        private void rbThickCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrustType();
        }
        void UpdateToppings()
        {
            int line = 0;
            UpdateTotalPrice();
            string sToppings = "";
            if(chExtraCheese.Checked)
            {
                sToppings += "Extra Cheese, ";
                line++;
                if (line == 3)
                {
                    sToppings += "\n";
                }
            }
            if(chMashrooms.Checked)
            {
                sToppings += "Mashrooms, ";
                line++;
                if (line == 3)
                {
                    sToppings += "\n";
                }
            }
            if(chTomatoes.Checked)
            {
                sToppings += "Tomatoes, ";
                line++;
                if (line == 3)
                {
                    sToppings += "\n";
                }
            }
            if(chOnion.Checked)
            {
                sToppings += "Onion, ";
                line++;
                if (line == 3)
                {
                    sToppings += "\n";
                }
            }
            if(chOlives.Checked)
            {
                sToppings += "Olives, ";
                line++;
                if (line == 3)
                {
                    sToppings += "\n";
                }
            }
            if(chGreenPeppers.Checked)
            {
                sToppings += "Green Pepper, ";
                line++;
                if (line == 3)
                {
                    sToppings += "\n";
                }
            }
            if(sToppings.StartsWith(","))
            {
                sToppings = sToppings.Substring(1, sToppings.Length - 1).Trim();
            }
            if (sToppings.EndsWith(", "))
            {
                sToppings = sToppings.Substring(0, sToppings.Length - 2);
            }
            lblFinalToppings.Text = sToppings;
        }
        private void chExtraCheese_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }
        private void chMashrooms_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }
        private void chTomatoes_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }
        private void chOnion_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }
        private void chOlives_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }
        private void chGreenPeppers_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void rbDineIn_CheckedChanged(object sender, EventArgs e)
        {
            lblPlaceToEat.Text = "Dine In";
        }

        private void rbTakeAway_CheckedChanged(object sender, EventArgs e)
        {
            lblPlaceToEat.Text = "Take Away";
        }

        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Confirm Order", "Confirm"
                ,MessageBoxButtons.OKCancel, MessageBoxIcon.Question)==DialogResult.OK)
            {
                MessageBox.Show("Order Placed Successfully", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnPlaceOrder.Enabled = false;
                grSize.Enabled = false;
                grToppings.Enabled = false;
                grCrustType.Enabled = false;
                grWhereToEat.Enabled = false;
            }
            else
                MessageBox.Show("Update your order", "Update",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            //reset Groups
            grSize.Enabled = true;
            grToppings.Enabled = true;
            grCrustType.Enabled = true;
            grWhereToEat.Enabled = true;
            //reset Size
            rbMedium.Checked = true;
            //reset Toppings.
            chExtraCheese.Checked = false;
            chOnion.Checked = false;
            chMashrooms.Checked = false;
            chOlives.Checked = false;
            chTomatoes.Checked = false;
            chGreenPeppers.Checked = false;
            //reset CrustType
            rbThinCrust.Checked = true;
            //reset Where to Eat
            rbDineIn.Checked = true;
            //Reset Order Button
            btnPlaceOrder.Enabled = true;
        }
    }
}
