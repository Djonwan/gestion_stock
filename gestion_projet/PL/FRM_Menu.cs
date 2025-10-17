using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;






namespace gestion_projet
{
    public partial class FRM_Menu : Form
    {
        public FRM_Menu()
        {
            InitializeComponent();
            panel1.Size = new Size(175, 559);
            pnlparametre.Visible = false;
        }

       //desactiver formulaire
       void desacriverForm()
        {
            btnaccueil.Enabled = false;
            btnclient.Enabled = false;
            btnproduit.Enabled = false;
            btncategorie.Enabled = false;
            btnStock.Enabled = false;
            btnFournisseur.Enabled = false;
           // btnutilisateur.Enabled = false;
            btncopie.Enabled = false;
            btndeconnecter.Enabled = false;
           // btninventaire.Enabled = false;
            btncommande.Enabled = false;
            btnrestaurer.Enabled = false;
            pnlBut.Enabled = false;
            btnSortie.Enabled = false;
            btnEntree.Enabled = false;
            btnutilisateur.Enabled = false;
           // btnInventaire2.Text = false;
            
            //connecter activer
            btnconnecter.Enabled = true;
        }
        //activer formulaire
        public void activerform()
        {
            btnaccueil.Enabled = true;
            btnclient.Enabled = true;
            btnproduit.Enabled = true;
            btncategorie.Enabled = true;
            btnFournisseur.Enabled = true;
            btnStock.Enabled = true;
           // btnutilisateur.Enabled = true;
            btncopie.Enabled = true;
            btndeconnecter.Enabled = true;
          //  btninventaire.Enabled = true;
            btncommande.Enabled = true;
            btnrestaurer.Enabled = true;
            pnlBut.Enabled = true;
            btnSortie.Enabled = true;
            btnEntree.Enabled = true;
            btnutilisateur.Enabled = true;
            //connecter desactiver
            btnconnecter.Enabled = true;
            pnlparametre.Visible = true;
            //btnInventaire2.Text = true;
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            desacriverForm();

        }

        private void Menu_Click(object sender, EventArgs e)
        {
            if (panel1.Width == 175)
            {
                panel1.Size = new Size(52, 559);
                //pblogo.Visible = false;
            }
            else
            {
                panel1.Size = new Size(175, 559);
                //pblogo.Visible = true;
            }
        }

        private void Button3_Click_1(object sender, EventArgs e)
        {
           
           
        }

        private void Btnproduit_Click(object sender, EventArgs e)
        {
            pnlBut.Top = btnproduit.Top;
            if (!pnlafficheclient.Controls.Contains(PL.USER_Liste_Produit.Instance))
            {
                pnlafficheclient.Controls.Add(PL.USER_Liste_Produit.Instance);
                PL.USER_Liste_Produit.Instance.Dock = DockStyle.Fill;
                PL.USER_Liste_Produit.Instance.BringToFront();
            }
            else
            {
                PL.USER_Liste_Produit.Instance.BringToFront();
            }
        }

        private void Btnproduit_Click_1(object sender, EventArgs e)
        {
           
        }

        private void Btncategorie_Click_1(object sender, EventArgs e)
        {
            pnlBut.Top = btncategorie.Top;
            if (!pnlafficheclient.Controls.Contains(PL.User_Liste_Categorie.Instance))
            {
                pnlafficheclient.Controls.Add(PL.User_Liste_Categorie.Instance);
                PL.User_Liste_Categorie.Instance.Dock = DockStyle.Fill;
                PL.User_Liste_Categorie.Instance.BringToFront();
            }
            else
            {
                PL.User_Liste_Categorie.Instance.BringToFront();
            }
        }

        private void Btncommande_Click_1(object sender, EventArgs e)
        {
            pnlBut.Top = btncommande.Top;
            if (!pnlafficheclient.Controls.Contains(PL.User_Liste_Commande.Instance))
            {
                pnlafficheclient.Controls.Add(PL.User_Liste_Commande.Instance);
                PL.User_Liste_Commande.Instance.Dock = DockStyle.Fill;
                PL.User_Liste_Commande.Instance.BringToFront();
            }
            else
            {
                PL.User_Liste_Commande.Instance.BringToFront();
            }
        }

       

        private void Btnutilisateur_Click(object sender, EventArgs e)
        {
           // pnlBut.Top = btnutilisateur.Top;
        }

        private void Btnclient1_Click(object sender, EventArgs e)
        {
            pnlBut.Top = btnclient.Top;
            if (!pnlafficheclient.Controls.Contains(PL.USER_Liste_Client.Instance))
            {
                pnlafficheclient.Controls.Add(PL.USER_Liste_Client.Instance);
                PL.USER_Liste_Client.Instance.Dock = DockStyle.Fill;
                PL.USER_Liste_Client.Instance.BringToFront();
            }
            else
            {
                PL.USER_Liste_Client.Instance.BringToFront();
            }
        }
        private void Btnclient_Click(object sender, EventArgs e)
        {
           
            
            
           
        }

        private void Button4_Click(object sender, EventArgs e)
        {

        }

        private void Button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Btnrestrint_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Normal;
           
        }
        private void Button2_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void Btnparametre_Click_1(object sender, EventArgs e)
        {
            pnlparametre.Size = new Size(238, 179);
            pnlparametre.Visible = !pnlparametre.Visible;
        }

        private void Button8_Click(object sender, EventArgs e)
        {
           // pnlBut.Top = btninventaire.Top;
        }

        private void Button4_Click_1(object sender, EventArgs e)
        {
            //afficher le formulaire de connection
            PL.FRM_Connexion frmC = new PL.FRM_Connexion(this);// this = FRM_MENU
            frmC.ShowDialog();
        }

        private void Button7_Click(object sender, EventArgs e)
        {
            desacriverForm();
        }

        private void Panel3_Paint(object sender, PaintEventArgs e)
        {

        }
        private void Btnaccueil_Click_2(object sender, EventArgs e)
        {
            pnlBut.Top = btnaccueil.Top;
            if (!pnlafficheclient.Controls.Contains(PL.User_acceuille.Instance))
            {
                pnlafficheclient.Controls.Add(PL.User_acceuille.Instance);
                PL.User_acceuille.Instance.Dock = DockStyle.Fill;
                PL.User_acceuille.Instance.BringToFront();
            }
            else
            {
                PL.User_acceuille.Instance.BringToFront();
            }
        }

        

        private void GunaButton1_Click(object sender, EventArgs e)
        {
            pnlparametre.Size = new Size(350, 176);
            pnlparametre.Visible = !pnlparametre.Visible;
        }

        private void Pnlafficheclient_Paint(object sender, PaintEventArgs e)
        {

        }
        private void Btnaccueil_Click_1(object sender, EventArgs e)
        {

        }

        private void Btnconnecter_Click(object sender, EventArgs e)
        {
            //afficher formulaire connexion
            PL.FRM_Connexion frmC = new PL.FRM_Connexion(this);
            frmC.ShowDialog();
        }

        private void Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Btnutilisateur_Click_1(object sender, EventArgs e)
        {
            pnlBut.Top = btnutilisateur.Top;
            if(!pnlafficheclient.Controls.Contains(PL.USER_Utilisateur.Instance))
            {
                pnlafficheclient.Controls.Add(PL.USER_Utilisateur.Instance);
                PL.USER_Utilisateur.Instance.Dock = DockStyle.Fill;
                PL.USER_Utilisateur.Instance.BringToFront();       
            }
            else
            {
                PL.USER_Utilisateur.Instance.BringToFront();
            }
        }

        private void Pnlafficheclient_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void GunaPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void GunaCircleButton1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void GunaButton11_Click(object sender, EventArgs e)
        {
            pnlBut.Top = btnFournisseur.Top;
            if (!pnlafficheclient.Controls.Contains(PL.User_liste_fournisseur.Instance))
            {
                pnlafficheclient.Controls.Add(PL.User_liste_fournisseur.Instance);
                PL.User_liste_fournisseur.Instance.Dock = DockStyle.Fill;
                PL.User_liste_fournisseur.Instance.BringToFront();
            }
            else
            {
                PL.User_liste_fournisseur.Instance.BringToFront();
            }
        }

        private void BtnFacture_Click(object sender, EventArgs e)
        {
            pnlBut.Top = btnStock.Top;
            if (!pnlafficheclient.Controls.Contains(PL.User_liste_stock.Instance))
            {
                pnlafficheclient.Controls.Add(PL.User_liste_stock.Instance);
                PL.User_liste_stock.Instance.Dock = DockStyle.Fill;
                PL.User_liste_stock.Instance.BringToFront();
            }
            else
            {
                PL.User_liste_stock.Instance.BringToFront();
            }
        }

        private void GunaButton2_Click(object sender, EventArgs e)
        {

        }

        private void GunaButton13_Click(object sender, EventArgs e)
        {
            pnlBut.Top = btnEntree.Top;
            if (!pnlafficheclient.Controls.Contains(PL.User_Liste_Entree.Instance))
            {
                pnlafficheclient.Controls.Add(PL.User_Liste_Entree.Instance);
                PL.User_Liste_Entree.Instance.Dock = DockStyle.Fill;
                PL.User_Liste_Entree.Instance.BringToFront();
            }
            else
            {
                PL.User_Liste_Entree.Instance.BringToFront();
            }
        }

        private void Btnsortie_Click(object sender, EventArgs e)
        {
            pnlBut.Top = btnSortie.Top;
            if (!pnlafficheclient.Controls.Contains(PL.USER_Liste_Sortie.Instance))
            {
                pnlafficheclient.Controls.Add(PL.USER_Liste_Sortie.Instance);
                PL.USER_Liste_Sortie.Instance.Dock = DockStyle.Fill;
                PL.USER_Liste_Sortie.Instance.BringToFront();
            }
            else
            {
                PL.USER_Liste_Sortie.Instance.BringToFront();
            }
        }

        private void GunaButton13_Click_1(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
    }
}
