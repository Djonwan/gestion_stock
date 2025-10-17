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
    public partial class FRM_Produit_Stock : Form
    {
        public Form frmdetailStock;
        public FRM_Produit_Stock(Form frmDetail)
        {
            InitializeComponent();
            frmdetailStock = frmDetail;
        }

        private void BtnEnregistrerValider_Click(object sender, EventArgs e)
        {
            //si text et textbox remis vide
            float quant;
            if (txtQuantiteStock.Text != "")
            {
                quant = float.Parse(txtQuantiteStock.Text);
            }
            else
            {
                quant = 1;
            }
            //ajouter produit dans commande
            BL.D_Stock DETAIL = new BL.D_Stock
            {
                Id = int.Parse(lbliStock.Text),
                Nom = lblnomStock.Text,
                Quantite = quant,
                prix = lblprixStock.Text,
                total = txtTotalStock.Text,
            };
            //Ajouter dans liste
            if (grpproduit.Text == "Stock Produit")
            {
                if (BL.D_Stock.listeDetailStock.SingleOrDefault(s => s.Id == DETAIL.Id) != null)
                {
                    MessageBox.Show("produit existe deja dans commende", "produit", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    BL.D_Stock.listeDetailStock.Add(DETAIL);
                }
            }
            else//modifier produit dans liste
            {
                DialogResult PR = MessageBox.Show("Voulez vous vraiment modifier ce produit", "Modification", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (PR == DialogResult.Yes)
                {
                    //trouver index de produit modifier
                    int index = BL.D_Stock.listeDetailStock.FindIndex(s => s.Id == int.Parse(lbliStock.Text));
                    BL.D_Stock.listeDetailStock[index] = DETAIL;
                    MessageBox.Show("Modification Succes", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Modification Annulee", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            //actualiser datagrid
            (frmdetailStock as FRM_Detail_Stock).actualiser_detailcommande_stock();
            Close();
        }

        private void TxtQuantiteStock_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8)
            {
                e.Handled = true;
            }
        }

        private void TxtQuantiteStock_TextChanged(object sender, EventArgs e)
        {
            //alcul de prix total
            if (txtQuantiteStock.Text != "")//pas vide
            {
                float quantite = float.Parse(txtQuantiteStock.Text);
                float prix = float.Parse(lblprixStock.Text);
                //calcul total
               txtTotalStock.Text = (quantite * prix).ToString();
            }
            else
            {
                txtTotalStock.Text = lblprixStock.Text;
            }
        }
    }
}
