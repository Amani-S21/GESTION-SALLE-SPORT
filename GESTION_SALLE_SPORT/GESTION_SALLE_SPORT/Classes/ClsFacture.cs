using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GESTION_SALLE_SPORT.Classes
{
    class ClsFacture
    {
        int Id;
        int IdAbonne;
        int IdAbonnement;
        int IdPaiement;
        DateTime DateEmission;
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

        public int IdAbonnement1
        {
            get
            {
                return IdAbonnement;
            }

            set
            {
                IdAbonnement = value;
            }
        }

        public int IdPaiement1
        {
            get
            {
                return IdPaiement;
            }

            set
            {
                IdPaiement = value;
            }
        }

        public DateTime DateEmission1
        {
            get
            {
                return DateEmission;
            }

            set
            {
                DateEmission = value;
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
