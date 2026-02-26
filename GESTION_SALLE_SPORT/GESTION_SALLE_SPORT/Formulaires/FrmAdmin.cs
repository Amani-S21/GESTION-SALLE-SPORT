using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GESTION_SALLE_SPORT.Classes;

namespace GESTION_SALLE_SPORT.Formulaires
{
    public partial class FrmAdmin : Form
    {
        public FrmAdmin()
        {
            InitializeComponent();
        }

        private string message = "BIENVENUE DANS GESTION\n" + "SALLE DE SPORT GROUPE 1\n";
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

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            AfficheFrm(new FrmUtilisateur());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult resultat = MessageBox.Show("Voulez-vous vraiment vous  deconnecter ?", "Confirmation de fermeture", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultat == DialogResult.Yes)
            {
                this.Hide();
                FrmLogin log = new FrmLogin();
                log.Show();
            }

        }

        private void panelPrincipale_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FrmAdmin_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "";
            index = 0;
            timer1.Start();
        }

        private void btnRapport_Click(object sender, EventArgs e)
        {
            AfficheFrm(new FrmRapportAbonne());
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

        private void button3_Click(object sender, EventArgs e)
        {
            FrmAdmin adm = new FrmAdmin();
            adm.Show();
            this.Close();
        }
    }
}
