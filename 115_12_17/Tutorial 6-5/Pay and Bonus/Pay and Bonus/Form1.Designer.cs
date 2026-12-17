namespace Pay_and_Bonus
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.layoutTable = new System.Windows.Forms.TableLayoutPanel();
            this.grossPayPromptLabel = new System.Windows.Forms.Label();
            this.grossPayTextBox = new System.Windows.Forms.TextBox();
            this.bonusPromptLabel = new System.Windows.Forms.Label();
            this.bonusTextBox = new System.Windows.Forms.TextBox();
            this.outputDescriptionLabel = new System.Windows.Forms.Label();
            this.contributionLabel = new System.Windows.Forms.Label();
            this.calculateButton = new System.Windows.Forms.Button();
            this.exitButton = new System.Windows.Forms.Button();
            this.layoutTable.SuspendLayout();
            this.SuspendLayout();
            // 
            // layoutTable
            // 
            this.layoutTable.ColumnCount = 2;
            this.layoutTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.layoutTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.layoutTable.Controls.Add(this.grossPayPromptLabel, 0, 0);
            this.layoutTable.Controls.Add(this.grossPayTextBox, 1, 0);
            this.layoutTable.Controls.Add(this.bonusPromptLabel, 0, 1);
            this.layoutTable.Controls.Add(this.bonusTextBox, 1, 1);
            this.layoutTable.Controls.Add(this.outputDescriptionLabel, 0, 2);
            this.layoutTable.Controls.Add(this.contributionLabel, 1, 2);
            this.layoutTable.Controls.Add(this.calculateButton, 0, 3);
            this.layoutTable.Controls.Add(this.exitButton, 1, 3);
            this.layoutTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutTable.Location = new System.Drawing.Point(0, 0);
            this.layoutTable.Name = "layoutTable";
            this.layoutTable.Padding = new System.Windows.Forms.Padding(20);
            this.layoutTable.RowCount = 4;
            this.layoutTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.layoutTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.layoutTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.layoutTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.layoutTable.Size = new System.Drawing.Size(900, 500);
            this.layoutTable.TabIndex = 0;
            // 
            // grossPayPromptLabel
            // 
            this.grossPayPromptLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grossPayPromptLabel.Location = new System.Drawing.Point(24, 24);
            this.grossPayPromptLabel.Margin = new System.Windows.Forms.Padding(4);
            this.grossPayPromptLabel.Name = "grossPayPromptLabel";
            this.grossPayPromptLabel.Size = new System.Drawing.Size(422, 84);
            this.grossPayPromptLabel.TabIndex = 1;
            this.grossPayPromptLabel.Text = "總薪資：";
            this.grossPayPromptLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grossPayTextBox
            // 
            this.grossPayTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grossPayTextBox.Location = new System.Drawing.Point(454, 24);
            this.grossPayTextBox.Margin = new System.Windows.Forms.Padding(4);
            this.grossPayTextBox.Name = "grossPayTextBox";
            this.grossPayTextBox.Size = new System.Drawing.Size(422, 65);
            this.grossPayTextBox.TabIndex = 3;
            this.grossPayTextBox.TextChanged += new System.EventHandler(this.grossPayTextBox_TextChanged);
            // 
            // bonusPromptLabel
            // 
            this.bonusPromptLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bonusPromptLabel.Location = new System.Drawing.Point(24, 116);
            this.bonusPromptLabel.Margin = new System.Windows.Forms.Padding(4);
            this.bonusPromptLabel.Name = "bonusPromptLabel";
            this.bonusPromptLabel.Size = new System.Drawing.Size(422, 84);
            this.bonusPromptLabel.TabIndex = 2;
            this.bonusPromptLabel.Text = "獎金金額：";
            this.bonusPromptLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // bonusTextBox
            // 
            this.bonusTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bonusTextBox.Location = new System.Drawing.Point(454, 116);
            this.bonusTextBox.Margin = new System.Windows.Forms.Padding(4);
            this.bonusTextBox.Name = "bonusTextBox";
            this.bonusTextBox.Size = new System.Drawing.Size(422, 65);
            this.bonusTextBox.TabIndex = 4;
            // 
            // outputDescriptionLabel
            // 
            this.outputDescriptionLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.outputDescriptionLabel.Location = new System.Drawing.Point(24, 208);
            this.outputDescriptionLabel.Margin = new System.Windows.Forms.Padding(4);
            this.outputDescriptionLabel.Name = "outputDescriptionLabel";
            this.outputDescriptionLabel.Size = new System.Drawing.Size(422, 84);
            this.outputDescriptionLabel.TabIndex = 5;
            this.outputDescriptionLabel.Text = "退休金提撥：";
            this.outputDescriptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // contributionLabel
            // 
            this.contributionLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.contributionLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contributionLabel.Location = new System.Drawing.Point(454, 208);
            this.contributionLabel.Margin = new System.Windows.Forms.Padding(4);
            this.contributionLabel.Name = "contributionLabel";
            this.contributionLabel.Size = new System.Drawing.Size(422, 84);
            this.contributionLabel.TabIndex = 6;
            this.contributionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // calculateButton
            // 
            this.calculateButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.calculateButton.Location = new System.Drawing.Point(24, 300);
            this.calculateButton.Margin = new System.Windows.Forms.Padding(4);
            this.calculateButton.Name = "calculateButton";
            this.calculateButton.Size = new System.Drawing.Size(422, 176);
            this.calculateButton.TabIndex = 7;
            this.calculateButton.Text = "計算提撥金額";
            this.calculateButton.UseVisualStyleBackColor = true;
            this.calculateButton.Click += new System.EventHandler(this.calculateButton_Click);
            // 
            // exitButton
            // 
            this.exitButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.exitButton.Location = new System.Drawing.Point(454, 300);
            this.exitButton.Margin = new System.Windows.Forms.Padding(4);
            this.exitButton.Name = "exitButton";
            this.exitButton.Size = new System.Drawing.Size(422, 176);
            this.exitButton.TabIndex = 8;
            this.exitButton.Text = "離開";
            this.exitButton.UseVisualStyleBackColor = true;
            this.exitButton.Click += new System.EventHandler(this.exitButton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(24F, 48F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 500);
            this.Controls.Add(this.layoutTable);
            this.Font = new System.Drawing.Font("標楷體", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimumSize = new System.Drawing.Size(600, 400);
            this.Name = "Form1";
            this.Text = "薪資與獎金";
            this.layoutTable.ResumeLayout(false);
            this.layoutTable.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel layoutTable;
        private System.Windows.Forms.Label grossPayPromptLabel;
        private System.Windows.Forms.Label bonusPromptLabel;
        private System.Windows.Forms.TextBox grossPayTextBox;
        private System.Windows.Forms.TextBox bonusTextBox;
        private System.Windows.Forms.Label outputDescriptionLabel;
        private System.Windows.Forms.Label contributionLabel;
        private System.Windows.Forms.Button calculateButton;
        private System.Windows.Forms.Button exitButton;
    }
}

