namespace Engineer101_6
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
            this.txtfile = new System.Windows.Forms.TextBox();
            this.btnSend = new System.Windows.Forms.Button();
            this.txtout = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // txtfile
            // 
            this.txtfile.Location = new System.Drawing.Point(37, 24);
            this.txtfile.Name = "txtfile";
            this.txtfile.Size = new System.Drawing.Size(220, 22);
            this.txtfile.TabIndex = 0;
            // 
            // btnSend
            // 
            this.btnSend.Location = new System.Drawing.Point(263, 23);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(75, 23);
            this.btnSend.TabIndex = 1;
            this.btnSend.Text = "送出";
            this.btnSend.UseVisualStyleBackColor = true;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            // 
            // txtout
            // 
            this.txtout.Location = new System.Drawing.Point(37, 67);
            this.txtout.Multiline = true;
            this.txtout.Name = "txtout";
            this.txtout.Size = new System.Drawing.Size(301, 236);
            this.txtout.TabIndex = 2;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(377, 315);
            this.Controls.Add(this.txtout);
            this.Controls.Add(this.btnSend);
            this.Controls.Add(this.txtfile);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtfile;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.TextBox txtout;
    }
}

