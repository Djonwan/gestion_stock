using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gestion_projet.BL
{
    class CLS_Categorie
    {
        private dbStockContext db = new dbStockContext();
        private categorie cat;
        //fonction pour ajouter categorie
        public bool Ajouter_categorie(string Nomcat)
        {
            cat = new categorie();
            cat.nom_categorie = Nomcat;
            if(db.categories.SingleOrDefault(s=>s.nom_categorie==Nomcat)==null)//si n existe pas
            {
                db.categories.Add(cat);
                db.SaveChanges();
                return true;
            }
            else //si le nom existe deja
            {
                return false;
            }

        }
        //modifier categorie
        public void Modifier_categorie(int idcat, string nomCat)
        {
            cat = new categorie();
            cat = db.categories.SingleOrDefault(s => s.id_categorie == idcat);
            if(cat!=null)
            {
                cat.nom_categorie = nomCat;
                db.SaveChanges();

            }
        }
        //supprimer categorie
        public void supprimer_categorie(int idcat)
        {
            cat = new categorie();

            cat = db.categories.SingleOrDefault(s => s.id_categorie == idcat);
            if(cat!=null)//existe
            {
                db.categories.Remove(cat);
                db.SaveChanges();
            }
        }
    }
}
