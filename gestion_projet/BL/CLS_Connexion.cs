using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace gestion_projet.BL
{


    class CLS_Connexion
    {

        //fonction pour verifier la connexion
        public bool ConnexionValide(dbStockContext db, string Nom, string Mot_de_passe)
        {
            utlisateur U = new utlisateur(); //table d utilisateur
            U.nom_utilisateur = Nom;
            U.mot_de_passe = Mot_de_passe;
            if(db.utlisateurs.SingleOrDefault(s=>s.nom_utilisateur==Nom && s.mot_de_passe==Mot_de_passe)!=null) //si le nm d;utilisateur et le mot de passe existe dans la bd
            {
                return true;
            }
            else //si n'existe pas
            {
                return false;
            }
        }



    }
}
