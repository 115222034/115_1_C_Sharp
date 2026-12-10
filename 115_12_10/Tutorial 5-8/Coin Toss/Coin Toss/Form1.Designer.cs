namespace Coin_Toss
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
            this.components = new System.ComponentModel.Container();
            this.a1 = new System.Windows.Forms.PictureBox();
            this.a2 = new System.Windows.Forms.PictureBox();
            this.tossButton = new System.Windows.Forms.Button();
            this.exitButton = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.b1 = new System.Windows.Forms.PictureBox();
            this.b2 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.a1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.a2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.b1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.b2)).BeginInit();
            this.SuspendLayout();
            // 
            // a1
            // 
            this.a1.Image = global::Coin_Toss.Properties.Resources.Tails1;
            this.a1.Location = new System.Drawing.Point(50, 17);
            this.a1.Margin = new System.Windows.Forms.Padding(4);
            this.a1.Name = "a1";
            this.a1.Size = new System.Drawing.Size(255, 235);
            this.a1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.a1.TabIndex = 1;
            this.a1.TabStop = false;
            this.a1.Visible = false;
            // 
            // a2
            // 
            this.a2.Image = global::Coin_Toss.Properties.Resources.Heads1;
            this.a2.Location = new System.Drawing.Point(50, 17);
            this.a2.Margin = new System.Windows.Forms.Padding(4);
            this.a2.Name = "a2";
            this.a2.Size = new System.Drawing.Size(255, 235);
            this.a2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.a2.TabIndex = 0;
            this.a2.TabStop = false;
            // 
            // tossButton
            // 
            this.tossButton.Location = new System.Drawing.Point(174, 272);
            this.tossButton.Margin = new System.Windows.Forms.Padding(4);
            this.tossButton.Name = "tossButton";
            this.tossButton.Size = new System.Drawing.Size(112, 32);
            this.tossButton.TabIndex = 2;
            this.tossButton.Text = "擲硬幣";
            this.tossButton.UseVisualStyleBackColor = true;
            this.tossButton.Click += new System.EventHandler(this.tossButton_Click);
            // 
            // exitButton
            // 
            this.exitButton.Location = new System.Drawing.Point(380, 272);
            this.exitButton.Margin = new System.Windows.Forms.Padding(4);
            this.exitButton.Name = "exitButton";
            this.exitButton.Size = new System.Drawing.Size(112, 32);
            this.exitButton.TabIndex = 3;
            this.exitButton.Text = "退出";
            this.exitButton.UseVisualStyleBackColor = true;
            this.exitButton.Click += new System.EventHandler(this.exitButton_Click);
            // 
            // b1
            // 
            this.b1.Image = global::Coin_Toss.Properties.Resources.Heads1;
            this.b1.Location = new System.Drawing.Point(368, 17);
            this.b1.Margin = new System.Windows.Forms.Padding(4);
            this.b1.Name = "b1";
            this.b1.Size = new System.Drawing.Size(255, 235);
            this.b1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.b1.TabIndex = 4;
            this.b1.TabStop = false;
            // 
            // b2
            // 
            this.b2.Image = global::Coin_Toss.Properties.Resources.Tails1;
            this.b2.Location = new System.Drawing.Point(368, 17);
            this.b2.Margin = new System.Windows.Forms.Padding(4);
            this.b2.Name = "b2";
            this.b2.Size = new System.Drawing.Size(255, 235);
            this.b2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.b2.TabIndex = 5;
            this.b2.TabStop = false;
            this.b2.Visible = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(671, 317);
            this.Controls.Add(this.b2);
            this.Controls.Add(this.b1);
            this.Controls.Add(this.exitButton);
            this.Controls.Add(this.tossButton);
            this.Controls.Add(this.a2);
            this.Controls.Add(this.a1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.Text = "擲硬幣";
            ((System.ComponentModel.ISupportInitialize)(this.a1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.a2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.b1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.b2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox a2;
        private System.Windows.Forms.PictureBox a1;
        private System.Windows.Forms.Button tossButton;
        private System.Windows.Forms.Button exitButton;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.PictureBox b1;
        private System.Windows.Forms.PictureBox b2;
    }
}
