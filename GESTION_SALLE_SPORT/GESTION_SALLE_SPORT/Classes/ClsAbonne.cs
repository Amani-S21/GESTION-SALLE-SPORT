using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GESTION_SALLE_SPORT.Classes
{
    class ClsAbonne
    {
        int Id;
        string Code;
        string Nom;
        string Email;
        string Telephone;
        DateTime DateInscription;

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

        public string Code1
        {
            get
            {
                return Code;
            }

            set
            {
                Code = value;
            }
        }

        public string Nom1
        {
            get
            {
                return Nom;
            }

            set
            {
                Nom = value;
            }
        }

        public string Email1
        {
            get
            {
                return Email;
            }

            set
            {
                Email = value;
            }
        }

        public string Telephone1
        {
            get
            {
                return Telephone;
            }

            set
            {
                Telephone = value;
            }
        }

        public DateTime DateInscription1
        {
            get
            {
                return DateInscription;
            }

            set
            {
                DateInscription = value;
            }
        }
    }
}
