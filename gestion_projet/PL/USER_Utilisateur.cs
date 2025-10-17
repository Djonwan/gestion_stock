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
    public partial class USER_Utilisateur : UserControl
    {
        private static USER_Utilisateur userutilisateur;
        //initialiser db
        private dbStockContext db;
        public static USER_Utilisateur Instance
        {
            get
            {
                if(userutilisateur==null)
                {
                    userutilisateur = new USER_Utilisateur();
                }
                return userutilisateur;
            }
        }
        public USER_Utilisateur()
        {
            InitializeComponent();
            //initialiser db
            db = new dbStockContext();
        }

        public void actualiserdatagridviewUtilisateur()
        {
            //initialiser datagridview
            db = new dbStockContext();
            dvgutilisateur.Rows.Clear();//vider datagridview
            foreach(var s in db.utlisateurs)
            {
                dvgutilisateur.Rows.Add(false, s.nom_utilisateur, s.adrres_utilisateur, s.telephone_utilisateur, s.type_utilisateur);
            }
        }

        private void Btnutilisateur_Click(object sender, EventArgs e)
        {
            //afficher formulaire de saisie
            PL.FRM_Ajouter_Modifier_Utilisateur frmutilisateur = new FRM_Ajouter_Modifier_Utilisateur(this);
            frmutilisateur.ShowDialog();
        }

        private void USER_Utilisateur_Load(object sender, EventArgs e)
        {
            actualiserdatagridviewUtilisateur();
        }
    }
}
