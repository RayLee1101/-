namespace WindowsFormsApplication1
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.檔案ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.檔案FToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.開啟彩色影像檔OpenColorImageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.結束離開ExitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.彩色影像轉灰階影像ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.劃出灰階影像直方圖ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.求最小灰階和最大灰階ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.球出現最多隻灰接和此機率ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.ofd1 = new System.Windows.Forms.OpenFileDialog();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtmin = new System.Windows.Forms.TextBox();
            this.txtmax = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtview = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtc = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.檔案ToolStripMenuItem,
            this.檔案FToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1368, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // 檔案ToolStripMenuItem
            // 
            this.檔案ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.開啟彩色影像檔OpenColorImageToolStripMenuItem,
            this.結束離開ExitToolStripMenuItem});
            this.檔案ToolStripMenuItem.Name = "檔案ToolStripMenuItem";
            this.檔案ToolStripMenuItem.Size = new System.Drawing.Size(57, 20);
            this.檔案ToolStripMenuItem.Text = "檔案(&F)";
            // 
            // 檔案FToolStripMenuItem
            // 
            this.檔案FToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.彩色影像轉灰階影像ToolStripMenuItem,
            this.劃出灰階影像直方圖ToolStripMenuItem,
            this.求最小灰階和最大灰階ToolStripMenuItem,
            this.球出現最多隻灰接和此機率ToolStripMenuItem});
            this.檔案FToolStripMenuItem.Name = "檔案FToolStripMenuItem";
            this.檔案FToolStripMenuItem.Size = new System.Drawing.Size(83, 20);
            this.檔案FToolStripMenuItem.Text = "功能要求(&C)";
            // 
            // 開啟彩色影像檔OpenColorImageToolStripMenuItem
            // 
            this.開啟彩色影像檔OpenColorImageToolStripMenuItem.Name = "開啟彩色影像檔OpenColorImageToolStripMenuItem";
            this.開啟彩色影像檔OpenColorImageToolStripMenuItem.Size = new System.Drawing.Size(265, 22);
            this.開啟彩色影像檔OpenColorImageToolStripMenuItem.Text = "開啟彩色影像檔(OpenColorImage)";
            this.開啟彩色影像檔OpenColorImageToolStripMenuItem.Click += new System.EventHandler(this.開啟彩色影像檔OpenColorImageToolStripMenuItem_Click);
            // 
            // 結束離開ExitToolStripMenuItem
            // 
            this.結束離開ExitToolStripMenuItem.Name = "結束離開ExitToolStripMenuItem";
            this.結束離開ExitToolStripMenuItem.Size = new System.Drawing.Size(265, 22);
            this.結束離開ExitToolStripMenuItem.Text = "結束離開(Exit)";
            this.結束離開ExitToolStripMenuItem.Click += new System.EventHandler(this.結束離開ExitToolStripMenuItem_Click);
            // 
            // 彩色影像轉灰階影像ToolStripMenuItem
            // 
            this.彩色影像轉灰階影像ToolStripMenuItem.Name = "彩色影像轉灰階影像ToolStripMenuItem";
            this.彩色影像轉灰階影像ToolStripMenuItem.Size = new System.Drawing.Size(218, 22);
            this.彩色影像轉灰階影像ToolStripMenuItem.Text = "彩色影像轉灰階影像";
            this.彩色影像轉灰階影像ToolStripMenuItem.Click += new System.EventHandler(this.彩色影像轉灰階影像ToolStripMenuItem_Click);
            // 
            // 劃出灰階影像直方圖ToolStripMenuItem
            // 
            this.劃出灰階影像直方圖ToolStripMenuItem.Name = "劃出灰階影像直方圖ToolStripMenuItem";
            this.劃出灰階影像直方圖ToolStripMenuItem.Size = new System.Drawing.Size(218, 22);
            this.劃出灰階影像直方圖ToolStripMenuItem.Text = "劃出灰階影像直方圖";
            this.劃出灰階影像直方圖ToolStripMenuItem.Click += new System.EventHandler(this.劃出灰階影像直方圖ToolStripMenuItem_Click);
            // 
            // 求最小灰階和最大灰階ToolStripMenuItem
            // 
            this.求最小灰階和最大灰階ToolStripMenuItem.Name = "求最小灰階和最大灰階ToolStripMenuItem";
            this.求最小灰階和最大灰階ToolStripMenuItem.Size = new System.Drawing.Size(218, 22);
            this.求最小灰階和最大灰階ToolStripMenuItem.Text = "求最小灰階和最大灰階";
            this.求最小灰階和最大灰階ToolStripMenuItem.Click += new System.EventHandler(this.求最小灰階和最大灰階ToolStripMenuItem_Click);
            // 
            // 球出現最多隻灰接和此機率ToolStripMenuItem
            // 
            this.球出現最多隻灰接和此機率ToolStripMenuItem.Name = "球出現最多隻灰接和此機率ToolStripMenuItem";
            this.球出現最多隻灰接和此機率ToolStripMenuItem.Size = new System.Drawing.Size(218, 22);
            this.球出現最多隻灰接和此機率ToolStripMenuItem.Text = "求出現最多之灰階和此機率";
            this.球出現最多隻灰接和此機率ToolStripMenuItem.Click += new System.EventHandler(this.球出現最多隻灰接和此機率ToolStripMenuItem_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Location = new System.Drawing.Point(12, 61);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(376, 383);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox2.Location = new System.Drawing.Point(470, 61);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(376, 383);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 2;
            this.pictureBox2.TabStop = false;
            // 
            // ofd1
            // 
            this.ofd1.FileName = "openFileDialog1";
            this.ofd1.FileOk += new System.ComponentModel.CancelEventHandler(this.ofd1_FileOk);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.Location = new System.Drawing.Point(12, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(176, 20);
            this.label1.TabIndex = 4;
            this.label1.Text = "彩色影像(Color Image)";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label2.Location = new System.Drawing.Point(466, 38);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(212, 20);
            this.label2.TabIndex = 5;
            this.label2.Text = "灰階影像(Gray Level Image)";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label3.Location = new System.Drawing.Point(976, 38);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(335, 20);
            this.label3.TabIndex = 6;
            this.label3.Text = "灰階影像直方圖(Histogram Graylevel Image)";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label4.Location = new System.Drawing.Point(12, 483);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(135, 20);
            this.label4.TabIndex = 7;
            this.label4.Text = "最小灰階(亮度)為:";
            // 
            // txtmin
            // 
            this.txtmin.Location = new System.Drawing.Point(16, 521);
            this.txtmin.Name = "txtmin";
            this.txtmin.Size = new System.Drawing.Size(218, 22);
            this.txtmin.TabIndex = 8;
            // 
            // txtmax
            // 
            this.txtmax.Location = new System.Drawing.Point(321, 521);
            this.txtmax.Name = "txtmax";
            this.txtmax.Size = new System.Drawing.Size(218, 22);
            this.txtmax.TabIndex = 10;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label5.Location = new System.Drawing.Point(317, 483);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(135, 20);
            this.label5.TabIndex = 9;
            this.label5.Text = "最大灰階(亮度)為:";
            // 
            // txtview
            // 
            this.txtview.Location = new System.Drawing.Point(715, 521);
            this.txtview.Name = "txtview";
            this.txtview.Size = new System.Drawing.Size(218, 22);
            this.txtview.TabIndex = 12;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label6.Location = new System.Drawing.Point(711, 483);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(183, 20);
            this.label6.TabIndex = 11;
            this.label6.Text = "出現最多之灰階(亮度)為:";
            // 
            // txtc
            // 
            this.txtc.Location = new System.Drawing.Point(1051, 521);
            this.txtc.Name = "txtc";
            this.txtc.Size = new System.Drawing.Size(218, 22);
            this.txtc.TabIndex = 14;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label7.Location = new System.Drawing.Point(1047, 483);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(183, 20);
            this.label7.TabIndex = 13;
            this.label7.Text = "最多灰階(亮度)之機率為:";
            // 
            // chart1
            // 
            this.chart1.BorderlineColor = System.Drawing.Color.Black;
            this.chart1.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
            chartArea3.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea3);
            this.chart1.Location = new System.Drawing.Point(980, 61);
            this.chart1.Name = "chart1";
            this.chart1.Size = new System.Drawing.Size(376, 383);
            this.chart1.TabIndex = 15;
            this.chart1.Text = "chart1";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1368, 583);
            this.Controls.Add(this.chart1);
            this.Controls.Add(this.txtc);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtview);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtmax);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtmin);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem 檔案ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 開啟彩色影像檔OpenColorImageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 結束離開ExitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 檔案FToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 彩色影像轉灰階影像ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 劃出灰階影像直方圖ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 求最小灰階和最大灰階ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 球出現最多隻灰接和此機率ToolStripMenuItem;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.OpenFileDialog ofd1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtmin;
        private System.Windows.Forms.TextBox txtmax;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtview;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtc;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
    }
}

