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
    public partial class FRM_Ajouter_Modifier_Produit : Form
    {
        private dbStockContext db;
        private UserControl userProduit;
        public FRM_Ajouter_Modifier_Produit(UserControl user)
        {
            InitializeComponent();
            db = new dbStockContext();
            this.userProduit = user;
            //afficher les categories dans combocategorie
            combocategorie.DataSource = db.categories.ToList();
            //pour filtrer slmnt le nom de categorie
            combocategorie.DisplayMember = "nom_categorie";//
            combocategorie.ValueMember = "id_categorie";
        }

        string testobligatoire()
        {
            if(txtNomP.Text =="Nom du Produit" || txtNomP.Text =="")
            {
                return "entrer le nom du produit";
            }
            if(txtQuantite.Text =="Quantite du Produit" || txtQuantite.Text =="")
            {
                return "entrer la quantite du produit";
            }
            if(txtprix.Text =="Prix du Produit" || txtprix.Text == "")
            {
                return "Entrer le prix du Produit";
            }
            if(txtstock.Text =="Stock Alert" || txtstock.Text =="")
            {
                return "Entrer le stock alert du produit";
            }
            if(combocategorie.Text =="")
            {
                return "Choisir la categorie de votre produit";
            }
            return null;
        }

        private void Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Btnquitter_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void TxtNomP_Enter_1(object sender, EventArgs e)
        {
            if(txtNomP.Text=="Nom du Produit")
            {
                txtNomP.Text = "";
            }
        }
       
        private void TxtNomP_Leave_1(object sender, EventArgs e)
        {
            if(txtNomP.Text =="")
            {
                txtNomP.Text = "Nom du Produit";
                txtNomP.ForeColor = Color.Silver;
            }
        }

        private void TxtQuantite_Enter_1(object sender, EventArgs e)
        {
            if(txtQuantite.Text == "Quantite du Produit")
            {
                txtQuantite.Text = "";
            }
        }
        
        private void TxtQuantite_Leave_1(object sender, EventArgs e)
        {
            if(txtQuantite.Text == "")
            {
                txtQuantite.Text = "Quantite du Produit";
                txtQuantite.ForeColor = Color.Silver;
            }
        }

        private void Txtprix_Enter_1(object sender, EventArgs e)
        {
            if(txtprix.Text == "Prix du Produit")
            {
                txtprix.Text = "";
            }
        }
        

        private void Txtprix_Leave_1(object sender, EventArgs e)
        {
            if(txtprix.Text == "")
            {
                txtprix.Text = "Prix du Produit";
                txtprix.ForeColor = Color.Silver;
            }
        }
        

        private void Txtstock_Enter_1(object sender, EventArgs e)
        {
            if(txtstock.Text == "Stock alert")
            {
                txtstock.Text = "";
            }
        }
       
        private void Txtstock_Leave_1(object sender, EventArgs e)
        {
            if(txtstock.Text =="")
            {
                txtstock.Text = "Stock alert";
                txtstock.ForeColor = Color.Silver;
            }
        }
        private void Btnactualiser_Click(object sender, EventArgs e)
        {

        }
        private void Btnactualiser_Click_1(object sender, EventArgs e)
        {
            txtNomP.Text = "Nom du Produit"; txtNomP.ForeColor = Color.Silver;
            txtQuantite.Text = "Quantite du Produit"; txtQuantite.ForeColor = Color.Silver;
            txtprix.Text = "Prix du Produit"; txtprix.ForeColor = Color.Silver;
            txtstock.Text = "Stock alert"; txtstock.ForeColor = Color.Silver;
        }
        
        private void TxtQuantite_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            //text box numerique
            if (e.KeyChar < 48 || e.KeyChar > 57)//code asci des numero
            {
                e.Handled = true;
            }
            if (e.KeyChar == 8)
            {
                e.Handled = false;
            }
        }
       
        private void Txtprix_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            //text box numerique
            if (e.KeyChar < 48 || e.KeyChar > 57)//code asci des numero
            {
                e.Handled = true;
            }
            if (e.KeyChar == 8)
            {
                e.Handled = false;
            }
        }

        private void Txtstock_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar <48 || e.KeyChar > 57)//code asci des numero
            {
                e.Handled = true;
            }
            if(e.KeyChar == 8)
            {
                e.Handled = true;
            }

        }

        private void FRM_Ajouter_Modifier_Produit_Load(object sender, EventArgs e)
        {

        }

        private void Btnenregistrer_Click(object sender, EventArgs e)
        {

        }
        public int IDPRODUIT;
        private void Btnenregistrer_Click_1(object sender, EventArgs e)
        {
            if(testobligatoire()!= null)
            {
                MessageBox.Show(testobligatoire(), "Obligatoire", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if(IbITiTre.Text== "Ajouter Produit")
                {
                    BL.CLS_Produit clproduit = new BL.CLS_Produit();
                    if(clproduit.ajouter_produit(txtNomP.Text, int.Parse(txtQuantite.Text), txtprix.Text, int.Parse(txtstock.Text), Convert.ToInt32(combocategorie.SelectedValue))==true)
                    {
                        MessageBox.Show("Produit Ajouter avec succes", "Ajouter", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        (userProduit as USER_Liste_Produit).actualiserdvg();
                    }
                    else
                    {
                        MessageBox.Show("Produit Existe deja", "Ajouter", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    BL.CLS_Produit clsproduit = new BL.CLS_Produit();
                    DialogResult RS = MessageBox.Show("Voulez Vraiment modifier ce Produit", "Modification", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if(RS == DialogResult.Yes)
                    {
                        clsproduit.MOdifier_produit(IDPRODUIT, txtNomP.Text, int.Parse(txtQuantite.Text), txtprix.Text, int.Parse(txtstock.Text), Convert.ToInt32(combocategorie.SelectedValue));
                        MessageBox.Show("Produit Modifier avec Succes", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        //actualiser datagridview
                        (userProduit as USER_Liste_Produit).actualiserdvg();
                        Close();//pour quitter le formulaire si produit modifier
                    }
                    else
                    {
                        MessageBox.Show("Modification Annulee", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        private void Btnquitter_Click_1(object sender, EventArgs e)
        {
            Close();//quitter formulaire produit
        }

        private void Panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void TxtNomP_TextChanged(object sender, EventArgs e)
        {

        }

        private void GunaTextBox1_Leave(object sender, EventArgs e)
        {

        }

        
    }
}
