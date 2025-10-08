
namespace 灰階影像直方圖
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
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.檔案FileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.開啓彩色影像檔OpenColorImageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.結束離開ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.功能要求ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.彩色影像轉灰階影像ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.劃出灰階影像直方圖ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.求最小灰階和最大灰階ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.求出現最多之灰階和此機率ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.picBox1 = new System.Windows.Forms.PictureBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.picBox2 = new System.Windows.Forms.PictureBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.chart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBox1)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBox2)).BeginInit();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.檔案FileToolStripMenuItem,
            this.功能要求ToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1094, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // 檔案FileToolStripMenuItem
            // 
            this.檔案FileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.開啓彩色影像檔OpenColorImageToolStripMenuItem,
            this.結束離開ToolStripMenuItem});
            this.檔案FileToolStripMenuItem.Name = "檔案FileToolStripMenuItem";
            this.檔案FileToolStripMenuItem.Size = new System.Drawing.Size(70, 20);
            this.檔案FileToolStripMenuItem.Text = "檔案(File)";
            // 
            // 開啓彩色影像檔OpenColorImageToolStripMenuItem
            // 
            this.開啓彩色影像檔OpenColorImageToolStripMenuItem.Name = "開啓彩色影像檔OpenColorImageToolStripMenuItem";
            this.開啓彩色影像檔OpenColorImageToolStripMenuItem.Size = new System.Drawing.Size(265, 22);
            this.開啓彩色影像檔OpenColorImageToolStripMenuItem.Text = "開啓彩色影像檔(OpenColorImage)";
            this.開啓彩色影像檔OpenColorImageToolStripMenuItem.Click += new System.EventHandler(this.開啓彩色影像檔OpenColorImageToolStripMenuItem_Click);
            // 
            // 結束離開ToolStripMenuItem
            // 
            this.結束離開ToolStripMenuItem.Name = "結束離開ToolStripMenuItem";
            this.結束離開ToolStripMenuItem.Size = new System.Drawing.Size(265, 22);
            this.結束離開ToolStripMenuItem.Text = "結束離開(Exit)";
            this.結束離開ToolStripMenuItem.Click += new System.EventHandler(this.結束離開ToolStripMenuItem_Click);
            // 
            // 功能要求ToolStripMenuItem
            // 
            this.功能要求ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.彩色影像轉灰階影像ToolStripMenuItem,
            this.劃出灰階影像直方圖ToolStripMenuItem,
            this.求最小灰階和最大灰階ToolStripMenuItem,
            this.求出現最多之灰階和此機率ToolStripMenuItem});
            this.功能要求ToolStripMenuItem.Name = "功能要求ToolStripMenuItem";
            this.功能要求ToolStripMenuItem.Size = new System.Drawing.Size(67, 20);
            this.功能要求ToolStripMenuItem.Text = "功能要求";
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
            // 求出現最多之灰階和此機率ToolStripMenuItem
            // 
            this.求出現最多之灰階和此機率ToolStripMenuItem.Name = "求出現最多之灰階和此機率ToolStripMenuItem";
            this.求出現最多之灰階和此機率ToolStripMenuItem.Size = new System.Drawing.Size(218, 22);
            this.求出現最多之灰階和此機率ToolStripMenuItem.Text = "求出現最多之灰階和此機率";
            this.求出現最多之灰階和此機率ToolStripMenuItem.Click += new System.EventHandler(this.求出現最多之灰階和此機率ToolStripMenuItem_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.picBox1);
            this.groupBox1.Location = new System.Drawing.Point(12, 27);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(336, 486);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "彩色檔案(Color Level Image)";
            // 
            // picBox1
            // 
            this.picBox1.Location = new System.Drawing.Point(6, 26);
            this.picBox1.Name = "picBox1";
            this.picBox1.Size = new System.Drawing.Size(324, 454);
            this.picBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBox1.TabIndex = 0;
            this.picBox1.TabStop = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.picBox2);
            this.groupBox2.Location = new System.Drawing.Point(354, 27);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(336, 486);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "灰階檔案(Gray Level Image)";
            // 
            // picBox2
            // 
            this.picBox2.Location = new System.Drawing.Point(6, 26);
            this.picBox2.Name = "picBox2";
            this.picBox2.Size = new System.Drawing.Size(324, 454);
            this.picBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBox2.TabIndex = 1;
            this.picBox2.TabStop = false;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.chart);
            this.groupBox3.Location = new System.Drawing.Point(696, 27);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(386, 486);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "灰階影像直方圖(Histogram of Gray Level Image)";
            // 
            // chart
            // 
            chartArea1.AxisX.Title = "Histogram of Gradient Magnitude";
            chartArea1.AxisY.Title = "Strength";
            chartArea1.Name = "ChartArea1";
            this.chart.ChartAreas.Add(chartArea1);
            this.chart.Location = new System.Drawing.Point(6, 26);
            this.chart.Name = "chart";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Area;
            series1.Name = "Series1";
            this.chart.Series.Add(series1);
            this.chart.Size = new System.Drawing.Size(374, 454);
            this.chart.TabIndex = 0;
            this.chart.Text = "chart1";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 526);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(178, 16);
            this.label1.TabIndex = 3;
            this.label1.Text = "最小灰階（亮度）為：";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(12, 552);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(178, 27);
            this.textBox1.TabIndex = 4;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(245, 552);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(178, 27);
            this.textBox2.TabIndex = 6;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(245, 526);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(178, 16);
            this.label2.TabIndex = 5;
            this.label2.Text = "最大灰階（亮度）為：";
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(469, 552);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(178, 27);
            this.textBox3.TabIndex = 8;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(469, 526);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(229, 16);
            this.label3.TabIndex = 7;
            this.label3.Text = "出現之最多灰階（亮度）為：";
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(731, 552);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(178, 27);
            this.textBox4.TabIndex = 10;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(731, 526);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(280, 16);
            this.label4.TabIndex = 9;
            this.label4.Text = "出現之最多灰階（亮度）之機率為：";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1094, 600);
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
            this.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.Name = "Form1";
            this.Text = "100-4";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picBox1)).EndInit();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picBox2)).EndInit();
            this.groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chart)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem 檔案FileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 開啓彩色影像檔OpenColorImageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 結束離開ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 功能要求ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 彩色影像轉灰階影像ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 劃出灰階影像直方圖ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 求最小灰階和最大灰階ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 求出現最多之灰階和此機率ToolStripMenuItem;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.PictureBox picBox1;
        private System.Windows.Forms.PictureBox picBox2;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.Label label4;
    }
}

