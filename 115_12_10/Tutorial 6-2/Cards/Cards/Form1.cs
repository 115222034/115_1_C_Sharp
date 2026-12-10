using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cards
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void showCardButton_Click(object sender, EventArgs e)
        {
           if(cardListBox.SelectedIndex != -1)
            {
                aaa(cardListBox.SelectedIndex.ToString());
            }
            else
            {
                MessageBox.Show("請選擇牌。");
            }
        }
        private void aaa(string b) {
            switch (b)
            {
                case "0":
                    c();
                    break;
                case "1":
                    d();
                    break;
                case "2":
                    e();
                    break;
            }
            
        }
        private void c() {
            aceSpadesPictureBox.Visible = true;
            tenHeartsPictureBox.Visible = false;
            kingClubsPictureBox.Visible = false;
        }
        private void d() {
            aceSpadesPictureBox.Visible = false;
            tenHeartsPictureBox.Visible = true;
            kingClubsPictureBox.Visible = false;
        }
        private void e() {
            aceSpadesPictureBox.Visible = false;
            tenHeartsPictureBox.Visible = false;
            kingClubsPictureBox.Visible = true;
        }
        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the form.
            this.Close();
        }

        private void cardListBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
