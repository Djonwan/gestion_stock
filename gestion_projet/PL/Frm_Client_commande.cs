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
    public partial class Frm_Client_commande : Form
    {
        private dbStockContext db;
        public Frm_Client_commande()
        {
            InitializeComponent();
            db = new dbStockContext();
        }

        private void Dvgclient_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            //quitter le formulaire
            Close();
        }


        private void Frm_Client_commande_Load(object sender, EventArgs e)
        {
            foreach (var S in db.Clients)
            {
                //ajouter les lignes dans datagrid
                dvgclient.Rows.Add(S.id_client, S.nom_client, S.prenom_client, S.adresse_client, S.telephone_client, S.pays_client);
            }
        }

        private void Dvgclient_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
