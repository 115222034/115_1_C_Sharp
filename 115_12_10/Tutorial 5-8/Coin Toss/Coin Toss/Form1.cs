using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Coin_Toss
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void tossButton_Click(object sender, EventArgs e)
        {
            Random random = new Random();
            int number = random.Next(1, 4);
            if (number == 1)
            {
                a1.Visible = false;
                a2.Visible = true;
                b1.Visible = false;
                b2.Visible = true;
            }
            else if (number == 2)
            {
                a1.Visible = true;
                a2.Visible = false;
                b1.Visible = false;
                b2.Visible = true;
            }
            else if (number == 3) {
                a1.Visible = false;
                a2.Visible = true;
                b1.Visible = true;
                b2.Visible = false;
            }
            else if (number == 4) {
                a1.Visible = true;
                a2.Visible = false;
                b1.Visible = true;
                b2.Visible = false;
            }

        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the form.
            this.Close();
        }
    }
}
