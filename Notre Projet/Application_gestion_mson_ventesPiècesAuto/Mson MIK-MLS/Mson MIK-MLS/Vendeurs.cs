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
using Microsoft.VisualBasic;
using System.IO;

namespace Mson_MIK_MLS
{
    public partial class Vendeurs : Form
    {
        public Vendeurs()
        {
            InitializeComponent();
        }
        private void btnvendeurs_Click(object sender, EventArgs e)
        {
            new Vendeurs().Show();
        }

        private void effacer()
        {
            CodeVendeurs.Text = "";
            NomVendeurs.Text = "";
            PrenomVendeurs.Text = "";
            PostnomVendeurs.Text = "";
            SexeVendeurs.Text = "";
            EtatCivile.Text = "";
            Tel.Text = "";
            Email.Text = "";
            Adresse.Text = "";
            password.Text = "";
            DateAdhesion.Text = "";
            imgvendeur.Image = null;
        }

        private void Email_TextChanged(object sender, EventArgs e)
        {

        }

        private void CodeVendeurs_TextChanged(object sender, EventArgs e)
        {

        }


        private void btnajouter_Click_1(object sender, EventArgs e)
        {
            connexionConfig.AjouterVendeurs(this); 
            effacer();
        }
        //Le bouton modifier pour modifier les données d'un vendeur
        private void btnmodifier_Click_1(object sender, EventArgs e)
        {
            using (var bdconnex = new SqlConnection("Data Source=NKOLE-VIPRA\\VIPRASERVER;Initial Catalog=MIK_MLS_BD;Integrated Security=True"))
            {
                try
                {
                    bdconnex.Open();

                    string query = @"UPDATE VENDEURS SET 
                            NomVend = @Nom,PrenomVend = @Prenom,PostnomVend = @Postnom,SexeVend = @Sexe,EtatCivend = @EtatCivil, TelVend = @Telephone,
                            EmailVend = @Email,DateAdVend = @DateAdhesion,AdresseVend = @Adresse WHERE CodeVend = @Code";

                    var commande = new SqlCommand(query, bdconnex);

                    commande.Parameters.AddWithValue("@Code", CodeVendeurs.Text);
                    commande.Parameters.AddWithValue("@Nom", NomVendeurs.Text);
                    commande.Parameters.AddWithValue("@Prenom", PrenomVendeurs.Text);
                    commande.Parameters.AddWithValue("@Postnom", PostnomVendeurs.Text);
                    commande.Parameters.AddWithValue("@Sexe", SexeVendeurs.Text);
                    commande.Parameters.AddWithValue("@EtatCivil", EtatCivile.Text);
                    commande.Parameters.AddWithValue("@Telephone", Tel.Text);
                    commande.Parameters.AddWithValue("@Email", Email.Text);
                    commande.Parameters.AddWithValue("@DateAdhesion", DateTime.Parse(DateAdhesion.Text));
                    commande.Parameters.AddWithValue("@Adresse", Adresse.Text);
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
        //Le Bouton rechercher pour chercher un client via son Code
        private void btnrechercher_Click_1(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection bdconnex = new SqlConnection("Data Source=NKOLE-VIPRA\\VIPRASERVER;Initial Catalog=MIK_MLS_BD;Integrated Security=True"))
                {
                    bdconnex.Open();

                    string RCH = Microsoft.VisualBasic.Interaction.InputBox("Donner l'identifiant du Vendeur", "Recherche Vendeur", "", 0, 0);

                    if (!string.IsNullOrEmpty(RCH))
                    {
                        using (SqlCommand mycommand = new SqlCommand("SELECT * FROM VENDEURS WHERE CodeVend = @CodeVendeurs", bdconnex))
                        {
                            mycommand.Parameters.AddWithValue("@CodeVendeurs", RCH);

                            using (SqlDataReader dataReader = mycommand.ExecuteReader())
                            {
                                if (dataReader.Read())
                                {
                                    CodeVendeurs.Text = dataReader["CodeVend"].ToString();
                                    NomVendeurs.Text = dataReader["Nomvend"].ToString();
                                    PostnomVendeurs.Text = dataReader["PostnomVend"].ToString();
                                    PrenomVendeurs.Text = dataReader["PrenomVend"].ToString();
                                    SexeVendeurs.Text = dataReader["SexeVend"].ToString();
                                    EtatCivile.Text = dataReader["EtatCiVend"].ToString();
                                    Adresse.Text = dataReader["AdresseVend"].ToString();
                                    Tel.Text = dataReader["TelVend"].ToString();
                                    password.Text = dataReader["Mot_De_Passe"].ToString();
                                    Email.Text = dataReader["EmailVend"].ToString();
                                    DateAdhesion.Text = dataReader["DateAdVend"].ToString();

                                    // Récupération du chemin d’image
                                    URL.FileName = dataReader["Image_Vend"].ToString();

                                    // Affichage dans le PictureBox
                                    if (!string.IsNullOrEmpty(URL.FileName) && File.Exists(URL.FileName))
                                    {
                                        // Méthode 2 (évite de verrouiller le fichier) :
                                        using (var fs = new FileStream(URL.FileName, FileMode.Open, FileAccess.Read))
                                        {
                                            imgvendeur.Image = Image.FromStream(fs);
                                        }
                                    }
                                    else
                                    {
                                        imgvendeur.Image = null;
                                        MessageBox.Show("Image introuvable");
                                    }  
                                }
                                else
                                {
                                    MessageBox.Show("Aucun vendeurs trouvé avec cet ID");
                                    // Optionnel : effacer les champs
                                }}}}}
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la recherche : " + ex.Message);
            }
        }
        //bouton Annuler
        private void btnannuler_Click(object sender, EventArgs e)
        {
            effacer();
        }
        //le bouton supprimer qui servira à supprimer les données d'un vendeur dans la table VENDEURS.
        private void btnsupprimer_Click_1(object sender, EventArgs e)
        {
            try
            {
                using (var bdconnex = new SqlConnection("Data Source=NKOLE-VIPRA\\VIPRASERVER;Initial Catalog=MIK_MLS_BD;Integrated Security=True"))
                {
                    bdconnex.Open();
                    var commande = new SqlCommand("DELETE FROM VENDEURS WHERE CodeVend = @CodeVendeurs", bdconnex);


                    commande.Parameters.AddWithValue("@CodeVendeurs", CodeVendeurs.Text);
                    commande.ExecuteNonQuery();
                    MessageBox.Show("Le pièce a été supprimer avec succès");
                    effacer();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur d'enregistrement : " + ex.Message);
            }
        }

        // les boutons de navigation
        private void btnadmin_Click(object sender, EventArgs e)
        {
            new Admin().Show();
        }
        private void btnproduits_Click(object sender, EventArgs e)
        {
            new Produits().Show();
        }
        private void btnclients_Click(object sender, EventArgs e)
        {
            new Rapport_Client().Show();
        }
        //bouton parcourir pour prendre l'image dans un fichier et mettre les liens dans la base des données
        private void btnparcourir_Click(object sender, EventArgs e)
        {
            URL.Filter = "Select image(*.Jpg; *.png; *.Jpeg)|*.Jpg; *.png; *.Jpeg";
            if (URL.ShowDialog() == DialogResult.OK)
            {
                imgvendeur.Image = Image.FromFile(URL.FileName);
            }
        }

        private void label12_Click(object sender, EventArgs e)
        {

        }
    }
}