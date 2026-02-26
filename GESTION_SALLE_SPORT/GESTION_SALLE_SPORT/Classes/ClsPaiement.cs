using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GESTION_SALLE_SPORT.Classes
{
    class ClsPaiement
    {
        int Id;
        int IdAbonne;
        DateTime DatePaiement;
        double Montant;
        string Modepaiement;
        string Statut;

        public int Id1
        {
            get
            {
                return Id;
            }

            set
            {
                Id = value;
            }
        }

        public int IdAbonne1
        {
            get
            {
                return IdAbonne;
            }

            set
            {
                IdAbonne = value;
            }
        }

        public DateTime DatePaiement1
        {
            get
            {
                return DatePaiement;
            }

            set
            {
                DatePaiement = value;
            }
        }

        public double Montant1
        {
            get
            {
                return Montant;
            }

            set
            {
                Montant = value;
            }
        }

        public string Modepaiement1
        {
            get
            {
                return Modepaiement;
            }

            set
            {
                Modepaiement = value;
            }
        }

        public string Statut1
        {
            get
            {
                return Statut;
            }

            set
            {
                Statut = value;
            }
        }
    }
}
