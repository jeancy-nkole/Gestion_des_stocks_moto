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
    public partial class Ventes : Form
    {
        public Ventes()
        {
            InitializeComponent();
            codepiece.Visible = false; // Rendre invisible les textBox codepice
            this.Controls.Add(codepiece); // Ajouter au formulaire
        }

        public TextBox codepiece = new TextBox();
        
        //pilotage vers des autres onglets
        private void btnclients_Click(object sender, EventArgs e)
        {
            new ajoutClient().Show();
        }

        private void btnventes_Click(object sender, EventArgs e)
        {
            new Ventes().Show();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label18_Click(object sender, EventArgs e)
        {

        }

        private void Label11_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void Label12_Click(object sender, EventArgs e)
        {

        }

        private void Label13_Click(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        // le bouton rechercher client

        private void btnrech_client_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection myconex = new SqlConnection("Data Source=NKOLE-VIPRA\\VIPRASERVER;Initial Catalog=MIK_MLS_BD;Integrated Security=True"))
                {
                    myconex.Open();

                    string RCH = Microsoft.VisualBasic.Interaction.InputBox("Donner l'identifiant du client", "Recherche client", "", 0, 0);

                    if (!string.IsNullOrEmpty(RCH))
                    {
                        using (SqlCommand mycommand = new SqlCommand("SELECT * FROM CLIENTS WHERE CodeClient = @Code", myconex))
                        {
                            mycommand.Parameters.AddWithValue("@Code", RCH);

                            using (SqlDataReader dataReader = mycommand.ExecuteReader())
                            {
                                if (dataReader.Read())
                                {
                                    codeclient.Text = dataReader["CodeClient"].ToString();
                                    nomclient.Text = dataReader["NomClient"].ToString();
                                    telclie.Text = dataReader["TelClient"].ToString();
                                    adresseclient.Text = dataReader["AdresseClient"].ToString();                                
                                }
                                else
                                {
                                    MessageBox.Show("Aucun client trouvé avec cet ID");
                                    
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

        //le bouton rechercher produit avec la récupération de l'image via OpenFileDialog()
        public OpenFileDialog URL = new OpenFileDialog();
        private void btnrech_p_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection myconex = new SqlConnection(@"Data Source=NKOLE-VIPRA\\VIPRASERVER;Initial Catalog=MIK_MLS_BD;Integrated Security=True"))
                {
                    myconex.Open();

                    string RCH = Microsoft.VisualBasic.Interaction.InputBox("Donner l'identifiant du Produit", "Recherche Produit", "", 0, 0);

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
                                    quantstock.Text = dataReader["QuantPiece"].ToString();
                                    prixunit.Text = dataReader["PrixVente"].ToString();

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

        private void codevendeur_TextChanged(object sender, EventArgs e)
        {

        }

        //l'appel de la classe connextionConfing pour ajouter ou enregistrer une vente

        private void enregistrer_ventes_Click(object sender, EventArgs e)
        {
            connexionConfig.EnregistrerVente(this); 
            effacer();
        }

        // la fonction effacer() 
        private void effacer()
        {
            codeclient.Text = "";
            nomclient.Text = "";
            telclie.Text = "";
            adresseclient.Text = "";
            codevente.Text = "";
            nompiece.Text = "";
            catpiece.Text = "";
            quantstock.Text = "";
            prixunit.Text = "";
            quantcommand.Text = "";
            pt.Text = "";
            remise.Text = "";
            tva.Text = "";
            nap.Text = "";
            datevente.Text = "";
            imgpiece.Image = null;

        }

        // le bouton Annuler
        private void btnannuler_Click(object sender, EventArgs e)
        {
            effacer();
        }

        // le bouton supprimer
        private void btnsupprimer_Click(object sender, EventArgs e)
        {
            try
            {
                using (var bdconnex = new SqlConnection("Data Source=NKOLE-VIPRA\\VIPRASERVER;Initial Catalog=MIK_MLS_BD;Integrated Security=True"))
                {
                    bdconnex.Open();
                    var commande = new SqlCommand("DELETE FROM VENTES WHERE Code_Vente = @CodeVente", bdconnex);


                    commande.Parameters.AddWithValue("@CodeVente", codevente.Text);
                    commande.ExecuteNonQuery();
                    MessageBox.Show("La Vente a été supprimer avec succès");
                    effacer();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur d'enregistrement : " + ex.Message);
            }
        }

        // le bouton rechercher vente
        private void btnrech_v_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection bdconnex = new SqlConnection("Data Source=NKOLE-VIPRA\\VIPRASERVER;Initial Catalog=MIK_MLS_BD;Integrated Security=True"))
                {
                    bdconnex.Open();

                    string RCH = Microsoft.VisualBasic.Interaction.InputBox("Donner l'identifiant de la Vente", "Recherche Vente", "", 0, 0);

                    if (!string.IsNullOrEmpty(RCH))
                    {
                        using (SqlCommand mycommand = new SqlCommand("SELECT * FROM VENTES WHERE Code_Vente = @CodeVente", bdconnex))
                        {
                            mycommand.Parameters.AddWithValue("@CodeVente", RCH);

                            using (SqlDataReader dataReader = mycommand.ExecuteReader())
                            {
                                if (dataReader.Read())
                                {
                                    //recuperation des donnes la table VENTES
                                    codevente.Text = dataReader["Code_Vente"].ToString();
                                    codevendeur.Text = dataReader["Code_Vend"].ToString();
                                    nomvendeur.Text = dataReader["Nom_Vend"].ToString();
                                    codeclient.Text = dataReader["Code_Cli"].ToString();
                                    nomclient.Text = dataReader["Nom_Cli"].ToString();
                                    telclie.Text = dataReader["Tel_Cli"].ToString();
                                    adresseclient.Text = dataReader["Adresse_Cli"].ToString();
                                    nompiece.Text = dataReader["Nom_Piece"].ToString();
                                    catpiece.Text = dataReader["Cat_Piece"].ToString();
                                    quantstock.Text = dataReader["Stock_Piece"].ToString();
                                    prixunit.Text = dataReader["Prix_Unit"].ToString();
                                    quantcommand.Text = dataReader["Quant_Command"].ToString();
                                    datevente.Text = dataReader["Date_Vente"].ToString();
                                    pt.Text = dataReader["PT"].ToString();
                                    remise.Text = dataReader["REM"].ToString();
                                    tva.Text = dataReader["TVA"].ToString();
                                    nap.Text = dataReader["NAP"].ToString();

                                    // Récupération du chemin d’image
                                    //URL.FileName = dataReader["Image_Piece"].ToString();

                                    // Affichage dans le PictureBox
                                    if (!string.IsNullOrEmpty(URL.FileName) && File.Exists(URL.FileName))
                                    {
                                        // Affichage avec Image.FromFile
                                        imgpiece.Image = Image.FromFile(URL.FileName);

                                        // Affichage en evitant de verrouiller le fichier :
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
                                    MessageBox.Show("Aucune vente trouvé avec cet ID");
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

        //le bouton caluler

        private void btncalcul_Click(object sender, EventArgs e)
        {
            try
            {
                //Déclarer et initialiser les variables
                double PrixT, PT, TVA, remis = 0; // Initialiser remis à 0 par défaut
                double netAPayer;
                //Convertir les textes en nombres
                double prixUnitaire = double.Parse(prixunit.Text);
                double quantite = double.Parse(quantcommand.Text);

                // Calculer le prix total
                PrixT= PT = prixUnitaire * quantite;
                pt.Text = PrixT.ToString("N2");

                // Calculer la TVA (16%)
                TVA = PrixT * 16/100;
                tva.Text = TVA.ToString("N2");

                // Calculer la remise (5%) SI PrixT > 100000
                if (PrixT > 100000)
                {
                    remis = PT * 0.05;
                    remise.Text = remis.ToString("N2");
                }

                else
                {
                    remise.Text = "0.00"; 
                }

                //Calculer le net à payer
                netAPayer = PrixT - remis + TVA;
                nap.Text = netAPayer.ToString("N2");
               
            }
            catch (FormatException)
            {
                MessageBox.Show("Erreur : Veuillez entrer des nombres valides");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur inattendue:" + ex.Message);
            }
        }
    
        //bouton rechercher vendeurs

        private void btnRechVendeur_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection myconex = new SqlConnection("Data Source=NKOLE-VIPRA\\VIPRASERVER;Initial Catalog=MIK_MLS_BD;Integrated Security=True"))
                {
                    myconex.Open();

                    string RCH = Microsoft.VisualBasic.Interaction.InputBox("Donner l'identifiant du Vendeur", "Recherche Vendeur", "", 0, 0);

                    if (!string.IsNullOrEmpty(RCH))
                    {
                        using (SqlCommand mycommand = new SqlCommand("SELECT * FROM VENDEURS WHERE CodeVend = @codevendeurs", myconex))
                        {
                            mycommand.Parameters.AddWithValue("@codevendeurs", RCH);

                            using (SqlDataReader dataReader = mycommand.ExecuteReader())
                            {
                                if (dataReader.Read())
                                {
                                    codevendeur.Text = dataReader["CodeVend"].ToString();
                                    nomvendeur.Text = dataReader["NomVend"].ToString();
                                }
                                else
                                {
                                    MessageBox.Show("Aucun client trouvé avec cet ID");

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

        //le bouton imprime vente pour pivoter l'utilisateur vers la page imprimer vente pour la facture

        private void btnimp_vente_Click(object sender, EventArgs e)
        {
            
        }
    }
}
