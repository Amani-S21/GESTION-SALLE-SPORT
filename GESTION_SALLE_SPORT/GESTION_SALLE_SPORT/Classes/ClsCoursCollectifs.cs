using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GESTION_SALLE_SPORT.Classes
{
    class ClsCoursCollectifs
    {
        int Id;
        string Titre;
        string Jour;
        DateTime Heure;
        string Coach;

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

        public string Titre1
        {
            get
            {
                return Titre;
            }

            set
            {
                Titre = value;
            }
        }

        public string Jour1
        {
            get
            {
                return Jour;
            }

            set
            {
                Jour = value;
            }
        }

        public DateTime Heure1
        {
            get
            {
                return Heure;
            }

            set
            {
                Heure = value;
            }
        }

        public string Coach1
        {
            get
            {
                return Coach;
            }

            set
            {
                Coach = value;
            }
        }
    }
}
