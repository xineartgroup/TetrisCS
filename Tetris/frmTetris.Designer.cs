namespace Tetris
{
    partial class FrmTetris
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
            this.canvas = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblSpeed = new System.Windows.Forms.Label();
            this.canvasNext = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblScore = new System.Windows.Forms.Label();
            this.lblRestart = new System.Windows.Forms.Label();
            this.lblPause = new System.Windows.Forms.Label();
            this.lblArrowLeft = new System.Windows.Forms.Label();
            this.lblArrowRight = new System.Windows.Forms.Label();
            this.lblArrowTop = new System.Windows.Forms.Label();
            this.lblArrowBottom = new System.Windows.Forms.Label();
            this.lblFPS = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblSave = new System.Windows.Forms.Label();
            this.lblSaveAs = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.canvas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.canvasNext)).BeginInit();
            this.SuspendLayout();
            // 
            // canvas
            // 
            this.canvas.BackColor = System.Drawing.Color.White;
            this.canvas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.canvas.Location = new System.Drawing.Point(7, 7);
            this.canvas.Name = "canvas";
            this.canvas.Size = new System.Drawing.Size(400, 600);
            this.canvas.TabIndex = 0;
            this.canvas.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(632, 199);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 17);
            this.label1.TabIndex = 2;
            this.label1.Text = "Speed:";
            // 
            // lblSpeed
            // 
            this.lblSpeed.AutoSize = true;
            this.lblSpeed.Location = new System.Drawing.Point(716, 199);
            this.lblSpeed.Name = "lblSpeed";
            this.lblSpeed.Size = new System.Drawing.Size(62, 17);
            this.lblSpeed.TabIndex = 2;
            this.lblSpeed.Text = "[SPEED]";
            // 
            // canvasNext
            // 
            this.canvasNext.BackColor = System.Drawing.Color.White;
            this.canvasNext.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.canvasNext.Location = new System.Drawing.Point(635, 38);
            this.canvasNext.Name = "canvasNext";
            this.canvasNext.Size = new System.Drawing.Size(100, 100);
            this.canvasNext.TabIndex = 3;
            this.canvasNext.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(632, 18);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(40, 17);
            this.label2.TabIndex = 2;
            this.label2.Text = "Next:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(632, 241);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(49, 17);
            this.label3.TabIndex = 2;
            this.label3.Text = "Score:";
            // 
            // lblScore
            // 
            this.lblScore.AutoSize = true;
            this.lblScore.Location = new System.Drawing.Point(716, 241);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(64, 17);
            this.lblScore.TabIndex = 2;
            this.lblScore.Text = "[SCORE]";
            // 
            // lblRestart
            // 
            this.lblRestart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblRestart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblRestart.Location = new System.Drawing.Point(635, 295);
            this.lblRestart.Name = "lblRestart";
            this.lblRestart.Size = new System.Drawing.Size(100, 23);
            this.lblRestart.TabIndex = 4;
            this.lblRestart.Text = "Restart";
            this.lblRestart.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblRestart.Click += new System.EventHandler(this.LblRestart_Click);
            // 
            // lblPause
            // 
            this.lblPause.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPause.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblPause.Location = new System.Drawing.Point(635, 328);
            this.lblPause.Name = "lblPause";
            this.lblPause.Size = new System.Drawing.Size(100, 23);
            this.lblPause.TabIndex = 5;
            this.lblPause.Text = "Pause";
            this.lblPause.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblPause.Click += new System.EventHandler(this.LblPause_Click);
            // 
            // lblArrowLeft
            // 
            this.lblArrowLeft.AutoSize = true;
            this.lblArrowLeft.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblArrowLeft.Location = new System.Drawing.Point(627, 528);
            this.lblArrowLeft.Name = "lblArrowLeft";
            this.lblArrowLeft.Size = new System.Drawing.Size(21, 24);
            this.lblArrowLeft.TabIndex = 6;
            this.lblArrowLeft.Text = "<";
            // 
            // lblArrowRight
            // 
            this.lblArrowRight.AutoSize = true;
            this.lblArrowRight.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblArrowRight.Location = new System.Drawing.Point(706, 528);
            this.lblArrowRight.Name = "lblArrowRight";
            this.lblArrowRight.Size = new System.Drawing.Size(21, 24);
            this.lblArrowRight.TabIndex = 6;
            this.lblArrowRight.Text = ">";
            // 
            // lblArrowTop
            // 
            this.lblArrowTop.AutoSize = true;
            this.lblArrowTop.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblArrowTop.Location = new System.Drawing.Point(666, 488);
            this.lblArrowTop.Name = "lblArrowTop";
            this.lblArrowTop.Size = new System.Drawing.Size(19, 24);
            this.lblArrowTop.TabIndex = 6;
            this.lblArrowTop.Text = "^";
            // 
            // lblArrowBottom
            // 
            this.lblArrowBottom.AutoSize = true;
            this.lblArrowBottom.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblArrowBottom.Location = new System.Drawing.Point(666, 572);
            this.lblArrowBottom.Name = "lblArrowBottom";
            this.lblArrowBottom.Size = new System.Drawing.Size(19, 24);
            this.lblArrowBottom.TabIndex = 6;
            this.lblArrowBottom.Text = "v";
            // 
            // lblFPS
            // 
            this.lblFPS.AutoSize = true;
            this.lblFPS.Location = new System.Drawing.Point(716, 159);
            this.lblFPS.Name = "lblFPS";
            this.lblFPS.Size = new System.Drawing.Size(42, 17);
            this.lblFPS.TabIndex = 2;
            this.lblFPS.Text = "[FPS]";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(632, 159);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(85, 17);
            this.label4.TabIndex = 2;
            this.label4.Text = "Frames/sec:";
            // 
            // lblSave
            // 
            this.lblSave.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblSave.Location = new System.Drawing.Point(635, 364);
            this.lblSave.Name = "lblSave";
            this.lblSave.Size = new System.Drawing.Size(100, 23);
            this.lblSave.TabIndex = 5;
            this.lblSave.Text = "Save";
            this.lblSave.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSave.Click += new System.EventHandler(this.LblSave_Click);
            // 
            // lblSaveAs
            // 
            this.lblSaveAs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblSaveAs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblSaveAs.Location = new System.Drawing.Point(635, 399);
            this.lblSaveAs.Name = "lblSaveAs";
            this.lblSaveAs.Size = new System.Drawing.Size(100, 23);
            this.lblSaveAs.TabIndex = 5;
            this.lblSaveAs.Text = "Save As";
            this.lblSaveAs.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSaveAs.Click += new System.EventHandler(this.LblSaveAs_Click);
            // 
            // frmTetris
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(782, 753);
            this.Controls.Add(this.lblArrowBottom);
            this.Controls.Add(this.lblArrowTop);
            this.Controls.Add(this.lblArrowRight);
            this.Controls.Add(this.lblArrowLeft);
            this.Controls.Add(this.lblSaveAs);
            this.Controls.Add(this.lblSave);
            this.Controls.Add(this.lblPause);
            this.Controls.Add(this.lblRestart);
            this.Controls.Add(this.canvasNext);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.lblFPS);
            this.Controls.Add(this.lblSpeed);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.canvas);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmTetris";
            this.Text = "Tetris";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Shown += new System.EventHandler(this.Form1_Shown);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Form1_KeyPress);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.FrmTetris_KeyUp);
            ((System.ComponentModel.ISupportInitialize)(this.canvas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.canvasNext)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox canvas;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblSpeed;
        private System.Windows.Forms.PictureBox canvasNext;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblRestart;
        private System.Windows.Forms.Label lblPause;
        private System.Windows.Forms.Label lblArrowLeft;
        private System.Windows.Forms.Label lblArrowRight;
        private System.Windows.Forms.Label lblArrowTop;
        private System.Windows.Forms.Label lblArrowBottom;
        private System.Windows.Forms.Label lblFPS;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblSave;
        private System.Windows.Forms.Label lblSaveAs;
    }
}

