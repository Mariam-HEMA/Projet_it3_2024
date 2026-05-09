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
    public partial class Rporting2 : Form
    {
        OleDbConnection cnx_bd = new OleDbConnection(); // identifiant de la connection a la base de donnees
        OleDbDataAdapter cnx_dataAdapter; // variable devant contenir la requette a executer
        OleDbCommandBuilder cnx_commandBuilder;// variable permettant de lancer l'execution de la requette

        DataTable vue_users = new DataTable(); //Table virtuelle devant contenir les resultant des requettes sur la table produits

        Connexion cnx = new Connexion(); // Instanciation de la classe ConnexionBD permettant de se connecter a notre base de donnees
        public Rporting2()
        {
            InitializeComponent();
        }

        private void Rporting2_Load(object sender, EventArgs e)
        {

            this.reportViewer1.RefreshReport();
        }
    }
}
