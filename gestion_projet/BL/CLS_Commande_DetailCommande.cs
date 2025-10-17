using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gestion_projet.BL
{
    class CLS_Commande_DetailCommande
    {
        private dbStockContext db = new dbStockContext();
        private commande clscmd;
        private Details_commande clsD;
        public int IDcommande;
        //premier chose c est sauvagarder commande
        public void ajoute_commande(DateTime datecommande, int idclient, string totalht, string TVA, string totalttc)
        {
            clscmd = new commande();
            clscmd.date_commande = datecommande;                    
            clscmd.id_client = idclient;
            clscmd.total_ht = totalht;      
            clscmd.tva = TVA;
            clscmd.total_ttc = totalttc;        
            db.commandes.Add(clscmd);
            db.SaveChanges();
            IDcommande = clscmd.id_commande;//id de commande ajouter
        }
        //puis on va ajouter detail de commande
        public void Ajouter_Detail( int idproduit,string nomproduit, int quantite, string Prix, string Remise, string Total)
        {
            clsD = new Details_commande();
            clsD.id_commande = IDcommande;
            clsD.id_produit = idproduit;
            clsD.nom_produit = nomproduit;
            clsD.quantite = quantite;
            clsD.prix = Prix;
            clsD.remise = Remise;
            clsD.total = Total;
            db.Details_commande.Add(clsD);
            db.SaveChanges();
        }
    }
}
