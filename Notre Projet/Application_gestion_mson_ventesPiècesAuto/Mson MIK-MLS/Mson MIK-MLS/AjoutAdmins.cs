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
using System.IO;

namespace Mson_MIK_MLS
{
    public partial class AjoutAdmins : Form
    {
        public AjoutAdmins()
        {
            InitializeComponent();
        }

        //Le bouton inscrire qui appel la class connexionConfig
        private void btninscrire_Click(object sender, EventArgs e)
        {
            connexionConfig.InscrireAdmin(this);
            effacer();
        }
        //la fonction effacer() 
        private void effacer()
        {
            codead.Text = "";
            nomad.Text = "";
            postnomad.Text = "";
            prenomad.Text = "";
            titread.Text = "";
            passad.Text = "";
            imgadmin.Image = null;
        }
        //le bouton supprimer pour faire le delete d'un administrateur        
        private void btnsupprimer_Click(object sender, EventArgs e)
        {
            try
            {
                using (var bdconnex = new SqlConnection("Data Source=NKOLE-VIPRA\\VIPRASERVER;Initial Catalog=MIK_MLS_BD;Integrated Security=True"))
                {
                    bdconnex.Open();
                    var commande = new SqlCommand("DELETE FROM ADMINS WHERE Code_Admin = @Code", bdconnex);


                    commande.Parameters.AddWithValue("@Code", nomad.Text);
                    commande.ExecuteNonQuery();
                    MessageBox.Show("L'administrateur a été supprimer avec succès");
                    effacer();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur d'enregistrement : " + ex.Message);
            }
        }
        //Le bouton rechercher pour chercher les administrateur par leur noms
        private void btnrechercher_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection bdconnex = new SqlConnection("Data Source=NKOLE-VIPRA\\VIPRASERVER;Initial Catalog=MIK_MLS_BD;Integrated Security=True"))
                {
                    bdconnex.Open();

                    string RCH = Microsoft.VisualBasic.Interaction.InputBox("Enter le code de l'administrateur", "Recherche Administrateur", "", 0, 0);

                    if (!string.IsNullOrEmpty(RCH))
                    {
                        using (SqlCommand mycommand = new SqlCommand("SELECT * FROM ADMINS WHERE Code_Admin = @Code", bdconnex))
                        {
                            mycommand.Parameters.AddWithValue("@Code", RCH);

                            using (SqlDataReader dataReader = mycommand.ExecuteReader())
                            {
                                if (dataReader.Read())
                                {
                                    codead.Text = dataReader["Code_Admin"].ToString();
                                    nomad.Text = dataReader["NomAD"].ToString();
                                    postnomad.Text = dataReader["PostnomAD"].ToString();
                                    prenomad.Text = dataReader["PrenomAD"].ToString();
                                    titread.Text = dataReader["TitreAD"].ToString();
                                    passad.Text = dataReader["Mot_De_PasseAD"].ToString();

                                    // Récupération du chemin d’image
                                    URL.FileName = dataReader["Image_Admin"].ToString();

                                    // Affichage dans le PictureBox
                                    if (!string.IsNullOrEmpty(URL.FileName) && File.Exists(URL.FileName))
                                    {
                                        // Méthode 1 : Image.FromFile
                                        //imgpiece.Image = Image.FromFile(URL.FileName);

                                        // Méthode 2 (évite de verrouiller le fichier) :
                                        using (var fs = new FileStream(URL.FileName, FileMode.Open, FileAccess.Read))
                                        {
                                            imgadmin.Image = Image.FromStream(fs);
                                        }
                                    }
                                    else
                                    {
                                        imgadmin.Image = null;
                                        MessageBox.Show("Image introuvable");
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Aucun administrateur trouvé avec ce nom");
                                    
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la recherche : " + ex.Message);
            }
        }
        //le bouton parcourir pour mettre l'image de l'admin ensemble avec ces données
        private void btnparcourir_Click(object sender, EventArgs e)
        {
            URL.Filter = "Select image(*.Jpg; *.png; *.Jpeg)|*.Jpg; *.png; *.Jpeg";
            if (URL.ShowDialog() == DialogResult.OK)
            {
                imgadmin.Image = Image.FromFile(URL.FileName);
            }
        }
        //Bouton modifier pour bouger les identifiants d'un Administrateur
        private void btnmodifeir_Click(object sender, EventArgs e)
        {
            using (var bdconnex = new SqlConnection(@"Data Source=NKOLE-VIPRA\\VIPRASERVER;Initial Catalog=MIK_MLS_BD;Integrated Security=True"))
            {
                try
                {
                    bdconnex.Open();

                    string query = @"UPDATE ADMINS SET 
                           NomAD = @nom,
                           PostnomAD = @postnom,
                           PrenomAD = @prenom,
                           TitreAD = @titre,
                           Mot_De_PasseAD = @pass,
                           Image_Admin = @image
                            WHERE Code_Admin = @Code";

                    var commande = new SqlCommand(query, bdconnex);

                    commande.Parameters.AddWithValue("@Code", codead.Text);
                    commande.Parameters.AddWithValue("@nom", nomad.Text);
                    commande.Parameters.AddWithValue("@postnom", postnomad.Text);
                    commande.Parameters.AddWithValue("@prenom", prenomad.Text);
                    commande.Parameters.AddWithValue("@titre", titread.Text);
                    commande.Parameters.AddWithValue("@pass", passad.Text);
                     commande.Parameters.AddWithValue("@Image", URL.FileName);

                    commande.ExecuteNonQuery();
                    MessageBox.Show("Modification réussie !");
                    effacer();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors de la modification : " + ex.Message);
                }
            }
        }

    }
}
