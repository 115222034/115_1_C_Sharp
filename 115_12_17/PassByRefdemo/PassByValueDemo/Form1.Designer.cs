namespace PassByValueDemo
{
    partial class Form1
    {
        private System.Windows.Forms.Label originalValueLabel;
        private System.Windows.Forms.TextBox originalValueTextBox;
        private System.Windows.Forms.Label modifiedValueLabel;
        private System.Windows.Forms.TextBox modifiedValueTextBox;
        private System.Windows.Forms.Button startButton;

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
            originalValueLabel = new Label();
            originalValueTextBox = new TextBox();
            modifiedValueLabel = new Label();
            modifiedValueTextBox = new TextBox();
            startButton = new Button();
            SuspendLayout();
            // 
            // originalValueLabel
            // 
            originalValueLabel.AutoSize = true;
            originalValueLabel.Font = new Font("標楷體", 20F, FontStyle.Bold);
            originalValueLabel.ForeColor = Color.MidnightBlue;
            originalValueLabel.Location = new Point(90, 85);
            originalValueLabel.Name = "originalValueLabel";
            originalValueLabel.Size = new Size(87, 36);
            originalValueLabel.TabIndex = 0;
            originalValueLabel.Text = "原值";
            // 
            // originalValueTextBox
            // 
            originalValueTextBox.BackColor = Color.White;
            originalValueTextBox.Font = new Font("標楷體", 20F);
            originalValueTextBox.Location = new Point(350, 75);
            originalValueTextBox.Name = "originalValueTextBox";
            originalValueTextBox.Size = new Size(330, 55);
            originalValueTextBox.TabIndex = 1;
            originalValueTextBox.TextChanged += originalValueTextBox_TextChanged;
            // 
            // modifiedValueLabel
            // 
            modifiedValueLabel.AutoSize = true;
            modifiedValueLabel.Font = new Font("標楷體", 20F, FontStyle.Bold);
            modifiedValueLabel.ForeColor = Color.MidnightBlue;
            modifiedValueLabel.Location = new Point(90, 175);
            modifiedValueLabel.Name = "modifiedValueLabel";
            modifiedValueLabel.Size = new Size(195, 36);
            modifiedValueLabel.TabIndex = 2;
            modifiedValueLabel.Text = "修改後的值";
            // 
            // modifiedValueTextBox
            // 
            modifiedValueTextBox.BackColor = Color.Honeydew;
            modifiedValueTextBox.Font = new Font("標楷體", 20F);
            modifiedValueTextBox.Location = new Point(350, 165);
            modifiedValueTextBox.Name = "modifiedValueTextBox";
            modifiedValueTextBox.ReadOnly = true;
            modifiedValueTextBox.Size = new Size(330, 55);
            modifiedValueTextBox.TabIndex = 3;
            // 
            // startButton
            // 
            startButton.BackColor = Color.CornflowerBlue;
            startButton.Font = new Font("標楷體", 20F, FontStyle.Bold);
            startButton.ForeColor = Color.White;
            startButton.Location = new Point(345, 300);
            startButton.Name = "startButton";
            startButton.Size = new Size(160, 60);
            startButton.TabIndex = 4;
            startButton.Text = "開始";
            startButton.UseVisualStyleBackColor = true;
            startButton.Click += startButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(850, 450);
            Controls.Add(startButton);
            Controls.Add(modifiedValueTextBox);
            Controls.Add(modifiedValueLabel);
            Controls.Add(originalValueTextBox);
            Controls.Add(originalValueLabel);
            Name = "Form1";
            Text = "傳值示範";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
