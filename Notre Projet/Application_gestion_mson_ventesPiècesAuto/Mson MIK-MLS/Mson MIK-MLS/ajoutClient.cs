using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;



namespace Mson_MIK_MLS
{
    public partial class ajoutClient : Form
    {

        public ajoutClient()
        {
            InitializeComponent();
        }

        private void btnrechclient_Click(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void codeclient_TextChanged(object sender, EventArgs e)
        {

        }
        //La fonction 
        private void effacer()
        {
            codeclient.Text = "";
            nomclient.Text = "";
            postnomclient.Text = "";
            prenomclient.Text = "";
            telclient.Text = "";
            sexeclient.Text = "";
            typeclient.Text = "";
            adresseclient.Text = "";
            dateclient.Text = ""; 
        }


        //Le Bouton ajouter qui appel la class connexionConfig pour l'ajouter

        private void btnajoutercli_Click_1(object sender, EventArgs e)
        {
            connexionConfig.AjouterClients(this); // "this" = est correctement passé
            effacer();
        }

        // le bouton Annuler
        private void btnanncli_Click_1(object sender, EventArgs e)
        {
            effacer();
        }

        //le bouton supprimer pour supprimer un client via son Code
        private void btnsupcli_Click_1(object sender, EventArgs e)
        {
            try
            {
                using (var bdconnex = new SqlConnection("Data Source=NKOLE-VIPRA\\VIPRASERVER;Initial Catalog=MIK_MLS_BD;Integrated Security=True"))
                {
                    bdconnex.Open();
                    var commande = new SqlCommand("DELETE FROM CLIENTS WHERE CodeClient = @codeclient", bdconnex);


                    commande.Parameters.AddWithValue("@codeclient", codeclient.Text);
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
        //le bouton modifier pour faire l'UPDATE d'un client via son Code
        private void btnmodicli_Click(object sender, EventArgs e)
        {
            using (var bdconnex = new SqlConnection("Data Source=NKOLE-VIPRA\\VIPRASERVER;Initial Catalog=MIK_MLS_BD;Integrated Security=True"))
            {
                try
                {
                    bdconnex.Open();

                    string query = @"UPDATE CLIENTS SET 
                            NomClient = @Nom,
                            PrenomClient = @Prenom,
                            PostnomClient = @Postnom,
                            TelClient = @Tel,
                            SexClient = @Sexe,
                            TypeClient = @Type,
                            AdresseClient = @Adresse,
                            DateClient = @Date
                            WHERE CodeClient = @Code";

                    var commande = new SqlCommand(query, bdconnex);

                    commande.Parameters.AddWithValue("@Code", codeclient.Text);
                    commande.Parameters.AddWithValue("@Nom", nomclient.Text);
                    commande.Parameters.AddWithValue("@Prenom", prenomclient.Text);
                    commande.Parameters.AddWithValue("@Postnom", postnomclient.Text);
                    commande.Parameters.AddWithValue("@Tel", telclient.Text);
                    commande.Parameters.AddWithValue("@Sexe", sexeclient.Text);
                    commande.Parameters.AddWithValue("@Type", typeclient.Text);
                    commande.Parameters.AddWithValue("@Adresse", adresseclient.Text);
                    commande.Parameters.AddWithValue("@Date", DateTime.Parse(dateclient.Text));                    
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
        //le bouton Rechercher via son Code
        private void btnrechcli_Click(object sender, EventArgs e)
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
                                    postnomclient.Text = dataReader["PostnomClient"].ToString();
                                    prenomclient.Text = dataReader["PrenomClient"].ToString();
                                    sexeclient.Text = dataReader["SexClient"].ToString();
                                    telclient.Text = dataReader["TelClient"].ToString();
                                    adresseclient.Text = dataReader["AdresseClient"].ToString();
                                    typeclient.Text = dataReader["TypeClient"].ToString();
                                    dateclient.Text = dataReader["DateClient"].ToString();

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
                                            imgclient.Image = Image.FromStream(fs);
                                        }
                                    }
                                    else
                                    {
                                        imgclient.Image = null;
                                        MessageBox.Show("Image introuvable");
                                    }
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
        // le bouton vente du menu pour rentrer à la page vente
        private void btnventes_Click(object sender, EventArgs e)
        {
            new Ventes().Show();
        }
       //Le bouton pour metttre une la photo du client enfin que ça soit stock dans la base des données.
        private void btnparcourir_Click(object sender, EventArgs e)
        {
            URL.Filter = "Select image(*.Jpg; *.png; *.Jpeg)|*.Jpg; *.png; *.Jpeg";
            if (URL.ShowDialog() == DialogResult.OK)
            {
                imgclient.Image = Image.FromFile(URL.FileName);
            }
        }
    }
}
