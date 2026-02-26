namespace Tetris
{
    partial class frmSettings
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
            this.nSpeed = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.btnOK = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.cboUpKey = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cboGames = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.nSpeed)).BeginInit();
            this.SuspendLayout();
            // 
            // nSpeed
            // 
            this.nSpeed.Location = new System.Drawing.Point(158, 24);
            this.nSpeed.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nSpeed.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nSpeed.Name = "nSpeed";
            this.nSpeed.Size = new System.Drawing.Size(87, 22);
            this.nSpeed.TabIndex = 0;
            this.nSpeed.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(88, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 17);
            this.label1.TabIndex = 3;
            this.label1.Text = "Speed:";
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(158, 210);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 4;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(83, 72);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 17);
            this.label2.TabIndex = 3;
            this.label2.Text = "Up Key:";
            // 
            // cboUpKey
            // 
            this.cboUpKey.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUpKey.FormattingEnabled = true;
            this.cboUpKey.Items.AddRange(new object[] {
            "Rotates Clockwise",
            "Rotates Counter-clockwise"});
            this.cboUpKey.Location = new System.Drawing.Point(158, 69);
            this.cboUpKey.Name = "cboUpKey";
            this.cboUpKey.Size = new System.Drawing.Size(142, 24);
            this.cboUpKey.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(55, 117);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(86, 17);
            this.label3.TabIndex = 3;
            this.label3.Text = "Load Game:";
            // 
            // cboGames
            // 
            this.cboGames.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGames.FormattingEnabled = true;
            this.cboGames.Location = new System.Drawing.Point(158, 114);
            this.cboGames.Name = "cboGames";
            this.cboGames.Size = new System.Drawing.Size(142, 24);
            this.cboGames.TabIndex = 5;
            // 
            // frmSettings
            // 
            this.AcceptButton = this.btnOK;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(382, 253);
            this.Controls.Add(this.cboGames);
            this.Controls.Add(this.cboUpKey);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.nSpeed);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmSettings";
            this.Text = "Settings";
            this.Load += new System.EventHandler(this.frmSettings_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nSpeed)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.NumericUpDown nSpeed;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cboUpKey;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cboGames;
    }
}