using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gestion_projet.BL
{
    public class D_Commande
    {
        //sauvegarder les produits commander dans liste
        public static List<D_Commande> listeDetail = new List<D_Commande>();
        public int Id { get; set; }
        public string Nom { get; set; }
        public int Quantite { get; set; }
        public string prix { get; set; }
        public string remise { get; set; }
        public string total { get; set; }
    }
}
