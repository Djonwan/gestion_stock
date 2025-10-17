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
    public partial class FRM_Detail_Commande : Form
    {
        //initialiser la base de donnees
        private dbStockContext db;
        private UserControl userCommande;
        public FRM_Detail_Commande(UserControl user)
        {
            InitializeComponent();
            db = new dbStockContext();
            userCommande = user;
        }
        //remplir datagrid de commande par liste
        public void actualiser_detailcommande()
        {
            //calcul total ht,tva,total,ttc
            float Totalht = 0, tva=0,  totalttC;
            if(txttva.Text!="")
            {
                tva = float.Parse(txttva.Text);
            }
            else
            {
                tva = 0;
            }
            dvgdetailCommande.Rows.Clear();
            foreach(var L in BL.D_Commande.listeDetail)
            {
                dvgdetailCommande.Rows.Add(L.Id, L.Nom, L.Quantite, L.prix, L.remise, L.total);
                Totalht += Totalht + float.Parse(L.total);
            }
            dvgdetailCommande.Rows.Clear();
            foreach(var L in BL.D_Commande.listeDetail)
            {
                dvgdetailCommande.Rows.Add(L.Id, L.Nom, L.Quantite, L.prix, L.remise, L.total);
            }
            //calcul de ttc
            txttotalht.Text = Totalht.ToString();
            //calcul de tva
            totalttC = Totalht + Totalht * (tva / 100);
            txttotalttc.Text = totalttC.ToString();
        }
        //fonction remplir datagrid produit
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

        private void Button1_Click(object sender, EventArgs e)
        {

        }
        private void Button_Click(object sender, EventArgs e)
        {
            PL.Frm_Client_commande frmc = new Frm_Client_commande();
            frmc.ShowDialog();
            //afficher les info de client 
            IDCLIENT = (int)frmc.dvgclient.CurrentRow.Cells[0].Value;
            txtNom.Text = frmc.dvgclient.CurrentRow.Cells[1].Value.ToString();
            txtPrenom.Text = frmc.dvgclient.CurrentRow.Cells[2].Value.ToString();
            txtAdresse.Text = frmc.dvgclient.CurrentRow.Cells[3].Value.ToString();
            txtTelephone.Text = frmc.dvgclient.CurrentRow.Cells[4].Value.ToString(); 
            txtPays.Text = frmc.dvgclient.CurrentRow.Cells[5].Value.ToString();
        }

        private void TextBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void TextBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void Btnquitter_Click(object sender, EventArgs e)
        {
            Close();
            //vider la liste des produits commander
            BL.D_Commande.listeDetail.Clear();
        }

        private void Dvgproduit_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void FRM_Detail_Commande_Load(object sender, EventArgs e)
        {
            remplirdvgproduit();
        }


        private void Dvgproduit_CellContentDoubleClick_1(object sender, DataGridViewCellEventArgs e)
        {
            FRM_Produit_Commande frmp = new FRM_Produit_Commande(this);
            //si le stock vide
            if ((int)dvgproduit.CurrentRow.Cells[2].Value == 0)
            {
                MessageBox.Show("stock vide", "stock", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                //afficher information de produit
                frmp.lbli.Text = dvgproduit.CurrentRow.Cells[0].Value.ToString();
                frmp.lblnom.Text = dvgproduit.CurrentRow.Cells[1].Value.ToString();
                frmp.lblstock.Text = dvgproduit.CurrentRow.Cells[2].Value.ToString();
                frmp.lblprix.Text = dvgproduit.CurrentRow.Cells[3].Value.ToString();
                frmp.txtTotal.Text = dvgproduit.CurrentRow.Cells[3].Value.ToString();
                frmp.ShowDialog();
            }

        }
        private void Dvgproduit_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            
            
        }

        private void ModifierToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FRM_Produit_Commande frm = new FRM_Produit_Commande(this);
            produit pr = new produit();
            if(dvgdetailCommande.CurrentRow!=null)
            {
                frm.grpproduit.Text = "Modifier Produit";
                //afficher les informations de modifier
                frm.lbli.Text = dvgdetailCommande.CurrentRow.Cells[0].Value.ToString();
                frm.lblnom.Text = dvgdetailCommande.CurrentRow.Cells[1].Value.ToString();
                //importer stock de produit
                int IDP = int.Parse(dvgdetailCommande.CurrentRow.Cells[0].Value.ToString());
                pr = db.produits.Single(s => s.id_produit == IDP);
                frm.lblstock.Text = pr.quantite_produit.ToString();
                frm.lblprix.Text = dvgdetailCommande.CurrentRow.Cells[3].Value.ToString();
                frm.txtQuantite.Text = dvgdetailCommande.CurrentRow.Cells[2].Value.ToString();
                frm.txtRemise.Text = dvgdetailCommande.CurrentRow.Cells[4].Value.ToString();
                frm.txtTotal.Text = dvgdetailCommande.CurrentRow.Cells[5].Value.ToString();
                frm.ShowDialog();
            }
        }

        private void SupprimerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult PS = MessageBox.Show("Voulez vraiment supprimer cette commande","Suppression", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (PS == DialogResult.Yes)
            {
                //supprimer produit commender dans la liste
                int index = BL.D_Commande.listeDetail.FindIndex(s => s.Id == int.Parse(dvgdetailCommande.CurrentRow.Cells[0].Value.ToString()));
                BL.D_Commande.listeDetail.RemoveAt(index);
                //actualiser datagrid
                actualiser_detailcommande();
                MessageBox.Show("Produit Supprime avec Succes", "Suppresion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("suppresion annule", "Suppresion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Txttva_TextChanged(object sender, EventArgs e)
        {
            actualiser_detailcommande();
        }

        private void Dvgproduit_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void DvgdetailCommande_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        public int IDCLIENT;
        private void BtnEnregistrerC_Click_1(object sender, EventArgs e)
        {
            BL.CLS_Commande_DetailCommande clscommande = new BL.CLS_Commande_DetailCommande();
            if(dvgdetailCommande.Rows.Count == 0)
            {
                MessageBox.Show("La liste de commande est vide", "Commande", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if(txtNom.Text == "")
                {
                    MessageBox.Show("Ajouter un client", "Client", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
                else
                {
                    //valeur de tva
                    if (txttva.Text == "")
                    {
                        txttva.Text = "0";
                    }
                    //enregistrer commande
                    clscommande.ajoute_commande(commandedate.Value, IDCLIENT, txttotalht.Text, txttva.Text, txttotalttc.Text);
                    //enregistrer liste detail commande dans base des donnees
                    foreach (var LD in BL.D_Commande.listeDetail) 
                    {
                        clscommande.Ajouter_Detail(LD.Id, LD.Nom,LD.Quantite,LD.prix,LD.remise,LD.total);
                    }
                    (userCommande as User_Liste_Commande).Remplirdata();
                    //vider liste
                    BL.D_Commande.listeDetail.Clear();
                    //quitter formulaire
                    Close();
                    MessageBox.Show("Commende ajoute avec succes", "Commande", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
            }
        }

        private void TxtNom_TextChanged(object sender, EventArgs e)
        {

        }

        private void Btnquitter_Click_1(object sender, EventArgs e)
        {
            //vider liste
            BL.D_Commande.listeDetail.Clear();
            Close();
            
        }

        private void GroupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void Dvgproduit_CellContentClick_2(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void DvgdetailCommande_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Txttva_TextChanged_1(object sender, EventArgs e)
        {
            //alcul de prix total
            if (txttva.Text != "")//pas vide
            {
                float tva = float.Parse(txttva.Text);
                if (tva <= 100)
                {
                    float totalht = float.Parse(txttotalht.Text);
                    //calcul ttc
                    float totalttc = totalht + (totalht * tva / 100);
                    txttotalttc.Text = totalttc.ToString();
                }
                else
                {
                    MessageBox.Show("Entrer un tva inferieur a 100", "Stock", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txttva.Text = "";
                }

            }
            else
            {
                txttotalttc.Text = txttotalht.Text;
                //txttvaStock.Text = "0";
            }
        }
    }
}
