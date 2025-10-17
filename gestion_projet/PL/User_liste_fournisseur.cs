using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gestion_projet.PL
{
    public partial class User_liste_fournisseur : UserControl
    {
        //initialiser la bd
        private dbStockContext db;
        //creer un instance pour le userclient
        private static User_liste_fournisseur Userfournisseur;
        public static User_liste_fournisseur Instance
        {
            get
            {
                if (Userfournisseur == null)
                {
                    Userfournisseur = new User_liste_fournisseur();
                }
                return Userfournisseur;
            }
        }
        public User_liste_fournisseur()
        {
            InitializeComponent();
            db = new dbStockContext();
        }

        public string selectVerif()
        {
            int nbreselect = 0;
            for(int i = 0; i< dvgfournisseur.Rows.Count; i++)
            {
                if((bool)dvgfournisseur.Rows[i].Cells[0].Value == true)
                {
                    nbreselect++;
                }  
            }
            if (nbreselect == 0)
            {
                return "Veuiller selectionner le fournisseur a modifier";
            }
            if (nbreselect > 1)
            {
                return "Veuillez selectionner un seul fournisseur pour modifier";
            }
            return null;
        }

        public void actualiserdatagridviewfournisseur()
        {
            db = new dbStockContext();//initialiser bd
            dvgfournisseur.Rows.Clear();//vider la ligne
            foreach(var S in db.fournisseurs)
            {
                dvgfournisseur.Rows.Add(false,S.id_fournisseur, S.nom_fournisseur, S.adresse_fournisseur, S.contact_fournisseur,S.email);
            }
        }

        private void User_liste_fournisseur_Load(object sender, EventArgs e)
        {
            actualiserdatagridviewfournisseur();
        }

        private void Btnajouteclient_Click(object sender, EventArgs e)
        {
            //afficher formulaire de saisie
            PL.FRM_Ajouter_Modifier_fourniss frmfournisseur = new FRM_Ajouter_Modifier_fourniss(this);
            frmfournisseur.ShowDialog();
        }

        private void Btnmodifierfournisseur_Click(object sender, EventArgs e)
        {
            PL.FRM_Ajouter_Modifier_fourniss frmFournisseur = new PL.FRM_Ajouter_Modifier_fourniss(this);
            if(selectVerif()== null)
            {
                for(int i=0; i< dvgfournisseur.Rows.Count; i++)
                {
                    if((bool)dvgfournisseur.Rows[i].Cells[0].Value == true)//si la ligne est selectionner
                    {
                        frmFournisseur.idSelect = (int)dvgfournisseur.Rows[i].Cells[1].Value;
                        frmFournisseur.txtNomFournisseur.Text = dvgfournisseur.Rows[i].Cells[2].Value.ToString();
                        frmFournisseur.txtAdresseFournisseur.Text = dvgfournisseur.Rows[i].Cells[3].Value.ToString();
                        frmFournisseur.txtTelephoneFournisseur.Text = dvgfournisseur.Rows[i].Cells[4].Value.ToString();
                        frmFournisseur.txtEmail.Text = dvgfournisseur.Rows[i].Cells[5].Value.ToString();
                    }
                }
                frmFournisseur.IbITiTre.Text = "Modifier fournisseur";
                frmFournisseur.btnactualiser.Visible = false;
                frmFournisseur.ShowDialog();
            }
            else
            {
                MessageBox.Show(selectVerif(), "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Btnsupprimerclient_Click(object sender, EventArgs e)
        {
            BL.CLS_Fournisseur clsfournisseur = new BL.CLS_Fournisseur();
            int select = 0;
            for(int i=0; i<dvgfournisseur.Rows.Count; i++)
            {
                if((bool)dvgfournisseur.Rows[i].Cells[0].Value == true)
                {
                    select++;
                }
            }
            if(select == 0)
            {
                MessageBox.Show("Veuillez selectionner les champs a supprimer", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                DialogResult R = MessageBox.Show("Voulez-vraiment supprimer ce fournisseur", "Suppression", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if(R == DialogResult.Yes)
                {
                    for(int i =0; i< dvgfournisseur.Rows.Count; i++)
                    {
                        if((bool)dvgfournisseur.Rows[i].Cells[0].Value == true)
                        {
                            clsfournisseur.supprimerFournisseur(int.Parse(dvgfournisseur.Rows[i].Cells[1].Value.ToString()));
                        }
                    }
                    //actualiser datagrig
                    actualiserdatagridviewfournisseur();
                    MessageBox.Show("Fournisseur supprimer avec succes", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
                else
                {
                    MessageBox.Show("Suppression Annulé", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
                
            }
        }

        private void Txtrecherche_DragEnter(object sender, DragEventArgs e)
        {
            if(txtrecherche.Text == "Recherche")
            {
                txtrecherche.Text = "";
            }
        }

        private void Txtrecherche_TextChanged(object sender, EventArgs e)
        {
            var maliste = db.fournisseurs.ToList();
            maliste = maliste.Where(s => s.nom_fournisseur.IndexOf(txtrecherche.Text, StringComparison.CurrentCultureIgnoreCase) != -1).ToList();
            dvgfournisseur.Rows.Clear();
            foreach (var l in maliste)
            {
                dvgfournisseur.Rows.Add(false, l.id_fournisseur, l.nom_fournisseur,l.adresse_fournisseur,l.contact_fournisseur, l.email);
            }
        }

        private void Txtrecherche_Enter(object sender, EventArgs e)
        {
            if(txtrecherche.Text == "Recherche")
            {
                txtrecherche.Text = "";
            }
        }
    }
}
