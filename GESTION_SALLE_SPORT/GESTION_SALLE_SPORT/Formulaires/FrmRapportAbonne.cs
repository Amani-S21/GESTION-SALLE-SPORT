using DevExpress.XtraReports.UI;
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
using System.Data.SqlClient;

namespace GESTION_SALLE_SPORT.Formulaires
{
    public partial class FrmRapportAbonne : Form
    {
        public FrmRapportAbonne()
        {
            InitializeComponent();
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

        private void btnListePaiement_Click(object sender, EventArgs e)
        {
            try
            {
                DataSet ds = ClsDictionnaire.GetInstance().get_Report_All("AfficheNomAbonnedansPaiement");
                RptListePaiement rpt = new RptListePaiement();
                rpt.DataSource = ds;
                rpt.DataMember = "AfficheNomAbonnedansPaiement"; // ligne qui débloque tout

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

        private void ChargerStatistiquesDashboard()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(ClsConnexion.query))
                {
                    con.Open();

                    // Total utilisateurs
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM tUtilisateurs", con))
                    {
                        int totalUtilisateurs = (int)cmd.ExecuteScalar();
                        lblTotalUtilisateurs.Text = totalUtilisateurs.ToString();
                    }

                    // Total abonnés
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM tAbonnes", con))
                    {
                        int totalAbonnes = (int)cmd.ExecuteScalar();
                        lblTotalAbonnes.Text = totalAbonnes.ToString();
                    }

                    // Total paiements
                    using (SqlCommand cmd = new SqlCommand("SELECT ISNULL(SUM(Montant), 0) FROM tPaiements", con))
                    {
                        decimal totalPaiements = (decimal)cmd.ExecuteScalar();
                        lblTotalPaiement.Text = totalPaiements.ToString("N2") + " FC";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement du tableau de bord : " + ex.Message);
            }
        }

        private void FrmRapportAbonne_Load(object sender, EventArgs e)
        {
            ChargerStatistiquesDashboard();
        }

        private void btnActualisr_Click(object sender, EventArgs e)
        {
            ChargerStatistiquesDashboard();
        }

        private void btnListeAbonnes_Click(object sender, EventArgs e)
        {
            try
            {
                DataSet ds = ClsDictionnaire.GetInstance().get_Report_All("tAbonnes");
                RptAbonnes rpt = new RptAbonnes();
                rpt.DataSource = ds;
                rpt.DataMember = "tAbonnes"; // ligne qui débloque tout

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
