using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gestion_projet.BL
{
    class CLS_Produit
    {
        private dbStockContext db = new dbStockContext();
        private produit PR;

        public bool ajouter_produit(string nomP, int quantiteP, string prixP, int stockP, int idcategorie)
        {
            PR = new produit(); //nouveau produit
            PR.nom_produit = nomP;
            PR.quantite_produit = quantiteP;
            PR.prix_produit = prixP;
            PR.alerte_produit = stockP;
            PR.id_categorie = idcategorie;
            //verifier si le produit existe deja
            if(db.produits.SingleOrDefault(a=>a.nom_produit==nomP)==null)//n existe pas
            {
                db.produits.Add(PR);
                db.SaveChanges();
                return true;

            }
            else
            {
                return false;
            }
        }
        public void MOdifier_produit(int IDP, string nomP, int quantite, string prix, int stock, int idcategorie)
        {
            PR = new produit();
            PR = db.produits.SingleOrDefault(s => s.id_produit == IDP); //si id de produit = mon id
            if(PR!= null)//si existe
            {
                PR.nom_produit = nomP;
                PR.quantite_produit = quantite;
                PR.prix_produit = prix;
                PR.alerte_produit = stock;
                PR.id_categorie = idcategorie;
                db.SaveChanges();
            }
        }
        //supprimer un produit
        public void supprimer_produit(int id)
        {
            PR = new produit();
            PR = db.produits.SingleOrDefault(s => s.id_produit == id);
            if(PR!=null)
            {
                db.produits.Remove(PR);
                db.SaveChanges();
            }
        }

        public void rechercherProduit()
        {
            using (var prod = new dbStockContext())
            {
                var produit = (from s in prod.produits
                               where s.quantite_produit == 0
                               select s).FirstOrDefault<produit>();
            }
        }
    }
}
