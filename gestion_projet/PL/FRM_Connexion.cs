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
    public partial class FRM_Connexion : Form
    {
        private dbStockContext db;
        private Form frmmenu;
        //classe connection
        BL.CLS_Connexion C = new BL.CLS_Connexion();
        public FRM_Connexion(Form Menu)
        {
            InitializeComponent();
            this.frmmenu = Menu;
            //initialiser la bd
            db = new dbStockContext();
        }

        //pour verifier les champs obligatoires
        string testobligatoire()
        {
            if(textNom.Text=="" || textNom.Text== "Nom d'utilisateur")//si le nom est vide
            {
                return "Entrer votre nom";
            }
            if(textmotdepasse.Text =="" || textmotdepasse.Text == "Mot de passe")
            {
                return "entrer votre mot de passe";
            }
            //si l'utilisateur est entrer son et son mot de passe 
            return null;
        }

        private void Label1_Click(object sender, EventArgs e)
        {

        }

        private void Btnquitter_Click(object sender, EventArgs e)
        {
           // quitter le formulaire de connection
            this.Close();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            if(testobligatoire() == null)
            {
               if(C.ConnexionValide(db,textNom.Text,textmotdepasse.Text)==true)//utilisateur existe
                {
                   // MessageBox.Show("connexion a reussi","Connexion",MessageBoxButtons.OK,MessageBoxIcon.Asterisk);
                    (frmmenu as FRM_Menu).activerform();
            
                    this.Close(); //quitter formulaire de connection
                }
                else //false n'existe
                {
                    MessageBox.Show("connexion a echoué", "Connexion", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show(testobligatoire(), "obligatoire", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TextNom_Enter(object sender, EventArgs e)
        {
            //pour vider le texbox
            if(textNom.Text== "Nom d'utilisateur")
            {
                textNom.Text = "";
                textNom.ForeColor = Color.WhiteSmoke; //changee le couleur de texte

            }
        }

        private void Textmotdepasse_Enter(object sender, EventArgs e)
        {
            //pour vider le texbox
            if (textmotdepasse.Text == "Mot de passe")
            {
                textmotdepasse.Text = "";
                textmotdepasse.UseSystemPasswordChar = false;
                textmotdepasse.PasswordChar = '*';
                textmotdepasse.ForeColor = Color.WhiteSmoke; //changee le couleur de texte
            }
        }

        private void TextNom_Leave(object sender, EventArgs e)
        {
            if(textNom.Text=="")
            {
                textNom.Text = "Nom d'utilisateur";
                textNom.ForeColor = Color.Silver;
            }
        }

        private void Textmotdepasse_Leave(object sender, EventArgs e)
        {
            if (textmotdepasse.Text == "")
            {
                textmotdepasse.Text = "Mot de passe";
                textmotdepasse.UseSystemPasswordChar = true;
                textmotdepasse.ForeColor = Color.Silver;
            }
        }

        private void Button1_Enter(object sender, EventArgs e)
        {

        }

        private void FRM_Connexion_Load(object sender, EventArgs e)
        {

        }

        private void Button2_Click(object sender, EventArgs e)
        {
            textNom.Text = "Nom d'utilisateur";
            textNom.ForeColor = Color.Silver;
            textmotdepasse.Text = "Mot de passe";
            textmotdepasse.ForeColor = Color.Silver;
        }

        private void Textmotdepasse_TextChanged(object sender, EventArgs e)
        {

        }

        private void GunaButton2_Click(object sender, EventArgs e)
        {
            Close();//quitter formulaire
        }
    }
}
