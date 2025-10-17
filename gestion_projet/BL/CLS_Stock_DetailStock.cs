using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gestion_projet.BL
{
    class CLS_Stock_DetailStock
    {
        private dbStockContext db = new dbStockContext();
        private stock clsstock;
        private detail_stock clsD;
        public int IDstock;
        //premier chose c est sauvagarder stock
        public void ajoute_stock(DateTime datecommande, int idfournisseur, string totalht, string TVA, string totalttc)
        {
            clsstock = new stock();
            clsstock.date_stock = datecommande;
            clsstock.id_fournisseur = idfournisseur;
            clsstock.total_ht = totalht;
            clsstock.tva = TVA;
            clsstock.total_ttc = totalttc;
            db.stocks.Add(clsstock);
            db.SaveChanges();
            IDstock = clsstock.id_stock;//id de stock ajouter
        }
        //puis on va ajouter detail de commande
        public void ajouter_detail_stock(int idproduit, string nomproduit, float quantite, string Prix, string Total)
        {
            clsD = new detail_stock();
            clsD.id_stock = IDstock;
            clsD.id_produit = idproduit;
            clsD.nom_produit = nomproduit;
            clsD.quantite = quantite;
            clsD.prix = Prix;
            clsD.total = Total;
            db.detail_stock.Add(clsD);
            db.SaveChanges();
        }
    }
}

