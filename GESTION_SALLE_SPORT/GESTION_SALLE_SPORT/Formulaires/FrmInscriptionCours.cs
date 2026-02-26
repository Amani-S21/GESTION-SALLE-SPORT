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
    public partial class FrmInscriptionCours : Form
    {
        public FrmInscriptionCours()
        {
            InitializeComponent();
        }

        ClsIncriptionCours insCours = new ClsIncriptionCours();

        void InsertUpdateDelete(int a)
        {
            try
            {
                insCours.IdAbonne1 = int.Parse(ClsDictionnaire.GetInstance().getcode_Combo("tAbonnes", "Id", "Nom", cmbAbonne.Text));
                insCours.IdCours1 = int.Parse(ClsDictionnaire.GetInstance().getcode_Combo("tCoursCollectifs", "Id", "Titre", cmbCours.Text));
                insCours.DateIncription1 = DateTime.Parse(dtpDateInscription.Text);

                if (a == 1)
                {
                    insCours.Id1 = -1;
                    ClsDictionnaire.GetInstance().InserUpdateDeleteInscriptionsCours(insCours);
                    dgvListeInscriptionCours.DataSource = ClsDictionnaire.GetInstance().loadData("AfficheNomAbonnedansInscriptionCours");
                }
                else if (a == 2)
                {
                    insCours.Id1 = int.Parse(txtId.Text);
                    ClsDictionnaire.GetInstance().InserUpdateDeleteInscriptionsCours(insCours);
                    dgvListeInscriptionCours.DataSource = ClsDictionnaire.GetInstance().loadData("AfficheNomAbonnedansInscriptionCours");
                }
                else if (a == 3)
                {
                    ClsDictionnaire.GetInstance().DeleteData("tAbonnements", "Id", int.Parse(txtId.Text));
                    dgvListeInscriptionCours.DataSource = ClsDictionnaire.GetInstance().loadData("AfficheNomAbonnedansInscriptionCours");
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FrmInscriptionCours_Load(object sender, EventArgs e)
        {
            dgvListeInscriptionCours.DataSource = ClsDictionnaire.GetInstance().loadData("AfficheNomAbonnedansInscriptionCours");

            ClsDictionnaire.GetInstance().loadCombo("tAbonnes", "Nom", cmbAbonne);

            ClsDictionnaire.GetInstance().loadCombo("tCoursCollectifs", "Titre", cmbCours);

        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            InsertUpdateDelete(1);
            MessageBox.Show("Inscription au cours ajouter avec succes !", "ENREGISTREMENT INSCRIPTION AU COURS", MessageBoxButtons.OK, MessageBoxIcon.Information);
            dgvListeInscriptionCours.DataSource = ClsDictionnaire.GetInstance().loadData("AfficheNomAbonnedansInscriptionCours");
            Actualiser();
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            InsertUpdateDelete(2);
            MessageBox.Show("Inscription au cours modifier avec succes !", "MODIFICATION INSCRIPTION AU COURS", MessageBoxButtons.OK, MessageBoxIcon.Information);
            dgvListeInscriptionCours.DataSource = ClsDictionnaire.GetInstance().loadData("AfficheNomAbonnedansInscriptionCours");
            Actualiser();
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            InsertUpdateDelete(3);
            MessageBox.Show("Inscription au cours supprimer avec succes !", "SUPPRESSION INSCRIPTION AU COURS", MessageBoxButtons.OK, MessageBoxIcon.Information);
            dgvListeInscriptionCours.DataSource = ClsDictionnaire.GetInstance().loadData("AfficheNomAbonnedansInscriptionCours");
            Actualiser();
        }

        public void Actualiser()
        {
            txtId.Text = "";
            cmbAbonne.Text = "";
            cmbCours.Text = "";
            dtpDateInscription.Text = "";
        }

        private void dgvListeInscriptionCours_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                DataGridViewRow row = dgvListeInscriptionCours.Rows[e.RowIndex];

                txtId.Text = row.Cells["Id"].Value.ToString();
                cmbAbonne.Text = row.Cells["IdAbonne"].Value.ToString();
                cmbCours.Text = row.Cells["IdCours"].Value.ToString();
                dtpDateInscription.Text = row.Cells["DateInscription"].Value.ToString();
            }
            catch
            {
                MessageBox.Show("Attention ! Vous ne pouvez pas modifier ou supprimer le nom d'une colonne", "INTERDIT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
