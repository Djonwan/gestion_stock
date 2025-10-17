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
    public partial class FRM_Detail_Stock : Form
    {
        private dbStockContext db;
        private UserControl userStock;
        public FRM_Detail_Stock(UserControl usStock )
        {
            InitializeComponent();
            db = new dbStockContext();
            userStock = usStock;
        }

        public void actualiser_detailcommande_stock()
        {
            //calcul total ht,tva,total,ttc
            float Totalht = 0;
            float tva;
            if (txttvaStock.Text != "")
            {
                tva = float.Parse(txttvaStock.Text);
            }
            else
            {
                tva = 100;
            }
            dvgdetailStock.Rows.Clear();
            foreach (var L in BL.D_Stock.listeDetailStock)
            {
                dvgdetailStock.Rows.Add(L.Id, L.Nom, L.Quantite, L.prix,L.total);
                Totalht += Totalht + float.Parse(L.total);
            }
            dvgdetailStock.Rows.Clear();
            foreach (var L in BL.D_Stock.listeDetailStock)
            {
                dvgdetailStock.Rows.Add(L.Id, L.Nom, L.Quantite, L.prix,L.total);
            }
            //calcul de ttc
            txttotalhtStock.Text = Totalht.ToString();
            //calcul de tva
            float totalttC = Totalht * (tva / 100);
            txttotalttcStock.Text = totalttC.ToString();
        }

        public void remplirdvgproduit()
        {
            foreach (var Lis in db.produits)
            {
                dvgproduit.Rows.Add(Lis.id_produit, Lis.nom_produit, Lis.quantite_produit, Lis.prix_produit);//cate.nom_categore pour afficher le nom de categorie
            }
            //colorer stock vide en rouge
            for (int i = 0; i < dvgproduit.Rows.Count; i++)
            {
                if ((int)dvgproduit.Rows[i].Cells[2].Value == 0)
                {
                    dvgproduit.Rows[i].Cells[2].Style.BackColor = Color.Red; //colorer en rouge
                }
                else
                {
                    dvgproduit.Rows[i].Cells[2].Style.BackColor = Color.LightGreen; //colorer en vert
                }
            }

            //vider ligne selectionner
            dvgproduit.ClearSelection();
        }

        private void GroupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void Btnquitter_Click(object sender, EventArgs e)
        {
            //vider liste
            BL.D_Stock.listeDetailStock.Clear();
            Close();
        }

        private void FRM_Detail_Stock_Load(object sender, EventArgs e)
        {
            remplirdvgproduit();
        }
        public int IDFOURNISSEUR;
        private void Button_Click(object sender, EventArgs e)
        {
            PL.FRM_liste_fournisseur_stock frmf = new FRM_liste_fournisseur_stock();
            frmf.ShowDialog();
            //afficher les info de client 
            IDFOURNISSEUR = (int)frmf.dvgfournisseur.CurrentRow.Cells[0].Value;
            txtNomF.Text = frmf.dvgfournisseur.CurrentRow.Cells[1].Value.ToString();
            txtadresseF.Text = frmf.dvgfournisseur.CurrentRow.Cells[2].Value.ToString();
            txtTelephoneF.Text = frmf.dvgfournisseur.CurrentRow.Cells[3].Value.ToString();
            
        }

        private void Dvgproduit_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            FRM_Produit_Stock frmS = new FRM_Produit_Stock(this);
            
            //afficher information de produit
            frmS.lbliStock.Text = dvgproduit.CurrentRow.Cells[0].Value.ToString();
            frmS.lblnomStock.Text = dvgproduit.CurrentRow.Cells[1].Value.ToString();
            frmS.lblStock.Text = dvgproduit.CurrentRow.Cells[2].Value.ToString();
            frmS.lblprixStock.Text = dvgproduit.CurrentRow.Cells[3].Value.ToString();
            frmS.txtTotalStock.Text = dvgproduit.CurrentRow.Cells[3].Value.ToString();
            frmS.ShowDialog();
            
        }

        private void TxttvaStock_TextChanged(object sender, EventArgs e)
        {
            //alcul de prix total
            if (txttvaStock.Text != "")//pas vide
            {
                if (dvgdetailStock.Rows.Count == 0)
                {
                    txttvaStock.Text = "";
                }
                float tva = float.Parse(txttvaStock.Text);
                if(tva <= 100)
                {
                    float totalht = float.Parse(txttotalhtStock.Text);
                    //calcul ttc
                    float totalttc = totalht + (totalht * tva / 100);
                    txttotalttcStock.Text = totalttc.ToString();
                }
                else
                {
                    MessageBox.Show("Entrer un tva inferieur a 100", "Stock", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txttvaStock.Text = "";
                }
                
            }
            else
            {
                txttotalttcStock.Text = txttotalhtStock.Text;
                //txttvaStock.Text = "0";
            }
        }

        private void TxtrechercheProdStock_Enter(object sender, EventArgs e)
        {
            if(txtrechercheProdStock.Text == "Entrer produit à stocker")
            {
                txtrechercheProdStock.Text = "";
            }
        }

        private void TxtrechercheProdStock_TextChanged(object sender, EventArgs e)
        {
            db = new dbStockContext();
            var listerecherche = db.produits.ToList();
            //recherche seulement avec le nom de produit

            listerecherche = listerecherche.Where(s => s.nom_produit.IndexOf(txtrechercheProdStock.Text, StringComparison.CurrentCultureIgnoreCase) != -1).ToList();
            //StringComparison.CurrentCultureIgnoreCase = sois j ai ecrit la premier lettre en majuscule ou en minuscule
            // !=1 existe dans la base des donnees
            //vider data grid
            dvgproduit.Rows.Clear();
            //ajouter listerecherche dans datagridview client
            categorie cat = new categorie();
            foreach (var l in listerecherche)
            {
                cat = db.categories.SingleOrDefault(s => s.id_categorie == l.id_categorie);//pour afficher nom de categorie
                dvgproduit.Rows.Add(l.id_produit, l.nom_produit, l.quantite_produit, l.prix_produit);
            }
            //colorer produit vide en rouge
           for (int i = 0; i < dvgproduit.Rows.Count; i++)
            {
                if ((int)dvgproduit.Rows[i].Cells[2].Value == 0)
                {
                    dvgproduit.Rows[i].Cells[2].Style.BackColor = Color.Red; //colorer en rouge
                }
                else
                {
                    dvgproduit.Rows[i].Cells[2].Style.BackColor = Color.LightGreen; //colorer en vert
                }
            }
        }

        private void BtnEnregistrerC_Click(object sender, EventArgs e)
        {
            BL.CLS_Stock_DetailStock clsstock = new BL.CLS_Stock_DetailStock();
            if (dvgdetailStock.Rows.Count == 0)
            {
                MessageBox.Show("La liste de stock est vide", "Stockage", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (txtNomF.Text == "")
                {
                    MessageBox.Show("Ajouter un fournisseur", "Fournisseur", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
                else
                {
                    //enregistrer STOCK
                    clsstock.ajoute_stock(stockdate.Value, IDFOURNISSEUR, txttotalhtStock.Text, txttvaStock.Text, txttotalttcStock.Text);
                    //enregistrer liste detail commande dans base des donnees
                    foreach (var LD in BL.D_Stock.listeDetailStock)
                    {
                        clsstock.ajouter_detail_stock(LD.Id, LD.Nom, LD.Quantite, LD.prix, LD.total);
                    }
                    (userStock as User_liste_stock).RemplirdataStock();
                    //vider liste
                    BL.D_Stock.listeDetailStock.Clear();
                    //quitter formulaire
                    Close();
                    MessageBox.Show("Commende ajoute avec succes", "Commande", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
            }
        }

        private void GroupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void TxttotalttcStock_TextChanged(object sender, EventArgs e)
        {

        }

        private void TxttvaStock_KeyPress(object sender, KeyPressEventArgs e)
        {
                  //fgfff//si le tableau de detail est vide
            if (dvgdetailStock.Rows.Count == 0)
            {
                //Mes sageBox.Show("la liste des produits à stocker est vide", "Stockage", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txttvaStock.Text = "";
            }
        }
    }
}
