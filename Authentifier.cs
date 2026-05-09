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
    public partial class Authentifier : Form
    {
        OleDbConnection chaine_cnx = new OleDbConnection(); // identifiant de la connection a la base de donnees
        OleDbDataAdapter cnx_dataAdapter; // variable devant contenir la requette a executer
        OleDbCommandBuilder cnx_commandBuilder;// variable permettant de lancer l'execution de la requette

        DataTable vue_users = new DataTable(); //Table virtuelle devant contenir les resultant des requettes sur la table produits

        Connexion cnx = new Connexion(); // Instanciat
        public Authentifier()
        {
            InitializeComponent();
        }

        private void cmdautentifier_Click(object sender, EventArgs e)
        {
            String xlogin = txtlogin.Text;
            String xpassword = txtpassword.Text;
            if (cnx.OuvrirBD() == 1)
            {
                chaine_cnx = cnx.cnx_bd;
                vue_users.Reset();
                cnx_dataAdapter = new OleDbDataAdapter("Select * From Users where login like '" + xlogin + "' and password like '" + xpassword + "'", chaine_cnx);
                cnx_commandBuilder = new OleDbCommandBuilder(cnx_dataAdapter);
                cnx_dataAdapter.Fill(vue_users);
                if (vue_users.Rows.Count > 0)
                {
                    this.Visible = false;
                    Menu menu = new Menu();
                    menu.Show();
                }
                else
                {
                    MessageBox.Show("Nom d'utilisateur ou mot de passe incorrect", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Problème de connexion à la base de données !");
            }
        }
    }
}
