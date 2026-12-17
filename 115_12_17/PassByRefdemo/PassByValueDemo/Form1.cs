namespace PassByValueDemo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void originalValueTextBox_TextChanged(object sender, EventArgs e)
        {

        }
        private void startButton_Click(object sender, EventArgs e)
        {
            if (int.TryParse(originalValueTextBox.Text, out int a))
            {
                modifiedValueTextBox.Text = (a * 10).ToString();
            }
            else
            {
                MessageBox.Show("½Ð¿é¤J¼Æ¦r");
            }
        }
    }
}
