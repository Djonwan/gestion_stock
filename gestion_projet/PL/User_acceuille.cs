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
    public partial class User_acceuille : UserControl
    {
        private static User_acceuille UserAcceul;
        private dbStockContext db;

        public static User_acceuille Instance
        {
            get
            {
                if (UserAcceul == null)
                {
                    UserAcceul = new User_acceuille();
                }
                return UserAcceul;
            }
        }
        public User_acceuille()
        {
            InitializeComponent();
            db = new dbStockContext();
        }


        private void GunaPictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void GunaLabel1_Click(object sender, EventArgs e)
        {

        }

        private void User_acceuille_Load(object sender, EventArgs e)
        {
            actualiserdvg();
            lblTime.Text = DateTime.Now.ToString("HH:mm:ss");
            lblDate.Text = DateTime.Now.ToString("MM/dd/yyyy");
        }

        private void GunaLabel2_Click(object sender, EventArgs e)
        {

        }

        private void GunaButton2_Click(object sender, EventArgs e)
        {

        }

        //actualisation
        public void actualiserdvg()
        {
            db = new dbStockContext();
            dvgproduitAceuille.Rows.Clear();
            dvglisteStockAlert.Rows.Clear();
            //pour afficher le nom de categorie a partir de idcategorie
            categorie cat = new categorie();
            foreach (var Lis in db.produits)
            {
                cat = db.categories.SingleOrDefault(s => s.id_categorie == Lis.id_categorie);//si idcategorie de produit ==idcategorie de categorie
                if (cat != null)//si existe
                {
                    dvgproduitAceuille.Rows.Add(false, Lis.id_produit, Lis.nom_produit, Lis.quantite_produit, Lis.prix_produit, Lis.alerte_produit, cat.nom_categorie);//cate.nom_categore pour afficher le nom de categorie

                }
            }
            int sum = 0;
            for (int j = 0; j < dvgproduitAceuille.Rows.Count; j++)
            {
                sum = sum + Convert.ToInt32(dvgproduitAceuille.Rows[j].Cells[4].Value);
            }
            qteStock.Text = sum.ToString();
            nbreClient.Text = db.Clients.Count().ToString();
            lblNbreAchat.Text = db.stocks.Count().ToString();
            lblNbreVente.Text = db.commandes.Count().ToString();
            lblnbreproduit.Text = db.produits.Count().ToString();
            /////////////////////////////////////////////////////////
            List<produit> produits;
            using (var prod = new dbStockContext())
            {
                produits = prod.produits.Where(p => p.quantite_produit < p.alerte_produit).ToList();
            }
            
            foreach (var ls in produits)
            {
                cat = db.categories.SingleOrDefault(s => s.id_categorie == ls.id_categorie);//si idcategorie de produit ==idcategorie de categorie
                dvglisteStockAlert.Rows.Add(ls.nom_produit, ls.quantite_produit, ls.prix_produit, cat.nom_categorie);
               
            }
           


        }

        private void Button1_Click(object sender, EventArgs e)
        {
            actualiserdvg();
        }
    }
}
