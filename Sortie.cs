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
    public partial class Sortie : Form
    {
        OleDbConnection chaine_cnx = new OleDbConnection(); // identifiant de la connection a la base de donnees
        OleDbDataAdapter cnx_dataAdapter; // variable devant contenir la requette a executer
        OleDbCommandBuilder cnx_commandBuilder;// variable permettant de lancer l'execution de la requette

        DataTable vue_produits = new DataTable(); //Table virtuelle devant contenir les resultant des requettes sur la table produits
        Connexion cnx = new Connexion(); // Instanciation de la classe ConnexionBD permettant de se connecter a notre base de donnees
        public Sortie()
        {
            InitializeComponent();
        }

        private void btneffectuer_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Voulez vous effectuer la sortie", "Validation de la modification", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (cnx.OuvrirBD() == 1)
                {
                    // Recupérer la valeur du combobox sélectionné (ici la valeur et non le texte)
                    DataRowView ComboboxSelectedItemRow = (DataRowView)cmbproduit.SelectedItem;
                    if (ComboboxSelectedItemRow != null)
                    {
                        // Le champ Reference étant de type texte, c'est pourquoi on fait un cast explicite avec le string
                        String xProduit = (String)ComboboxSelectedItemRow[0]; // 0 parceque le champ Reference est en première position dans notre select

                        // Création d'un datatable privé pour faire la recherche du prix du produit sélectionné
                        DataTable vue_recherche_produit = new DataTable();

                        chaine_cnx = cnx.cnx_bd;
                        vue_recherche_produit.Reset();
                        cnx_dataAdapter = new OleDbDataAdapter("Select * From Produits where Reference like '" + xProduit + "'", chaine_cnx);
                        cnx_commandBuilder = new OleDbCommandBuilder(cnx_dataAdapter);
                        cnx_dataAdapter.Fill(vue_recherche_produit);

                        if (vue_recherche_produit.Rows.Count > 0)
                        {
                            if ((int.Parse(vue_recherche_produit.Rows[0]["Quantite"].ToString()) -
                                int.Parse(txtquantite.Text.Trim())) < 5)
                            {
                                if ((int.Parse(vue_recherche_produit.Rows[0]["Quantite"].ToString()) -
                                    int.Parse(txtquantite.Text.Trim())) >= 0)
                                {
                                    vue_recherche_produit.Rows[0]["Quantite"] =
                                        int.Parse(vue_recherche_produit.Rows[0]["Quantite"].ToString()) -
                                        int.Parse(txtquantite.Text.Trim());

                                    cnx_dataAdapter.Update(vue_recherche_produit);
                                    MessageBox.Show("Stock minum atteint, Veuillez reapprovisionner");
                                    txtquantite.Text = "";
                                }
                                else
                                {
                                    MessageBox.Show("Stock insuffisant");
                                    txtquantite.Focus();
                                }
                            }
                            else
                            {
                                vue_recherche_produit.Rows[0]["Quantite"] =
                                    int.Parse(vue_recherche_produit.Rows[0]["Quantite"].ToString()) -
                                    int.Parse(txtquantite.Text.Trim());

                                cnx_dataAdapter.Update(vue_recherche_produit);

                                MessageBox.Show("Sortie effectuée");
                                txtquantite.Focus();
                            }
                        }
                    }
                    cnx.FermerBD();
                    txtprix.Text = "";
                    txtquantite.Text = "";
                }
            }
        }

        private void cmbproduit_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbproduit.SelectedItem != null) // Faire ce traitement si seulement un item combobox est sélectionné
            {
                ComboBox cmb = (ComboBox)sender; // le sender est l'élément qui a déclencher cet évènement donc le combobox cmbproduit

                // Recupérer la valeur du combobox sélectionné 
                DataRowView ComboboxSelectedItemRow = (DataRowView)cmb.SelectedItem;
                if (ComboboxSelectedItemRow != null)
                {
                    // Le champ Reference étant de type texte, c'est pourquoi on fait un cast explicite avec le string
                    String selectedValue = (String)ComboboxSelectedItemRow[0]; // 0 parceque le champ Reference est en première position dans notre select

                    // Création d'un datatable privé pour faire la recherche du prix du produit sélectionné
                    DataTable vue_recherche_produit = new DataTable();

                    if (cnx.OuvrirBD() == 1)
                    {
                        chaine_cnx = cnx.cnx_bd;
                        cnx_dataAdapter = new OleDbDataAdapter("Select * From Produits where Reference like '" + selectedValue + "'", chaine_cnx);
                        cnx_commandBuilder = new OleDbCommandBuilder(cnx_dataAdapter);
                        cnx_dataAdapter.Fill(vue_recherche_produit);

                        // Affecter le prix du produit sélectionné dans le champ de formulaire txtprix
                        if (vue_recherche_produit.Rows.Count > 0)
                        {
                            txtprix.Text = vue_recherche_produit.Rows[0]["Prix"].ToString();
                        }
                    }
                }
            }
        }

        private void Sortie_Load(object sender, EventArgs e)
        {
            if (cnx.OuvrirBD() == 1)
            {
                // Efface les données du datatable vue_produits
                vue_produits.Clear();

                chaine_cnx = cnx.cnx_bd;
                cnx_dataAdapter = new OleDbDataAdapter("Select * From Produits", chaine_cnx);
                cnx_commandBuilder = new OleDbCommandBuilder(cnx_dataAdapter);
                cnx_dataAdapter.Fill(vue_produits);

                // Affectation dynamique d'une source de données au combobox
                cmbproduit.DataSource = vue_produits;
                // Préciser le champ devant constituer le texte de chaque item du combobox
                cmbproduit.DisplayMember = "Libelle";
                // Préciser le champ devant constituer la valeur de chaque item du combobox
                cmbproduit.ValueMember = "Reference";

                // Sélectionner par défaut le premier item du combobox (NB: ce qui déclenche automatiquement l'évènement SelectedIndexChanged du combobox)
                if (cmbproduit.Items.Count > 0)
                    cmbproduit.SelectedIndex = 0;
            }
        }
    }
}
