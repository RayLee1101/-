namespace 點燈遊戲
{
    partial class Form1
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置 Managed 資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.lbl1 = new System.Windows.Forms.Label();
            this.lbl2 = new System.Windows.Forms.Label();
            this.lbl3 = new System.Windows.Forms.Label();
            this.lbl6 = new System.Windows.Forms.Label();
            this.lbl5 = new System.Windows.Forms.Label();
            this.lbl4 = new System.Windows.Forms.Label();
            this.lbl7 = new System.Windows.Forms.Label();
            this.lbl8 = new System.Windows.Forms.Label();
            this.lbl9 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbl1
            // 
            this.lbl1.BackColor = System.Drawing.Color.Black;
            this.lbl1.Location = new System.Drawing.Point(12, 9);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(50, 50);
            this.lbl1.TabIndex = 0;
            this.lbl1.Click += new System.EventHandler(this.lbl9_Click);
            // 
            // lbl2
            // 
            this.lbl2.BackColor = System.Drawing.Color.Black;
            this.lbl2.Location = new System.Drawing.Point(68, 9);
            this.lbl2.Name = "lbl2";
            this.lbl2.Size = new System.Drawing.Size(50, 50);
            this.lbl2.TabIndex = 0;
            this.lbl2.Click += new System.EventHandler(this.lbl9_Click);
            // 
            // lbl3
            // 
            this.lbl3.BackColor = System.Drawing.Color.Black;
            this.lbl3.Location = new System.Drawing.Point(124, 9);
            this.lbl3.Name = "lbl3";
            this.lbl3.Size = new System.Drawing.Size(50, 50);
            this.lbl3.TabIndex = 0;
            this.lbl3.Click += new System.EventHandler(this.lbl9_Click);
            // 
            // lbl6
            // 
            this.lbl6.BackColor = System.Drawing.Color.Black;
            this.lbl6.Location = new System.Drawing.Point(124, 69);
            this.lbl6.Name = "lbl6";
            this.lbl6.Size = new System.Drawing.Size(50, 50);
            this.lbl6.TabIndex = 0;
            this.lbl6.Click += new System.EventHandler(this.lbl9_Click);
            // 
            // lbl5
            // 
            this.lbl5.BackColor = System.Drawing.Color.Black;
            this.lbl5.Location = new System.Drawing.Point(68, 69);
            this.lbl5.Name = "lbl5";
            this.lbl5.Size = new System.Drawing.Size(50, 50);
            this.lbl5.TabIndex = 0;
            this.lbl5.Click += new System.EventHandler(this.lbl9_Click);
            // 
            // lbl4
            // 
            this.lbl4.BackColor = System.Drawing.Color.Black;
            this.lbl4.Location = new System.Drawing.Point(12, 69);
            this.lbl4.Name = "lbl4";
            this.lbl4.Size = new System.Drawing.Size(50, 50);
            this.lbl4.TabIndex = 0;
            this.lbl4.Click += new System.EventHandler(this.lbl9_Click);
            // 
            // lbl7
            // 
            this.lbl7.BackColor = System.Drawing.Color.Black;
            this.lbl7.Location = new System.Drawing.Point(12, 131);
            this.lbl7.Name = "lbl7";
            this.lbl7.Size = new System.Drawing.Size(50, 50);
            this.lbl7.TabIndex = 0;
            this.lbl7.Click += new System.EventHandler(this.lbl9_Click);
            // 
            // lbl8
            // 
            this.lbl8.BackColor = System.Drawing.Color.Black;
            this.lbl8.Location = new System.Drawing.Point(68, 131);
            this.lbl8.Name = "lbl8";
            this.lbl8.Size = new System.Drawing.Size(50, 50);
            this.lbl8.TabIndex = 0;
            this.lbl8.Click += new System.EventHandler(this.lbl9_Click);
            // 
            // lbl9
            // 
            this.lbl9.BackColor = System.Drawing.Color.Black;
            this.lbl9.Location = new System.Drawing.Point(124, 131);
            this.lbl9.Name = "lbl9";
            this.lbl9.Size = new System.Drawing.Size(50, 50);
            this.lbl9.TabIndex = 0;
            this.lbl9.Click += new System.EventHandler(this.lbl9_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(199, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 1;
            this.button1.Text = "新遊戲";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(286, 196);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.lbl9);
            this.Controls.Add(this.lbl8);
            this.Controls.Add(this.lbl7);
            this.Controls.Add(this.lbl4);
            this.Controls.Add(this.lbl5);
            this.Controls.Add(this.lbl6);
            this.Controls.Add(this.lbl3);
            this.Controls.Add(this.lbl2);
            this.Controls.Add(this.lbl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.Label lbl2;
        private System.Windows.Forms.Label lbl3;
        private System.Windows.Forms.Label lbl6;
        private System.Windows.Forms.Label lbl5;
        private System.Windows.Forms.Label lbl4;
        private System.Windows.Forms.Label lbl7;
        private System.Windows.Forms.Label lbl8;
        private System.Windows.Forms.Label lbl9;
        private System.Windows.Forms.Button button1;
    }
}

