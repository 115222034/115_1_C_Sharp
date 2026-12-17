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
        // 負責運算，計算完成後 return 結果
        private int aa(int a)
        {
            return a * 10;
        }

        // 負責讀取資料及操作畫面
        private void startButton_Click(object sender, EventArgs e)
        {
            if (int.TryParse(originalValueTextBox.Text, out int a))
            {
                int result = aa(a);

                modifiedValueTextBox.Text = result.ToString();
            }
            else
            {
                MessageBox.Show("請輸入數字");
            }
        }
    }
}
