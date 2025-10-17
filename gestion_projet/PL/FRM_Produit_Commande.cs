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
    public partial class FRM_Produit_Commande : Form
    {
        public Form frmdetail;
        public FRM_Produit_Commande(Form frm)
        {
            InitializeComponent();
            frmdetail = frm;
        }

        private void TxtQuantite_KeyPress(object sender, KeyPressEventArgs e)
        {
            //que de text numerique
            if(!char.IsDigit(e.KeyChar) && e.KeyChar!=8)
            {
                e.Handled = true;
            }
        }

        private void TxtRemise_KeyPress(object sender, KeyPressEventArgs e)
        {
            //que de text numerique
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8)
            {
                e.Handled = true;
            }
        }

        private void TxtQuantite_TextChanged(object sender, EventArgs e)
        {
            //calcul de prix total
            if(txtQuantite.Text != "")//pas vide
            {
                int quantite = int.Parse(txtQuantite.Text);
                int prix = int.Parse(lblprix.Text);
                //verifier si la quantite == stock
                if(int.Parse(txtQuantite.Text)>int.Parse(lblstock.Text))
                {
                    MessageBox.Show("Il y a seulement " + int.Parse(lblstock.Text) + " en stock","Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtQuantite.Text = "";
                    txtTotal.Text = lblprix.Text;
                }
                else
                {
                    //calcul total
                    txtTotal.Text = (quantite * prix).ToString();
                }
               
            }
            else
            {
                txtTotal.Text = lblprix.Text;
            }
            
        }

        private void TxtRemise_TextChanged(object sender, EventArgs e)
        {
            if(txtRemise.Text!="")
            {
                int quantite;
                if (txtQuantite.Text!="")
                {
                    quantite= int.Parse(txtQuantite.Text);
                }
                else
                {
                    quantite = 1;
                }
                
                int prix = int.Parse(lblprix.Text);
                int total = quantite * prix;
                int remis = int.Parse(txtRemise.Text);
                txtTotal.Text = (total - (total * remis / 100)).ToString();
            }
            else
            {
                int quantite;
                if (txtQuantite.Text != "")
                {
                    quantite = int.Parse(txtQuantite.Text);
                }
                else
                {
                    quantite = 1;
                }
               
                int prix = int.Parse(lblprix.Text);
                txtTotal.Text = (quantite * prix).ToString();
            }
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            //si text et textbox remis vide
            int quant, re;
            if(txtQuantite.Text!="")
            {
                quant = int.Parse(txtQuantite.Text);
            }
            else
            {
                quant = 1;
            }
            if(txtRemise.Text!="")
            {
                re = int.Parse(txtRemise.Text);
            }
            else
            {
                re = 0;
            }
            //ajouter produit dans commande
            BL.D_Commande DETAIL = new BL.D_Commande
            {
                Id = int.Parse(lbli.Text),
                Nom = lblnom.Text,
                Quantite = quant,
                prix = lblprix.Text,
                remise = re.ToString(),
                total = txtTotal.Text,
            };
            //Ajouter dans liste
            if (grpproduit.Text == "Vente Produit")
            {
                if (BL.D_Commande.listeDetail.SingleOrDefault(s => s.Id == DETAIL.Id) != null)
                {
                    MessageBox.Show("produit existe deja dans commende", "produit", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    BL.D_Commande.listeDetail.Add(DETAIL);
                }
            }
            else//modifier produit dans liste
            {
                DialogResult PR = MessageBox.Show("Voulez vous vraiment modifier ce produit", "Modification", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if(PR == DialogResult.Yes)
                {
                    //trouver index de produit modifier
                    int index = BL.D_Commande.listeDetail.FindIndex(s => s.Id == int.Parse(lbli.Text));
                    BL.D_Commande.listeDetail[index] = DETAIL;
                    MessageBox.Show("Modification Succes", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Modification Annulee", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
           
           
            //actualiser datagrid
            (frmdetail as FRM_Detail_Commande).actualiser_detailcommande();
            Close();
        }

        private void Lblprix_Click(object sender, EventArgs e)
        {

        }

        private void TxtTotal_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
