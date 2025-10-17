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
    public partial class User_Liste_Entree : UserControl
    {
        private static User_Liste_Entree UserEntree;
        private dbStockContext db;

        public static User_Liste_Entree Instance
        {
            get
            {
                if (UserEntree == null)
                {
                    UserEntree = new User_Liste_Entree();
                }
                return UserEntree;
            }
        }
        public User_Liste_Entree()
        {
            InitializeComponent();
            db = new dbStockContext();
        }

        public void RemplirdataStock()
        {
            dvglisteEntree.Rows.Clear();
            produit p = new produit();
            stock t = new stock();
            foreach (var LC in db.detail_stock)
            {
                //affiche  nom de produit
                p = db.produits.Single(s => s.id_produit == LC.id_produit);
                t = db.stocks.Single(l => l.id_stock == LC.id_stock);
                dvglisteEntree.Rows.Add(p.id_produit, p.nom_produit, t.date_stock, LC.quantite);
            }
        }

        private void User_Liste_Entree_Load(object sender, EventArgs e)
        {
            RemplirdataStock();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            RemplirdataStock();
        }
    }
}
