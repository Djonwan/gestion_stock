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
    public partial class User_Liste_Categorie : UserControl
    {

        private static User_Liste_Categorie usercategorie;
        private dbStockContext db;
        //creer une instance pour le usercontrole
        public static User_Liste_Categorie Instance
        {
            get
            {
                if(usercategorie == null)
                {
                    usercategorie = new User_Liste_Categorie();
                }
                return usercategorie;
            }
        }
        public User_Liste_Categorie()
        {
            InitializeComponent();
            db = new dbStockContext();
        }
        public void remplirdatagrid()//remplir datagrid 
        {
            db = new dbStockContext();
            dvgcategorie.Rows.Clear();
            foreach(var Cat in db.categories)
            {
                dvgcategorie.Rows.Add(false, Cat.id_categorie, Cat.nom_categorie);
            }
        }

        private void Txtrecherche_TextChanged(object sender, EventArgs e)
        {

        }
        private void Txtrecherche_Enter_1(object sender, EventArgs e)
        {

            if (txtrecherche.Text == "Recherche")
            {
                txtrecherche.Text = "";
                txtrecherche.ForeColor = Color.Black;
            }
        }
        private void Txtrecherche_Enter(object sender, EventArgs e)
        {

        }

        private void Txtrecherche_Leave(object sender, EventArgs e)
        {

        }

        private void User_Liste_Categorie_Load(object sender, EventArgs e)
        {
            remplirdatagrid();
        }
        private void Btnajouteproduit_Click(object sender, EventArgs e)
        {

        }
        private void Btnajouteproduit_Click_1(object sender, EventArgs e)
        {
            PL.FRM_Ajouter_Modifier_Categorie frmcat = new PL.FRM_Ajouter_Modifier_Categorie(this);
            frmcat.ShowDialog();
        }
        private void Dvgcategorie_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void Dvgcategorie_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            PL.FRM_Ajouter_Modifier_Categorie frmcat = new PL.FRM_Ajouter_Modifier_Categorie(this);
            if(dvgcategorie.Columns[e.ColumnIndex].Name== "modifier")//si je click sur button modifier
            {
                //id de categorie
                frmcat.idcategorie = (int)dvgcategorie.Rows[e.RowIndex].Cells[1].Value;
                //afficher nom de categorie dans formulaire pour modifier
                frmcat.lbTitre.Text = "Modifier Categorie";
                frmcat.txtNom.Text = dvgcategorie.Rows[e.RowIndex].Cells[2].Value.ToString();//e.rowsindex c est l index de ligne click
                frmcat.ShowDialog();
            }
            //supprimer un categorie
            if(dvgcategorie.Columns[e.ColumnIndex].Name == "supprimer")
            {
                BL.CLS_Categorie clscat = new BL.CLS_Categorie();
                DialogResult PR = MessageBox.Show("Voulez-vous vraiment supprime cette categorie","Suppression", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if(PR==DialogResult.Yes)
                {
                    //verifie si il ya des produit dans ce categorie
                    int idcat = (int)dvgcategorie.Rows[e.RowIndex].Cells[1].Value;
                    int p = db.produits.Count(s => s.id_categorie == idcat);//count = combien de produit dans categorie
                    if(p==0)//aucun produit dans cette categorie
                    {
                        clscat.supprimer_categorie(idcat);
                        //actualiser datagridview
                        remplirdatagrid();
                        MessageBox.Show("Categorie supprime avec succes","Suppresion",MessageBoxButtons.OK,MessageBoxIcon.Asterisk);
                       
                    }
                    else
                    {
                        //il ya des produit dans cette categories
                        DialogResult PDP = MessageBox.Show("Il ya " + p + " produit dans cette categorie voulez vous vraiment supprime", "suppresion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if(PDP == DialogResult.Yes)
                        {
                            clscat.supprimer_categorie(idcat);
                            //actualiser datagrid
                            remplirdatagrid();
                            MessageBox.Show("Categorie supprime avec succes ", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        }
                        else
                        {
                            MessageBox.Show("suppression annule ", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Warning) ;
                        }
                    }
                }
            }
        }
        private void Txtrecherche_TextChanged_1(object sender, EventArgs e)
        {
            var maliste = db.categories.ToList();
            maliste = maliste.Where(s => s.nom_categorie.IndexOf(txtrecherche.Text, StringComparison.CurrentCultureIgnoreCase) != -1).ToList();
            dvgcategorie.Rows.Clear();
            foreach(var l in maliste)
            {
                dvgcategorie.Rows.Add(false, l.id_categorie, l.nom_categorie);
            }
        }
      
        private void BtnimprimerTout_Click(object sender, EventArgs e)
        {

        }
        private void BtnimprimerSelect_Click(object sender, EventArgs e)
        {
            RAP.FRM_RAPPORT frmR = new RAP.FRM_RAPPORT();
            db = new dbStockContext();
            try
            {
                //liste categories
                var listeCat = db.categories.ToList();
                //nombre de categorie
                int NBcategorie = db.categories.Count();
                //ajouter datasource
                frmR.RPAfficher.LocalReport.ReportEmbeddedResource = "gestion_projet.RAP.RPT_LISTES_CATEGORIES.rdlc";
                frmR.RPAfficher.LocalReport.DataSources.Add(new ReportDataSource("databasecategorie", listeCat));//ajouter datasource
                //date system
                ReportParameter date = new ReportParameter("Date", DateTime.Now.ToShortDateString());
                //nombre categorie
                ReportParameter nbcategorie = new ReportParameter("NBCategorie", NBcategorie.ToString());
                frmR.RPAfficher.LocalReport.SetParameters(new ReportParameter[] { date, nbcategorie });
                frmR.RPAfficher.RefreshReport();
                frmR.ShowDialog();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Txtrecherche_Move(object sender, EventArgs e)
        {

        }

        private void Btnexcel1_Click(object sender, EventArgs e)
        {

        }

        private void Dvgclient_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        
    }
}
