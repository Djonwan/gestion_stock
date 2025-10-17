using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gestion_projet.PL
{
    public partial class USER_Liste_Sortie : UserControl
    {
        private static USER_Liste_Sortie Usersortie;
        private dbStockContext db;

        public static USER_Liste_Sortie Instance
        {
            get
            {
                if (Usersortie == null)
                {
                    Usersortie = new USER_Liste_Sortie();
                }
                return Usersortie;
            }
        }
        public USER_Liste_Sortie()
        {
            InitializeComponent();
            db = new dbStockContext();
        }

        public void RemplirdataCommande()
        {
            dvglisteSortie.Rows.Clear();
            produit p = new produit();
            commande t = new commande();
            foreach (var LC in db.Details_commande)
            {
                //affiche  nom de produit
                p = db.produits.Single(s => s.id_produit == LC.id_produit);
                t = db.commandes.Single(l => l.id_commande == LC.id_commande);
                dvglisteSortie.Rows.Add(p.id_produit, p.nom_produit, t.date_commande, LC.quantite);
            }
        }

        private void USER_Liste_Sortie_Load(object sender, EventArgs e)
        {
            RemplirdataCommande();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            RemplirdataCommande();
        }
    }
}
