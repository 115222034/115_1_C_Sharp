using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Time_Zone
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            switch (cityListBox.SelectedIndex)
            {
                case 0:
                    timeZoneLabel.Text = "山地時間";
                    break;
                case 1:
                    timeZoneLabel.Text = "夏威夷時間";
                    break;
                case 2:
                    timeZoneLabel.Text = "中部時間";
                    break;
                case 3:
                    timeZoneLabel.Text = "東部時間";
                    break;
                case 4:
                    timeZoneLabel.Text = "太平洋時間";
                    break;
                default:
                    timeZoneLabel.Text = "";
                    break;
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the form.
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            cityListBox.Items.Add("水牛城");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            cityListBox.Items.Clear();
        }.
        
    }
}
