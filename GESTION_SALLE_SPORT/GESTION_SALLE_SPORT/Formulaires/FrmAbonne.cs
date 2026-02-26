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
    public partial class FrmAbonne : Form
    {
        public FrmAbonne()
        {
            InitializeComponent();
        }

        ClsAbonne abon = new ClsAbonne();

        void InsertUpdateDelete(int a)
        {
            try
            {
                abon.Nom1 = txtNom.Text;
                abon.Email1 = txtEmail.Text;
                abon.Telephone1 = txtTelephone.Text;
                abon.DateInscription1 = DateTime.Parse(dtpDateInscription.Text);
                if (a == 1)
                {
                    abon.Id1 = -1;
                    ClsDictionnaire.GetInstance().InserUpdateDeleteAbonne(abon);
                    dgvListeAbonne.DataSource = ClsDictionnaire.GetInstance().loadData("tAbonnes");
                }
                else if (a == 2)
                {
                    abon.Id1 = int.Parse(txtId.Text);
                    ClsDictionnaire.GetInstance().InserUpdateDeleteAbonne(abon);
                    dgvListeAbonne.DataSource = ClsDictionnaire.GetInstance().loadData("tAbonnes");
                }
                else if (a == 3)
                {
                    ClsDictionnaire.GetInstance().DeleteData("tAbonnes", "Id", int.Parse(txtId.Text));
                    dgvListeAbonne.DataSource = ClsDictionnaire.GetInstance().loadData("tAbonnes");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            InsertUpdateDelete(2);
            MessageBox.Show("Abonne modifier avec succes !", "MODIFICATION ABONNE", MessageBoxButtons.OK, MessageBoxIcon.Information);
            dgvListeAbonne.DataSource = ClsDictionnaire.GetInstance().loadData("tAbonnes");
            Actualiser();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            InsertUpdateDelete(3);
            MessageBox.Show("Abonne supprimer avec succes !", "SUPPRESSION ABONNE", MessageBoxButtons.OK, MessageBoxIcon.Information);
            dgvListeAbonne.DataSource = ClsDictionnaire.GetInstance().loadData("tAbonnes");
            Actualiser();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            InsertUpdateDelete(1);
            MessageBox.Show("Abonne enregistrer avec succes !", "ENREGISTREMENT ABONNE", MessageBoxButtons.OK, MessageBoxIcon.Information);
            dgvListeAbonne.DataSource = ClsDictionnaire.GetInstance().loadData("tAbonnes");
            Actualiser();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
            dgvListeAbonne.DataSource = ClsDictionnaire.GetInstance().loadData("tAbonnes");
        }

        public void Actualiser()
        {
            txtId.Text = "";
            txtCode.Text = "";
            txtNom.Text = "";
            txtEmail.Text = "";
            txtTelephone.Text = "";
            dtpDateInscription.Text = "";
        }

        private void dgvListeAbonne_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                DataGridViewRow row = dgvListeAbonne.Rows[e.RowIndex];

                txtId.Text = row.Cells["Id"].Value.ToString();
                txtCode.Text = row.Cells["Code"].Value.ToString();
                txtNom.Text = row.Cells["Nom"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
                txtTelephone.Text = row.Cells["Telephone"].Value.ToString();
                dtpDateInscription.Text = row.Cells["DateInscription"].Value.ToString();
            }
            catch
            {
                MessageBox.Show("Attention ! Vous ne pouvez pas modifier ou supprimer le nom d'une colonne", "INTERDIT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void FrmAbonne_Load(object sender, EventArgs e)
        {

        }
    }
}
