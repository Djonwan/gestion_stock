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
    public partial class USER_Liste_Client : UserControl
    {
        //creer un instance pour le userclient
        private static USER_Liste_Client Userclient;
        //initialiser la base de donnees
        private dbStockContext db;
        public static USER_Liste_Client Instance
        {
            get
            {
                if(Userclient==null)
                {
                    Userclient = new USER_Liste_Client();
                }
                return Userclient;
            }
        }

        public USER_Liste_Client()
        {
            InitializeComponent();
            db = new dbStockContext();
            //desactiver texbox de recherche
            txtrecherche.Enabled = false;
        }
        //ajouter dans datagridview
        public void Actualiserdatagridview()
        {
            db = new dbStockContext();
            dvgclient.Rows.Clear(); //vider datagridview
            foreach (var S in db.Clients)
            {
                //ajouter les lignes dans datagrid
                dvgclient.Rows.Add(false, S.id_client, S.nom_client, S.prenom_client, S.adresse_client, S.telephone_client, S.pays_client);
            }
        }
        //verifier combien de ligne est selectionner
        public string SelectVerif()
        {
            int Nombreligneselect = 0;
            for(int i=0; i<dvgclient.Rows.Count;i++)
            {
                if((bool)dvgclient.Rows[i].Cells[0].Value==true)//si ligne est selectionne
                {
                    Nombreligneselect++;//nombre ligne +1
                }
            }
            if(Nombreligneselect==0)
            {
                return "Selectionner le client que vous voulez modifier";
            }
            if (Nombreligneselect>1)
            {
                return "Selectionner un seul client pour modifier";
            }
            return null;


        }

        private void USER_Liste_Client_Load(object sender, EventArgs e)
        {
            Actualiserdatagridview();
        }

        private void TextBox1_Enter(object sender, EventArgs e)
        {
            if(txtrecherche.Text=="Recherche")
            {
                txtrecherche.Text = "";
                txtrecherche.ForeColor = Color.Black;

            }
        }

        private void Btnajouteclient_Click(object sender, EventArgs e)
        {
            //Afficher formulaire de saisie
            PL.FRM_Ajoute_Modifier_Client frmclient = new FRM_Ajoute_Modifier_Client(this);
            frmclient.ShowDialog();

        }
        private void Btnmodifierclient_Click(object sender, EventArgs e)
        {
            PL.FRM_Ajoute_Modifier_Client frmclient = new PL.FRM_Ajoute_Modifier_Client(this);
            if(SelectVerif() ==null)
            {
                for(int i=0; i<dvgclient.Rows.Count;i++)
                {
                    if((bool)dvgclient.Rows[i].Cells[0].Value==true)//si le checbox est vrai affiche les informations dans le formulaire client
                    {
                        frmclient.Idselect = (int)dvgclient.Rows[i].Cells[1].Value;
                        frmclient.txtNom.Text = dvgclient.Rows[i].Cells[2].Value.ToString();
                        frmclient.txtPrenom.Text = dvgclient.Rows[i].Cells[3].Value.ToString();
                        frmclient.txtAdresse.Text = dvgclient.Rows[i].Cells[4].Value.ToString();
                        frmclient.txtTelephone.Text = dvgclient.Rows[i].Cells[5].Value.ToString();
                        frmclient.txtPays.Text = dvgclient.Rows[i].Cells[6].Value.ToString();
                    }
                }
                frmclient.IbITiTre.Text = "Modifier Client";
                frmclient.btnactualiser.Visible = false;
                frmclient.ShowDialog();
            }
            else
            {
                MessageBox.Show(SelectVerif(), "Modification", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
           


        }

        private void Btnsupprimerclient_Click(object sender, EventArgs e)
        {
            BL.CLS_Client clclient = new BL.CLS_Client();      
            //pour supprimer les clients selectionnees
            int select = 0;

            for (int i = 0; i<dvgclient.Rows.Count; i++)
            {
                if ((bool)dvgclient.Rows[i].Cells[0].Value == true)
                {
                    select++; //combien de ligne selectionner
                }
            }
            if(select==0)
            {
                MessageBox.Show("aucun client selectionner", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                    DialogResult R =
                    MessageBox.Show("voulez Vous Vraiment Supprimer ?", "Suppression", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if(R==DialogResult.Yes)
                    {
                         //pour supprimer toutes les clients selectionner
                        for (int i = 0; i < dvgclient.Rows.Count; i++)
                        {
                           if ((bool)dvgclient.Rows[i].Cells[0].Value == true)
                           {
                               clclient.supprimer_client(int.Parse(dvgclient.Rows[i].Cells[1].Value.ToString())); //id client 
                           }
                        }
                        //actualiser datagridview
                        Actualiserdatagridview();
                        MessageBox.Show("Suppression avec succées", "Suppresion",MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    }
                    else
                    {
                        MessageBox.Show("Suppresion est annulé", "Suppresion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
            }
            
        }

        private void Comborecherche_SelectedIndexChanged(object sender, EventArgs e)
        {
            //activer le text recherche si j ai choisie un champ
            txtrecherche.Enabled = true;
            txtrecherche.Text = "";//vider le text box de recherche
        }

        private void Txtrecherche_TextChanged(object sender, EventArgs e)
        {
            db = new dbStockContext();
            var listerecherche = db.Clients.ToList();
            if(txtrecherche.Text!="")//pas vide
            {
                switch(comborecherche.Text)
                {
                    case "Nom":
                        listerecherche = listerecherche.Where(s => s.nom_client.IndexOf(txtrecherche.Text, StringComparison.CurrentCultureIgnoreCase) != -1).ToList();
                        //StringComparison.CurrentCultureIgnoreCase = sois j ai ecrit la premier lettre en majuscule ou en minuscule
                        // !=1 existe dans la base des donnees
                        break;
                    case "Prenom":
                        listerecherche = listerecherche.Where(s => s.prenom_client.IndexOf(txtrecherche.Text, StringComparison.CurrentCultureIgnoreCase) != -1).ToList();
                        break;
                    case "Adresse":
                        listerecherche = listerecherche.Where(s => s.adresse_client.IndexOf(txtrecherche.Text, StringComparison.CurrentCultureIgnoreCase) != -1).ToList();
                        break;
                    case "Telephone":
                        listerecherche = listerecherche.Where(s => s.telephone_client.IndexOf(txtrecherche.Text, StringComparison.CurrentCultureIgnoreCase) != -1).ToList();
                        break;
                    case "Pays":
                        listerecherche = listerecherche.Where(s => s.pays_client.IndexOf(txtrecherche.Text, StringComparison.CurrentCultureIgnoreCase) != -1).ToList();
                        break;
                }
            }
            //vider data grid
            dvgclient.Rows.Clear();
            //ajouter listerecherche dans datagridview client
            foreach(var l in listerecherche)
            {
                dvgclient.Rows.Add(false, l.id_client, l.nom_client, l.prenom_client, l.adresse_client, l.telephone_client, l.pays_client);
            }
        }

        private void Btnajouteclient1_Click(object sender, EventArgs e)
        {
            //Afficher formulaire de saisie
            PL.FRM_Ajoute_Modifier_Client frmclient = new FRM_Ajoute_Modifier_Client(this);
            frmclient.ShowDialog();
        }

        private void Btnsupprimerclient1_Click(object sender, EventArgs e)
        {
            BL.CLS_Client clclient = new BL.CLS_Client();
            //pour supprimer les clients selectionnees
            int select = 0;

            for (int i = 0; i < dvgclient.Rows.Count; i++)
            {
                if ((bool)dvgclient.Rows[i].Cells[0].Value == true)
                {
                    select++; //combien de ligne selectionner
                }
            }
            if (select == 0)
            {
                MessageBox.Show("Aucun client selectionner", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                DialogResult R =
                MessageBox.Show("voulez Vous Vraiment Supprimer ?", "Suppression", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (R == DialogResult.Yes)
                {
                    //pour supprimer toutes les clients selectionner
                    for (int i = 0; i < dvgclient.Rows.Count; i++)
                    {
                        if ((bool)dvgclient.Rows[i].Cells[0].Value == true)
                        {
                            clclient.supprimer_client(int.Parse(dvgclient.Rows[i].Cells[1].Value.ToString())); //id client 
                        }
                    }
                    //actualiser datagridview
                    Actualiserdatagridview();
                    MessageBox.Show("Suppression avec succées", "Suppresion", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
                else
                {
                    MessageBox.Show("Suppresion est annulé", "Suppresion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void Btnmodifierclient1_Click(object sender, EventArgs e)
        {
            PL.FRM_Ajoute_Modifier_Client frmclient = new PL.FRM_Ajoute_Modifier_Client(this);
            if (SelectVerif() == null)
            {
                for (int i = 0; i < dvgclient.Rows.Count; i++)
                {
                    if ((bool)dvgclient.Rows[i].Cells[0].Value == true)//si le checbox est vrai affiche les informations dans le formulaire client
                    {
                        frmclient.Idselect = (int)dvgclient.Rows[i].Cells[1].Value;
                        frmclient.txtNom.Text = dvgclient.Rows[i].Cells[2].Value.ToString();
                        frmclient.txtPrenom.Text = dvgclient.Rows[i].Cells[3].Value.ToString();
                        frmclient.txtAdresse.Text = dvgclient.Rows[i].Cells[4].Value.ToString();
                        frmclient.txtTelephone.Text = dvgclient.Rows[i].Cells[5].Value.ToString();
                        frmclient.txtPays.Text = dvgclient.Rows[i].Cells[6].Value.ToString();
                    }
                }
                frmclient.IbITiTre.Text = "Modifier Client";
                frmclient.btnactualiser.Visible = false;
                frmclient.ShowDialog();
            }
            else
            {
                MessageBox.Show(SelectVerif(), "Modification", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Txtrecherche1_TextChanged(object sender, EventArgs e)
        {
            db = new dbStockContext();
            var listerecherche = db.Clients.ToList();
            if (txtrecherche.Text != "")//pas vide
            {
                switch (comborecherche.Text)
                {
                    case "Nom":
                        listerecherche = listerecherche.Where(s => s.nom_client.IndexOf(txtrecherche.Text, StringComparison.CurrentCultureIgnoreCase) != -1).ToList();
                        //StringComparison.CurrentCultureIgnoreCase = sois j ai ecrit la premier lettre en majuscule ou en minuscule
                        // !=1 existe dans la base des donnees
                        break;
                    case "Prenom":
                        listerecherche = listerecherche.Where(s => s.prenom_client.IndexOf(txtrecherche.Text, StringComparison.CurrentCultureIgnoreCase) != -1).ToList();
                        break;
                    case "Adresse":
                        listerecherche = listerecherche.Where(s => s.adresse_client.IndexOf(txtrecherche.Text, StringComparison.CurrentCultureIgnoreCase) != -1).ToList();
                        break;
                    case "Telephone":
                        listerecherche = listerecherche.Where(s => s.telephone_client.IndexOf(txtrecherche.Text, StringComparison.CurrentCultureIgnoreCase) != -1).ToList();
                        break;
                    case "Pays":
                        listerecherche = listerecherche.Where(s => s.pays_client.IndexOf(txtrecherche.Text, StringComparison.CurrentCultureIgnoreCase) != -1).ToList();
                        break;
                }
            }
            //vider data grid
            dvgclient.Rows.Clear();
            //ajouter listerecherche dans datagridview client
            foreach (var l in listerecherche)
            {
                dvgclient.Rows.Add(false, l.id_client, l.nom_client, l.prenom_client, l.adresse_client, l.telephone_client, l.pays_client);
            }
        }

        private void PnlBut_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
