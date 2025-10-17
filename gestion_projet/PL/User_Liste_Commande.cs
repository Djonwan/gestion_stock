using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace gestion_projet.PL
{
    public partial class User_Liste_Commande : UserControl
    {

        //creer un instance pour le userclient
        private static User_Liste_Commande Usercommande;
        //initialiser la base de donnees
        private dbStockContext db;
        public static User_Liste_Commande Instance
        {
            get
            {
                if (Usercommande == null)
                {
                    Usercommande = new User_Liste_Commande();
                }
                return Usercommande;
            }
        }


        public User_Liste_Commande()
        {
            InitializeComponent();
            db = new dbStockContext();
        }
        //remplir datagrid commande
        public void Remplirdata()
        {
            dvglistecommande.Rows.Clear();
            Client c = new Client();
            string NomPrenom;
            foreach(var LC in db.commandes)
            {
                //affiche  nom et prenom de client
                c = db.Clients.Single(s => s.id_client == LC.id_client);
                NomPrenom = c.nom_client + " " + c.prenom_client;
                dvglistecommande.Rows.Add(LC.id_commande, LC.date_commande, NomPrenom, LC.total_ht, LC.tva, LC.total_ttc);
            }
        }

        private void User_Liste_Commande_Load(object sender, EventArgs e)
        {
            Remplirdata();
        }
        private void Btnajouteproduit_Click(object sender, EventArgs e)
        {

        }
        private void Btnajouteproduit_Click_1(object sender, EventArgs e)
        {
            //Afficher formulaire de saisie
            //Afficher formulaire de saisie
            PL.FRM_Detail_Commande frmcommande = new FRM_Detail_Commande(this);
            frmcommande.ShowDialog();

        }

        private void Button1_Click(object sender, EventArgs e)
        {
            
        }
        private void BtnRecherche_Click(object sender, EventArgs e)
        {
            //recherche entre deux dates
            var listecommande = db.commandes.ToList(); //listses des commandes
            if(dvglistecommande.Rows.Count!=0)
            {
                listecommande = listecommande.Where(s => s.date_commande.Date >= dateD.Value.Date && s.date_commande.Date <= dateF.Value.Date).ToList();
                //remplir datagrid
                dvglistecommande.Rows.Clear();
                Client c = new Client();
                string NomPrenom;
                foreach (var LC in db.commandes)
                {
                    //affiche  nom et prenom de client
                    c = db.Clients.Single(s => s.id_client == LC.id_client);
                    NomPrenom = c.nom_client + " " + c.prenom_client;
                    dvglistecommande.Rows.Add(LC.id_commande, LC.date_commande, NomPrenom, LC.total_ht, LC.tva, LC.total_ttc);
                }
            }
        }

        private void BtnimprimerTout_Click(object sender, EventArgs e)
        {

        }
        private void BtnimprimerTout_Click_1(object sender, EventArgs e)
        {
            RAP.FRM_RAPPORT fmrap = new RAP.FRM_RAPPORT();
            db = new dbStockContext();
            try
            {
                //commande selectionner
                int Idcommande = (int)dvglistecommande.CurrentRow.Cells[0].Value;
                var commande = db.commandes.Single(s => s.id_commande == Idcommande);
                //client
                var clientcommande = db.Clients.Single(s => s.id_client == commande.id_client);
                //detail commande
                var listedetail = db.Details_commande.Where(s => s.id_commande == Idcommande).ToList();
                //ajouter listedetail dans datasource de rapport
                fmrap.RPAfficher.LocalReport.ReportEmbeddedResource = "gestion_projet.RAP.RPT_Commande.rdlc";
                fmrap.RPAfficher.LocalReport.DataSources.Add(new ReportDataSource("dataCommande", listedetail));
                //ajouter information de client
                ReportParameter NomPrenom = new ReportParameter("NomPrenomClient", clientcommande.nom_client + " " + clientcommande.prenom_client);
                ReportParameter Adresse = new ReportParameter("AdresseClient", clientcommande.adresse_client);
                ReportParameter telephone = new ReportParameter("TelephoneClient", clientcommande.telephone_client);
                //ajout info de commande
                ReportParameter numerocommande = new ReportParameter("NumeroCommande", Idcommande.ToString());
                ReportParameter datecommande = new ReportParameter("DateCommande",commande.date_commande.ToString());
                //ajouter totalht tva totalttc
                ReportParameter totalht = new ReportParameter("totalht", commande.total_ht);
                ReportParameter tva = new ReportParameter("tva", commande.tva);
                ReportParameter totalttc = new ReportParameter("totalttc", commande.total_ttc);
                //enregistrer les valeurs
                fmrap.RPAfficher.LocalReport.SetParameters(new ReportParameter[] { NomPrenom, Adresse, telephone, numerocommande, datecommande, totalht, tva, totalttc });
                fmrap.RPAfficher.RefreshReport();
                fmrap.ShowDialog();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Dvglistecommande_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void GunaPanel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
