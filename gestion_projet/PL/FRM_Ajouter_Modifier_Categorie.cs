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
    public partial class FRM_Ajouter_Modifier_Categorie : Form
    {
        private UserControl usercat;
        public FRM_Ajouter_Modifier_Categorie(UserControl usercategorie)
        {
            InitializeComponent();
            this.usercat = usercategorie;

        }

        private void TextNom_TextChanged(object sender, EventArgs e)
        {

        }

        private void TxtNom_Enter_1(object sender, EventArgs e)
        {
            if(txtNom.Text == "Nom de Categorie")
            {
                txtNom.Text = "";
                txtNom.ForeColor = Color.White;
            }
        }
        private void TxtNom_Enter(object sender, EventArgs e)
        {

        }
        private void TxtNom_Leave(object sender, EventArgs e)
        {

        }

        private void TxtNom_Leave_1(object sender, EventArgs e)
        {
            if(txtNom.Text == "")
            {
                txtNom.Text = "Nom de Categorie";
                txtNom.ForeColor = Color.Silver;
            }
        }
        public int idcategorie;
        private void Btnenregistrer_Click_1(object sender, EventArgs e)
        {
            BL.CLS_Categorie clcat = new BL.CLS_Categorie();
            if(txtNom.Text == "" || txtNom.Text == "Nom de Categorie")
            {
                MessageBox.Show("Entrer le nom de produit", "Ajout produit", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (lbTitre.Text == "Ajout Categorie")
                {
                    if(clcat.Ajouter_categorie(txtNom.Text)==false)
                    {
                        MessageBox.Show("Categorie existe dejas", "Ajout produit", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show("Categorie ajouter avec Succes", "Ajout produit", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        (usercat as User_Liste_Categorie).remplirdatagrid();
                    }
                }
                if(lbTitre.Text == "Modifier Categorie")
                {
                    DialogResult DR = MessageBox.Show("Voulez-vraiment modidifiez", "Modification", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if(DR == DialogResult.Yes)
                    {
                        clcat.Modifier_categorie(idcategorie, txtNom.Text);
                        MessageBox.Show("Categorie modifier avec Succes", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        //actualiser datagridview
                        (usercat as User_Liste_Categorie).remplirdatagrid();
                    }
                    else
                    {
                        MessageBox.Show("Modification annule", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
           
        }

        private void Btnquitter_Click(object sender, EventArgs e)
        {
            Close();
        }

       
    }
}
