using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using Microsoft.Reporting.WinForms;
using Microsoft.Office.Interop.Excel;
using Guna.UI;

namespace gestion_projet.PL
{
    public partial class USER_Liste_Produit : UserControl
    {
        //creer un instance pour le userclient
        private static USER_Liste_Produit Userclient;
        //initialiser la base de donnees
        private dbStockContext db;
        public static USER_Liste_Produit Instance
        {
            get
            {
                if (Userclient == null)
                {
                    Userclient = new USER_Liste_Produit();
                }
                return Userclient;
            }
        }
        //la selection de ligne
        public string SelectVerif()
        {
            int Nombreligneselect = 0;
            for (int i = 0; i < dvgproduit.Rows.Count; i++)
            {
                if ((bool)dvgproduit.Rows[i].Cells[0].Value == true)//si ligne est selectionne
                {
                    Nombreligneselect++;//nombre ligne +1
                }
            }
            if (Nombreligneselect == 0)
            {
                return "Selectionner  produit";
            }
            if (Nombreligneselect > 1)
            {
                return "Selectionner un seul produit pour modifier";
            }
            return null;


        }
        public USER_Liste_Produit()
        {
            InitializeComponent();
            db = new dbStockContext();
        }
        //actualiser datagridview
        public void actualiserdvg()
        {
            db = new dbStockContext();
            dvgproduit.Rows.Clear();
            //pour afficher le nom de categorie a partir de idcategorie
            categorie cat = new categorie();
            foreach(var Lis in db.produits)
            {
                cat = db.categories.SingleOrDefault(s => s.id_categorie == Lis.id_categorie);//si idcategorie de produit ==idcategorie de categorie
                if(cat != null)//si existe
                {
                    dvgproduit.Rows.Add(false, Lis.id_produit, Lis.nom_produit, Lis.quantite_produit, Lis.prix_produit,Lis.alerte_produit, cat.nom_categorie);//cate.nom_categore pour afficher le nom de categorie

                }
            }
            int sum = 0;
            for (int j = 0; j < dvgproduit.Rows.Count; j++)
            {
                sum = sum + Convert.ToInt32(dvgproduit.Rows[j].Cells[4].Value);
            }
            label1.Text = sum.ToString();
            //colorer stock vide en rouge
            for (int i = 0; i<dvgproduit.Rows.Count; i++)
              {
                 if((int)dvgproduit.Rows[i].Cells[3].Value < (int)dvgproduit.Rows[i].Cells[5].Value)
                 {
                    dvgproduit.Rows[i].Cells[3].Style.BackColor = Color.Red; //colorer en rouge
                 }
                 else if ((int)dvgproduit.Rows[i].Cells[3].Value == (int)dvgproduit.Rows[i].Cells[5].Value)
                 {
                   dvgproduit.Rows[i].Cells[3].Style.BackColor = Color.Orange;//colorer en orange
                 }
                 else
                 {
                    dvgproduit.Rows[i].Cells[3].Style.BackColor = Color.LightGreen; //colorer en vert
                 }
                 dvgproduit.Rows[i].Cells[5].Style.BackColor = Color.Orange;
            }
            
        }
        //btn imprimer tout produit
        private void BtnimprimerTout_Click(object sender, EventArgs e)
        {
            RAP.FRM_RAPPORT frrpt = new RAP.FRM_RAPPORT();
            db = new dbStockContext();
            try
            {
                var listeProduit = db.produits.ToList();//listes des produits
                frrpt.RPAfficher.LocalReport.ReportEmbeddedResource = "gestion_projet.RAP.RPT_LISTES_PRODUITS.rdlc";//chemin de rapporte
                                                                                                                    //ajouter data source
                frrpt.RPAfficher.LocalReport.DataSources.Add(new ReportDataSource("databaseproduit", listeProduit));//listes de produits
                ReportParameter date = new ReportParameter("Date", DateTime.Now.ToString());//date system
                frrpt.RPAfficher.LocalReport.SetParameters(new ReportParameter[] { date });
                frrpt.RPAfficher.RefreshReport();
                frrpt.ShowDialog();
            }catch(Exception EX)
            {
                MessageBox.Show(EX.Message);
            }
           

        }

        private void USER_Liste_Produit_Load(object sender, EventArgs e)
        {
            actualiserdvg();
        }
        private void Txtrecherche_Enter_1(object sender, EventArgs e)
        {
            if (txtrecherche.Text == "Recherche")
            {
                txtrecherche.Text = "";
                txtrecherche.ForeColor = Color.Black;

            }
        }
        private void Btnajouteproduit_Click_1(object sender, EventArgs e)
        {
            PL.FRM_Ajouter_Modifier_Produit frmproduit = new PL.FRM_Ajouter_Modifier_Produit(this);
            frmproduit.ShowDialog();
        }
        //btn pour modifier produit
        private void Btnmodifierproduit_Click_1(object sender, EventArgs e)
        {
            PL.FRM_Ajouter_Modifier_Produit frmproduit = new PL.FRM_Ajouter_Modifier_Produit(this);
            if (SelectVerif() == null)
            {
                for (int i = 0; i < dvgproduit.Rows.Count; i++)
                {
                    if ((bool)dvgproduit.Rows[i].Cells[0].Value == true)//si le checbox est vrai affiche les informations dans le formulaire client
                    {
                        frmproduit.combocategorie.Text = dvgproduit.Rows[i].Cells[6].Value.ToString();
                        frmproduit.txtNomP.Text = dvgproduit.Rows[i].Cells[2].Value.ToString();
                        frmproduit.txtQuantite.Text = dvgproduit.Rows[i].Cells[3].Value.ToString();
                        frmproduit.txtprix.Text = dvgproduit.Rows[i].Cells[4].Value.ToString();
                        frmproduit.txtstock.Text = dvgproduit.Rows[i].Cells[5].Value.ToString();
                        frmproduit.IDPRODUIT = (int)dvgproduit.Rows[i].Cells[1].Value;
                    }
                }
                frmproduit.IbITiTre.Text = "Modifier Produit";
                //frmproduit.txtQuantite.Enabled = false;
                frmproduit.btnactualiser.Visible = false;
                frmproduit.ShowDialog();

            }
            else
            {
                MessageBox.Show(SelectVerif(), "Selectionner", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //btn supprimer produit
        private void Btnsupprimerproduit_Click_1(object sender, EventArgs e)
        {
            if (SelectVerif() == "Selectionner  produit")//verifier si le produit est selectionner
            {
                MessageBox.Show(SelectVerif(), "Suppresion", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                DialogResult DR = MessageBox.Show("Voulez-vouus Vraiment Supprimer", "Suppresion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (DR == DialogResult.Yes)
                {
                    //verifier si combiel de ligne est selctionnee
                    for (int i = 0; i < dvgproduit.Rows.Count; i++)
                    {
                        if ((bool)dvgproduit.Rows[i].Cells[0].Value == true)//si ligne cocher
                        {
                            BL.CLS_Produit clproduit = new BL.CLS_Produit();
                            int idselect = (int)dvgproduit.Rows[i].Cells[1].Value;//id de ligne cocher
                            clproduit.supprimer_produit(idselect);
                        }
                    }
                    //actualiser datagridview
                    actualiserdvg();
                    MessageBox.Show("Produit Suupprimer Avec Succès", "Suppresion", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
                else
                {
                    MessageBox.Show("Suppresion Annulée", "Suppresion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
        //button de recherche produit
        private void Txtrecherche_TextChanged_1(object sender, EventArgs e)
        {
            db = new dbStockContext();
            var listerecherche = db.produits.ToList();
            //recherche seulement avec le nom de produit

            listerecherche = listerecherche.Where(s => s.nom_produit.IndexOf(txtrecherche.Text, StringComparison.CurrentCultureIgnoreCase) != -1).ToList();
            //StringComparison.CurrentCultureIgnoreCase = sois j ai ecrit la premier lettre en majuscule ou en minuscule
            // !=1 existe dans la base des donnees
            //vider data grid
            dvgproduit.Rows.Clear();
            //ajouter listerecherche dans datagridview client
            categorie cat = new categorie();
            foreach (var l in listerecherche)
            {
                cat = db.categories.SingleOrDefault(s => s.id_categorie == l.id_categorie);//pour afficher nom de categorie
                dvgproduit.Rows.Add(false, l.id_produit, l.nom_produit, l.quantite_produit, l.prix_produit, l.alerte_produit, cat.nom_categorie);
            }
        }

        //imprimer produit selectionner
        private void BtnimprimerSelect_Click(object sender, EventArgs e)
        {
            db = new dbStockContext();
            int idselect=0;
            string Nomcategorie=null;
            RAP.FRM_RAPPORT frmrpt = new RAP.FRM_RAPPORT();
            produit PR = new produit();
            if(SelectVerif()!=null)
            {
                MessageBox.Show(SelectVerif(), "Imprimer Produit", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                for(int i=0;i<dvgproduit.Rows.Count;i++)
                {
                    if((bool)dvgproduit.Rows[i].Cells[0].Value==true)//si ligne est cocher
                    {
                        idselect = (int)dvgproduit.Rows[i].Cells[1].Value;//id de ligne selectionner
                        Nomcategorie = dvgproduit.Rows[i].Cells[6].Value.ToString();//nom de categorie
                    }
                }
                ///////////////////////////////////////////////////////////////////
                PR = db.produits.SingleOrDefault(s => s.id_produit == idselect);
                if(PR!=null)//si produit existe
                {
                    //donner le rapporte
                    frmrpt.RPAfficher.LocalReport.ReportEmbeddedResource = "gestion_projet.RAP.RPT_Produit.rdlc";//chemin de rapporte
                    //ajouter using microsoft.reporting.winform
                    ReportParameter Pcategorie = new ReportParameter("RPCategorie", Nomcategorie);//nom de la categorie
                    ReportParameter PNom = new ReportParameter("RPNom", PR.nom_produit);//nom du produit
                    ReportParameter PPrix = new ReportParameter("RPPrix", PR.prix_produit.ToString());//prix
                    ReportParameter PQuantite = new ReportParameter("RPQuantite", PR.quantite_produit.ToString());//quantite
                    ReportParameter PStock = new ReportParameter("RPStock", PR.alerte_produit.ToString());//stock alert
                    //sauvegarder les nouveau paramettre dans la rapporte
                    frmrpt.RPAfficher.LocalReport.SetParameters(new ReportParameter[] { Pcategorie, PNom, PPrix, PQuantite, PStock });
                    frmrpt.RPAfficher.RefreshReport();
                    frmrpt.ShowDialog();//afficher formulaire de rpporte
                }
            }
        }
        
        //afficher dans excel
        private void Btnexcel_Click_1(object sender, EventArgs e)
        {
            using (SaveFileDialog SFD = new SaveFileDialog() { Filter = "Excel Workbook|*.xlsx", ValidateNames = true })//filtrer seulement fichier excel
            {
                if (SFD.ShowDialog() == DialogResult.OK)
                {
                    Microsoft.Office.Interop.Excel.Application app = new Microsoft.Office.Interop.Excel.Application();
                    Workbook wb = app.Workbooks.Add(XlSheetType.xlWorksheet);
                    Worksheet ws = (Worksheet)app.ActiveSheet;
                    app.Visible = false;
                    //Ajouter les lignes de fichier excel
                    ws.Cells[1, 1] = "Id Produit";
                    ws.Cells[1, 2] = "Nom Produit";
                    ws.Cells[1, 3] = "Quantite";
                    ws.Cells[1, 4] = "Prix";
                    //ajouter liste de produit de basse de donnees dans fichier excel
                    var ListeProduit = db.produits.ToList();//liste des produits
                    int i = 2;
                    foreach (var L in ListeProduit)
                    {
                        ws.Cells[i, 1] = L.id_produit;
                        ws.Cells[i, 2] = L.nom_produit;
                        ws.Cells[i, 3] = L.quantite_produit;
                        ws.Cells[i, 4] = L.prix_produit;
                        i++;
                    }

                    //changer style de fichier-------------------
                    ws.Range["A1:D1"].Interior.Color = Color.Teal; //background color
                    ws.Range["A1:D1"].Font.Color = Color.White;//text color
                    ws.Range["A1:D1"].Font.Size = 15;//taille du text
                    //centrer le text
                    ws.Range["A:D"].HorizontalAlignment = XlHAlign.xlHAlignCenter;
                    ws.Range["A1:D1"].ColumnWidth = 16; //change column sizof
                    //---------------------------------------------


                    wb.SaveAs(SFD.FileName);//sauvegarder dans fichier excel
                    app.Quit();
                    MessageBox.Show("sauvegarder avec succes dans excel", "Excel", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

                }
            }

        }
        private void Button1_Click_1(object sender, EventArgs e)
        {
            //pour actualiser datagridview
            actualiserdvg();
        }
        private void Txtrecherche_Leave(object sender, EventArgs e)
        {
          /*  if(txtrecherche.Text == "")
            {
                txtrecherche.Text = "Recherche";
                txtrecherche.ForeColor = Color.Silver;
            } */
        }

        private void Dvgproduit_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

       
    }
}
