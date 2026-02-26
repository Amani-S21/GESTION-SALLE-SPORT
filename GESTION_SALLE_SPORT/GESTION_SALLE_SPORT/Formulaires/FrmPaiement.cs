using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GESTION_SALLE_SPORT.Classes;

namespace GESTION_SALLE_SPORT.Formulaires
{
    public partial class FrmPaiement : Form
    {
        public FrmPaiement()
        {
            InitializeComponent();
        }

        ClsPaiement paiem = new ClsPaiement();

        void InsertUpdateDelete(int a)
        {
            try
            {
                paiem.IdAbonne1 = int.Parse(ClsDictionnaire.GetInstance().getcode_Combo("tAbonnes", "Id", "Nom", cmbAbonne.Text));
                paiem.DatePaiement1 = DateTime.Parse(dtpDatePaiement.Text);
                paiem.Montant1 = double.Parse(txtMontant.Text);
                paiem.Modepaiement1 = cmbModePaiement.Text;
                paiem.Statut1 = cmbStatutPaiement.Text;

                if (a == 1)
                {
                    paiem.Id1 = -1;
                    ClsDictionnaire.GetInstance().InserUpdateDeletePaiement(paiem);
                    dgvListePaiement.DataSource = ClsDictionnaire.GetInstance().loadData("AfficheNomAbonnedansPaiement");
                }
                else if (a == 2)
                {
                    paiem.Id1 = int.Parse(txtId.Text);
                    ClsDictionnaire.GetInstance().InserUpdateDeletePaiement(paiem);
                    dgvListePaiement.DataSource = ClsDictionnaire.GetInstance().loadData("AfficheNomAbonnedansPaiement");
                }
                else if (a == 3)
                {
                    ClsDictionnaire.GetInstance().DeleteData("tPaiements", "Id", int.Parse(txtId.Text));
                    dgvListePaiement.DataSource = ClsDictionnaire.GetInstance().loadData("AfficheNomAbonnedansPaiement");
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void FrmPaiement_Load(object sender, EventArgs e)
        {
            ClsDictionnaire.GetInstance().loadCombo("tAbonnes", "Nom", cmbAbonne);

            string[] modepaiement = { "Carte", "Espèces", "Virement" };
            cmbModePaiement.Items.AddRange(modepaiement);

            string[] statutpaiement = { "Payé", "En attente", "En retard" };
            cmbStatutPaiement.Items.AddRange(statutpaiement);

            dgvListePaiement.DataSource = ClsDictionnaire.GetInstance().loadData("AfficheNomAbonnedansPaiement");
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            InsertUpdateDelete(1);
            MessageBox.Show("Paiement effectuer avec succes !", "ENREGISTREMENT PAIEMENT", MessageBoxButtons.OK, MessageBoxIcon.Information);
            dgvListePaiement.DataSource = ClsDictionnaire.GetInstance().loadData("AfficheNomAbonnedansPaiement");
            Actualiser();

        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            InsertUpdateDelete(2);
            MessageBox.Show("Paiement modifier avec succes !", "MODIFICATION PAIEMENT", MessageBoxButtons.OK, MessageBoxIcon.Information);
            dgvListePaiement.DataSource = ClsDictionnaire.GetInstance().loadData("AfficheNomAbonnedansPaiement");
            Actualiser();
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            InsertUpdateDelete(3);
            MessageBox.Show("Paiement supprimer avec succes !", "SUPPRESSION PAIEMENT", MessageBoxButtons.OK, MessageBoxIcon.Information);
            dgvListePaiement.DataSource = ClsDictionnaire.GetInstance().loadData("AfficheNomAbonnedansPaiement");
            Actualiser();
        }

        public void Actualiser()
        {
            txtId.Text = "";
            cmbAbonne.Text = "";
            cmbModePaiement.Text = "";
            cmbStatutPaiement.Text = "";
            dtpDatePaiement.Text = "";
            txtMontant.Text = "";
        }

        private void dgvListePaiement_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                DataGridViewRow row = dgvListePaiement.Rows[e.RowIndex];

                txtId.Text = row.Cells["Id"].Value.ToString();
                cmbAbonne.Text = row.Cells["IdAbonne"].Value.ToString();
                cmbModePaiement.Text = row.Cells["ModePaiement"].Value.ToString();
                dtpDatePaiement.Text = row.Cells["DatePaiement"].Value.ToString();
                txtMontant.Text = row.Cells["Montant"].Value.ToString();
                cmbStatutPaiement.Text = row.Cells["Statut"].Value.ToString();

            }
            catch
            {
                MessageBox.Show("Attention ! Vous ne pouvez pas modifier ou supprimer le nom d'une colonne", "INTERDIT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnfacture_Click(object sender, EventArgs e)
        {
            FrmFacture fact = new FrmFacture();
            fact.Show();
        }
    }
}
