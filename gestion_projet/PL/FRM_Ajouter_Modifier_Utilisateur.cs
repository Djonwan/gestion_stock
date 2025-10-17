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
    public partial class FRM_Ajouter_Modifier_Utilisateur : Form
    {
        private UserControl userUtilisateur;
        public FRM_Ajouter_Modifier_Utilisateur(UserControl usUtilisateur)
        {
            InitializeComponent();
            this.userUtilisateur = usUtilisateur;
        }

        private void FRM_Ajouter_Modifier_Utilisateur_Load(object sender, EventArgs e)
        {

        }

        public string testobligatoire()
        {
            if(cmbuser.Text =="")
            {
                return "Choisir votre type";
            }
            if(txtNomuser.Text == "" || txtNomuser.Text == "Entrer le nom et prenom")
            {
                return "Inserer le nom de l'utilisateur";
            }
            if(txtAdresseuser.Text =="" || txtAdresseuser.Text == "Entrer l'adressse")
            {
                return "Inserer l'adresse de l'utilisateur";
            }
            if(txtTelephoneuser.Text =="" || txtTelephoneuser.Text == "Entrer le telephone")
            {
                return "Inserer le contact de l'utilisateur";
            }
            if(txtmotdepasse1.Text == "" || txtmotdepasse1.Text == "Nouveau mot de passe")
            {
                return "Inser son  nouveau mot de passe de passe";
            }
            if(txtmotpasse2.Text=="" || txtmotpasse2.Text == "Confirmer mot de passe" || txtmotdepasse1.Text != txtmotpasse2.Text)
            {
                return "Confirmer votre mot de passe ou mot de passe incorrect";
            }
            return null;
        }

        private void Btnquitter_Click(object sender, EventArgs e)
        {
            Close();//quitter
        }

        private void Btnactualiseruser_Click(object sender, EventArgs e)
        {
            txtNomuser.Text = "Entrer le nom et prenom";
            txtNomuser.ForeColor = Color.Silver;
            txtAdresseuser.Text = "Entrer l'adressse";
            txtAdresseuser.ForeColor = Color.Silver;
            txtTelephoneuser.Text = "Entrer le telephone";
            txtTelephoneuser.ForeColor = Color.Silver;
            txtmotdepasse1.Text = "Nouveau mot de passe";
            txtmotdepasse1.ForeColor = Color.Silver;
            txtmotpasse2.Text = "Confirmer mot de passe";
            txtmotpasse2.ForeColor = Color.Silver;
        }

        private void TxtNomuser_Enter_1(object sender, EventArgs e)
        {
            if(txtNomuser.Text == "Entrer le nom et prenom")
            {
                txtNomuser.Text = "";
            }
        }
        
        private void TxtNomuser_MouseLeave(object sender, EventArgs e)
        {

        }

        private void TxtNomuser_Leave_1(object sender, EventArgs e)
        {
            if(txtNomuser.Text== "")
            {
                txtNomuser.Text = "Entrer le nom et prenom";
            }
        }

        private void TxtAdresseuser_Enter_1(object sender, EventArgs e)
        {
            if(txtAdresseuser.Text == "Entrer l'adressse ")
            {
                txtAdresseuser.Text = "";
            }
        }

        
        private void TxtAdresseuser_Leave_1(object sender, EventArgs e)
        {
            if(txtAdresseuser.Text=="")
            {
                txtAdresseuser.Text = "Entrer l'adressse ";
            }
        }

        private void TxtTelephoneuser_Enter_1(object sender, EventArgs e)
        {
            if(txtTelephoneuser.Text== "Entrer le telephone")
            {
                txtTelephoneuser.Text = "";
            }
        }
        private void TxtTelephoneuser_Leave_1(object sender, EventArgs e)
        {
            if(txtTelephoneuser.Text == "")
            {
                txtTelephoneuser.Text = "Entrer le telephone";
            }
        }

        private void Txtmotdepasse1_Enter_1(object sender, EventArgs e)
        {
            if(txtmotdepasse1.Text == "Nouveau mot de passe")
            {
                txtmotdepasse1.Text = "";
                txtmotdepasse1.UseSystemPasswordChar = false;
                txtmotdepasse1.PasswordChar = '.';
            }
        }
       
        private void Txtmotdepasse1_Leave_1(object sender, EventArgs e)
        {
            if(txtmotdepasse1.Text == "")
            {
                txtmotdepasse1.Text = "Nouveau mot de passe";
                txtmotdepasse1.UseSystemPasswordChar = false;
            }
        }

        private void Txtmotpasse2_Enter_1(object sender, EventArgs e)
        {
            if(txtmotpasse2.Text == "Confirmer mot de passe")
            {
                txtmotpasse2.Text = "";
                txtmotpasse2.UseSystemPasswordChar = false;
                txtmotpasse2.PasswordChar = '.';
            }
        }
       
        private void Txtmotpasse2_Leave_1(object sender, EventArgs e)
        {
            if(txtmotpasse2.Text == "")
            {
                txtmotpasse2.Text = "Confirmer mot de passe";
            }
        }

        private void Btnenregistreruser_Click(object sender, EventArgs e)
        {
            if(testobligatoire()!= null)
            {
                MessageBox.Show(testobligatoire(), "obligatoire", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                BL.utilisateur clutilisateur = new BL.utilisateur();
                if(clutilisateur.ajouterUtilisateur(txtNomuser.Text,txtmotpasse2.Text,txtAdresseuser.Text,txtTelephoneuser.Text,cmbuser.Text)==true)
                {
                    MessageBox.Show("Utilisateur ajouter avec succes", "Ajout", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    (userUtilisateur as USER_Utilisateur).actualiserdatagridviewUtilisateur();
                    Close();//quitter le formulaire
                }
                else
                {
                    MessageBox.Show("Ce utilisateur existe deja", "Ajout", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
            }
        }

       
    }
}
