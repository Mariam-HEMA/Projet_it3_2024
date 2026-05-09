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
    public partial class Recherche : Form
    {
        OleDbConnection chaine_cnx = new OleDbConnection(); // identifiant de la connection a la base de donnees
        OleDbDataAdapter cnx_dataAdapter; // variable devant contenir la requette a executer
        OleDbCommandBuilder cnx_commandBuilder;// variable permettant de lancer l'execution de la requette

        DataTable vue_produits = new DataTable(); //Table virtuelle devant contenir les resultant des requettes sur la table produits

        Connexion cnx = new Connexion(); // Instanciation de la classe ConnexionBD permettant de se connecter a notre base de donnees
        public Recherche()
        {
            InitializeComponent();
        }

        private void btnrechercher_Click(object sender, EventArgs e)
        {
            if (txtreference.Text.Length == 0)
            {
                MessageBox.Show("Bien vouloir renseigner le champs reference", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtreference.Focus();
            }
            else
            {
                string xRef = txtreference.Text.Trim();
                if (cnx.OuvrirBD() == 1)
                {
                    chaine_cnx = cnx.cnx_bd;
                    vue_produits.Reset();
                    cnx_dataAdapter = new OleDbDataAdapter("Select * From Produits where Reference like '" + xRef + "'", chaine_cnx);
                    cnx_commandBuilder = new OleDbCommandBuilder(cnx_dataAdapter);
                    cnx_dataAdapter.Fill(vue_produits);
                    if (vue_produits.Rows.Count > 0)
                    {
                        txtreference.Text = vue_produits.Rows[0]["Reference"].ToString();
                        txtnomproduit.Text = vue_produits.Rows[0]["Libelle"].ToString();
                        txtorigine.Text = vue_produits.Rows[0]["Origine"].ToString();
                        dtpperemtion.Text = vue_produits.Rows[0]["Dateexpiration"].ToString();
                        txtprix.Text = vue_produits.Rows[0]["Prix"].ToString();
                        txtstock.Text = vue_produits.Rows[0]["Quantite"].ToString();
                        cmbcategorie.Text = vue_produits.Rows[0]["Categorie"].ToString();
                        txtlot.Text = vue_produits.Rows[0]["Lot"].ToString();

                        MessageBox.Show("Recherche effectuée", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Recherche non aboutie", "Infos recherche", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtreference.Focus();
                    }
                }
            }

        }
    }
}
