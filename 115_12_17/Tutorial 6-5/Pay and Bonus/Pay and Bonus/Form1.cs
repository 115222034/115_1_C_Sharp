using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pay_and_Bonus
{
    public partial class Form1 : Form
    {
        private const decimal CONTRIB_RATE = 0.05m;

        public Form1()
        {
            InitializeComponent();
        }

        private bool InputIsValid(TextBox inputTextBox, out decimal amount)
        {
            if (!decimal.TryParse(inputTextBox.Text, out amount) || amount < 0)
            {
                string fieldName = inputTextBox == grossPayTextBox ? "總薪資" : "獎金";
                MessageBox.Show(fieldName + "格式錯誤，請輸入大於或等於 0 的有效數字。", "輸入錯誤",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                grossPayTextBox.Clear();
                bonusTextBox.Clear();
                contributionLabel.Text = string.Empty;
                grossPayTextBox.Focus();
                grossPayTextBox.SelectAll();
                return false;
            }

            return true;
        }

        private void calculateButton_Click(object sender, EventArgs e)
        {
            decimal grossPay;
            decimal bonus;

            if (!InputIsValid(grossPayTextBox, out grossPay))
            {
                return;
            }

            if (!InputIsValid(bonusTextBox, out bonus))
            {
                return;
            }

            decimal totalPay = grossPay + bonus;
            decimal contribution = totalPay * CONTRIB_RATE;
            contributionLabel.Text = contribution.ToString("C2");
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the form.
            this.Close();
        }

        private void grossPayTextBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
