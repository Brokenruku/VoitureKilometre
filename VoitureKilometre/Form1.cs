using System;
using System.Windows.Forms;

namespace VoitureKilometre
{
    public partial class vrouuummmmm : Form
    {
        double velocity = 0;          
        double vitesseMaximale = 500;
        double acceleration = 150;    
        double friction = 80;       
        bool keyispressed = false;
        DateTime dernierTemps;

        public vrouuummmmm()
        {
            InitializeComponent();
        }

        private void gameTimerEvent(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
            double dt = (now - dernierTemps).TotalSeconds;
            dernierTemps = now;

            if (keyispressed)
            {
                velocity += acceleration * dt;
                if (velocity > vitesseMaximale)
                    velocity = vitesseMaximale;
            }
            else
            {
                velocity -= friction * dt;
                if (velocity < 0)
                    velocity = 0;
            }

            voiture.Left -= (int)(velocity * dt);
        }

        private void gamekeyisdown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
                keyispressed = true;
        }

        private void gamekeyisup(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
                keyispressed = false;
        }

        private void Form1_Load(object sender, EventArgs e) { }
        private void pictureBox2_Click(object sender, EventArgs e) { }
    }
}