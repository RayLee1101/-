namespace _01_Q3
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
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器
        /// 修改這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.txtdata = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.txttotal = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtm1 = new System.Windows.Forms.TextBox();
            this.txtm2 = new System.Windows.Forms.TextBox();
            this.txtm3 = new System.Windows.Forms.TextBox();
            this.txtm4 = new System.Windows.Forms.TextBox();
            this.txtm5 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.Location = new System.Drawing.Point(26, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(184, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "請輸入大於二的正整數：";
            // 
            // txtdata
            // 
            this.txtdata.Location = new System.Drawing.Point(216, 23);
            this.txtdata.Name = "txtdata";
            this.txtdata.Size = new System.Drawing.Size(100, 22);
            this.txtdata.TabIndex = 1;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(135, 56);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 2;
            this.button1.Text = "計算";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txttotal
            // 
            this.txttotal.Location = new System.Drawing.Point(216, 95);
            this.txttotal.Name = "txttotal";
            this.txttotal.Size = new System.Drawing.Size(100, 22);
            this.txttotal.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label2.Location = new System.Drawing.Point(122, 95);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(88, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "質數總數：";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label3.Location = new System.Drawing.Point(161, 135);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(120, 16);
            this.label3.TabIndex = 5;
            this.label3.Text = "最大之五個質數";
            // 
            // txtm1
            // 
            this.txtm1.Location = new System.Drawing.Point(29, 191);
            this.txtm1.Name = "txtm1";
            this.txtm1.Size = new System.Drawing.Size(100, 22);
            this.txtm1.TabIndex = 6;
            // 
            // txtm2
            // 
            this.txtm2.Location = new System.Drawing.Point(135, 191);
            this.txtm2.Name = "txtm2";
            this.txtm2.Size = new System.Drawing.Size(100, 22);
            this.txtm2.TabIndex = 7;
            // 
            // txtm3
            // 
            this.txtm3.Location = new System.Drawing.Point(241, 191);
            this.txtm3.Name = "txtm3";
            this.txtm3.Size = new System.Drawing.Size(100, 22);
            this.txtm3.TabIndex = 8;
            // 
            // txtm4
            // 
            this.txtm4.Location = new System.Drawing.Point(347, 191);
            this.txtm4.Name = "txtm4";
            this.txtm4.Size = new System.Drawing.Size(100, 22);
            this.txtm4.TabIndex = 9;
            // 
            // txtm5
            // 
            this.txtm5.Location = new System.Drawing.Point(453, 191);
            this.txtm5.Name = "txtm5";
            this.txtm5.Size = new System.Drawing.Size(100, 22);
            this.txtm5.TabIndex = 10;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(675, 264);
            this.Controls.Add(this.txtm5);
            this.Controls.Add(this.txtm4);
            this.Controls.Add(this.txtm3);
            this.Controls.Add(this.txtm2);
            this.Controls.Add(this.txtm1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txttotal);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.txtdata);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtdata;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txttotal;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtm1;
        private System.Windows.Forms.TextBox txtm2;
        private System.Windows.Forms.TextBox txtm3;
        private System.Windows.Forms.TextBox txtm4;
        private System.Windows.Forms.TextBox txtm5;
    }
}

