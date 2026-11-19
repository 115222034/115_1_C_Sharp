using System;
using System.Windows.Forms;

namespace EquipmentRental
{
    public partial class RentalForm : Form
    {




        int b = 0;
        public RentalForm()
        {
            InitializeComponent();
        }

        private void calculateButton_Click(object sender, EventArgs e)
        {
            dailyRateLabel.Text = "—";
            totalLabel.Text = "—";
            feedbackLabel.Text = "";
            int a = 0;
            // TODO 1：新增優惠結果標籤後，每次試算也要將它重設為「—」。

            int days;
            if (int.TryParse(daysTextBox.Text, out days))
            {
                if (days >= 1 && days <= 7)
                {
                    // TODO 2：用 if-else 檢查天數是否在 1～7 天內。
                    // TODO 3：在天數有效的分支內判斷日費及社團優惠。
                    // TODO 4：算出應付金額並更新三個結果欄位。
                    // 完成 TODO 2～4 後，用你的程式取代下一行。
                    if (days >= 1 && days <= 2) { a = days * 80; dailyRateLabel.Text = "80元"; label2.Text = "無優惠"; }
                    else if (days >= 3 && days <= 5)
                    {
                        a = days * 70;
                        dailyRateLabel.Text = "70元";
                        if (clubCheckBox.Checked == true) { a -= 30; label2.Text = "折抵30元"; }
                        else { label2.Text = "無優惠"; }
                    }
                    else
                    {
                        a = days * 60;
                        dailyRateLabel.Text = "60元";
                        if (clubCheckBox.Checked == true) { a -= 30; label2.Text = "折抵30元"; }
                        else { label2.Text = "無優惠"; }
                    }
                    totalLabel.Text = a.ToString() + "元";
                }
                else
                {
                    feedbackLabel.Text = "請輸入 1 到 7 之間的整數。";
                }
            }
            else
            {
                feedbackLabel.Text = "請輸入 1 到 7 之間的整數。";
            }
        }

        private void clubCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (b == 0) { b = 1; }
            if (b == 1) { b = 0; }
        }

        private void dailyRateLabel_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            dailyRateLabel.Text = "—";
            totalLabel.Text = "—";
            feedbackLabel.Text = "";
            daysTextBox.Text = "";
            label2.Text = "—";
            clubCheckBox.Checked = false;
        }
    }
}
