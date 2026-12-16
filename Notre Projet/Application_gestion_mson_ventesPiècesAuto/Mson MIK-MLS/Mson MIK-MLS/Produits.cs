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
    public partial class Produits : Form
    {


        public Produits()
        {
            InitializeComponent();
        }

        private void btnadmin_Click(object sender, EventArgs e)
        {
            new Admin().Show();

        }

        private void btnproduits_Click_1(object sender, EventArgs e)
        {
            new Produits().Show();
        }

        private void btnventes_Click_1(object sender, EventArgs e)
        {
            new Ventes().Show();
        }

        private void btnclients_Click_1(object sender, EventArgs e)
        {

        }

        private void effacer()
        {
            codepiece.Text = "";
            nompiece.Text = "";
            catpiece.Text = "";
            quantpiece.Text = "";
            prixachat.Text = "";
            prixvente.Text = "";
            imgpiece.Image = null;
        }



        private void btnajoutpc_Click_1(object sender, EventArgs e)
        {
            connexionConfig.AjouterPieces(this);
            effacer();
        }

        private void btnparcourir_Click(object sender, EventArgs e)
        {
            URL.Filter = "Select image(*.Jpg; *.png; *.Jpeg)|*.Jpg; *.png; *.Jpeg";
            if (URL.ShowDialog() == DialogResult.OK)
            {
                imgpiece.Image = Image.FromFile(URL.FileName);
            }

        }

        private void btnsupprimer_Click_1(object sender, EventArgs e)
        {
            try
            {
                using (var bdconnex = new SqlConnection(@"Data Source=NKOLE-VIPRA\\VIPRASERVER;Initial Catalog=MIK_MLS_BD;Integrated Security=True"))
                {
                    bdconnex.Open();
                    var commande = new SqlCommand("DELETE FROM PRODUITS WHERE CodePiece = @codepiece", bdconnex);


                    commande.Parameters.AddWithValue("@codepiece", codepiece.Text);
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

        private void btnannpc_Click(object sender, EventArgs e)
        {
            effacer();
        }

        private void btnmodipc_Click(object sender, EventArgs e)
        {
            using (var bdconnex = new SqlConnection(@"Data Source=NKOLE-VIPRA\\VIPRASERVER;Initial Catalog=MIK_MLS_BD;Integrated Security=True"))
            {
                try
                {
                    bdconnex.Open();

                    // Requête corrigée (virgule avant WHERE supprimée)
                    string query = @"UPDATE PRODUITS SET 
                            NomPiece = @Nom,
                            CatPiece = @Categorie,
                            QuantPiece = @Quantité,
                            PrixAchat = @PrixA,
                            PrixVente = @PrixV,
                            Image_Piece = @Image
                            WHERE CodePiece = @Code";

                    var commande = new SqlCommand(query, bdconnex);

                    commande.Parameters.AddWithValue("@Code", codepiece.Text);
                    commande.Parameters.AddWithValue("@Nom", nompiece.Text);
                    commande.Parameters.AddWithValue("@Categorie", catpiece.Text);
                    commande.Parameters.AddWithValue("@Quantité", quantpiece.Text);
                    commande.Parameters.AddWithValue("@PrixA", prixachat.Text);
                    commande.Parameters.AddWithValue("@PrixV", prixvente.Text);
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

        private void btnrechpc_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection myconex = new SqlConnection(@"Data Source=NKOLE-VIPRA\\VIPRASERVER;Initial Catalog=MIK_MLS_BD;Integrated Security=True"))
                {
                    myconex.Open();

                    string RCH = Microsoft.VisualBasic.Interaction.InputBox("Donner l'identifiant du Vendeur", "Recherche Vendeur", "", 0, 0);

                    if (!string.IsNullOrEmpty(RCH))
                    {
                        using (SqlCommand mycommand = new SqlCommand("SELECT * FROM PRODUITS WHERE CodePiece = @Code", myconex))
                        {
                            mycommand.Parameters.AddWithValue("@Code", RCH);

                            using (SqlDataReader dataReader = mycommand.ExecuteReader())
                            {
                                if (dataReader.Read())
                                {
                                    codepiece.Text = dataReader["CodePiece"].ToString();
                                    nompiece.Text = dataReader["NomPiece"].ToString();
                                    catpiece.Text = dataReader["CatPiece"].ToString();
                                    quantpiece.Text = dataReader["QuantPiece"].ToString();
                                    prixachat.Text = dataReader["PrixAchat"].ToString();
                                    prixvente.Text = dataReader["PrixVente"].ToString();
                                        
                                      // Récupération du chemin d’image
                                    URL.FileName = dataReader["Image_Piece"].ToString();

                                     // Affichage dans le PictureBox
                                   if (!string.IsNullOrEmpty(URL.FileName) && File.Exists(URL.FileName))
                                    {
                                     // Méthode 1 : Image.FromFile
                                        //imgpiece.Image = Image.FromFile(URL.FileName);
                                
                                     // Méthode 2 (évite de verrouiller le fichier) :
                                      using (var fs = new FileStream(URL.FileName, FileMode.Open, FileAccess.Read))
                                        {
                                            imgpiece.Image = Image.FromStream(fs);
                                        }
                                    }
                                   else
                                    {
                                        imgpiece.Image = null; 
                                            MessageBox.Show("Image introuvable");
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Aucune pièce trouvé avec cet ID");
                                    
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

        private void btnadmin_Click_1(object sender, EventArgs e)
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
