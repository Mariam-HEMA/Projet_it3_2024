using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Projet_it3_2024
{
    public partial class Form1 : Form
    {
        OleDbConnection chaine_cnx = new OleDbConnection(); // identifiant de la connection a la base de donnees
        OleDbDataAdapter cnx_dataAdapter; // variable devant contenir la requette a executer
        OleDbCommandBuilder cnx_commandBuilder;// variable permettant de lancer l'execution de la requette

        DataTable vue_produits = new DataTable(); //Table virtuelle devant contenir les resultats des requettes sur la table produits

        Connexion cnx = new Connexion(); // Instanciation de la classe ConnexionBD permettant de se connecter a notre base de donnees

        List<ListViewItem> list_prod = new List<ListViewItem>();// Creation d'une liste de listeviewitem
        public Form1()
        {
            InitializeComponent();
            remplirListe();
            desactiver();
        }

        private void btnNouveau_Click(object sender, EventArgs e)
        {
            genereReference();
            activer();
        }

        private void btnenregistrer_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Voulez vous effectuer l'enregistrement", "Ajout d'un nouveau produit", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {

                if (cnx.OuvrirBD() == 1)
                {
                    chaine_cnx = cnx.cnx_bd;
                    vue_produits.Reset();

                    //Réinitialisation du dataset
                    cnx_dataAdapter = new OleDbDataAdapter("Select * From Produits", chaine_cnx); // 
                    cnx_commandBuilder = new OleDbCommandBuilder(cnx_dataAdapter);
                    cnx_dataAdapter.Fill(vue_produits);

                    //Création d'une nouvelle ligne dans la table produits
                    DataRow drNewProd = vue_produits.NewRow();

                    //Affectation des champs dans la table
                    drNewProd["Reference"] = txtreference.Text.Trim();
                    drNewProd["Libelle"] = txtproduit.Text.Trim();
                    drNewProd["Origine"] = txtorigine.Text.Trim();
                    drNewProd["Dateexpiration"] = dtpperemtion.Text.Trim();
                    drNewProd["Prix"] = txtprix.Text.Trim();
                    drNewProd["Categorie"] = cmbcategorie.Text.Trim();
                    drNewProd["Quantite"] = txtstock.Text.Trim();
                    drNewProd["Lot"] = txtlot.Text.Trim();

                    //Enregistrement du nouveau produit
                    vue_produits.Rows.Add(drNewProd);
                    cnx_dataAdapter.Update(vue_produits);

                    MessageBox.Show("Enregistrement effectué avec succès", "Enregistrement", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //fermeture de la base de données
                    remplirListe();
                    cnx.FermerBD();
                }
                viderChamps();
                desactiver();

            }
        }

        public void genereReference()
        {
            if (cnx.OuvrirBD() == 1)
            {
                chaine_cnx = cnx.cnx_bd;
                vue_produits.Reset();
                cnx_dataAdapter = new OleDbDataAdapter("Select * From Produits Order by Reference DESC", chaine_cnx);
                cnx_commandBuilder = new OleDbCommandBuilder(cnx_dataAdapter);
                cnx_dataAdapter.Fill(vue_produits);

                int xNew_Code = 1;
                if (vue_produits.Rows.Count > 0)
                {
                    string der_enreg = vue_produits.Rows[0]["Reference"].ToString().Trim();
                    xNew_Code = int.Parse(der_enreg.Trim()) + 1;
                }
                txtreference.Text = "0000".Substring(0, 4 - xNew_Code.ToString().Length) + xNew_Code.ToString();
                vue_produits.Dispose();
            }
        }

        public void remplirListe()
        {
            if (cnx.OuvrirBD() == 1)
            {
                chaine_cnx = cnx.cnx_bd;
                vue_produits.Reset();
                cnx_dataAdapter = new OleDbDataAdapter("Select * From Produits", chaine_cnx);
                cnx_commandBuilder = new OleDbCommandBuilder(cnx_dataAdapter);
                cnx_dataAdapter.Fill(vue_produits);

                int TotalEng = vue_produits.Rows.Count;
                lsvProduit.BeginUpdate(); // Prepare le composant listview a recevoir des donnees
                list_prod.Clear(); // vider la variable list des donnees eventuelles

                for (int i = 0; i < TotalEng; i++)    // Parcourir toutes les ligne de la vue vue_produits
                {
                    ListViewItem listItem = new ListViewItem(vue_produits.Rows[i].ItemArray[0].ToString());
                    for (int j = 1; j < vue_produits.Columns.Count; j++) // Parcourir toutes les colonnes de la vue vue_produits
                    {
                        listItem.SubItems.Add(vue_produits.Rows[i].ItemArray[j].ToString().Trim());
                    }
                    list_prod.Add(listItem);
                }
                lsvProduit.Items.Clear();   //Vider le contenu du composant listview
                lsvProduit.Items.AddRange(list_prod.ToArray());   // charger le composant listview avec les donnees contenue dans notre variable list
                lsvProduit.EndUpdate();   //Mise a jour du composant listview
            }
        }

        private void btnQuitter_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void lsvProduit_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvProduit.SelectedItems.Count > 0)
            {
                ListViewItem lvItemSelected = lsvProduit.SelectedItems[0] as ListViewItem;

                txtreference.Text = lvItemSelected.SubItems[0].Text.Trim();
                txtproduit.Text = lvItemSelected.SubItems[1].Text.Trim();
                txtstock.Text = lvItemSelected.SubItems[2].Text.Trim();
                txtprix.Text = lvItemSelected.SubItems[3].Text.Trim();
                dtpperemtion.Text = lvItemSelected.SubItems[4].Text.Trim();
                cmbcategorie.Text = lvItemSelected.SubItems[5].Text.Trim();
                txtorigine.Text = lvItemSelected.SubItems[6].Text.Trim();
                txtlot.Text = lvItemSelected.SubItems[7].Text.Trim();
            }
            desactiverListe();
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            String xRef = txtreference.Text.Trim();
            if (cnx.OuvrirBD() == 1)
            {
                chaine_cnx = cnx.cnx_bd;
                vue_produits.Reset();
                cnx_dataAdapter = new OleDbDataAdapter("Select * From Produits where Reference like '" + xRef + "'", chaine_cnx);
                cnx_commandBuilder = new OleDbCommandBuilder(cnx_dataAdapter);
                cnx_dataAdapter.Fill(vue_produits);

                if (MessageBox.Show("Voulez vous apporter la modification effectuee", "Validation de la modification", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    vue_produits.Rows[0]["Reference"] = txtreference.Text.Trim();
                    vue_produits.Rows[0]["Libelle"] = txtproduit.Text.Trim();
                    vue_produits.Rows[0]["Origine"] = txtorigine.Text.Trim();
                    vue_produits.Rows[0]["Dateexpiration"] = dtpperemtion.Text.Trim();
                    vue_produits.Rows[0]["Prix"] = txtprix.Text.Trim();
                    vue_produits.Rows[0]["Quantite"] = txtstock.Text.Trim();
                    vue_produits.Rows[0]["Categorie"] = cmbcategorie.Text.Trim();
                    vue_produits.Rows[0]["Lot"] = txtlot.Text.Trim();

                    cnx_dataAdapter.Update(vue_produits);
                    MessageBox.Show("Modification effectuee");
                    cnx.FermerBD();
                    remplirListe();
                    viderChamps();
                    desactiver();
                }
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Voulez vous supprimer cet enregistrement", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (cnx.OuvrirBD() == 1)
                {
                    chaine_cnx = cnx.cnx_bd;
                    if (lsvProduit.SelectedItems.Count > 0)
                    {
                        foreach (ListViewItem itemCourant in lsvProduit.SelectedItems)
                        {
                            string xProd = itemCourant.SubItems[0].Text.Trim();
                            vue_produits.Reset();
                            cnx_dataAdapter = new OleDbDataAdapter("Select * from Produits where Reference like '" + xProd + "'", chaine_cnx);
                            cnx_commandBuilder = new OleDbCommandBuilder(cnx_dataAdapter);
                            cnx_dataAdapter.Fill(vue_produits);

                            if (vue_produits.Rows.Count > 0)
                            {
                                vue_produits.Rows[0].Delete();
                            }
                            cnx_dataAdapter.Update(vue_produits);
                        }
                        remplirListe();
                        MessageBox.Show("Suppression effectuee");
                        viderChamps();
                        desactiver();
                    }
                    
                }
                //desactiver();
                //viderChamps();
            }
        }

        public void viderChamps()
        {
            txtreference.Clear();
            txtproduit.Clear();
            txtorigine.Clear();
            txtprix.Clear();
            txtstock.Clear();
            txtlot.Clear();
            cmbcategorie.Text = "";
        }

        private void desactiver()
        {
            //txtreference.Enabled = false;
            txtproduit.Enabled = false;
            txtorigine.Enabled = false;
            txtprix.Enabled = false;
            txtstock.Enabled = false;
            txtlot.Enabled = false;
            dtpperemtion.Enabled = false;
            cmbcategorie.Enabled = false;

            btnNouveau.Enabled = true;
            btnenregistrer.Enabled = false;
            btnModifier.Enabled = false;
            btnAnnuler.Enabled = false;
            btnSupprimer.Enabled = false;
            btnQuitter.Enabled = true;
        }

        private void activer()
        {
            // txtreference.Enabled = true;
            txtproduit.Enabled = true;
            txtorigine.Enabled = true;
            txtprix.Enabled = true;
            txtstock.Enabled = true;
            dtpperemtion.Enabled = true;
            cmbcategorie.Enabled = true;
            txtlot.Enabled = true;

            btnNouveau.Enabled = false;
            btnenregistrer.Enabled = true;
            btnModifier.Enabled = false;
            btnAnnuler.Enabled = true;
            btnSupprimer.Enabled = false;
            btnQuitter.Enabled = false;
        }

        private void desactiverListe()
        {
            txtproduit.Enabled = true;
            txtorigine.Enabled = true;
            txtprix.Enabled = true;
            txtstock.Enabled = true;
            txtlot.Enabled = true;
            dtpperemtion.Enabled = true;
            cmbcategorie.Enabled = true;

            btnNouveau.Enabled = false;
            btnenregistrer.Enabled = false;
            btnModifier.Enabled = true;
            btnAnnuler.Enabled = true;
            btnSupprimer.Enabled = true;
            btnQuitter.Enabled = false;
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            viderChamps();
            desactiver();
        }
    }
}
