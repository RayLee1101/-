
namespace Q4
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
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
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
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.lb_t1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.lb_content2 = new System.Windows.Forms.Label();
            this.lb_num2 = new System.Windows.Forms.Label();
            this.lb_num1 = new System.Windows.Forms.Label();
            this.lb_content1 = new System.Windows.Forms.Label();
            this.lb_air = new System.Windows.Forms.Label();
            this.lb_t2 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(410, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "鍵入數值";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(469, 12);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 22);
            this.textBox1.TabIndex = 1;
            this.textBox1.Text = "9";
            // 
            // lb_t1
            // 
            this.lb_t1.AutoSize = true;
            this.lb_t1.Location = new System.Drawing.Point(12, 41);
            this.lb_t1.Name = "lb_t1";
            this.lb_t1.Size = new System.Drawing.Size(0, 12);
            this.lb_t1.TabIndex = 2;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(266, 41);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 63);
            this.button1.TabIndex = 3;
            this.button1.Text = "執行";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // lb_content2
            // 
            this.lb_content2.AutoSize = true;
            this.lb_content2.Location = new System.Drawing.Point(12, 190);
            this.lb_content2.Name = "lb_content2";
            this.lb_content2.Size = new System.Drawing.Size(65, 12);
            this.lb_content2.TabIndex = 14;
            this.lb_content2.Text = "顯示方向：";
            // 
            // lb_num2
            // 
            this.lb_num2.AutoSize = true;
            this.lb_num2.Location = new System.Drawing.Point(12, 177);
            this.lb_num2.Name = "lb_num2";
            this.lb_num2.Size = new System.Drawing.Size(41, 12);
            this.lb_num2.TabIndex = 13;
            this.lb_num2.Text = "數值：";
            // 
            // lb_num1
            // 
            this.lb_num1.AutoSize = true;
            this.lb_num1.Location = new System.Drawing.Point(12, 9);
            this.lb_num1.Name = "lb_num1";
            this.lb_num1.Size = new System.Drawing.Size(41, 12);
            this.lb_num1.TabIndex = 15;
            this.lb_num1.Text = "數值：";
            // 
            // lb_content1
            // 
            this.lb_content1.AutoSize = true;
            this.lb_content1.Location = new System.Drawing.Point(12, 22);
            this.lb_content1.Name = "lb_content1";
            this.lb_content1.Size = new System.Drawing.Size(53, 12);
            this.lb_content1.TabIndex = 16;
            this.lb_content1.Text = "顯示方向";
            // 
            // lb_air
            // 
            this.lb_air.AutoSize = true;
            this.lb_air.Location = new System.Drawing.Point(12, 202);
            this.lb_air.Name = "lb_air";
            this.lb_air.Size = new System.Drawing.Size(53, 12);
            this.lb_air.TabIndex = 17;
            this.lb_air.Text = "設為中空";
            // 
            // lb_t2
            // 
            this.lb_t2.AutoSize = true;
            this.lb_t2.Location = new System.Drawing.Point(12, 222);
            this.lb_t2.Name = "lb_t2";
            this.lb_t2.Size = new System.Drawing.Size(0, 12);
            this.lb_t2.TabIndex = 18;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(412, 41);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 38);
            this.button2.TabIndex = 28;
            this.button2.Text = "正向";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(494, 40);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 38);
            this.button3.TabIndex = 29;
            this.button3.Text = "垂直翻轉";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(412, 85);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(75, 38);
            this.button4.TabIndex = 30;
            this.button4.Text = "設為中空";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(412, 164);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(75, 38);
            this.button5.TabIndex = 31;
            this.button5.Text = "清除畫面";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // button6
            // 
            this.button6.Location = new System.Drawing.Point(494, 164);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(75, 38);
            this.button6.TabIndex = 32;
            this.button6.Text = "離開";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(587, 363);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.lb_t2);
            this.Controls.Add(this.lb_air);
            this.Controls.Add(this.lb_content1);
            this.Controls.Add(this.lb_num1);
            this.Controls.Add(this.lb_content2);
            this.Controls.Add(this.lb_num2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.lb_t1);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label lb_t1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lb_content2;
        private System.Windows.Forms.Label lb_num2;
        private System.Windows.Forms.Label lb_num1;
        private System.Windows.Forms.Label lb_content1;
        private System.Windows.Forms.Label lb_air;
        private System.Windows.Forms.Label lb_t2;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button6;
    }
}

