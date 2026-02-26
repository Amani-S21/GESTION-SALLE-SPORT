using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GESTION_SALLE_SPORT.Classes
{
    class ClsIncriptionCours
    {
        int Id;
        int IdAbonne;
        int IdCours;
        DateTime DateIncription;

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

        public int IdCours1
        {
            get
            {
                return IdCours;
            }

            set
            {
                IdCours = value;
            }
        }

        public DateTime DateIncription1
        {
            get
            {
                return DateIncription;
            }

            set
            {
                DateIncription = value;
            }
        }
    }
}
