using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cups_To_Ounces
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // 杯數轉液量盎司的方法會接收杯數，並回傳相等的液量盎司。
     

        private void convertButton_Click(object sender, EventArgs e)
        {
            if (double.TryParse(cupsTextBox.Text, out double cups))
            {
                ouncesLabel.Text = (cups * 8).ToString();
            }
            else
            {
                MessageBox.Show("輸入格式錯誤，請輸入數字！");
                cupsTextBox.Clear();
                cupsTextBox.Focus();
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉視窗。
            this.Close();
        }

        private void cupsTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void ouncesLabel_Click(object sender, EventArgs e)
        {

        }
    }
}
