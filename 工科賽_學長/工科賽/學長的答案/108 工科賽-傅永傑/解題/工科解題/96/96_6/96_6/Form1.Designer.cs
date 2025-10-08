namespace _96_6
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
            this.label1 = new System.Windows.Forms.Label();
            this.txtE1 = new System.Windows.Forms.TextBox();
            this.txtN1 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtM1 = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.txtC1 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtM2 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.txtC2 = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtN2 = new System.Windows.Forms.TextBox();
            this.txtD2 = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(37, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "公開金鑰";
            // 
            // txtE1
            // 
            this.txtE1.Location = new System.Drawing.Point(96, 34);
            this.txtE1.Name = "txtE1";
            this.txtE1.Size = new System.Drawing.Size(58, 22);
            this.txtE1.TabIndex = 1;
            this.txtE1.Text = "8315";
            // 
            // txtN1
            // 
            this.txtN1.Location = new System.Drawing.Point(160, 34);
            this.txtN1.Name = "txtN1";
            this.txtN1.Size = new System.Drawing.Size(58, 22);
            this.txtN1.TabIndex = 2;
            this.txtN1.Text = "68269";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(61, 90);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(29, 12);
            this.label2.TabIndex = 3;
            this.label2.Text = "明文";
            // 
            // txtM1
            // 
            this.txtM1.Location = new System.Drawing.Point(96, 87);
            this.txtM1.Name = "txtM1";
            this.txtM1.Size = new System.Drawing.Size(122, 22);
            this.txtM1.TabIndex = 4;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(96, 136);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(67, 23);
            this.button1.TabIndex = 5;
            this.button1.Text = "加密";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtC1
            // 
            this.txtC1.Location = new System.Drawing.Point(96, 181);
            this.txtC1.Name = "txtC1";
            this.txtC1.Size = new System.Drawing.Size(257, 22);
            this.txtC1.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(61, 184);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(29, 12);
            this.label3.TabIndex = 6;
            this.label3.Text = "密文";
            // 
            // txtM2
            // 
            this.txtM2.Location = new System.Drawing.Point(96, 391);
            this.txtM2.Name = "txtM2";
            this.txtM2.Size = new System.Drawing.Size(286, 22);
            this.txtM2.TabIndex = 15;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(61, 394);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(29, 12);
            this.label4.TabIndex = 14;
            this.label4.Text = "明文";
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(96, 346);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(67, 23);
            this.button2.TabIndex = 13;
            this.button2.Text = "加密";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // txtC2
            // 
            this.txtC2.Location = new System.Drawing.Point(96, 297);
            this.txtC2.Name = "txtC2";
            this.txtC2.Size = new System.Drawing.Size(286, 22);
            this.txtC2.TabIndex = 12;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(61, 300);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(29, 12);
            this.label5.TabIndex = 11;
            this.label5.Text = "密文";
            // 
            // txtN2
            // 
            this.txtN2.Location = new System.Drawing.Point(160, 244);
            this.txtN2.Name = "txtN2";
            this.txtN2.Size = new System.Drawing.Size(58, 22);
            this.txtN2.TabIndex = 10;
            // 
            // txtD2
            // 
            this.txtD2.Location = new System.Drawing.Point(96, 244);
            this.txtD2.Name = "txtD2";
            this.txtD2.Size = new System.Drawing.Size(58, 22);
            this.txtD2.TabIndex = 9;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(37, 254);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(53, 12);
            this.label6.TabIndex = 8;
            this.label6.Text = "私密金鑰";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(720, 457);
            this.Controls.Add(this.txtM2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.txtC2);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtN2);
            this.Controls.Add(this.txtD2);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtC1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.txtM1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtN1);
            this.Controls.Add(this.txtE1);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtE1;
        private System.Windows.Forms.TextBox txtN1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtM1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txtC1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtM2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox txtC2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtN2;
        private System.Windows.Forms.TextBox txtD2;
        private System.Windows.Forms.Label label6;
    }
}

