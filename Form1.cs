using System;
using System.Windows.Forms;

namespace Project_4
{
    public partial class Form1 : Form
    {
        int totalCredits = 0;

        public Form1()
        {
            InitializeComponent();

            // wire up button events
            button1.Click += Button1_Click; // add
            button2.Click += Button2_Click; // subtract
            button3.Click += Button3_Click; // reset

            UpdateTotalLabel();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            if (TryGetAmount(out int amount))
            {
                totalCredits += amount;
                UpdateTotalLabel();
            }
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            if (TryGetAmount(out int amount))
            {
                if (amount <= totalCredits)
                {
                    totalCredits -= amount;
                    UpdateTotalLabel();
                }
                else
                {
                    MessageBox.Show("Not enough credits to subtract.", "Insufficient Credits", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            totalCredits = 0;
            UpdateTotalLabel();
        }

        private bool TryGetAmount(out int amount)
        {
            amount = 0;
            var text = textBox1?.Text?.Trim();
            if (string.IsNullOrEmpty(text))
            {
                MessageBox.Show("Enter an amount first.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            if (!int.TryParse(text, out amount) || amount < 0)
            {
                MessageBox.Show("Please enter a valid non-negative whole number.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void UpdateTotalLabel()
        {
            if (lblTotal != null)
                lblTotal.Text = $"Total: {totalCredits}";
        }
    }
}
