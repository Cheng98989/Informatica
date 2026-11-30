namespace CorrezioneEsame
{
    partial class Form1
    {
        /// <summary>
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Pulire le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione Windows Form

        /// <summary>
        /// Metodo necessario per il supporto della finestra di progettazione. Non modificare
        /// il contenuto del metodo con l'editor di codice.
        /// </summary>
        private void InitializeComponent()
        {
            this.nudStudenti = new System.Windows.Forms.NumericUpDown();
            this.nudCommisari = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnStart = new System.Windows.Forms.Button();
            this.lblMedia = new System.Windows.Forms.Label();
            this.lstView = new System.Windows.Forms.ListBox();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nudStudenti)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCommisari)).BeginInit();
            this.SuspendLayout();
            // 
            // nudStudenti
            // 
            this.nudStudenti.Location = new System.Drawing.Point(158, 57);
            this.nudStudenti.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudStudenti.Name = "nudStudenti";
            this.nudStudenti.Size = new System.Drawing.Size(120, 20);
            this.nudStudenti.TabIndex = 0;
            this.nudStudenti.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // nudCommisari
            // 
            this.nudCommisari.Location = new System.Drawing.Point(158, 83);
            this.nudCommisari.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudCommisari.Name = "nudCommisari";
            this.nudCommisari.Size = new System.Drawing.Size(120, 20);
            this.nudCommisari.TabIndex = 1;
            this.nudCommisari.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(42, 63);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "N° STUDENTI";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(42, 90);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(83, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "N° COMMISARI";
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(45, 132);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(233, 36);
            this.btnStart.TabIndex = 4;
            this.btnStart.Text = "btnStart";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // lblMedia
            // 
            this.lblMedia.AutoSize = true;
            this.lblMedia.Location = new System.Drawing.Point(134, 206);
            this.lblMedia.Name = "lblMedia";
            this.lblMedia.Size = new System.Drawing.Size(10, 13);
            this.lblMedia.TabIndex = 5;
            this.lblMedia.Text = "-";
            // 
            // lstView
            // 
            this.lstView.FormattingEnabled = true;
            this.lstView.Location = new System.Drawing.Point(334, 57);
            this.lstView.Name = "lstView";
            this.lstView.Size = new System.Drawing.Size(357, 134);
            this.lstView.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(44, 206);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(75, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "VOTO MEDIO";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lstView);
            this.Controls.Add(this.lblMedia);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.nudCommisari);
            this.Controls.Add(this.nudStudenti);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.nudStudenti)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCommisari)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.NumericUpDown nudStudenti;
        private System.Windows.Forms.NumericUpDown nudCommisari;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Label lblMedia;
        private System.Windows.Forms.ListBox lstView;
        private System.Windows.Forms.Label label3;
    }
}

