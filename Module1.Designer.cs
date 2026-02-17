namespace DevelopApplication
{
    partial class Module1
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
            this.button1 = new System.Windows.Forms.Button();
            this.cal1 = new System.Windows.Forms.TextBox();
            this.cal2 = new System.Windows.Forms.TextBox();
            this.Ans = new System.Windows.Forms.TextBox();
            this.Multiply = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(407, 305);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(59, 50);
            this.button1.TabIndex = 0;
            this.button1.Text = "+";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // cal1
            // 
            this.cal1.Location = new System.Drawing.Point(338, 93);
            this.cal1.Multiline = true;
            this.cal1.Name = "cal1";
            this.cal1.Size = new System.Drawing.Size(62, 54);
            this.cal1.TabIndex = 1;
            this.cal1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // cal2
            // 
            this.cal2.Location = new System.Drawing.Point(457, 93);
            this.cal2.Multiline = true;
            this.cal2.Name = "cal2";
            this.cal2.Size = new System.Drawing.Size(62, 54);
            this.cal2.TabIndex = 2;
            this.cal2.TextChanged += new System.EventHandler(this.cal2_TextChanged);
            // 
            // Ans
            // 
            this.Ans.Location = new System.Drawing.Point(582, 93);
            this.Ans.Multiline = true;
            this.Ans.Name = "Ans";
            this.Ans.Size = new System.Drawing.Size(62, 54);
            this.Ans.TabIndex = 3;
            this.Ans.TextChanged += new System.EventHandler(this.Ans_TextChanged);
            // 
            // Multiply
            // 
            this.Multiply.Location = new System.Drawing.Point(497, 305);
            this.Multiply.Name = "Multiply";
            this.Multiply.Size = new System.Drawing.Size(53, 50);
            this.Multiply.TabIndex = 4;
            this.Multiply.Text = "X";
            this.Multiply.UseVisualStyleBackColor = true;
            this.Multiply.Click += new System.EventHandler(this.Multiply_Click);
            // 
            // Module1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1108, 534);
            this.Controls.Add(this.Multiply);
            this.Controls.Add(this.Ans);
            this.Controls.Add(this.cal2);
            this.Controls.Add(this.cal1);
            this.Controls.Add(this.button1);
            this.Name = "Module1";
            this.Text = "Module1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox cal1;
        private System.Windows.Forms.TextBox cal2;
        private System.Windows.Forms.TextBox Ans;
        private System.Windows.Forms.Button Multiply;
    }
}