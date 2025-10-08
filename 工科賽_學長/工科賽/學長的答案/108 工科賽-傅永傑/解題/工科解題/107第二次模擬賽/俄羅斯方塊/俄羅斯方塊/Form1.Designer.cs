namespace 俄羅斯方塊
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
            this.components = new System.ComponentModel.Container();
            this.pbGround = new System.Windows.Forms.PictureBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lblScore = new System.Windows.Forms.Label();
            this.pbNext = new System.Windows.Forms.PictureBox();
            this.pbNow = new System.Windows.Forms.PictureBox();
            this.timer = new System.Windows.Forms.Timer(this.components);
            this.pbArea = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbGround)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbNext)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbNow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbArea)).BeginInit();
            this.SuspendLayout();
            // 
            // pbGround
            // 
            this.pbGround.Location = new System.Drawing.Point(12, 12);
            this.pbGround.Name = "pbGround";
            this.pbGround.Size = new System.Drawing.Size(360, 630);
            this.pbGround.TabIndex = 0;
            this.pbGround.TabStop = false;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(452, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(164, 39);
            this.button1.TabIndex = 1;
            this.button1.Text = "開始/重來";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(450, 82);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(29, 12);
            this.label1.TabIndex = 2;
            this.label1.Text = "得分";
            // 
            // lblScore
            // 
            this.lblScore.AutoSize = true;
            this.lblScore.Location = new System.Drawing.Point(485, 82);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(11, 12);
            this.lblScore.TabIndex = 2;
            this.lblScore.Text = "0";
            // 
            // pbNext
            // 
            this.pbNext.Location = new System.Drawing.Point(452, 97);
            this.pbNext.Name = "pbNext";
            this.pbNext.Size = new System.Drawing.Size(137, 120);
            this.pbNext.TabIndex = 3;
            this.pbNext.TabStop = false;
            // 
            // pbNow
            // 
            this.pbNow.Location = new System.Drawing.Point(454, 276);
            this.pbNow.Name = "pbNow";
            this.pbNow.Size = new System.Drawing.Size(135, 120);
            this.pbNow.TabIndex = 3;
            this.pbNow.TabStop = false;
            // 
            // timer
            // 
            this.timer.Interval = 1000;
            this.timer.Tick += new System.EventHandler(this.timer_Tick);
            // 
            // pbArea
            // 
            this.pbArea.Location = new System.Drawing.Point(42, 12);
            this.pbArea.Name = "pbArea";
            this.pbArea.Size = new System.Drawing.Size(300, 600);
            this.pbArea.TabIndex = 4;
            this.pbArea.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(628, 669);
            this.Controls.Add(this.pbArea);
            this.Controls.Add(this.pbNow);
            this.Controls.Add(this.pbNext);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.pbGround);
            this.KeyPreview = true;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbGround)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbNext)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbNow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbArea)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pbGround;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.PictureBox pbNext;
        private System.Windows.Forms.PictureBox pbNow;
        private System.Windows.Forms.Timer timer;
        private System.Windows.Forms.PictureBox pbArea;
    }
}

