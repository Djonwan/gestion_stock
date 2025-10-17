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
    public partial class FRM_Ajoute_Modifier_Client : Form
    {
        private UserControl usclient;
        public FRM_Ajoute_Modifier_Client(UserControl userC)
        {
            InitializeComponent();
            this.usclient = userC;
        }
        //les champs obligatoires
        string testobligatoire()
        {
            if(txtNom.Text == "" || txtNom.Text == "Nom de Client")
            {
                return "entrer le nom de client";
            }
            if(txtPrenom.Text =="" || txtPrenom.Text =="Prenom de Client")
            {
                return "entrer le prenom de client";
            }
            if(txtAdresse.Text == "" || txtAdresse.Text =="Adresse du Client")
            {
                return "entrer l adresse du client";
            }
            if(txtTelephone.Text == "" || txtTelephone.Text == "Telephone du Client")
            {
                return "entrer le telephone du client";
            }
            if(txtPays.Text=="" || txtPays.Text == "Pays du Client")
            {
                return "entrer le pays du client";
            }
            return null;
        }
        private void FRM_Ajoute_Modifier_Client_Load(object sender, EventArgs e)
        {

        }

        private void TxtNom_Enter_1(object sender, EventArgs e)
        {
            if(txtNom.Text == "Nom de Client")
            {
                txtNom.Text = "";
                txtNom.ForeColor = Color.Black;
            }
        }
        
        private void TxtNom_Leave_1(object sender, EventArgs e)
        {
            if (txtNom.Text == "")
            {
                txtNom.Text = "Nom de Client";
                txtNom.ForeColor = Color.Silver;
            }
        }

        private void TxtPrenom_Enter_1(object sender, EventArgs e)
        {
            if (txtPrenom.Text == "Prenom de Client")
            {
                txtPrenom.Text = "";
                txtPrenom.ForeColor = Color.Black;
            }
        }
        
        private void TxtPrenom_Leave_1(object sender, EventArgs e)
        {
            if (txtPrenom.Text == "")
            {
                txtPrenom.Text = "Prenom de Client";
                txtPrenom.ForeColor = Color.Silver;
            }
        }

        private void TxtAdresse_Enter_1(object sender, EventArgs e)
        {
            if (txtAdresse.Text == "Adresse du Client")
            {
                txtAdresse.Text = "";
                txtAdresse.ForeColor = Color.Black;
            }
        }
       
        private void TxtAdresse_Leave_1(object sender, EventArgs e)
        {
            if (txtAdresse.Text == "")
            {
                txtAdresse.Text = "Adresse du Client";
                txtAdresse.ForeColor = Color.Silver;
            }
        }
       
        private void TxtTelephone_Enter_1(object sender, EventArgs e)
        {
            if (txtTelephone.Text == "Telephone du Client")
            {
                txtTelephone.Text = "";
                txtTelephone.ForeColor = Color.Black;
            }
        }

        private void TxtTelephone_Leave_1(object sender, EventArgs e)
        {
            if (txtTelephone.Text == "")
            {
                txtTelephone.Text = "Telephone du Client";
                txtTelephone.ForeColor = Color.Silver;
            }
        }

        private void TxtPays_Enter_1(object sender, EventArgs e)
        {
            if (txtPays.Text == "Pays du Client")
            {
                txtPays.Text = "";
                txtPays.ForeColor = Color.Black;
            }
        }
        
        private void TxtPays_Leave_1(object sender, EventArgs e)
        {
            if (txtPays.Text == "")
            {
                txtPays.Text = "Pays du Client";
                txtPays.ForeColor = Color.Silver;
            }
        }

        
        private void TxtVille_Enter(object sender, EventArgs e)
        {
            if (txtVille.Text == "Ville du Client")
            {
                txtVille.Text = "";
                txtVille.ForeColor = Color.Black;
            }
        }
       
        private void TxtVille_Leave_1(object sender, EventArgs e)
        {
            if (txtVille.Text == "")
            {
                txtVille.Text = "NDjamena";
                txtVille.ForeColor = Color.Silver;
            }
        }
        
        private void TxtTelephone_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            //text box numerique
            if(e.KeyChar<48 || e.KeyChar>57)//code asci des numero
            {
                e.Handled = true;
            }
            if(e.KeyChar==8)
            {
                e.Handled = false;
            }
        }
        public int Idselect;
      
        private void Btnenregistrer_Click_1(object sender, EventArgs e)
        {
            if(testobligatoire()!=null)
            {
                MessageBox.Show(testobligatoire(),"Obligatoire",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }else
            if(IbITiTre.Text=="Ajouter Client")
            {
                BL.CLS_Client clclient = new BL.CLS_Client();
                if(clclient.Ajouter_Client(txtNom.Text,txtPrenom.Text,txtAdresse.Text,txtTelephone.Text,txtPays.Text)==true)
                {
                    MessageBox.Show("Client ajouter avec suucces", "Ajouter", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    (usclient as USER_Liste_Client).Actualiserdatagridview();
                }
                else
                {
                    MessageBox.Show("Nom et Prenom ce client existant", "Ajouter", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }else //si btn est modifier
            {
                BL.CLS_Client clclient = new BL.CLS_Client();
                DialogResult R = MessageBox.Show("voulez vraiment modifier le client", "Modification", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if(R==DialogResult.Yes)
                {
                    clclient.Modifier_client(Idselect, txtNom.Text, txtPrenom.Text, txtAdresse.Text, txtTelephone.Text, txtPays.Text);
                    //pour actualiser datagridview
                    (usclient as USER_Liste_Client).Actualiserdatagridview();
                    MessageBox.Show("Client Modifier avec succes", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    Close();
                    
                }
                else
                {
                    MessageBox.Show("Modification Annulée", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
        private void Btnactualiser_Click_1(object sender, EventArgs e)
        {
            //vider les textbox
            txtNom.Text = "Nom de Client"; txtNom.ForeColor = Color.Silver;
            txtPrenom.Text = "Prenom de Client"; txtPrenom.ForeColor = Color.Silver;
            txtAdresse.Text = "Adresse du Client"; txtAdresse.ForeColor = Color.Silver;
            txtTelephone.Text = "Telephone du Client"; txtTelephone.ForeColor = Color.Silver;
            txtPays.Text = "Pays du Client"; txtPays.ForeColor = Color.Silver;


        }

        private void Btnquitter_Click_1(object sender, EventArgs e)
        {
            Close();//quitter formulaire
        }

        
    }
}
