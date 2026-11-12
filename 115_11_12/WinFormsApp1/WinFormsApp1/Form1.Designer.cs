namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            listBox1 = new ListBox();
            SuspendLayout();
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Items.AddRange(new object[] { "柴犬", "秋田犬", "柯基犬", "貴賓犬", "博美犬", "吉娃娃", "臘腸犬", "瑪爾濟斯", "比熊犬", "法國鬥牛犬", "英國鬥牛犬", "巴哥犬", "黃金獵犬", "拉布拉多犬", "哈士奇", "阿拉斯加雪橇犬", "薩摩耶犬", "邊境牧羊犬", "澳洲牧羊犬", "德國牧羊犬", "比利時牧羊犬", "杜賓犬", "羅威納犬", "大丹犬", "聖伯納犬", "伯恩山犬", "紐芬蘭犬", "松獅犬", "沙皮犬", "西施犬", "約克夏犬", "蝴蝶犬", "雪納瑞", "迷你杜賓犬", "西高地白㹴", "傑克羅素㹴", "牛頭㹴", "史賓格犬", "可卡犬", "英國獵狐犬", "巴吉度獵犬", "米格魯", "靈緹犬", "惠比特犬", "阿富汗獵犬", "波索爾犬", "羅得西亞背脊犬", "大麥町犬", "拳師犬", "凱恩㹴", "愛爾蘭㹴", "蘇格蘭㹴", "日本尖嘴犬", "美國可卡犬", "葡萄牙水犬", "標準貴賓犬", "玩具貴賓犬", "迷你貴賓犬", "絲毛㹴", "藏獒", "中華田園犬" });
            listBox1.Location = new Point(379, 148);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(285, 211);
            listBox1.TabIndex = 0;
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(listBox1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private ListBox listBox1;
    }
}
