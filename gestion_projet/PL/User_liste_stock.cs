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
    public partial class User_liste_stock : UserControl
    {
        private static User_liste_stock Userstock;
        private dbStockContext db;

        public static User_liste_stock Instance
        {
            get
            {
                if(Userstock == null)
                {
                    Userstock = new User_liste_stock();
                }
                return Userstock;
            }
        }
        public User_liste_stock()
        {
            InitializeComponent();
            db = new dbStockContext();
        }
        //remplir data
        public void RemplirdataStock()
        {
            dvglisteStock.Rows.Clear();
            fournisseur c = new fournisseur();
            foreach (var LC in db.stocks)
            {
                //affiche  nom de fournisseur
                c = db.fournisseurs.Single(s => s.id_fournisseur == LC.id_fournisseur);
                dvglisteStock.Rows.Add(LC.id_stock, LC.date_stock, c.nom_fournisseur,c.email, LC.total_ht, LC.tva, LC.total_ttc);
            }
        }

        //fonction de verification
        

        private void User_liste_stock_Load(object sender, EventArgs e)
        {
            RemplirdataStock();
        }

        private void Btnajouteproduit_Click(object sender, EventArgs e)
        {
            FRM_Detail_Stock frmDetailStock = new FRM_Detail_Stock(this);
            frmDetailStock.ShowDialog();
        }

        private void BtnimprimerTout_Click(object sender, EventArgs e)
        {
            RAP.FRM_RAPPORT fmrap = new RAP.FRM_RAPPORT();
            db = new dbStockContext();
            try
            {
                //stock selectionner
                int Idstock = (int)dvglisteStock.CurrentRow.Cells[0].Value;
                var stock = db.stocks.Single(s => s.id_stock == Idstock);
                //fournisseur
                var fournisseurstock = db.fournisseurs.Single(s => s.id_fournisseur == stock.id_fournisseur);
                //detail stock
                var listedetail = db.detail_stock.Where(s => s.id_stock == Idstock).ToList();
                //ajouter listedetail dans datasource de rapport
                fmrap.RPAfficher.LocalReport.ReportEmbeddedResource = "gestion_projet.RAP.RPT_Stock.rdlc";
                fmrap.RPAfficher.LocalReport.DataSources.Add(new ReportDataSource("dataStock", listedetail));
                //ajouter information de fournisseur
                ReportParameter Nom = new ReportParameter("nomFournisseur", fournisseurstock.nom_fournisseur);
                ReportParameter Adresse = new ReportParameter("adresseF", fournisseurstock.adresse_fournisseur);
                ReportParameter telephone = new ReportParameter("telephoneF", fournisseurstock.contact_fournisseur);
                //ajout info de stock
                ReportParameter numerostock = new ReportParameter("IDStock", Idstock.ToString());
                ReportParameter datestock = new ReportParameter("dateStock", stock.date_stock.ToString());
                //ajouter totalht tva totalttc
                ReportParameter totalht = new ReportParameter("Totalht", stock.total_ht);
                ReportParameter tva = new ReportParameter("tva", stock.tva);
                ReportParameter totalttc = new ReportParameter("Totalttc", stock.total_ttc);
                //enregistrer les valeurs
                fmrap.RPAfficher.LocalReport.SetParameters(new ReportParameter[] { Nom, Adresse, telephone, numerostock, datestock, totalht, tva, totalttc });
                fmrap.RPAfficher.RefreshReport();
                fmrap.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void GunaButton1_Click(object sender, EventArgs e)
        {

            PL.FRM_Envoi_sms frmSend = new PL.FRM_Envoi_sms();

            for (int i = 0; i < dvglisteStock.Rows.Count; i++)
            {
              //si le checbox est vrai affiche les informations dans le formulaire client
              frmSend.txtTo.Text = dvglisteStock.CurrentRow.Cells[3].Value.ToString();      
            }
              
                frmSend.ShowDialog();

        }

        private void GunaLabel1_Click(object sender, EventArgs e)
        {

        }

        private void BtnRecherche_Click(object sender, EventArgs e)
        {

        }
    }
}
