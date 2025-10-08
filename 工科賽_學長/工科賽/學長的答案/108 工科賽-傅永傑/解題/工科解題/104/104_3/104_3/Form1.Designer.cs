namespace _104_3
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
            this.label2 = new System.Windows.Forms.Label();
            this.txtSign = new System.Windows.Forms.TextBox();
            this.txtExponent = new System.Windows.Forms.TextBox();
            this.txtMantissa = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtAns = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.Location = new System.Drawing.Point(180, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(416, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "IEEE超127單精確度浮點二進制值轉換為十進制實數值系統";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label2.Location = new System.Drawing.Point(78, 46);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(120, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "IEEE Excess-127:";
            // 
            // txtSign
            // 
            this.txtSign.Location = new System.Drawing.Point(204, 46);
            this.txtSign.MaxLength = 1;
            this.txtSign.Name = "txtSign";
            this.txtSign.Size = new System.Drawing.Size(25, 22);
            this.txtSign.TabIndex = 2;
            this.txtSign.Text = "1";
            // 
            // txtExponent
            // 
            this.txtExponent.Location = new System.Drawing.Point(235, 46);
            this.txtExponent.MaxLength = 8;
            this.txtExponent.Name = "txtExponent";
            this.txtExponent.Size = new System.Drawing.Size(80, 22);
            this.txtExponent.TabIndex = 3;
            this.txtExponent.Text = "10000110";
            // 
            // txtMantissa
            // 
            this.txtMantissa.Location = new System.Drawing.Point(321, 46);
            this.txtMantissa.MaxLength = 23;
            this.txtMantissa.Name = "txtMantissa";
            this.txtMantissa.Size = new System.Drawing.Size(323, 22);
            this.txtMantissa.TabIndex = 4;
            this.txtMantissa.Text = "01000011110000000000000";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label11.Location = new System.Drawing.Point(78, 97);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(92, 16);
            this.label11.TabIndex = 5;
            this.label11.Text = "Real number:";
            // 
            // txtAns
            // 
            this.txtAns.Location = new System.Drawing.Point(176, 97);
            this.txtAns.Name = "txtAns";
            this.txtAns.Size = new System.Drawing.Size(468, 22);
            this.txtAns.TabIndex = 6;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(321, 163);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 7;
            this.button1.Text = "Random";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(569, 163);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 8;
            this.button2.Text = "Exit";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(488, 163);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 23);
            this.button3.TabIndex = 9;
            this.button3.Text = "Convert";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(785, 198);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.txtAns);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.txtMantissa);
            this.Controls.Add(this.txtExponent);
            this.Controls.Add(this.txtSign);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtSign;
        private System.Windows.Forms.TextBox txtExponent;
        private System.Windows.Forms.TextBox txtMantissa;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtAns;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
    }
}

