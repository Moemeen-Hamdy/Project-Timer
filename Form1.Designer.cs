namespace Timer
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlCotrol = new System.Windows.Forms.Panel();
            this.btnStopwatch = new System.Windows.Forms.Button();
            this.btnTimer = new System.Windows.Forms.Button();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pnlCotrol.SuspendLayout();
            this.pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlCotrol
            // 
            this.pnlCotrol.Controls.Add(this.btnStopwatch);
            this.pnlCotrol.Controls.Add(this.btnTimer);
            this.pnlCotrol.Controls.Add(this.pictureBox1);
            this.pnlCotrol.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlCotrol.Location = new System.Drawing.Point(0, 0);
            this.pnlCotrol.Name = "pnlCotrol";
            this.pnlCotrol.Size = new System.Drawing.Size(179, 467);
            this.pnlCotrol.TabIndex = 0;
            // 
            // btnStopwatch
            // 
            this.btnStopwatch.BackColor = System.Drawing.Color.Transparent;
            this.btnStopwatch.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnStopwatch.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnStopwatch.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStopwatch.Location = new System.Drawing.Point(22, 267);
            this.btnStopwatch.Name = "btnStopwatch";
            this.btnStopwatch.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.btnStopwatch.Size = new System.Drawing.Size(131, 56);
            this.btnStopwatch.TabIndex = 2;
            this.btnStopwatch.Text = "Stop Watch";
            this.btnStopwatch.UseVisualStyleBackColor = false;
            this.btnStopwatch.Click += new System.EventHandler(this.btnStopwatch_Click);
            // 
            // btnTimer
            // 
            this.btnTimer.BackColor = System.Drawing.Color.Transparent;
            this.btnTimer.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnTimer.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnTimer.Font = new System.Drawing.Font("Modern No. 20", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimer.Location = new System.Drawing.Point(22, 176);
            this.btnTimer.Name = "btnTimer";
            this.btnTimer.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.btnTimer.Size = new System.Drawing.Size(131, 56);
            this.btnTimer.TabIndex = 1;
            this.btnTimer.Text = "Timer";
            this.btnTimer.UseVisualStyleBackColor = false;
            this.btnTimer.Click += new System.EventHandler(this.btnTimer_Click);
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.pictureBox2);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(179, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(853, 467);
            this.pnlMain.TabIndex = 1;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackgroundImage = global::Timer.Properties.Resources.file_00000000ca30820ab2fa795c57811e89;
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox2.Location = new System.Drawing.Point(0, 0);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(853, 467);
            this.pictureBox2.TabIndex = 0;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::Timer.Properties.Resources.file_00000000a3a481f4a7a56cb46f5f3b4d;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(179, 467);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1032, 467);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlCotrol);
            this.Name = "Form1";
            this.Text = "Form1";
            this.pnlCotrol.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel pnlCotrol;
        private System.Windows.Forms.Button btnStopwatch;
        private System.Windows.Forms.Button btnTimer;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}

