namespace _100_4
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.檔案ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.開啟彩色檔案ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.結束離開ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.功能要求ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.彩色影像轉灰階影像ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.畫出灰階影像質方圖ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.求最小灰階和最大灰階ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.求出現最多灰階和此機率ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.menuStrip1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.檔案ToolStripMenuItem,
            this.功能要求ToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1961, 38);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // 檔案ToolStripMenuItem
            // 
            this.檔案ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.開啟彩色檔案ToolStripMenuItem,
            this.結束離開ToolStripMenuItem});
            this.檔案ToolStripMenuItem.Name = "檔案ToolStripMenuItem";
            this.檔案ToolStripMenuItem.Size = new System.Drawing.Size(81, 34);
            this.檔案ToolStripMenuItem.Text = "檔案";
            this.檔案ToolStripMenuItem.Click += new System.EventHandler(this.檔案ToolStripMenuItem_Click);
            // 
            // 開啟彩色檔案ToolStripMenuItem
            // 
            this.開啟彩色檔案ToolStripMenuItem.Name = "開啟彩色檔案ToolStripMenuItem";
            this.開啟彩色檔案ToolStripMenuItem.Size = new System.Drawing.Size(359, 44);
            this.開啟彩色檔案ToolStripMenuItem.Text = "開啟彩色檔案";
            this.開啟彩色檔案ToolStripMenuItem.Click += new System.EventHandler(this.開啟彩色檔案ToolStripMenuItem_Click);
            // 
            // 結束離開ToolStripMenuItem
            // 
            this.結束離開ToolStripMenuItem.Name = "結束離開ToolStripMenuItem";
            this.結束離開ToolStripMenuItem.Size = new System.Drawing.Size(359, 44);
            this.結束離開ToolStripMenuItem.Text = "結束離開";
            this.結束離開ToolStripMenuItem.Click += new System.EventHandler(this.結束離開ToolStripMenuItem_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.pictureBox1);
            this.groupBox1.Location = new System.Drawing.Point(13, 79);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(548, 601);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "彩色影像";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(6, 35);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(536, 560);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Location = new System.Drawing.Point(6, 35);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(536, 560);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 4;
            this.pictureBox2.TabStop = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.pictureBox2);
            this.groupBox2.Location = new System.Drawing.Point(600, 79);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(548, 601);
            this.groupBox2.TabIndex = 5;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "灰階影像";
            // 
            // 功能要求ToolStripMenuItem
            // 
            this.功能要求ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.彩色影像轉灰階影像ToolStripMenuItem,
            this.畫出灰階影像質方圖ToolStripMenuItem,
            this.求最小灰階和最大灰階ToolStripMenuItem,
            this.求出現最多灰階和此機率ToolStripMenuItem});
            this.功能要求ToolStripMenuItem.Name = "功能要求ToolStripMenuItem";
            this.功能要求ToolStripMenuItem.Size = new System.Drawing.Size(129, 34);
            this.功能要求ToolStripMenuItem.Text = "功能要求";
            // 
            // 彩色影像轉灰階影像ToolStripMenuItem
            // 
            this.彩色影像轉灰階影像ToolStripMenuItem.Name = "彩色影像轉灰階影像ToolStripMenuItem";
            this.彩色影像轉灰階影像ToolStripMenuItem.Size = new System.Drawing.Size(409, 44);
            this.彩色影像轉灰階影像ToolStripMenuItem.Text = "彩色影像轉灰階影像";
            this.彩色影像轉灰階影像ToolStripMenuItem.Click += new System.EventHandler(this.彩色影像轉灰階影像ToolStripMenuItem_Click);
            // 
            // 畫出灰階影像質方圖ToolStripMenuItem
            // 
            this.畫出灰階影像質方圖ToolStripMenuItem.Name = "畫出灰階影像質方圖ToolStripMenuItem";
            this.畫出灰階影像質方圖ToolStripMenuItem.Size = new System.Drawing.Size(409, 44);
            this.畫出灰階影像質方圖ToolStripMenuItem.Text = "畫出灰階影像質方圖";
            this.畫出灰階影像質方圖ToolStripMenuItem.Click += new System.EventHandler(this.畫出灰階影像質方圖ToolStripMenuItem_Click);
            // 
            // 求最小灰階和最大灰階ToolStripMenuItem
            // 
            this.求最小灰階和最大灰階ToolStripMenuItem.Name = "求最小灰階和最大灰階ToolStripMenuItem";
            this.求最小灰階和最大灰階ToolStripMenuItem.Size = new System.Drawing.Size(409, 44);
            this.求最小灰階和最大灰階ToolStripMenuItem.Text = "求最小灰階和最大灰階";
            this.求最小灰階和最大灰階ToolStripMenuItem.Click += new System.EventHandler(this.求最小灰階和最大灰階ToolStripMenuItem_Click);
            // 
            // 求出現最多灰階和此機率ToolStripMenuItem
            // 
            this.求出現最多灰階和此機率ToolStripMenuItem.Name = "求出現最多灰階和此機率ToolStripMenuItem";
            this.求出現最多灰階和此機率ToolStripMenuItem.Size = new System.Drawing.Size(409, 44);
            this.求出現最多灰階和此機率ToolStripMenuItem.Text = "求出現最多灰階和此機率";
            this.求出現最多灰階和此機率ToolStripMenuItem.Click += new System.EventHandler(this.求出現最多灰階和此機率ToolStripMenuItem_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.chart1);
            this.groupBox3.Location = new System.Drawing.Point(1189, 79);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(760, 601);
            this.groupBox3.TabIndex = 6;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "灰階影像直方圖";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 696);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(218, 24);
            this.label1.TabIndex = 7;
            this.label1.Text = "最小灰階(亮度)為：";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(19, 736);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(197, 36);
            this.textBox1.TabIndex = 8;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(476, 736);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(197, 36);
            this.textBox2.TabIndex = 10;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(472, 696);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(218, 24);
            this.label2.TabIndex = 9;
            this.label2.Text = "最大灰階(亮度)為：";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(1053, 736);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(197, 36);
            this.textBox3.TabIndex = 12;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(1049, 696);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(266, 24);
            this.label3.TabIndex = 11;
            this.label3.Text = "出現最多灰階(亮度)為：";
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(1507, 736);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(197, 36);
            this.textBox4.TabIndex = 14;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(1461, 696);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(290, 24);
            this.label4.TabIndex = 13;
            this.label4.Text = "最多灰階(亮度)之機率為：";
            // 
            // chart1
            // 
            chartArea1.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea1);
            legend1.Enabled = false;
            legend1.Name = "Legend1";
            this.chart1.Legends.Add(legend1);
            this.chart1.Location = new System.Drawing.Point(6, 35);
            this.chart1.Name = "chart1";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chart1.Series.Add(series1);
            this.chart1.Size = new System.Drawing.Size(748, 560);
            this.chart1.TabIndex = 0;
            this.chart1.Text = "chart1";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1961, 788);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem 檔案ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 開啟彩色檔案ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 結束離開ToolStripMenuItem;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ToolStripMenuItem 功能要求ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 彩色影像轉灰階影像ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 畫出灰階影像質方圖ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 求最小灰階和最大灰階ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 求出現最多灰階和此機率ToolStripMenuItem;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
    }
}

