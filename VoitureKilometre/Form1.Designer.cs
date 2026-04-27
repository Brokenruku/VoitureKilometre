namespace VoitureKilometre
{
    partial class vrouuummmmm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            tany = new PictureBox();
            voiture = new PictureBox();
            timer1 = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)tany).BeginInit();
            ((System.ComponentModel.ISupportInitialize)voiture).BeginInit();
            SuspendLayout();
            // 
            // tany
            // 
            tany.Image = Properties.Resources.tany;
            tany.Location = new Point(-6, 307);
            tany.Name = "tany";
            tany.Size = new Size(2496, 50);
            tany.SizeMode = PictureBoxSizeMode.StretchImage;
            tany.TabIndex = 0;
            tany.TabStop = false;
            // 
            // voiture
            // 
            voiture.Image = Properties.Resources.R__2_;
            voiture.Location = new Point(2410, 253);
            voiture.Name = "voiture";
            voiture.Size = new Size(80, 74);
            voiture.SizeMode = PictureBoxSizeMode.Zoom;
            voiture.TabIndex = 1;
            voiture.TabStop = false;
            voiture.Click += pictureBox2_Click;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 20;
            timer1.Tick += gameTimerEvent;
            // 
            // vrouuummmmm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(2486, 755);
            Controls.Add(tany);
            Controls.Add(voiture);
            Name = "vrouuummmmm";
            Text = "vrouummm";
            Load += Form1_Load;
            KeyDown += gamekeyisdown;
            KeyUp += gamekeyisup;
            ((System.ComponentModel.ISupportInitialize)tany).EndInit();
            ((System.ComponentModel.ISupportInitialize)voiture).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox tany;
        private PictureBox voiture;
        private System.Windows.Forms.Timer timer1;
    }
}
