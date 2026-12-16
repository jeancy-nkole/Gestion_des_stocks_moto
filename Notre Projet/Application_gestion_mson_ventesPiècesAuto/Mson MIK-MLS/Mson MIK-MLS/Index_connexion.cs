using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Mson_MIK_MLS
{
    public partial class Index_connexion : Form
    {
        public Index_connexion()
        {
            InitializeComponent();
        }

        //les codes du bouton Administrateur

        private void btnadmin_Click(object sender, EventArgs e)
        {
            try
            {
                using (var bdconnex = new SqlConnection("Data Source=NKOLE-VIPRA\\VIPRASERVER;Initial Catalog=MIK_MLS_BD;Integrated Security=True"))
                {
                    bdconnex.Open();

                    var commande = new SqlCommand("SELECT * FROM ADMINS WHERE NomAD = @Nom AND Mot_De_PasseAD = @Password", bdconnex);


                    commande.Parameters.AddWithValue("@Nom", nomutilisateur.Text);
                    commande.Parameters.AddWithValue("@Password", pass.Text);

                    SqlDataReader data_read = commande.ExecuteReader();

                    if (data_read.HasRows == true)
                    {

                        MessageBox.Show(
                        "Connexion réussie. Ouverture de l'interface administrateur...",
                        "Succès",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                        new Admin().Show();
                        nomutilisateur.Text = "";
                        pass.Text = "";
                    }
                    else
                    {

                        MessageBox.Show("Identifiants incorrects");
                        nomutilisateur.Text = "";
                        pass.Text = "";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur, connexion échouée : " + ex.Message);
            }

        }

        // Le bouton Vendeur

        private void btnvendeur_Click(object sender, EventArgs e)
        {
            try
            {
                using (var bdconnex = new SqlConnection("Data Source=NKOLE-VIPRA\\VIPRASERVER;Initial Catalog=MIK_MLS_BD;Integrated Security=True"))
                {
                    bdconnex.Open();

                    var commande = new SqlCommand("SELECT * FROM VENDEURS WHERE NomVend = @Nom AND Mot_de_Passe = @Password", bdconnex);


                    commande.Parameters.AddWithValue("@Nom", nomutilisateur.Text);
                    commande.Parameters.AddWithValue("@Password", pass.Text);

                    SqlDataReader data_read = commande.ExecuteReader();

                    if (data_read.HasRows == true)
                    {

                        MessageBox.Show("Cher(é) Vendeur, Bienvenue, bon travail d'avance");
                        new Ventes().Show();
                        
                    }
                    else
                    {

                        MessageBox.Show("Identifiants incorrects");
                        nomutilisateur.Text = "";
                        pass.Text = "";

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur, connexion échouée : " + ex.Message);
            }
        }

    }
}
