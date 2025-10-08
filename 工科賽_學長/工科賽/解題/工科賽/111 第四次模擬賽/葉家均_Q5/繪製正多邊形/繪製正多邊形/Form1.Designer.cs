
namespace 繪製正多邊形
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
            this.pictureBox = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtNum = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.spColor = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtBold = new System.Windows.Forms.NumericUpDown();
            this.cbFill = new System.Windows.Forms.CheckBox();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtNum)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBold)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox
            // 
            this.pictureBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox.BackColor = System.Drawing.Color.White;
            this.pictureBox.Location = new System.Drawing.Point(12, 12);
            this.pictureBox.Name = "pictureBox";
            this.pictureBox.Size = new System.Drawing.Size(735, 532);
            this.pictureBox.TabIndex = 0;
            this.pictureBox.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 565);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(98, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "頂點數量N :";
            // 
            // txtNum
            // 
            this.txtNum.Location = new System.Drawing.Point(116, 562);
            this.txtNum.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.txtNum.Minimum = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.txtNum.Name = "txtNum";
            this.txtNum.Size = new System.Drawing.Size(85, 27);
            this.txtNum.TabIndex = 2;
            this.txtNum.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(221, 565);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "顔色：";
            // 
            // spColor
            // 
            this.spColor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.spColor.FormattingEnabled = true;
            this.spColor.Items.AddRange(new object[] {
            "黑色",
            "紅色",
            "綠色",
            "藍色"});
            this.spColor.Location = new System.Drawing.Point(286, 562);
            this.spColor.Name = "spColor";
            this.spColor.Size = new System.Drawing.Size(98, 24);
            this.spColor.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(390, 564);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 16);
            this.label3.TabIndex = 5;
            this.label3.Text = "粗細：";
            // 
            // txtBold
            // 
            this.txtBold.Location = new System.Drawing.Point(455, 562);
            this.txtBold.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.txtBold.Minimum = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.txtBold.Name = "txtBold";
            this.txtBold.Size = new System.Drawing.Size(85, 27);
            this.txtBold.TabIndex = 6;
            this.txtBold.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            // 
            // cbFill
            // 
            this.cbFill.AutoSize = true;
            this.cbFill.Location = new System.Drawing.Point(561, 564);
            this.cbFill.Name = "cbFill";
            this.cbFill.Size = new System.Drawing.Size(61, 20);
            this.cbFill.TabIndex = 7;
            this.cbFill.Text = "填滿";
            this.cbFill.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(656, 557);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(91, 32);
            this.button1.TabIndex = 8;
            this.button1.Text = "繪製";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(759, 601);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.cbFill);
            this.Controls.Add(this.txtBold);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.spColor);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtNum);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox);
            this.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.Name = "Form1";
            this.Text = "繪製正多邊形";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtNum)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBold)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown txtNum;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox spColor;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown txtBold;
        private System.Windows.Forms.CheckBox cbFill;
        private System.Windows.Forms.Button button1;
    }
}

