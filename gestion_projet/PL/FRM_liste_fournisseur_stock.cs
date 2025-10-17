using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gestion_projet.PL
{
    public partial class FRM_liste_fournisseur_stock : Form
    {
        private dbStockContext db;
        public FRM_liste_fournisseur_stock()
        {
            InitializeComponent();
            db = new dbStockContext();
        }

        private void FRM_liste_fournisseur_stock_Load(object sender, EventArgs e)
        {
            foreach (var S in db.fournisseurs)
            {
                //ajouter les lignes dans datagrid
                dvgfournisseur.Rows.Add(S.id_fournisseur, S.nom_fournisseur, S.adresse_fournisseur, S.contact_fournisseur);
            }
        }

        private void Dvgclient_DoubleClick(object sender, EventArgs e)
        {
            //fermer le formulaire
            Close();
        }

        private void Txtrecherche_Enter(object sender, EventArgs e)
        {
            if(txtrechercheFour.Text == "Entrer le nom defournisseur")
            {
                txtrechercheFour.Text = "";
            }
        }

        private void TxtrechercheFour_TextChanged(object sender, EventArgs e)
        {
            db = new dbStockContext();
            var listerecherche = db.fournisseurs.ToList();
            //recherche seulement avec le nom de produit

            listerecherche = listerecherche.Where(s => s.nom_fournisseur.IndexOf(txtrechercheFour.Text, StringComparison.CurrentCultureIgnoreCase) != -1).ToList();
            //StringComparison.CurrentCultureIgnoreCase = sois j ai ecrit la premier lettre en majuscule ou en minuscule
            // !=1 existe dans la base des donnees
            //vider data grid
            dvgfournisseur.Rows.Clear();
            //ajouter listerecherche dans datagridview client
            foreach (var l in listerecherche)
            {
                dvgfournisseur.Rows.Add(l.id_fournisseur,l.nom_fournisseur, l.adresse_fournisseur, l.contact_fournisseur);
            }
        }
    }
}
