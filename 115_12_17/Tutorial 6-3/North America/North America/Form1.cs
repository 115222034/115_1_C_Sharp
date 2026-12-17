using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace North_America
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // The GetFileName method gets a filename from the
        // user and assigns it to the variable passed as
        // an argument.

        // The GetCountries method accpets a filename as an
        // argument. It opens the specified file and displays
        // its contents in the countriesListBox control.


        private void getCountriesButton_Click(object sender, EventArgs e)
        {
            string fileName;

            openFile.Filter = "Text Files (*.txt)|*.txt";

            if (openFile.ShowDialog() == DialogResult.OK)
            {
                fileName = openFile.FileName;
            }
            else
            {
                fileName = "";
            }

            if (fileName != "")
            {
                try
                {
                    string a;

                    StreamReader inputFile = File.OpenText(fileName);

                    countriesListBox.Items.Clear();

                    while (!inputFile.EndOfStream)
                    {
                        a = inputFile.ReadLine();
                        countriesListBox.Items.Add(a);
                    }

                    inputFile.Close();
                }
                catch (Exception)
                {
                    MessageBox.Show("檔案格式錯誤，請重新選擇檔案！");
                }
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the form.
            this.Close();
        }

        private void countriesListBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
