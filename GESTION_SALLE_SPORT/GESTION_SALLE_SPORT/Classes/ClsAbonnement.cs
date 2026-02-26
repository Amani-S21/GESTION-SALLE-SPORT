using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GESTION_SALLE_SPORT.Classes
{
    class ClsAbonnement
    {
        int Id;
        int IdAbonne;
        string TypeAbonnement;
        DateTime DateDebut;
        DateTime DateFin;
        double Montant;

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

        public string TypeAbonnement1
        {
            get
            {
                return TypeAbonnement;
            }

            set
            {
                TypeAbonnement = value;
            }
        }

        public DateTime DateDebut1
        {
            get
            {
                return DateDebut;
            }

            set
            {
                DateDebut = value;
            }
        }

        public DateTime DateFin1
        {
            get
            {
                return DateFin;
            }

            set
            {
                DateFin = value;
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
    }
}
