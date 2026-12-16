using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Mson_MIK_MLS
{
    class connexionConfig
    {

        //la fonction qui qui sert de Pont entre la base de données et le formulaire aujoutClien pour enregistrer ou ajouter les clients
        public static void AjouterClients(ajoutClient form)
        {

            try
            {
                using (var bdconnex = new SqlConnection(@"Data Source=NKOLE-VIPRA\\VIPRASERVER;Initial Catalog=MIK_MLS_BD;Integrated Security=True"))
                {
                    bdconnex.Open();
                    var commande = new SqlCommand(
                        "INSERT INTO CLIENTS(CodeClient,NomClient,PostnomClient,PrenomClient,TelClient,SexClient,TypeClient,AdresseClient,DateClient,Image_Client) " +
                        "VALUES(@codeclient,@nomclient,@postnomclient,@prenomclient,@telclient,@sexeclient,@typeclient,@adresseclient,@dateclient,@image_client)",
                        bdconnex);

                    commande.Parameters.AddWithValue("@codeclient", form.codeclient.Text);
                    commande.Parameters.AddWithValue("@nomclient", form.nomclient.Text);
                    commande.Parameters.AddWithValue("@postnomclient", form.postnomclient.Text);
                    commande.Parameters.AddWithValue("@prenomclient", form.prenomclient.Text);
                    commande.Parameters.AddWithValue("@telclient", form.telclient.Text);
                    commande.Parameters.AddWithValue("@sexeclient", form.sexeclient.Text);
                    commande.Parameters.AddWithValue("@typeclient", form.typeclient.Text);
                    commande.Parameters.AddWithValue("@adresseclient", form.adresseclient.Text);
                    commande.Parameters.AddWithValue("@dateclient", DateTime.Parse(form.dateclient.Text));
                    
                    //insertion de l'image
                    commande.Parameters.AddWithValue("@image_client", form.URL.FileName);

                    commande.ExecuteNonQuery();
                    MessageBox.Show("Nouveau client ajouté avec succès");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }
        //la fonction qui qui sert de Pont entre la base de données et le formulaire Produits pour créer surtout la modularité et facilité le dépanage ou maintenance.
        public static void AjouterPieces(Produits form)
        {

            try
            {
                using (var bdconnex = new SqlConnection("Data Source=NKOLE-VIPRA\\VIPRASERVER;Initial Catalog=MIK_MLS_BD;Integrated Security=True"))
                {
                    bdconnex.Open();
                    var commande = new SqlCommand(
                        "INSERT INTO PRODUITS(CodePiece,NomPiece,CatPiece,QuantPiece,PrixAchat,PrixVente,Image_Piece)" +
                        "VALUES(@codepiece,@nompiece,@catpiece,@quantpiece,@prixachat,@prixvent,@image_piece)",
                        bdconnex);


                    commande.Parameters.AddWithValue("@codepiece", form.codepiece.Text);
                    commande.Parameters.AddWithValue("@nompiece", form.nompiece.Text);
                    commande.Parameters.AddWithValue("@catpiece", form.catpiece.Text);
                    commande.Parameters.AddWithValue("@quantpiece", form.quantpiece.Text);
                    commande.Parameters.AddWithValue("@prixachat", form.prixachat.Text);
                    commande.Parameters.AddWithValue("@prixvent", form.prixvente.Text);

                    //insertion de l'image
                    commande.Parameters.AddWithValue("@image_piece", form.URL.FileName);

                    commande.ExecuteNonQuery();
                    MessageBox.Show("Nouvelle pièce ajouté avec succès");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur, identifiant invalide\n" + ex.Message);
            }
        }
              /*la fonction qui qui sert de Pont entre la base de données (Tables VENDEURS) 
               * et le formulaire Vendeurs.cs pour créer surtout la modularité et facilité le dépanage ou maintenance.*/
        public static void AjouterVendeurs(Vendeurs form)
        {

            try
            {
                using (var bdconnex = new SqlConnection("Data Source=NKOLE-VIPRA\\VIPRASERVER;Initial Catalog=MIK_MLS_BD;Integrated Security=True"))
                {
                    bdconnex.Open();
                    var commande = new SqlCommand(
                        "INSERT INTO VENDEURS(CodeVend,NomVend,PostnomVend,PrenomVend,SexeVend,EtatCiVend,AdresseVend,TelVend,EmailVend,DateAdVend,Mot_De_Passe,Image_Vend )" +
                        "VALUES(@CodeVendeurs,@NomVendeurs,@Postnom,@PrenomVendeurs,@Sexe,@EtatCivile,@Adresse,@Telephone,@Email,@DateAdhesion,@pass,@image_vendeur)",
                        bdconnex);

                    commande.Parameters.AddWithValue("@CodeVendeurs", form.CodeVendeurs.Text);
                    commande.Parameters.AddWithValue("@NomVendeurs", form.NomVendeurs.Text);
                    commande.Parameters.AddWithValue("@Postnom", form.PostnomVendeurs.Text);
                    commande.Parameters.AddWithValue("@PrenomVendeurs", form.PrenomVendeurs.Text);
                    commande.Parameters.AddWithValue("@Sexe", form.SexeVendeurs.Text);
                    commande.Parameters.AddWithValue("@EtatCivile", form.EtatCivile.Text);
                    commande.Parameters.AddWithValue("@Adresse", form.Adresse.Text);
                    commande.Parameters.AddWithValue("@Telephone", form.Tel.Text);
                    commande.Parameters.AddWithValue("@Email", form.Email.Text);
                    commande.Parameters.AddWithValue("@DateAdhesion", DateTime.Parse(form.DateAdhesion.Text));
                    commande.Parameters.AddWithValue("@pass", form.password.Text);

                    //insertion de l'image
                    commande.Parameters.AddWithValue("@image_vendeur", form.URL.FileName);

                    commande.ExecuteNonQuery();
                    MessageBox.Show("Nouveau vendeurs ajouté avec succès");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur, identifiant invalide\n" + ex.Message);
            }
        }

        //la fonction qui qui sert de Pont entre la base de données (Table) et le formulaire vente pour enregistrer ou ajouter les ventes
        public static void EnregistrerVente(Ventes form)
        {

            try
            {
                using (var bdconnex = new SqlConnection("Data Source=NKOLE-VIPRA\\VIPRASERVER;Initial Catalog=MIK_MLS_BD;Integrated Security=True"))
                {
                    bdconnex.Open();
                    var commande = new SqlCommand(
                        "INSERT INTO VENTES(Code_Vend,Nom_Vend,Code_Cli,Nom_Cli,Tel_Cli,Adresse_Cli,Code_Vente,Nom_Piece,Cat_Piece,Stock_Piece,Prix_Unit,Quant_Command,PT,REM,TVA,NAP,Date_Vente,Image_Piece)" +
                        "VALUES(@codevend,@nomvend,@codeclient,@nomclient, @telclient,@adresseclient,@codevente,@nompiece,@catpiece,@quantpiece,@prixunit,@quantcommand,@pt,@remise,@tva,@nap,@datevente,@image_Piece)",
                        bdconnex);

                    commande.Parameters.AddWithValue("@codevend", form.codevendeur.Text);
                    commande.Parameters.AddWithValue("@nomvend", form.nomvendeur.Text);
                    commande.Parameters.AddWithValue("@codeclient", form.codeclient.Text);
                    commande.Parameters.AddWithValue("@nomclient", form.nomclient.Text);
                    commande.Parameters.AddWithValue("@telclient", form.telclie.Text);
                    commande.Parameters.AddWithValue("@adresseclient", form.adresseclient.Text);
                    commande.Parameters.AddWithValue("@codevente", form.codevente.Text);
                    commande.Parameters.AddWithValue("@nompiece", form.nompiece.Text);
                    commande.Parameters.AddWithValue("@catpiece", form.catpiece.Text);
                    commande.Parameters.AddWithValue("@quantpiece", form.quantstock.Text); 
                    commande.Parameters.AddWithValue("@prixunit", form.prixunit.Text);
                    commande.Parameters.AddWithValue("@quantcommand", form.quantcommand.Text);                
                    commande.Parameters.AddWithValue("@pt", form.pt.Text);
                    commande.Parameters.AddWithValue("@remise", form.remise.Text);
                    commande.Parameters.AddWithValue("@tva", form.tva.Text);
                    commande.Parameters.AddWithValue("@nap", form.nap.Text);
                    commande.Parameters.AddWithValue("@datevente", DateTime.Parse(form.datevente.Text));
                    // insertion de l'image
                    commande.Parameters.AddWithValue("@image_Piece", form.URL.FileName);

                    //  Mettre à jour le stock
                    var UP_commande = new SqlCommand(
                        "UPDATE PRODUITS " +
                        "SET QuantPiece = QuantPiece - @quantcommand " +
                        "WHERE CodePiece = @codePiece",
                        bdconnex);

                    UP_commande.Parameters.AddWithValue("@quantcommand", form.quantcommand.Text);
                    UP_commande.Parameters.AddWithValue("@codePiece", form.codepiece.Text); // Ajoutez ce textBox caché

                    UP_commande.ExecuteNonQuery();

                    MessageBox.Show("Vente enregistrée ! Stock mis à jour.");
                   
                    MessageBox.Show("Vente enregistrée ! Stock mis à jour.");
                    commande.ExecuteNonQuery();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur, identifiant invalide\n" + ex.Message);
            }
        }

        //la fonction qui qui sert de Pont entre la base de données et le formulaire AjoutAdmins pour enregistrer ou ajouter les AjoutsAdmins
        public static void InscrireAdmin(AjoutAdmins form)
        {

            try
            {
                using (var bdconnex = new SqlConnection("Data Source=NKOLE-VIPRA\\VIPRASERVER;Initial Catalog=MIK_MLS_BD;Integrated Security=True"))
                {
                    bdconnex.Open();
                    var commande = new SqlCommand(
                        "INSERT INTO ADMINS(Code_Admin,NomAD,PostnomAD,PrenomAD,TitreAD,Mot_De_PasseAD,Image_Admin)" +
                        "VALUES(@Code,@nom,@postnom,@prenom,@titre, @password,@image_admin)",
                        bdconnex);


                    commande.Parameters.AddWithValue("@Code", form.codead.Text);
                    commande.Parameters.AddWithValue("@nom", form.nomad.Text);
                    commande.Parameters.AddWithValue("@postnom", form.postnomad.Text);
                    commande.Parameters.AddWithValue("@prenom", form.prenomad.Text);
                    commande.Parameters.AddWithValue("@titre", form.titread.Text);
                    commande.Parameters.AddWithValue("@password", form.passad.Text);
                    //insertion de l'image
                    commande.Parameters.AddWithValue("@image_admin", form.URL.FileName);
                    commande.ExecuteNonQuery();
                    MessageBox.Show(" Administrateur enregistrer avec succès");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur, identifiant invalide\n" + ex.Message);
            }} }
          }

