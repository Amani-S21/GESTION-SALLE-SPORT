using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GESTION_SALLE_SPORT.Formulaires
{
    public partial class FrmAgentCaissier : Form
    {
        public FrmAgentCaissier()
        {
            InitializeComponent();
        }

        private string message = "BIENVENUE DANS PAIEMENT ET\n" + "FACTURATION DE LA SALLE DE\n" + "SPORT GROUPE 1\n";
        private int index = 0;

        public void AfficheFrm(Form childFom)
        {
            panelPrincipale.Controls.Clear();
            childFom.TopLevel = false;
            childFom.FormBorderStyle = FormBorderStyle.None;
            childFom.Dock = DockStyle.Fill;
            panelPrincipale.Controls.Add(childFom);
            childFom.Show();
        }
        private void FrmAgentCaissier_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "";
            index = 0;
            timer1.Start();
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            FrmAgentCaissier frm = new FrmAgentCaissier();
            frm.Show(); 
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AfficheFrm(new FrmAbonne());
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AfficheFrm(new FrmAbonnement());
        }

        private void button4_Click(object sender, EventArgs e)
        {
            AfficheFrm(new FrmCoursCollectifs());
        }

        private void button5_Click(object sender, EventArgs e)
        {
            AfficheFrm(new FrmInscriptionCours());
        }

        private void button6_Click(object sender, EventArgs e)
        {
            AfficheFrm(new FrmPaiement());
        }

        private void btnDeconnexion_Click(object sender, EventArgs e)
        {
            DialogResult resultat = MessageBox.Show("Voulez-vous vraiment vous  deconnecter ?","Confirmation de fermeture",MessageBoxButtons.YesNo,MessageBoxIcon.Question);

            if (resultat == DialogResult.Yes)
            {
                this.Hide();
                FrmLogin log = new FrmLogin();
                log.Show();
            }
            
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {

        }

        private void panelPrincipale_Paint(object sender, PaintEventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (index < message.Length)
            {
                lblWelcome.Text += message[index];
                index++;
            }
            else
            {
                timer1.Stop();
            }
        }
    }
}
