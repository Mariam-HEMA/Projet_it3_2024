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
    public partial class Reporting : Form
    {
        OleDbConnection chaine_cnx = new OleDbConnection(); // identifiant de la connection a la base de donnees
        OleDbDataAdapter cnx_dataAdapter; // variable devant contenir la requette a executer
        OleDbCommandBuilder cnx_commandBuilder;// variable permettant de lancer l'execution de la requette

        DataTable vue_produits = new DataTable(); //Table virtuelle devant contenir les resultant des requettes sur la table produits

        Connexion cnx = new Connexion(); // Instanciation de la classe ConnexionBD permettant de se connecter a notre base de donnees
        public Reporting()
        {
            InitializeComponent();
        }

        private void Reporting_Load(object sender, EventArgs e)
        {
            if (cnx.OuvrirBD() == 1)
            {
                chaine_cnx = cnx.cnx_bd;
                vue_produits.Reset();

                //Réinitialisation du dataset
                cnx_dataAdapter = new OleDbDataAdapter("Select * From Produits", chaine_cnx); // 
                cnx_commandBuilder = new OleDbCommandBuilder(cnx_dataAdapter);
                cnx_dataAdapter.Fill(vue_produits);

                ProduitsBindingSource.DataSource = vue_produits;

                this.reportViewer1.RefreshReport();
            }
        }
    }
}
