using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using GESTION_SALLE_SPORT.Classes;

namespace GESTION_SALLE_SPORT.Formulaires
{
    public partial class FrmLogin : Form
    {
        public static string query = "data source = AMANI-TUNGA62\\SQLEXPRESS; initial catalog = GESTION_SALLE_SPORT_EXAMEN;persist security info = True; Integrated Security = SSPI; encrypt = false";

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult resultat = MessageBox.Show("Voulez-vous vraiment quitter l'application ?", "Confirmation de fermeture", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultat == DialogResult.Yes)
            {
                Application.Exit();
            }

        }

        private void btnConnexion_Click(object sender, EventArgs e)
        {
            string nomUtilisateur = txtUserName.Text.Trim();
            string motDePasse = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(nomUtilisateur) || string.IsNullOrEmpty(motDePasse))
            {
                MessageBox.Show("Veuillez entrer le nom d'utilisateur et le mot de passe.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SqlConnection conn = new SqlConnection(ClsConnexion.query);
                conn.Open();

                SqlCommand cmd = new SqlCommand("SELECT * FROM tUtilisateurs WHERE NomUtilisateur = @NomUtilisateur AND MotDePasseHash = @MotDePasse", conn);
                cmd.Parameters.AddWithValue("@NomUtilisateur", nomUtilisateur);
                cmd.Parameters.AddWithValue("@MotDePasse", motDePasse); // En vrai : mot de passe hashé !

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    string role = reader["Roles"].ToString();

                    MessageBox.Show($"Bienvenue {reader["Nom"]} ({role})", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.Hide();

                    if (role == "Admin")
                    {
                        FrmAdmin admin = new FrmAdmin();
                        admin.Show();
                    }
                    else if (role == "Caissier")
                    {
                        FrmAgentCaissier caissier = new FrmAgentCaissier();
                        caissier.Show();
                    }
                    else if (role == "Coach")
                    {
                        //FrmAgentCoach coach = new FrmAgentCoach(); // Vérifie que ce formulaire existe
                        //coach.Show();
                    }
                    else
                    {
                        MessageBox.Show("Rôle non reconnu.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.Show();
                    }
                }
                else
                {
                    MessageBox.Show("Nom d'utilisateur ou mot de passe incorrect.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                reader.Close();
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la connexion : " + ex.Message);
            }
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
