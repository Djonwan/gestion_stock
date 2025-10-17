using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gestion_projet.BL
{
    class D_Stock
    {
        //sauvegarder les produits commander dans liste
        public static List<D_Stock> listeDetailStock = new List<D_Stock>();
        public int Id { get; set; }
        public string Nom { get; set; }
        public float Quantite { get; set; }
        public string prix { get; set; }
        public string total { get; set; }
    }
}
