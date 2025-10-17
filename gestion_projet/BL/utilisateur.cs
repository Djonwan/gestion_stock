using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gestion_projet.BL
{
    class utilisateur
    {
        private dbStockContext db = new dbStockContext();
        private utlisateur U;

        //fonction d ajout utlisateur
        public bool ajouterUtilisateur(string Nom, string motpasse, string adress, string telephone,string type)
        {
            U = new utlisateur(); //nouveau utlisateur
            U.nom_utilisateur = Nom;
            U.mot_de_passe = motpasse;
            U.adrres_utilisateur = adress;
            U.telephone_utilisateur = telephone;
            U.type_utilisateur = type;
            //verifier si le nom est unique
            if(db.utlisateurs.SingleOrDefault(s=>s.nom_utilisateur== Nom)==null)
            {
                db.utlisateurs.Add(U);
                db.SaveChanges();
                return true;
            }
            else
            {
                return false;
            }

        }
        
    }
}
