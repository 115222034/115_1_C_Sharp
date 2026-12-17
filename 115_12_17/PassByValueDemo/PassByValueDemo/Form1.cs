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
        private void aa(int aa) { modifiedValueTextBox.Text = (aa * 10).ToString(); }
        private void startButton_Click(object sender, EventArgs e)
        {
            if (int.TryParse(originalValueTextBox.Text, out int a))
            {
                 aa(a);
            }
            else
            {
                MessageBox.Show("½Ð¿é¤J¼Æ¦r");
            }
        }
    }
}
