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
    public partial class FRM_Ajouter_Modifier_fourniss : Form
    {
        private UserControl userFournisseur;
        public FRM_Ajouter_Modifier_fourniss(UserControl userF)
        {
            InitializeComponent();
            this.userFournisseur = userF;
        }

        private void Btnquitter_Click(object sender, EventArgs e)
        {
            //fermer la  fenetre
            Close();
        }

        public String obligatoire()
        {
            if(txtNomFournisseur.Text == "Nom du fournisseur" || txtNomFournisseur.Text == "")
            {
                return "Veuillez entrer le nom du fournisseur";
            }
            if(txtAdresseFournisseur.Text == "Adresse du fournisseur" || txtAdresseFournisseur.Text == "")
            {
                return "Veuillez entrer le contact du fournisseeur";
            }
            if(txtTelephoneFournisseur.Text == "Telephone du fournisseur" || txtTelephoneFournisseur.Text == "")
            {
                return "Veuillez entrer le telephone du fournisseur";
            }
            if(txtEmail.Text == "Email du fournisseur" || txtEmail.Text == "")
            {
                return "Veuillez entrer l email du fournisseur";
            }
            return null;
        }

        //fonction verification d email
        public static bool IsValidEmail(string email)
        {
            try
            {
                var endercoEmail = new System.Net.Mail.MailAddress(email);
                return endercoEmail.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void TxtNom_Enter(object sender, EventArgs e)
        {
            if(txtNomFournisseur.Text == "Nom du fournisseur")
            {
                txtNomFournisseur.Text = "";
                txtNomFournisseur.ForeColor = Color.Black;
            }
        }

        private void TxtNomFournisseur_Leave(object sender, EventArgs e)
        {
            if(txtNomFournisseur.Text == "")
            {
                txtNomFournisseur.Text = "Nom du fournisseur";
                txtNomFournisseur.ForeColor = Color.Silver;
            }
        }

        private void TxtAdresseFournisseur_Enter(object sender, EventArgs e)
        {
            if(txtAdresseFournisseur.Text == "Adresse du fournisseur")
            {
                txtAdresseFournisseur.Text = "";
                txtAdresseFournisseur.ForeColor = Color.Black;
            }
        }

        private void TxtAdresseFournisseur_Leave(object sender, EventArgs e)
        {
            if(txtAdresseFournisseur.Text == "")
            {
                txtAdresseFournisseur.Text = "Adresse du fournisseur";
                txtAdresseFournisseur.ForeColor = Color.Silver;
            }
        }

        private void TxtTelephoneFournisseur_Enter(object sender, EventArgs e)
        {
            if(txtTelephoneFournisseur.Text == "Telephone du fournisseur")
            {
                txtTelephoneFournisseur.Text = "";
                txtTelephoneFournisseur.ForeColor = Color.Black;
            }
        }

        private void TxtTelephoneFournisseur_Leave(object sender, EventArgs e)
        {
            if(txtTelephoneFournisseur.Text == "")
            {
                txtTelephoneFournisseur.Text = "Telephone du fournisseur";
                txtTelephoneFournisseur.ForeColor = Color.Silver;
            }
        }

        private void Btnactualiser_Click(object sender, EventArgs e)
        {
            txtNomFournisseur.Text = "Nom du fournisseur";
            txtNomFournisseur.ForeColor = Color.Silver;
            txtAdresseFournisseur.Text = "Adresse du fournisseur";
            txtAdresseFournisseur.ForeColor = Color.Silver;
            txtTelephoneFournisseur.Text = "Telephone du fournisseur";
            txtTelephoneFournisseur.ForeColor = Color.Silver;
        }

        //declaration de la variable de id fournisseur
        public int idSelect;
        private void Btnenregistrer_Click(object sender, EventArgs e)
        {
            if (obligatoire() != null)
            {
                MessageBox.Show(obligatoire(), "Obligatoire", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if(IbITiTre.Text == "Ajouter fournisseur")
                {
                    BL.CLS_Fournisseur clsFournisseur = new BL.CLS_Fournisseur();
                    if (IsValidEmail(txtEmail.Text))
                    {
                        if (clsFournisseur.ajouterFournisseur(txtNomFournisseur.Text, txtTelephoneFournisseur.Text, txtAdresseFournisseur.Text,txtEmail.Text) == true)
                        {
                            MessageBox.Show("Fournisseur ajouter avec succes", "Message", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                            Close();
                            (userFournisseur as User_liste_fournisseur).actualiserdatagridviewfournisseur();
                        }
                        else
                        {
                            MessageBox.Show("Ce fournisseur existe deja", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Email invalide", "Ajouter Fournisseur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    BL.CLS_Fournisseur clsfournisseur = new BL.CLS_Fournisseur();
                    DialogResult R = MessageBox.Show("Voulez-vous vraiment modifier ce fournisseur", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if(R == DialogResult.Yes)
                    {
                        clsfournisseur.modifierFournisseur(idSelect, txtNomFournisseur.Text, txtTelephoneFournisseur.Text, txtAdresseFournisseur.Text,txtEmail.Text);
                        //actualise datagriview
                        (userFournisseur as User_liste_fournisseur).actualiserdatagridviewfournisseur();
                        MessageBox.Show("Fournisseur modifier avec Succes", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        Close();
                    }
                    else
                    {
                        MessageBox.Show("Modification annulee", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        Close();
                    }

                }
            }
        }

        private void TxtTelephoneFournisseur_KeyPress(object sender, KeyPressEventArgs e)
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

        private void FRM_Ajouter_Modifier_fourniss_Load(object sender, EventArgs e)
        {

        }

        private void GunaTextBox1_Enter(object sender, EventArgs e)
        {
            if(txtEmail.Text == "Email du fournisseur")
            {
                txtEmail.Text = "";
                txtEmail.ForeColor = Color.Black;
            }
        }

        private void TxtEmail_Leave(object sender, EventArgs e)
        {
            if(txtEmail.Text == "")
            {
                txtEmail.Text = "Email du fournisseur";
                txtEmail.ForeColor = Color.Silver;
            }
        }
    }
}
