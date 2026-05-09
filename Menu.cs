using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Projet_it3_2024
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void entreesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1();
            frm.Show();
        }

        private void sortiesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Sortie srt = new Sortie();
            srt.Show();
        }

        private void rechercheToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Recherche rch = new Recherche();
            rch.Show();
        }

        private void etatProduitsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Reporting rpt = new Reporting();
            rpt.Show();
        }

        private void quitterToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
