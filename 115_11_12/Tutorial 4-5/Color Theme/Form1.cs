using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Color_Theme
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
int color = 3;

        private void yellowRadioButton_CheckedChanged(object sender, EventArgs e)
        {
             color = 0;
        }

        private void redRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            color = 1;
        }

        private void whiteRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            color = 2;

        }

        private void normalRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            color = 3;

        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉表單。
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            switch (color)
            {
                case 0:
                    BackColor = Color.Yellow;
                    break;
                case 1:
                    BackColor = Color.Red;
                    break;
                case 2:
                    BackColor = Color.White;
                    break;
                case 3:
                    BackColor = SystemColors.Control;
                    break;
            }
        }
    }
}

