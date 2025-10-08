namespace _101_4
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
            this.pb = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtpos1 = new System.Windows.Forms.TextBox();
            this.txtpos2 = new System.Windows.Forms.TextBox();
            this.txtpos4 = new System.Windows.Forms.TextBox();
            this.txtpos3 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtlinestolines = new System.Windows.Forms.TextBox();
            this.txtdit = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.lblfont = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pb)).BeginInit();
            this.SuspendLayout();
            // 
            // pb
            // 
            this.pb.Location = new System.Drawing.Point(12, 12);
            this.pb.Name = "pb";
            this.pb.Size = new System.Drawing.Size(440, 340);
            this.pb.TabIndex = 0;
            this.pb.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(19, 372);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 12);
            this.label1.TabIndex = 1;
            this.label1.Text = "第1條線段座標";
            // 
            // txtpos1
            // 
            this.txtpos1.Location = new System.Drawing.Point(108, 362);
            this.txtpos1.Name = "txtpos1";
            this.txtpos1.Size = new System.Drawing.Size(67, 22);
            this.txtpos1.TabIndex = 2;
            this.txtpos1.Text = "-12,12";
            // 
            // txtpos2
            // 
            this.txtpos2.Location = new System.Drawing.Point(181, 362);
            this.txtpos2.Name = "txtpos2";
            this.txtpos2.Size = new System.Drawing.Size(67, 22);
            this.txtpos2.TabIndex = 3;
            this.txtpos2.Text = "12,-12";
            // 
            // txtpos4
            // 
            this.txtpos4.Location = new System.Drawing.Point(181, 390);
            this.txtpos4.Name = "txtpos4";
            this.txtpos4.Size = new System.Drawing.Size(67, 22);
            this.txtpos4.TabIndex = 6;
            this.txtpos4.Text = "18,15";
            // 
            // txtpos3
            // 
            this.txtpos3.Location = new System.Drawing.Point(108, 390);
            this.txtpos3.Name = "txtpos3";
            this.txtpos3.Size = new System.Drawing.Size(67, 22);
            this.txtpos3.TabIndex = 5;
            this.txtpos3.Text = "-10,5";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(19, 400);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(83, 12);
            this.label2.TabIndex = 4;
            this.label2.Text = "第2條線段座標";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label3.Location = new System.Drawing.Point(30, 427);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(72, 16);
            this.label3.TabIndex = 7;
            this.label3.Text = "兩條線段";
            // 
            // txtlinestolines
            // 
            this.txtlinestolines.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtlinestolines.Location = new System.Drawing.Point(108, 418);
            this.txtlinestolines.Name = "txtlinestolines";
            this.txtlinestolines.Size = new System.Drawing.Size(67, 27);
            this.txtlinestolines.TabIndex = 8;
            // 
            // txtdit
            // 
            this.txtdit.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtdit.Location = new System.Drawing.Point(312, 418);
            this.txtdit.Name = "txtdit";
            this.txtdit.Size = new System.Drawing.Size(140, 27);
            this.txtdit.TabIndex = 10;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label4.Location = new System.Drawing.Point(218, 427);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(88, 16);
            this.label4.TabIndex = 9;
            this.label4.Text = "相交點座標";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(254, 372);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 11;
            this.button1.Text = "重畫及判斷";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(335, 372);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 12;
            this.button2.Text = "清除";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // lblfont
            // 
            this.lblfont.AutoSize = true;
            this.lblfont.Font = new System.Drawing.Font("新細明體", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblfont.Location = new System.Drawing.Point(6, 9);
            this.lblfont.Name = "lblfont";
            this.lblfont.Size = new System.Drawing.Size(0, 11);
            this.lblfont.TabIndex = 13;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(469, 476);
            this.Controls.Add(this.lblfont);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.txtdit);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtlinestolines);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtpos4);
            this.Controls.Add(this.txtpos3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtpos2);
            this.Controls.Add(this.txtpos1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pb);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pb)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pb;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtpos1;
        private System.Windows.Forms.TextBox txtpos2;
        private System.Windows.Forms.TextBox txtpos4;
        private System.Windows.Forms.TextBox txtpos3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtlinestolines;
        private System.Windows.Forms.TextBox txtdit;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label lblfont;
    }
}

