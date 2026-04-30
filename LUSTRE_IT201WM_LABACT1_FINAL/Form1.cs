using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LUSTRE_IT201WM_LABACT1_FINAL
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            cmbVehicleType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDiscount.DropDownStyle = ComboBoxStyle.DropDownList;

            txtPlate.TextChanged += new EventHandler(Input_Changed);
            cmbVehicleType.SelectedIndexChanged += new EventHandler(Input_Changed);
            txtHours.TextChanged += new EventHandler(Input_Changed);
            txtSlot.TextChanged += new EventHandler(Input_Changed);

            btnUpdateStatus.Click += new EventHandler(btnUpdateStatus_Click);
        }

        private void Input_Changed(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtPlate.Text) ||
                    cmbVehicleType.SelectedIndex == -1 ||
                    string.IsNullOrWhiteSpace(txtHours.Text) ||
                    string.IsNullOrWhiteSpace(txtSlot.Text))
                {
                    return;
                }

                if (!int.TryParse(txtHours.Text, out int hours)) return;

                Vehicle currentVehicle = new Vehicle(
                    txtPlate.Text,
                    cmbVehicleType.SelectedItem.ToString(),
                    hours,
                    txtSlot.Text
                );

                lblDisplayPlate.Text = currentVehicle.PlateNumber;
                lblDisplayInfo.Text = currentVehicle.Type;
                lblDisplayHours.Text = currentVehicle.Hours.ToString() + " hrs";
                lblDisplaySlot.Text = currentVehicle.Slot;

                double rate = 0;
                if (currentVehicle.Type == "Car") rate = 50;
                else if (currentVehicle.Type == "Motorcycle") rate = 30;
                else if (currentVehicle.Type == "Van") rate = 70;

                lblDisplayStandardFee.Text = "P" + (rate * currentVehicle.Hours).ToString();
                lblDisplayServiceCharge.Text = "P20";

                double total = currentVehicle.CalculateTotalFee();
                lblTotal.Text = "P" + total.ToString();
            }
            catch { }
        }

        private void SetSlotText(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
            {
                txtSlot.Text = btn.Name;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            btnUpdateStatus_Click(sender, e);
        }

        private void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtSlot.Text)) return;

                foreach (Control ctrl in groupBox3.Controls)
                {
                    if (ctrl is Button btn)
                    {
                        btn.BackColor = Color.Lime;
                        btn.ForeColor = Color.Black;
                        btn.Text = btn.Name;
                    }
                }

                foreach (Control ctrl in groupBox3.Controls)
                {
                    if (ctrl is Button btn && btn.Name == txtSlot.Text)
                    {
                        btn.BackColor = Color.Red;
                        btn.ForeColor = Color.White;
                        btn.Text = txtPlate.Text;
                        break;
                    }
                }
            }
            catch
            {
                MessageBox.Show("Please ensure all input fields are filled correctly.");
            }
        }

        private void btnProcessPayment_Click(object sender, EventArgs e)
        {
            try
            {
                double total = double.Parse(lblTotal.Text.Replace("P", ""));
                double paid = double.Parse(txtPayAmount.Text);

                if (cmbDiscount.Text == "Employee" || cmbDiscount.Text == "PWD/Senior Citizen")
                {
                    total *= 0.80;
                }

                if (paid >= total)
                {
                    double change = paid - total;
                    lblChange.Text = "P" + change.ToString("0.00");
                    MessageBox.Show("Payment Successful!");
                }
                else
                {
                    MessageBox.Show("Payment amount is insufficient.");
                }
            }
            catch
            {
                MessageBox.Show("Please calculate the fee and enter a valid payment amount first.");
            }
        }

        private void btnGenerateReceipt_Click(object sender, EventArgs e)
        {
            try
            {
                if (lblTotal.Text == "---" || lblTotal.Text == "P0") return;

                textBox6.Text = "== U.G. SMART PARKING ==\r\n\r\n" +
                                "PLATE NUMBER: " + lblDisplayPlate.Text + "\r\n" +
                                "VEHICLE TYPE: " + lblDisplayInfo.Text + "\r\n" +
                                "SLOT ASSIGNED: " + lblDisplaySlot.Text + "\r\n" +
                                "DURATION: " + lblDisplayHours.Text + "\r\n\r\n" +
                                "----------------------\r\n" +
                                "TOTAL DUE: " + lblTotal.Text + "\r\n" +
                                "AMOUNT PAID: P" + txtPayAmount.Text + "\r\n" +
                                "CHANGE: " + lblChange.Text + "\r\n\r\n" +
                                "== THANK YOU ==";
            }
            catch
            {
                MessageBox.Show("Please process a transaction before generating a receipt.");
            }
        }

        private void button39_Click(object sender, EventArgs e)
        {
            txtPlate.Clear();
            txtHours.Clear();
            txtSlot.Clear();
            txtPayAmount.Clear();
            textBox6.Clear();

            cmbVehicleType.SelectedIndex = -1;
            cmbDiscount.SelectedIndex = -1;

            lblDisplayPlate.Text = "---";
            lblDisplayInfo.Text = "---";
            lblDisplayHours.Text = "---";
            lblDisplaySlot.Text = "---";
            lblDisplayStandardFee.Text = "---";
            lblDisplayServiceCharge.Text = "---";
            lblTotal.Text = "---";
            lblChange.Text = "0";

           
        }

        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void groupBox2_Enter(object sender, EventArgs e) { }
        private void groupBox4_Enter(object sender, EventArgs e) { }
        private void groupBox6_Enter(object sender, EventArgs e) { }
        private void label10_Click(object sender, EventArgs e) { }
        private void Form1_Load(object sender, EventArgs e) { }

        private void A1_Click(object sender, EventArgs e) { SetSlotText(sender, e); }
        private void button3_Click(object sender, EventArgs e) { SetSlotText(sender, e); }
        private void A3_Click(object sender, EventArgs e) { SetSlotText(sender, e); }
        private void A4_Click(object sender, EventArgs e) { SetSlotText(sender, e); }
        private void A5_Click(object sender, EventArgs e) { SetSlotText(sender, e); }
        private void B1_Click(object sender, EventArgs e) { SetSlotText(sender, e); }
        private void B2_Click(object sender, EventArgs e) { SetSlotText(sender, e); }
        private void B3_Click(object sender, EventArgs e) { SetSlotText(sender, e); }
        private void B4_Click(object sender, EventArgs e) { SetSlotText(sender, e); }
        private void B5_Click(object sender, EventArgs e) { SetSlotText(sender, e); }
        private void C1_Click(object sender, EventArgs e) { SetSlotText(sender, e); }
        private void C2_Click(object sender, EventArgs e) { SetSlotText(sender, e); }
        private void C3_Click(object sender, EventArgs e) { SetSlotText(sender, e); }
        private void C4_Click(object sender, EventArgs e) { SetSlotText(sender, e); }
        private void C5_Click(object sender, EventArgs e) { SetSlotText(sender, e); }
        private void D1_Click(object sender, EventArgs e) { SetSlotText(sender, e); }
        private void D2_Click(object sender, EventArgs e) { SetSlotText(sender, e); }
        private void D3_Click(object sender, EventArgs e) { SetSlotText(sender, e); }
        private void D4_Click(object sender, EventArgs e) { SetSlotText(sender, e); }
        private void D5_Click(object sender, EventArgs e) { SetSlotText(sender, e); }
        private void E1_Click(object sender, EventArgs e) { SetSlotText(sender, e); }
        private void E2_Click(object sender, EventArgs e) { SetSlotText(sender, e); }
        private void E3_Click(object sender, EventArgs e) { SetSlotText(sender, e); }
        private void E4_Click(object sender, EventArgs e) { SetSlotText(sender, e); }
        private void E5_Click(object sender, EventArgs e) { SetSlotText(sender, e); }
        private void F1_Click(object sender, EventArgs e) { SetSlotText(sender, e); }
        private void F2_Click(object sender, EventArgs e) { SetSlotText(sender, e); }
        private void F3_Click(object sender, EventArgs e) { SetSlotText(sender, e); }
        private void F4_Click(object sender, EventArgs e) { SetSlotText(sender, e); }
        private void F5_Click(object sender, EventArgs e) { SetSlotText(sender, e); }
        private void G1_Click(object sender, EventArgs e) { SetSlotText(sender, e); }
        private void G2_Click(object sender, EventArgs e) { SetSlotText(sender, e); }
        private void G3_Click(object sender, EventArgs e) { SetSlotText(sender, e); }
        private void G4_Click(object sender, EventArgs e) { SetSlotText(sender, e); }
        private void G5_Click(object sender, EventArgs e) { SetSlotText(sender, e); }

        private void btnUpdateStatus_Click_1(object sender, EventArgs e)
        {

        }
    }
}