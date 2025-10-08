namespace _103_5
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
            this.txtbottom = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txttop = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtspecial = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.txtAns = new System.Windows.Forms.RichTextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(38, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(115, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "數字範圍(8位的數字)";
            // 
            // txtbottom
            // 
            this.txtbottom.Location = new System.Drawing.Point(159, 20);
            this.txtbottom.Name = "txtbottom";
            this.txtbottom.Size = new System.Drawing.Size(100, 22);
            this.txtbottom.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(265, 23);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(11, 12);
            this.label2.TabIndex = 2;
            this.label2.Text = "~";
            // 
            // txttop
            // 
            this.txttop.Location = new System.Drawing.Point(282, 20);
            this.txttop.Name = "txttop";
            this.txttop.Size = new System.Drawing.Size(100, 22);
            this.txttop.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(38, 56);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(223, 12);
            this.label3.TabIndex = 4;
            this.label3.Text = "個別數字(8位的數字，用逗號或空白分隔)";
            // 
            // txtspecial
            // 
            this.txtspecial.Location = new System.Drawing.Point(40, 71);
            this.txtspecial.Multiline = true;
            this.txtspecial.Name = "txtspecial";
            this.txtspecial.Size = new System.Drawing.Size(422, 58);
            this.txtspecial.TabIndex = 5;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(468, 69);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(103, 60);
            this.button1.TabIndex = 6;
            this.button1.Text = "產生整班Email";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtAns
            // 
            this.txtAns.Location = new System.Drawing.Point(40, 135);
            this.txtAns.Name = "txtAns";
            this.txtAns.Size = new System.Drawing.Size(531, 373);
            this.txtAns.TabIndex = 7;
            this.txtAns.Text = "";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(583, 520);
            this.Controls.Add(this.txtAns);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.txtspecial);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txttop);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtbottom);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtbottom;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txttop;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtspecial;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.RichTextBox txtAns;
    }
}

