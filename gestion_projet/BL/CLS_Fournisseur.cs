using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gestion_projet.BL
{
    class CLS_Fournisseur
    {
        //initialiser la base des donnees
        private dbStockContext db = new dbStockContext();
        private fournisseur F;//la table fournisseur

        //fonction pour ajouter fournisseur
        public bool ajouterFournisseur(String nom, String telephone, String adresse, String email)
        {
            F = new fournisseur(); //nouveau table
            F.nom_fournisseur = nom;
            F.contact_fournisseur = telephone;
            F.adresse_fournisseur = adresse;
            F.email = email;
            //verifier si le nom existe deja dans la base des donnees
            if(db.fournisseurs.SingleOrDefault(s=>s.nom_fournisseur == nom) == null)//s il existe pas
            {
                db.fournisseurs.Add(F); //ajouter dans la table fournisseur
                db.SaveChanges(); //enregistrer dans la bd
                return true;
            }
            else //s il existe dans la bd
            {
                return false;
            }
        }

        //fonction pour modifier fournisseur
        public void modifierFournisseur(int id, string nom, string contact, string adresse, string email)
        {
            F = new fournisseur(); //initialiser la table
            F = db.fournisseurs.SingleOrDefault(s => s.id_fournisseur == id);
            if (F != null)
            {
                F.nom_fournisseur = nom;
                F.contact_fournisseur = contact;
                F.adresse_fournisseur = adresse;
                F.email = email;
                db.SaveChanges();//enregistrer fournisseur modifier

            }
        }

        //fonction pour supprimer un fournisseur
        public void supprimerFournisseur(int id)
        {
            F = new fournisseur();
            F = db.fournisseurs.SingleOrDefault(s => s.id_fournisseur == id);
            if (F!= null) //fournisseur existe
            {
                db.fournisseurs.Remove(F);
                db.SaveChanges();
            }
        }

    }
}
