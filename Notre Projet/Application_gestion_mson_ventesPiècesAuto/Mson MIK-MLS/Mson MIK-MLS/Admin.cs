using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mson_MIK_MLS
{
    public partial class Admin : Form
    {
        public Admin()
        {
            InitializeComponent();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        //les codes qui ouvre les differents pages

        private void btnclients_Click(object sender, EventArgs e)
        {
            new Rapport_Client().Show();
        }

        private void btnadmin_Click(object sender, EventArgs e)
        {
            new Admin().Show();

        }

        private void btnproduits_Click(object sender, EventArgs e)
        {
            new Produits().Show();
        }

        private void btnrapport_Click(object sender, EventArgs e)
        {
            new rapportVentes().Show();
        }

        private void btnvendeurs_Click(object sender, EventArgs e)
        {
            new Vendeurs().Show();
        }

        private void ajoutadmin_Click(object sender, EventArgs e)
        {
            new AjoutAdmins().Show();
        }

        private void rappieces_Click(object sender, EventArgs e)
        {
            new Rapport_Produit().Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            new Rapport_Vendeur().Show();
        }
    }
}
