using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Data;
using GESTION_SALLE_SPORT.Classes;

namespace GESTION_SALLE_SPORT.Classes
{
    class ClsDictionnaire
    {
        public static ClsDictionnaire instance = null;

        public static ClsDictionnaire GetInstance()
        {
            if (instance == null)
            {
                instance = new ClsDictionnaire();
            }
            return instance;
        }

        SqlConnection connexion = null;
        SqlCommand commande = null;
        SqlDataAdapter datApter = null;
        SqlDataReader datReader = null;

        public void InitialiseConnect()
        {
            try
            {
                connexion = new SqlConnection(ClsConnexion.query);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connexion Echouer" + ex.Message);
            }
        }

        private static void setParameter(SqlCommand cmd, string name, DbType type, int length, object paramValue)
        {
            IDbDataParameter a = cmd.CreateParameter();
            a.ParameterName = name;
            a.Size = length;
            a.DbType = type;

            if (paramValue == null)
            {
                if (!a.IsNullable)
                {
                    a.DbType = DbType.String;
                }
                a.Value = DBNull.Value;
            }
            else
                a.Value = paramValue;
            cmd.Parameters.Add(a);
        }

        public void InsertUpdateUtilisateur(ClsUtilisateur util)
        {
            InitialiseConnect();
            connexion.Open();
            commande = new SqlCommand("exec SaveUtilisateurs @Id, @Nom, @Email, @NomUtilisateur, @MotDePasseHash, @Roles ", connexion);
            commande.Parameters.AddWithValue("@Id", util.Id1);
            commande.Parameters.AddWithValue("@Nom", util.Nom1);
            commande.Parameters.AddWithValue("@Email", util.Email1);
            commande.Parameters.AddWithValue("@NomUtilisateur", util.NomUtilisateur1);
            commande.Parameters.AddWithValue("@MotDePasseHash", util.MotdePasse1);
            commande.Parameters.AddWithValue("@Roles", util.Roles1);
            commande.ExecuteNonQuery();
            connexion.Close();
        }

        public void InserUpdateDeleteAbonne(ClsAbonne abon)
        {
            InitialiseConnect();
            connexion.Open();
            commande = new SqlCommand("exec SaveAbonnes @Id, @Nom, @Email, @Telephone, @DateInscription ", connexion);
            commande.Parameters.AddWithValue("@Id", abon.Id1);
            commande.Parameters.AddWithValue("@Nom", abon.Nom1);
            commande.Parameters.AddWithValue("@Email", abon.Email1);
            commande.Parameters.AddWithValue("@Telephone", abon.Telephone1);
            commande.Parameters.AddWithValue("@DateInscription", abon.DateInscription1);
            commande.ExecuteNonQuery();
            connexion.Close();
        }

        public void InserUpdateDeleteAbonnement(ClsAbonnement abonment)
        {
            try
            {
                InitialiseConnect();
                connexion.Open();
                commande = new SqlCommand("exec SaveAbonnements @Id, @IdAbonne, @TypeAbonnement, @DateDebut, @DateFin, @Montant ", connexion);
                commande.Parameters.AddWithValue("@Id", abonment.Id1);
                commande.Parameters.AddWithValue("@IdAbonne", abonment.IdAbonne1);
                // commande.Parameters.AddWithValue("@IdPromotion", abonment.IdPromotion1);
                commande.Parameters.AddWithValue("@TypeAbonnement", abonment.TypeAbonnement1);
                commande.Parameters.AddWithValue("@DateDebut", abonment.DateDebut1);
                commande.Parameters.AddWithValue("@DateFin", abonment.DateFin1);
                commande.Parameters.AddWithValue("@Montant", abonment.Montant1);
                commande.ExecuteNonQuery();
                connexion.Close();
            }
            catch(Exception ex)
            {
                MessageBox.Show("Erreur d'insertion" + ex.Message);
            };
        }

        public void InserUpdateDeleteFacture(ClsFacture fact)
        {
            InitialiseConnect();
            connexion.Open();
            commande = new SqlCommand("exec SaveFactures @Id, @IdAbonne, @IdAbonnement, @IdPaiement, @DateEmission, @Montant ", connexion);
            commande.Parameters.AddWithValue("@Id", fact.Id1);
            commande.Parameters.AddWithValue("@IdAbonne", fact.IdAbonne1);
            commande.Parameters.AddWithValue("@IdAbonnement", fact.IdAbonnement1);
            commande.Parameters.AddWithValue("@IdPaiement", fact.IdPaiement1);
            commande.Parameters.AddWithValue("@DateEmission", fact.DateEmission1);
            commande.Parameters.AddWithValue("@Montant", fact.Montant1);
            commande.ExecuteNonQuery();
            connexion.Close();
        }

        public void InserUpdateDeletePaiement(ClsPaiement paiem)
        {
            InitialiseConnect();
            connexion.Open();
            commande = new SqlCommand("exec SavePaiements @Id, @IdAbonne, @DatePaiement, @Montant, @ModePaiement, @Statut ", connexion);
            commande.Parameters.AddWithValue("@Id", paiem.Id1);
            commande.Parameters.AddWithValue("@IdAbonne", paiem.IdAbonne1);
            commande.Parameters.AddWithValue("@DatePaiement", paiem.DatePaiement1);
            commande.Parameters.AddWithValue("@Montant", paiem.Montant1);
            commande.Parameters.AddWithValue("@ModePaiement", paiem.Modepaiement1);
            commande.Parameters.AddWithValue("@Statut", paiem.Statut1);
            commande.ExecuteNonQuery();
            connexion.Close();
        }

        public void InserUpdateDeleteCoursCollectifs(ClsCoursCollectifs coursColl)
        {
            InitialiseConnect();
            connexion.Open();
            commande = new SqlCommand("exec SaveCoursCollectifs @Id, @Titre, @Jour, @Heure, @Coach ", connexion);
            commande.Parameters.AddWithValue("@Id", coursColl.Id1);
            commande.Parameters.AddWithValue("@Titre", coursColl.Titre1);
            commande.Parameters.AddWithValue("@Jour", coursColl.Jour1);
            commande.Parameters.AddWithValue("@Heure", coursColl.Heure1);
            commande.Parameters.AddWithValue("@Coach", coursColl.Coach1);
            commande.ExecuteNonQuery();
            connexion.Close();
        }

        public void InserUpdateDeleteInscriptionsCours(ClsIncriptionCours insCours)
        {
            InitialiseConnect();
            connexion.Open();
            commande = new SqlCommand("exec SaveInscriptionsCours @Id, @IdAbonne, @IdCours, @DateInscription ", connexion);
            commande.Parameters.AddWithValue("@Id", insCours.Id1);
            commande.Parameters.AddWithValue("@IdAbonne", insCours.IdAbonne1);
            commande.Parameters.AddWithValue("@IdCours", insCours.IdCours1);
            commande.Parameters.AddWithValue("@DateInscription", insCours.DateIncription1);
            commande.ExecuteNonQuery();
            connexion.Close();
        }

        public void InserUpdateDeleteSaveHistoriqueAction(ClsHistoriqueAction histAct)
        {
            InitialiseConnect();
            connexion.Open();
            commande = new SqlCommand("exec SaveHistoriqueActions @Id, @IdUtilisateur, @Actions, @DateAction ", connexion);
            commande.Parameters.AddWithValue("@Id", histAct.Id1);
            commande.Parameters.AddWithValue("@IdUtilisateur", histAct.IdUtilisateur1);
            commande.Parameters.AddWithValue("@Actions", histAct.Actions1);
            commande.Parameters.AddWithValue("@DateAction", histAct.DateAction1);
            commande.ExecuteNonQuery();
            connexion.Close();
        }

        public DataTable loadData(string nomTable)
        {

            InitialiseConnect();
            if (!connexion.State.ToString().ToLower().Equals("open")) connexion.Open();
            DataTable table = new DataTable();
            datApter = new SqlDataAdapter("select * from " + nomTable + "", connexion);
            datApter.Fill(table);
            connexion.Close();

            return table;
        }

        public void DeleteData(string nomTable, string champId, int id)
        {
            try
            {
                InitialiseConnect();
                connexion.Open();
                commande = new SqlCommand("delete from  " + nomTable + " where " + champId + " = @id", connexion);
                commande.Parameters.AddWithValue("@id", id);
                commande.ExecuteNonQuery();
                connexion.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void loadCombo(string nomTable, string nomchamp, System.Windows.Forms.ComboBox comb1)
        {
            InitialiseConnect();
            if (!connexion.State.ToString().ToLower().Equals("open")) connexion.Open();
            DataTable table = new DataTable();
            datApter = new SqlDataAdapter("SELECT " + nomchamp + " FROM " + nomTable + "", connexion);
            try
            {
                DataTable dt1 = new DataTable();
                datApter.Fill(dt1);

                foreach (DataRow dr in dt1.Rows)
                {
                    comb1.Items.Add(dr[nomchamp]);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur" + ex);
            }

            connexion.Close();
        }

        public string getcode_Combo(string nomTable, string nomChampId, string nomChamp, string valeur)
        {
            string IdData = "";
            try
            {
                InitialiseConnect();
                if (!connexion.State.ToString().ToLower().Equals("open")) connexion.Open();
                commande = new SqlCommand("select " + nomChampId + " from " + nomTable + " where " + nomChamp + "=@a", connexion);
                commande.Parameters.AddWithValue("@a", valeur);
                datReader = commande.ExecuteReader();
                while (datReader.Read())
                {
                    IdData = (datReader[nomChampId].ToString());
                }
                commande.Dispose();
                connexion.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return IdData;
        }

        public DataSet get_Report_All(string nomTable)
        {
            DataSet dst;
            try
            {
                InitialiseConnect();
                if (!connexion.State.ToString().ToLower().Equals("open")) connexion.Open();
                commande = new SqlCommand("SELECT * FROM " + nomTable + "", connexion);
                datApter = new SqlDataAdapter(commande);
                dst = new DataSet();
                datApter.Fill(dst, nomTable);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                datApter.Dispose(); connexion.Close();
            }
            return dst;
        }
        public DataSet get_Report_Trier(string nomTable, string nomchamp, DateTime val1, DateTime val2)
        {
            DataSet dst;
            try
            {
                InitialiseConnect();
                if (!connexion.State.ToString().ToLower().Equals("open")) connexion.Open();
                commande = new SqlCommand("SELECT * FROM " + nomTable + " WHERE " + nomchamp + " between @date1 and @date2 ", connexion);
                setParameter(commande, "@date1", DbType.DateTime, 30, val1);
                setParameter(commande, "@date2", DbType.DateTime, 30, val2);
                datApter = new SqlDataAdapter(commande);
                dst = new DataSet();
                datApter.Fill(dst, nomTable);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                datApter.Dispose(); connexion.Close();
            }
            return dst;
        }

        public DataSet get_Report_One(string nomTable, string nomchamp, string val1)
        {
            DataSet dst;
            try
            {
                InitialiseConnect();
                if (!connexion.State.ToString().ToLower().Equals("open")) connexion.Open();
                commande = new SqlCommand("SELECT * FROM " + nomTable + " WHERE " + nomchamp + " = @val1 ", connexion);
                setParameter(commande, "@val1", DbType.String, 30, val1);
                datApter = new SqlDataAdapter(commande);
                dst = new DataSet();
                datApter.Fill(dst, nomTable);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                datApter.Dispose(); connexion.Close();
            }
            return dst;
        }

        public DataTable LoadAllHistoriqueActions()
        {
            InitialiseConnect();
            if (!connexion.State.ToString().ToLower().Equals("open")) connexion.Open();
            DataTable table = new DataTable();
            datApter = new SqlDataAdapter("SELECT * FROM AfficheHistoriqueActionsAvecNom ORDER BY DateAction DESC", connexion);
            datApter.Fill(table);
            connexion.Close();
            return table;
        }

    }
}
