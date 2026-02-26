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
    public partial class FrmUtilisateur : Form
    {
        public FrmUtilisateur()
        {
            InitializeComponent();
        }

        ClsUtilisateur util = new ClsUtilisateur();

        void InsertUpdateDelete(int a)
        {
            try
            {
                util.Nom1 = txtNom.Text;
                util.Email1 = txtEmail.Text;
                util.NomUtilisateur1 = txtNomUtilisateur.Text;
                util.MotdePasse1 = txtMotdePasse.Text;
                util.Roles1 = cmbRoles.Text;
                if (a == 1)
                {
                    util.Id1 = -1;
                    ClsDictionnaire.GetInstance().InsertUpdateUtilisateur(util);
                    dgvListeUtilisateur.DataSource = ClsDictionnaire.GetInstance().loadData("tUtilisateurs");
                }
                else if (a == 2)
                {
                    util.Id1 = int.Parse(txtId.Text);
                    ClsDictionnaire.GetInstance().InsertUpdateUtilisateur(util);
                    dgvListeUtilisateur.DataSource = ClsDictionnaire.GetInstance().loadData("tUtilisateurs");
                }
                else if (a == 3)
                {
                    ClsDictionnaire.GetInstance().DeleteData("tUtilisateurs", "Id", int.Parse(txtId.Text));
                    dgvListeUtilisateur.DataSource = ClsDictionnaire.GetInstance().loadData("tUtilisateurs");
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FrmUtilisateur_Load(object sender, EventArgs e)
        {
            string[] RolesUtilis = { "Admin", "Caissier", "Coach" };
            cmbRoles.Items.AddRange(RolesUtilis);

            dgvListeUtilisateur.DataSource = ClsDictionnaire.GetInstance().loadData("tUtilisateurs");
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            InsertUpdateDelete(1);
            MessageBox.Show("Utilisateur ajouter avec succes !", "ENREGISTREMENT UTILISATEUR", MessageBoxButtons.OK, MessageBoxIcon.Information);
            dgvListeUtilisateur.DataSource = ClsDictionnaire.GetInstance().loadData("tUtilisateurs");
            Actualiser();
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            InsertUpdateDelete(2);
            MessageBox.Show("Utilisateur modifier avec succes !", "MODIFICATION UTILISATEUR", MessageBoxButtons.OK, MessageBoxIcon.Information);
            dgvListeUtilisateur.DataSource = ClsDictionnaire.GetInstance().loadData("tUtilisateurs");
            Actualiser();
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            InsertUpdateDelete(3);
            MessageBox.Show("Utilisateur supprimer avec succes !", "SUPPRESSION UTILISATEUR", MessageBoxButtons.OK, MessageBoxIcon.Information);
            dgvListeUtilisateur.DataSource = ClsDictionnaire.GetInstance().loadData("tUtilisateurs");
            Actualiser();
        }
        public void Actualiser()
        {
            txtId.Text = "";
            txtMatricule.Text = "";
            txtNom.Text = "";
            txtEmail.Text = "";
            txtNomUtilisateur.Text = "";
            txtMotdePasse.Text = "";
            cmbRoles.Text = "";
        }

        private void dgvListeUtilisateur_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                DataGridViewRow row = dgvListeUtilisateur.Rows[e.RowIndex];

                txtId.Text = row.Cells["Id"].Value.ToString();
                txtMatricule.Text = row.Cells["Matricule"].Value.ToString();
                txtNom.Text = row.Cells["Nom"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
                txtNomUtilisateur.Text = row.Cells["NomUtilisateur"].Value.ToString();
                txtMotdePasse.Text = row.Cells["MotDePasseHash"].Value.ToString();
                cmbRoles.Text = row.Cells["Roles"].Value.ToString();
            }
            catch
            {
                MessageBox.Show("Attention ! Vous ne pouvez pas modifier ou supprimer le nom d'une colonne", "INTERDIT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
