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
    public partial class rapportVentes : Form
    {
        public rapportVentes()
        {
            InitializeComponent();
        }

        private void btnadmin_Click(object sender, EventArgs e)
        {
            new Admin().Show();
        }

        private void btnvendeurs_Click(object sender, EventArgs e)
        {
            new Vendeurs().Show();
        }

        private void btnproduits_Click(object sender, EventArgs e)
        {
            new Produits().Show();
        }

        private void btnclients_Click(object sender, EventArgs e)
        {
            new Rapport_Client().Show();
        }


    }
}
