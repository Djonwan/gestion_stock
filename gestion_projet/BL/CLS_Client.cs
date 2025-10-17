using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gestion_projet.BL
{
    class CLS_Client
    {
        //initialiser la base des donnees
        private dbStockContext db = new dbStockContext();
        private Client C; //table client

        //fonction pour ajouter client dans la base des donnees
        public bool Ajouter_Client(string Nom, String Prenom, string Adresse, string Telephone, string Pays)
        {
            C = new Client(); //nouveau client
            C.nom_client = Nom;
            C.prenom_client = Prenom;
            C.adresse_client = Adresse;
            C.telephone_client = Telephone;
            C.pays_client = Pays;
            //verifier si le nom existe deja dans la base des donnees
            if(db.Clients.SingleOrDefault(s=>s.nom_client==Nom && C.prenom_client==Prenom)==null)//s il n existe pas
            {
                db.Clients.Add(C); //ajouter dans la table client
                db.SaveChanges();//enregistrer dans la bd
                return true;
            }else // si il n existe pas
            {
                return false;
            }
        }
        //fonction pour modifier client dans la base des donnees
        public void Modifier_client(int id, string Nom, String Prenom, string Adresse, string Telephone, string Pays)
        {
            C = new Client();
            C = db.Clients.SingleOrDefault(s => s.id_client == id); //verifier si id de client existe
            if(C!=null)//existee
            {
                C.nom_client = Nom;//nouveau de client
                C.prenom_client = Prenom;//nouveau prenom
                C.adresse_client = Adresse;
                C.telephone_client = Telephone;
                C.pays_client = Pays;
                db.SaveChanges();//sauvegarder les nouveau donnees dans la base des donnees

            }
        }
        //fonction pour supprimer un client
        public void supprimer_client(int id)
        {
            C = new Client();
            C = db.Clients.SingleOrDefault(s => s.id_client == id);
            if(C!=null)//existe
            {
                db.Clients.Remove(C);
                db.SaveChanges();
            }
        }
    }
}
