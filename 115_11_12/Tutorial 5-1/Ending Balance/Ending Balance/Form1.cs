using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ending_Balance
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void calculateButton_Click(object sender, EventArgs e)
        {
            double a = 0;
            int b =0;
            if (double.TryParse(startingBalTextBox.Text , out a)) {
                if (int.TryParse(monthsTextBox.Text, out b))
                {
                    for (int i = 0; i < b; i++)
                    { a = a * 1.05; }
                    endingBalanceLabel.Text = a.ToString();
                }
                else { MessageBox.Show("輸入的不是數字"); }

            }
            else { MessageBox.Show("輸入的不是數字"); }
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            // 清除 TextBoxes 和 endingBalanceLabel 控制項的內容。
            startingBalTextBox.Text = "";
            monthsTextBox.Text = "";
            endingBalanceLabel.Text = "";

            // 重設焦點。
            startingBalTextBox.Focus();
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉表單。
            this.Close();
        }
    }
}
