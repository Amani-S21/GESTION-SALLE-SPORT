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
    public partial class FrmCoursCollectifs : Form
    {
        public FrmCoursCollectifs()
        {
            InitializeComponent();
        }

        ClsCoursCollectifs cours = new ClsCoursCollectifs();

        void InsertUpdateDelete(int a)
        {
            try
            {
                cours.Titre1 = cmbTitre.Text;
                cours.Jour1 = cmbJour.Text;
                cours.Heure1 = DateTime.Parse(txtHeure.Text);
                cours.Coach1 = txtCoach.Text;
                if (a == 1)
                {
                    cours.Id1 = -1;
                    ClsDictionnaire.GetInstance().InserUpdateDeleteCoursCollectifs(cours);
                    dgvListeCoursCollectifs.DataSource = ClsDictionnaire.GetInstance().loadData("tCoursCollectifs");
                }
                else if (a == 2)
                {
                    cours.Id1 = int.Parse(txtId.Text);
                    ClsDictionnaire.GetInstance().InserUpdateDeleteCoursCollectifs(cours);
                    dgvListeCoursCollectifs.DataSource = ClsDictionnaire.GetInstance().loadData("tCoursCollectifs");
                }
                else if (a == 3)
                {
                    ClsDictionnaire.GetInstance().DeleteData("tCoursCollectifs", "Id", int.Parse(txtId.Text));
                    dgvListeCoursCollectifs.DataSource = ClsDictionnaire.GetInstance().loadData("tCoursCollectifs");
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void Actualiser()
        {
            txtId.Text = "";
            cmbTitre.Text = "";
            txtHeure.Text = "";
            cmbJour.Text = "";
            txtCoach.Text = "";
        }

        private void FrmCoursCollectifs_Load(object sender, EventArgs e)
        {
            string[] jours = { "Lundi", "Mardi", "Mercredi", "Jeudi", "Vendredi", "Samedi", "Dimanche" };
            cmbJour.Items.AddRange(jours);

            string[] titre = { "Football", "Cross training", "Cardio boxe", "Abdos-fessiers", "Boxe anglaise", "Elliptique/Spinning", "Circuit training" };
            cmbTitre.Items.AddRange(titre);

            dgvListeCoursCollectifs.DataSource = ClsDictionnaire.GetInstance().loadData("tCoursCollectifs");
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            InsertUpdateDelete(1);
            MessageBox.Show("Cours ajouter avec succes !", "ENREGISTREMENT COURS COLLECTIFS", MessageBoxButtons.OK, MessageBoxIcon.Information);
            dgvListeCoursCollectifs.DataSource = ClsDictionnaire.GetInstance().loadData("tCoursCollectifs");
            Actualiser();
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            InsertUpdateDelete(2);
            MessageBox.Show("Cours modifier avec succes !", "MODIFICATION COURS COLLECTIFS", MessageBoxButtons.OK, MessageBoxIcon.Information);
            dgvListeCoursCollectifs.DataSource = ClsDictionnaire.GetInstance().loadData("tCoursCollectifs");
            Actualiser();
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            InsertUpdateDelete(3);
            MessageBox.Show("Cours supprimer avec succes !", "SUPPRESSION COURS COLLECTIFS", MessageBoxButtons.OK, MessageBoxIcon.Information);
            dgvListeCoursCollectifs.DataSource = ClsDictionnaire.GetInstance().loadData("tCoursCollectifs");
            Actualiser();
        }

        private void dgvListeCoursCollectifs_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                DataGridViewRow row = dgvListeCoursCollectifs.Rows[e.RowIndex];

                txtId.Text = row.Cells["Id"].Value.ToString();
                cmbTitre.Text = row.Cells["Titre"].Value.ToString();
                cmbJour.Text = row.Cells["Jour"].Value.ToString();
                txtHeure.Text = row.Cells["Heure"].Value.ToString();
                txtCoach.Text = row.Cells["Coach"].Value.ToString();
            }
            catch
            {
                MessageBox.Show("Attention ! Vous ne pouvez pas modifier ou supprimer le nom d'une colonne", "INTERDIT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
