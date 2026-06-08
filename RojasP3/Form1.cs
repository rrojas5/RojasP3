// =======================================================
// Name: Randall Rojas
// Email: rrojas5@student.cnm.edu
// File: Form1.cs
// Assignment: RojasP3
// Purpose: Handles the Logo Store Windows Form events,
// creates a LogoOrderItem object, and displays the order
// summary.
// =======================================================

using System;
using System.Windows.Forms;

namespace RojasP3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            numColors.Visible = false;
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                LogoOrderItem order = new LogoOrderItem(textEngraving.Text, chkLogo.Checked);

                order.ItemID = int.Parse(orderNumber.Text);
                order.NumItems = int.Parse(numItems.Text);

                if (radPen.Checked)
                {
                    order.ItemType = "pen";
                }
                else if (radMug.Checked)
                {
                    order.ItemType = "mug";
                }
                else if (radUSB.Checked)
                {
                    order.ItemType = "usb";
                }
                else
                {
                    order.ItemType = "mug";
                }

                if (chkLogo.Checked)
                {
                    order.NumColors = int.Parse(numColors.Text);
                }
                else
                {
                    order.NumColors = 0;
                }

                results.Text = order.GetOrderSummary();
            }
            catch (Exception ex)
            {
                results.Text = ex.Message;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            orderNumber.Clear();
            numItems.Clear();
            textEngraving.Clear();
            numColors.Clear();
            results.Clear();

            chkLogo.Checked = false;
            radPen.Checked = false;
            radMug.Checked = false;
            radUSB.Checked = false;

            numColors.Visible = false;
        }

        private void chkLogo_CheckedChanged(object sender, EventArgs e)
        {
            numColors.Visible = chkLogo.Checked;

            if (!chkLogo.Checked)
            {
                numColors.Clear();
            }
        }
    }
}