using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GESTION_SALLE_SPORT.Classes
{
    class ClsHistoriqueAction
    {
        int Id;
        int IdUtilisateur;
        string Actions;
        DateTime DateAction;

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

        public int IdUtilisateur1
        {
            get
            {
                return IdUtilisateur;
            }

            set
            {
                IdUtilisateur = value;
            }
        }

        public string Actions1
        {
            get
            {
                return Actions;
            }

            set
            {
                Actions = value;
            }
        }

        public DateTime DateAction1
        {
            get
            {
                return DateAction;
            }

            set
            {
                DateAction = value;
            }
        }
    }
}
