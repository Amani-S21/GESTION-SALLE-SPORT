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
using DevExpress.XtraReports.UI;
using GESTION_SALLE_SPORT.Rapports;

namespace GESTION_SALLE_SPORT.Formulaires
{
    public partial class FrmFacture : Form
    {
        public FrmFacture()
        {
            InitializeComponent();
        }

        ClsFacture fact = new ClsFacture();

        void InsertUpdateDelete(int a)
        {
            try
            {
                fact.IdAbonne1 = int.Parse(ClsDictionnaire.GetInstance().getcode_Combo("tAbonnes", "Id", "Nom", cmbAbonne.Text));
                fact.IdAbonnement1 = int.Parse(ClsDictionnaire.GetInstance().getcode_Combo("tAbonnements", "Id", "TypeAbonnement", cmbAbonnement.Text));
                fact.IdPaiement1 = int.Parse(ClsDictionnaire.GetInstance().getcode_Combo("tPaiements", "Id", "Montant", cmbPaiement.Text));
                fact.DateEmission1 = DateTime.Parse(dtpDateEmission.Text);
                fact.Montant1 = double.Parse(txtMontant.Text);

                if (a == 1)
                {
                    fact.Id1 = -1;
                    ClsDictionnaire.GetInstance().InserUpdateDeleteFacture(fact);
                    dgvListeFacture.DataSource = ClsDictionnaire.GetInstance().loadData("AfficheNomAbonnedansFacture");
                }
                else if (a == 2)
                {
                    fact.Id1 = int.Parse(txtId.Text);
                    ClsDictionnaire.GetInstance().InserUpdateDeleteFacture(fact);
                    dgvListeFacture.DataSource = ClsDictionnaire.GetInstance().loadData("AfficheNomAbonnedansFacture");
                }
                else if (a == 3)
                {
                    ClsDictionnaire.GetInstance().DeleteData("tFactures", "Id", int.Parse(txtId.Text));
                    dgvListeFacture.DataSource = ClsDictionnaire.GetInstance().loadData("AfficheNomAbonnedansFacture");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void FrmFacture_Load(object sender, EventArgs e)
        {
            ClsDictionnaire.GetInstance().loadCombo("tAbonnes", "Nom", cmbAbonne);
            ClsDictionnaire.GetInstance().loadCombo("tAbonnements", "TypeAbonnement", cmbAbonnement);
            ClsDictionnaire.GetInstance().loadCombo("tPaiements", "Montant", cmbPaiement);

            dgvListeFacture.DataSource = ClsDictionnaire.GetInstance().loadData("AfficheNomAbonnedansFacture");

        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            InsertUpdateDelete(1);
            MessageBox.Show("Facrure ajouter avec succes !", "ENREGISTREMENT FACTURE", MessageBoxButtons.OK, MessageBoxIcon.Information);
            dgvListeFacture.DataSource = ClsDictionnaire.GetInstance().loadData("AfficheNomAbonnedansFacture");
            Actualiser();
        }

        public void Actualiser()
        {
            txtId.Text = "";
            cmbAbonne.Text = "";
            cmbAbonnement.Text = "";
            cmbPaiement.Text = "";
            dtpDateEmission.Text = "";
            txtMontant.Text = "";
        }

        private void btnImprimerFacture_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtId.Text))
                {
                    MessageBox.Show("Veuillez entrer l'ID de l'abonné.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Récupérer les données filtrées avec l'ID (via get_Report_One)
                DataSet ds = ClsDictionnaire.GetInstance().get_Report_One("AfficheNomAbonnedansFacture", "Id", txtId.Text);

                if (ds.Tables[0].Rows.Count == 0)
                {
                    MessageBox.Show("Aucune donnée trouvée pour cet ID.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Charger le rapport avec les données filtrées
                RptFacture rpt = new RptFacture();
                rpt.DataSource = ds.Tables[0]; // charger seulement les lignes correspondant à l'ID
                rpt.DataMember = ds.Tables[0].TableName;

                using (ReportPrintTool printTool = new ReportPrintTool(rpt))
                {
                    printTool.ShowPreviewDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void dgvListeFacture_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                DataGridViewRow row = dgvListeFacture.Rows[e.RowIndex];

                txtId.Text = row.Cells["Id"].Value.ToString();
                cmbAbonne.Text = row.Cells["IdAbonne"].Value.ToString();
                cmbAbonnement.Text = row.Cells["TypeAbonnement"].Value.ToString();
                cmbPaiement.Text = row.Cells["Montant"].Value.ToString();
                dtpDateEmission.Text = row.Cells["DateEmission"].Value.ToString();
                txtMontant.Text = row.Cells["Montant"].Value.ToString();

            }
            catch
            {
                MessageBox.Show("Attention ! Vous ne pouvez pas modifier ou supprimer le nom d'une colonne", "INTERDIT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
