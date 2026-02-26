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
using GESTION_SALLE_SPORT.Rapports;
using DevExpress.XtraReports.UI;

namespace GESTION_SALLE_SPORT.Formulaires
{
    public partial class FrmAbonnement : Form
    {
        public FrmAbonnement()
        {
            InitializeComponent();
        }

        ClsAbonnement abonment = new ClsAbonnement();

        void InsertUpdateDelete(int a)
        {
            try
            {
                abonment.IdAbonne1 = int.Parse(ClsDictionnaire.GetInstance().getcode_Combo("tAbonnes", "Id", "Nom", cmbAbonne.Text));
                abonment.TypeAbonnement1 = cmbTypeAbonnement.Text;
                abonment.DateDebut1 = DateTime.Parse(dtpDateDebut.Text);
                abonment.DateFin1 = DateTime.Parse(dtpDateFin.Text);
                abonment.Montant1 = double.Parse(txtMontant.Text);

                if (a == 1)
                {
                    abonment.Id1 = -1;
                    ClsDictionnaire.GetInstance().InserUpdateDeleteAbonnement(abonment);
                    dgvListeAbonnement.DataSource = ClsDictionnaire.GetInstance().loadData("AfficheNomAbonnedansAbonnement");
                }
                else if (a == 2)
                {
                    abonment.Id1 = int.Parse(txtId.Text);
                    ClsDictionnaire.GetInstance().InserUpdateDeleteAbonnement(abonment);
                    dgvListeAbonnement.DataSource = ClsDictionnaire.GetInstance().loadData("AfficheNomAbonnedansAbonnement");
                }
                else if (a == 3)
                {
                    ClsDictionnaire.GetInstance().DeleteData("tAbonnements", "Id", int.Parse(txtId.Text));
                    dgvListeAbonnement.DataSource = ClsDictionnaire.GetInstance().loadData("AfficheNomAbonnedansAbonnement");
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

        private void FrmAbonnement_Load(object sender, EventArgs e)
        {
            ClsDictionnaire.GetInstance().loadCombo("tAbonnes", "Nom", cmbAbonne);

            string[] typeAbonnement = { "Basic", "Standard", "Premium" };
            cmbTypeAbonnement.Items.AddRange(typeAbonnement);

            dgvListeAbonnement.DataSource = ClsDictionnaire.GetInstance().loadData("AfficheNomAbonnedansAbonnement");
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            InsertUpdateDelete(1);
            MessageBox.Show("Abonnement ajouter avec succes !", "ENREGISTREMENT ABONNEMENT", MessageBoxButtons.OK, MessageBoxIcon.Information);
            dgvListeAbonnement.DataSource = ClsDictionnaire.GetInstance().loadData("AfficheNomAbonnedansAbonnement");
            Actualiser();
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            InsertUpdateDelete(2);
            MessageBox.Show("Abonnement modifier avec succes !", "MODIFICATION ABONNEMENT", MessageBoxButtons.OK, MessageBoxIcon.Information);
            dgvListeAbonnement.DataSource = ClsDictionnaire.GetInstance().loadData("AfficheNomAbonnedansAbonnement");
            Actualiser();
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            InsertUpdateDelete(1);
            MessageBox.Show("Abonnement supprimer avec succes !", "SUPPRESSION ABONNEMENT", MessageBoxButtons.OK, MessageBoxIcon.Information);
            dgvListeAbonnement.DataSource = ClsDictionnaire.GetInstance().loadData("AfficheNomAbonnedansAbonnement");
            Actualiser();
        }

        public void Actualiser()
        {
            txtId.Text = "";
            cmbAbonne.Text = "";
            cmbTypeAbonnement.Text = "";
            dtpDateDebut.Text = "";
            dtpDateFin.Text = "";
            txtMontant.Text = "";
        }

        private void dgvListeAbonnement_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                DataGridViewRow row = dgvListeAbonnement.Rows[e.RowIndex];

                txtId.Text = row.Cells["Id"].Value.ToString();
                cmbAbonne.Text = row.Cells["IdAbonne"].Value.ToString();
                cmbTypeAbonnement.Text = row.Cells["TypeAbonnement"].Value.ToString();
                dtpDateDebut.Text = row.Cells["DateDebut"].Value.ToString();
                dtpDateFin.Text = row.Cells["DateFin"].Value.ToString();
                txtMontant.Text = row.Cells["Montant"].Value.ToString();

            }
            catch
            {
                MessageBox.Show("Attention ! Vous ne pouvez pas modifier ou supprimer le nom d'une colonne", "INTERDIT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnListeAbonnement_Click(object sender, EventArgs e)
        {
            try
            {
                DataSet ds = ClsDictionnaire.GetInstance().get_Report_All("AfficheNomAbonnedansAbonnement");
                MessageBox.Show("Nombre des abonnements trouve : " + ds.Tables[0].Rows.Count.ToString());

                RptListeAbonnement rpt = new RptListeAbonnement();
                rpt.DataSource = ds;
                rpt.DataMember = "AfficheNomAbonnedansAbonnement"; // ligne qui débloque tout

                using (ReportPrintTool printTool = new ReportPrintTool(rpt))
                {
                    printTool.ShowPreviewDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
