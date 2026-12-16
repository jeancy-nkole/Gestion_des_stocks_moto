namespace Mson_MIK_MLS
{
    partial class ajoutClient
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnclients = new System.Windows.Forms.Button();
            this.btnventes = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.ajouterclients = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnrechcli = new System.Windows.Forms.Button();
            this.btnmodicli = new System.Windows.Forms.Button();
            this.btnsupcli = new System.Windows.Forms.Button();
            this.btnanncli = new System.Windows.Forms.Button();
            this.btnajoutercli = new System.Windows.Forms.Button();
            this.imgclient = new System.Windows.Forms.PictureBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnparcourir = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.dateclient = new System.Windows.Forms.DateTimePicker();
            this.sexeclient = new System.Windows.Forms.ComboBox();
            this.typeclient = new System.Windows.Forms.ComboBox();
            this.telclient = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.adresseclient = new System.Windows.Forms.TextBox();
            this.adresse = new System.Windows.Forms.Label();
            this.prenomclient = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.prixvente = new System.Windows.Forms.Label();
            this.prixachat = new System.Windows.Forms.Label();
            this.postnomclient = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.nomclient = new System.Windows.Forms.TextBox();
            this.label = new System.Windows.Forms.Label();
            this.codeclient = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.URL = new System.Windows.Forms.OpenFileDialog();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.ajouterclients.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgclient)).BeginInit();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.PaleTurquoise;
            this.panel1.Controls.Add(this.btnclients);
            this.panel1.Controls.Add(this.btnventes);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Location = new System.Drawing.Point(0, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(170, 677);
            this.panel1.TabIndex = 0;
            // 
            // btnclients
            // 
            this.btnclients.BackColor = System.Drawing.Color.DarkCyan;
            this.btnclients.FlatAppearance.BorderColor = System.Drawing.Color.Lime;
            this.btnclients.FlatAppearance.BorderSize = 5;
            this.btnclients.FlatAppearance.CheckedBackColor = System.Drawing.Color.RoyalBlue;
            this.btnclients.FlatAppearance.MouseDownBackColor = System.Drawing.Color.PowderBlue;
            this.btnclients.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumSpringGreen;
            this.btnclients.Font = new System.Drawing.Font("Segoe Marker", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnclients.ForeColor = System.Drawing.Color.PaleGreen;
            this.btnclients.Location = new System.Drawing.Point(17, 435);
            this.btnclients.Name = "btnclients";
            this.btnclients.Size = new System.Drawing.Size(132, 35);
            this.btnclients.TabIndex = 11;
            this.btnclients.Text = "AjoutClients";
            this.btnclients.UseVisualStyleBackColor = false;
            // 
            // btnventes
            // 
            this.btnventes.FlatAppearance.BorderColor = System.Drawing.Color.Aquamarine;
            this.btnventes.FlatAppearance.BorderSize = 2;
            this.btnventes.FlatAppearance.CheckedBackColor = System.Drawing.Color.RoyalBlue;
            this.btnventes.FlatAppearance.MouseDownBackColor = System.Drawing.Color.PowderBlue;
            this.btnventes.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumSpringGreen;
            this.btnventes.Font = new System.Drawing.Font("Segoe Marker", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnventes.ForeColor = System.Drawing.Color.SeaGreen;
            this.btnventes.Location = new System.Drawing.Point(17, 361);
            this.btnventes.Name = "btnventes";
            this.btnventes.Size = new System.Drawing.Size(132, 35);
            this.btnventes.TabIndex = 10;
            this.btnventes.Text = "Vente";
            this.btnventes.UseVisualStyleBackColor = true;
            this.btnventes.Click += new System.EventHandler(this.btnventes_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(3, 306);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(82, 19);
            this.label2.TabIndex = 9;
            this.label2.Text = "Les pages";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Image = global::Mson_MIK_MLS.Properties.Resources.LOGO_FIN_2;
            this.pictureBox1.Location = new System.Drawing.Point(12, 98);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(132, 111);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 7;
            this.pictureBox1.TabStop = false;
            // 
            // ajouterclients
            // 
            this.ajouterclients.BackColor = System.Drawing.Color.DarkCyan;
            this.ajouterclients.Controls.Add(this.panel2);
            this.ajouterclients.Controls.Add(this.panel3);
            this.ajouterclients.Controls.Add(this.label3);
            this.ajouterclients.Location = new System.Drawing.Point(188, 12);
            this.ajouterclients.MaximumSize = new System.Drawing.Size(1025, 677);
            this.ajouterclients.Name = "ajouterclients";
            this.ajouterclients.Size = new System.Drawing.Size(1025, 677);
            this.ajouterclients.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.DarkTurquoise;
            this.panel2.Controls.Add(this.btnrechcli);
            this.panel2.Controls.Add(this.btnmodicli);
            this.panel2.Controls.Add(this.btnsupcli);
            this.panel2.Controls.Add(this.btnanncli);
            this.panel2.Controls.Add(this.btnajoutercli);
            this.panel2.Controls.Add(this.imgclient);
            this.panel2.Location = new System.Drawing.Point(611, 73);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(347, 573);
            this.panel2.TabIndex = 11;
            // 
            // btnrechcli
            // 
            this.btnrechcli.FlatAppearance.BorderColor = System.Drawing.Color.Aquamarine;
            this.btnrechcli.FlatAppearance.BorderSize = 2;
            this.btnrechcli.FlatAppearance.CheckedBackColor = System.Drawing.Color.RoyalBlue;
            this.btnrechcli.FlatAppearance.MouseDownBackColor = System.Drawing.Color.PowderBlue;
            this.btnrechcli.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumSpringGreen;
            this.btnrechcli.Font = new System.Drawing.Font("Segoe Marker", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnrechcli.ForeColor = System.Drawing.Color.SeaGreen;
            this.btnrechcli.Location = new System.Drawing.Point(50, 487);
            this.btnrechcli.Name = "btnrechcli";
            this.btnrechcli.Size = new System.Drawing.Size(245, 35);
            this.btnrechcli.TabIndex = 23;
            this.btnrechcli.Text = "Rechercher";
            this.btnrechcli.UseVisualStyleBackColor = true;
            this.btnrechcli.Click += new System.EventHandler(this.btnrechcli_Click);
            // 
            // btnmodicli
            // 
            this.btnmodicli.FlatAppearance.BorderColor = System.Drawing.Color.Aquamarine;
            this.btnmodicli.FlatAppearance.BorderSize = 2;
            this.btnmodicli.FlatAppearance.CheckedBackColor = System.Drawing.Color.RoyalBlue;
            this.btnmodicli.FlatAppearance.MouseDownBackColor = System.Drawing.Color.PowderBlue;
            this.btnmodicli.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumSpringGreen;
            this.btnmodicli.Font = new System.Drawing.Font("Segoe Marker", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnmodicli.ForeColor = System.Drawing.Color.SeaGreen;
            this.btnmodicli.Location = new System.Drawing.Point(194, 350);
            this.btnmodicli.Name = "btnmodicli";
            this.btnmodicli.Size = new System.Drawing.Size(132, 35);
            this.btnmodicli.TabIndex = 22;
            this.btnmodicli.Text = "Modifier";
            this.btnmodicli.UseVisualStyleBackColor = true;
            this.btnmodicli.Click += new System.EventHandler(this.btnmodicli_Click);
            // 
            // btnsupcli
            // 
            this.btnsupcli.FlatAppearance.BorderColor = System.Drawing.Color.Aquamarine;
            this.btnsupcli.FlatAppearance.BorderSize = 2;
            this.btnsupcli.FlatAppearance.CheckedBackColor = System.Drawing.Color.RoyalBlue;
            this.btnsupcli.FlatAppearance.MouseDownBackColor = System.Drawing.Color.PowderBlue;
            this.btnsupcli.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumSpringGreen;
            this.btnsupcli.Font = new System.Drawing.Font("Segoe Marker", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsupcli.ForeColor = System.Drawing.Color.SeaGreen;
            this.btnsupcli.Location = new System.Drawing.Point(7, 418);
            this.btnsupcli.Name = "btnsupcli";
            this.btnsupcli.Size = new System.Drawing.Size(132, 35);
            this.btnsupcli.TabIndex = 21;
            this.btnsupcli.Text = "Supprimer";
            this.btnsupcli.UseVisualStyleBackColor = true;
            this.btnsupcli.Click += new System.EventHandler(this.btnsupcli_Click_1);
            // 
            // btnanncli
            // 
            this.btnanncli.FlatAppearance.BorderColor = System.Drawing.Color.Aquamarine;
            this.btnanncli.FlatAppearance.BorderSize = 2;
            this.btnanncli.FlatAppearance.CheckedBackColor = System.Drawing.Color.RoyalBlue;
            this.btnanncli.FlatAppearance.MouseDownBackColor = System.Drawing.Color.PowderBlue;
            this.btnanncli.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumSpringGreen;
            this.btnanncli.Font = new System.Drawing.Font("Segoe Marker", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnanncli.ForeColor = System.Drawing.Color.SeaGreen;
            this.btnanncli.Location = new System.Drawing.Point(194, 418);
            this.btnanncli.Name = "btnanncli";
            this.btnanncli.Size = new System.Drawing.Size(132, 35);
            this.btnanncli.TabIndex = 20;
            this.btnanncli.Text = "Annuler";
            this.btnanncli.UseVisualStyleBackColor = true;
            this.btnanncli.Click += new System.EventHandler(this.btnanncli_Click_1);
            // 
            // btnajoutercli
            // 
            this.btnajoutercli.FlatAppearance.BorderColor = System.Drawing.Color.Aquamarine;
            this.btnajoutercli.FlatAppearance.BorderSize = 2;
            this.btnajoutercli.FlatAppearance.CheckedBackColor = System.Drawing.Color.RoyalBlue;
            this.btnajoutercli.FlatAppearance.MouseDownBackColor = System.Drawing.Color.PowderBlue;
            this.btnajoutercli.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumSpringGreen;
            this.btnajoutercli.Font = new System.Drawing.Font("Segoe Marker", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnajoutercli.ForeColor = System.Drawing.Color.SeaGreen;
            this.btnajoutercli.Location = new System.Drawing.Point(6, 350);
            this.btnajoutercli.Name = "btnajoutercli";
            this.btnajoutercli.Size = new System.Drawing.Size(132, 35);
            this.btnajoutercli.TabIndex = 19;
            this.btnajoutercli.Text = "Ajouter";
            this.btnajoutercli.UseVisualStyleBackColor = true;
            this.btnajoutercli.Click += new System.EventHandler(this.btnajoutercli_Click_1);
            // 
            // imgclient
            // 
            this.imgclient.BackColor = System.Drawing.Color.YellowGreen;
            this.imgclient.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.imgclient.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.imgclient.Location = new System.Drawing.Point(39, 51);
            this.imgclient.Name = "imgclient";
            this.imgclient.Size = new System.Drawing.Size(256, 272);
            this.imgclient.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.imgclient.TabIndex = 18;
            this.imgclient.TabStop = false;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.btnparcourir);
            this.panel3.Controls.Add(this.label9);
            this.panel3.Controls.Add(this.dateclient);
            this.panel3.Controls.Add(this.sexeclient);
            this.panel3.Controls.Add(this.typeclient);
            this.panel3.Controls.Add(this.telclient);
            this.panel3.Controls.Add(this.label8);
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this.adresseclient);
            this.panel3.Controls.Add(this.adresse);
            this.panel3.Controls.Add(this.prenomclient);
            this.panel3.Controls.Add(this.label7);
            this.panel3.Controls.Add(this.prixvente);
            this.panel3.Controls.Add(this.prixachat);
            this.panel3.Controls.Add(this.postnomclient);
            this.panel3.Controls.Add(this.label5);
            this.panel3.Controls.Add(this.nomclient);
            this.panel3.Controls.Add(this.label);
            this.panel3.Controls.Add(this.codeclient);
            this.panel3.Controls.Add(this.label4);
            this.panel3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(90)))));
            this.panel3.Location = new System.Drawing.Point(72, 73);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(533, 573);
            this.panel3.TabIndex = 10;
            this.panel3.Paint += new System.Windows.Forms.PaintEventHandler(this.panel3_Paint);
            // 
            // btnparcourir
            // 
            this.btnparcourir.Font = new System.Drawing.Font("Segoe Marker", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnparcourir.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnparcourir.Location = new System.Drawing.Point(401, 302);
            this.btnparcourir.Name = "btnparcourir";
            this.btnparcourir.Size = new System.Drawing.Size(98, 46);
            this.btnparcourir.TabIndex = 27;
            this.btnparcourir.Text = "Parcourir";
            this.btnparcourir.UseVisualStyleBackColor = true;
            this.btnparcourir.Click += new System.EventHandler(this.btnparcourir_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Rockwell", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.Azure;
            this.label9.Location = new System.Drawing.Point(269, 318);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(126, 19);
            this.label9.TabIndex = 26;
            this.label9.Text = "Inserer l\'image :";
            // 
            // dateclient
            // 
            this.dateclient.CalendarFont = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateclient.CalendarForeColor = System.Drawing.Color.Navy;
            this.dateclient.CalendarMonthBackground = System.Drawing.Color.DarkOrchid;
            this.dateclient.CalendarTitleBackColor = System.Drawing.Color.MediumBlue;
            this.dateclient.CalendarTitleForeColor = System.Drawing.Color.DarkSlateGray;
            this.dateclient.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(90)))));
            this.dateclient.Font = new System.Drawing.Font("Times New Roman", 12.75F);
            this.dateclient.Location = new System.Drawing.Point(273, 225);
            this.dateclient.Name = "dateclient";
            this.dateclient.Size = new System.Drawing.Size(226, 27);
            this.dateclient.TabIndex = 25;
            // 
            // sexeclient
            // 
            this.sexeclient.BackColor = System.Drawing.Color.MediumAquamarine;
            this.sexeclient.Font = new System.Drawing.Font("Times New Roman", 12.75F);
            this.sexeclient.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(90)))));
            this.sexeclient.FormattingEnabled = true;
            this.sexeclient.Items.AddRange(new object[] {
            "Masculin",
            "Feminin"});
            this.sexeclient.Location = new System.Drawing.Point(273, 127);
            this.sexeclient.Name = "sexeclient";
            this.sexeclient.Size = new System.Drawing.Size(226, 27);
            this.sexeclient.TabIndex = 20;
            // 
            // typeclient
            // 
            this.typeclient.BackColor = System.Drawing.Color.MediumAquamarine;
            this.typeclient.Font = new System.Drawing.Font("Times New Roman", 12.75F);
            this.typeclient.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(90)))));
            this.typeclient.FormattingEnabled = true;
            this.typeclient.Items.AddRange(new object[] {
            "Grossiste",
            "Détaillant",
            "Autres"});
            this.typeclient.Location = new System.Drawing.Point(273, 36);
            this.typeclient.Name = "typeclient";
            this.typeclient.Size = new System.Drawing.Size(226, 27);
            this.typeclient.TabIndex = 19;
            // 
            // telclient
            // 
            this.telclient.BackColor = System.Drawing.Color.MediumAquamarine;
            this.telclient.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.telclient.Font = new System.Drawing.Font("Times New Roman", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.telclient.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(90)))));
            this.telclient.Location = new System.Drawing.Point(17, 404);
            this.telclient.Name = "telclient";
            this.telclient.Size = new System.Drawing.Size(226, 27);
            this.telclient.TabIndex = 18;
            this.telclient.Text = "+243";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Rockwell", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Azure;
            this.label8.Location = new System.Drawing.Point(12, 377);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(125, 24);
            this.label8.TabIndex = 17;
            this.label8.Text = "Tel du Client";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Rockwell", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Azure;
            this.label6.Location = new System.Drawing.Point(269, 100);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(136, 24);
            this.label6.TabIndex = 15;
            this.label6.Text = "Sexe du Client";
            // 
            // adresseclient
            // 
            this.adresseclient.BackColor = System.Drawing.Color.MediumAquamarine;
            this.adresseclient.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.adresseclient.Font = new System.Drawing.Font("Times New Roman", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.adresseclient.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(60)))));
            this.adresseclient.Location = new System.Drawing.Point(17, 501);
            this.adresseclient.Name = "adresseclient";
            this.adresseclient.Size = new System.Drawing.Size(226, 27);
            this.adresseclient.TabIndex = 14;
            // 
            // adresse
            // 
            this.adresse.AutoSize = true;
            this.adresse.Font = new System.Drawing.Font("Rockwell", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.adresse.ForeColor = System.Drawing.Color.Azure;
            this.adresse.Location = new System.Drawing.Point(13, 474);
            this.adresse.Name = "adresse";
            this.adresse.Size = new System.Drawing.Size(133, 24);
            this.adresse.TabIndex = 13;
            this.adresse.Text = "AdresseClient";
            // 
            // prenomclient
            // 
            this.prenomclient.BackColor = System.Drawing.Color.MediumAquamarine;
            this.prenomclient.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.prenomclient.Font = new System.Drawing.Font("Times New Roman", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.prenomclient.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(90)))));
            this.prenomclient.Location = new System.Drawing.Point(17, 315);
            this.prenomclient.Name = "prenomclient";
            this.prenomclient.Size = new System.Drawing.Size(226, 27);
            this.prenomclient.TabIndex = 12;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Rockwell", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Azure;
            this.label7.Location = new System.Drawing.Point(13, 288);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(166, 24);
            this.label7.TabIndex = 11;
            this.label7.Text = "Prénom du Client";
            // 
            // prixvente
            // 
            this.prixvente.AutoSize = true;
            this.prixvente.Font = new System.Drawing.Font("Rockwell", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.prixvente.ForeColor = System.Drawing.Color.Azure;
            this.prixvente.Location = new System.Drawing.Point(269, 199);
            this.prixvente.Name = "prixvente";
            this.prixvente.Size = new System.Drawing.Size(182, 24);
            this.prixvente.TabIndex = 8;
            this.prixvente.Text = "Date d\'aujoutClient";
            // 
            // prixachat
            // 
            this.prixachat.AutoSize = true;
            this.prixachat.Font = new System.Drawing.Font("Rockwell", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.prixachat.ForeColor = System.Drawing.Color.Azure;
            this.prixachat.Location = new System.Drawing.Point(266, 10);
            this.prixachat.Name = "prixachat";
            this.prixachat.Size = new System.Drawing.Size(141, 24);
            this.prixachat.TabIndex = 6;
            this.prixachat.Text = "Type du Client";
            // 
            // postnomclient
            // 
            this.postnomclient.BackColor = System.Drawing.Color.MediumAquamarine;
            this.postnomclient.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.postnomclient.Font = new System.Drawing.Font("Times New Roman", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.postnomclient.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(90)))));
            this.postnomclient.Location = new System.Drawing.Point(17, 226);
            this.postnomclient.Name = "postnomclient";
            this.postnomclient.Size = new System.Drawing.Size(226, 27);
            this.postnomclient.TabIndex = 5;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Rockwell", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Azure;
            this.label5.Location = new System.Drawing.Point(13, 199);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(174, 24);
            this.label5.TabIndex = 4;
            this.label5.Text = "Postnom du Client";
            // 
            // nomclient
            // 
            this.nomclient.BackColor = System.Drawing.Color.MediumAquamarine;
            this.nomclient.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nomclient.Font = new System.Drawing.Font("Times New Roman", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nomclient.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(90)))));
            this.nomclient.Location = new System.Drawing.Point(16, 129);
            this.nomclient.Name = "nomclient";
            this.nomclient.Size = new System.Drawing.Size(226, 27);
            this.nomclient.TabIndex = 3;
            // 
            // label
            // 
            this.label.AutoSize = true;
            this.label.Font = new System.Drawing.Font("Rockwell", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label.ForeColor = System.Drawing.Color.Azure;
            this.label.Location = new System.Drawing.Point(13, 100);
            this.label.Name = "label";
            this.label.Size = new System.Drawing.Size(140, 24);
            this.label.TabIndex = 2;
            this.label.Text = "Nom du Client";
            // 
            // codeclient
            // 
            this.codeclient.BackColor = System.Drawing.Color.MediumAquamarine;
            this.codeclient.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.codeclient.Font = new System.Drawing.Font("Times New Roman", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.codeclient.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(90)))));
            this.codeclient.Location = new System.Drawing.Point(17, 37);
            this.codeclient.Name = "codeclient";
            this.codeclient.Size = new System.Drawing.Size(182, 27);
            this.codeclient.TabIndex = 1;
            this.codeclient.TextChanged += new System.EventHandler(this.codeclient_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Rockwell", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Azure;
            this.label4.Location = new System.Drawing.Point(13, 10);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(111, 24);
            this.label4.TabIndex = 0;
            this.label4.Text = "CodeClient";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe Marker", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Azure;
            this.label3.Location = new System.Drawing.Point(381, 19);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(257, 38);
            this.label3.TabIndex = 1;
            this.label3.Text = "Enregistré les Clients";
            // 
            // URL
            // 
            this.URL.FileName = "url";
            // 
            // ajoutClient
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSeaGreen;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1234, 701);
            this.Controls.Add(this.ajouterclients);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Rockwell", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(60)))));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximumSize = new System.Drawing.Size(1250, 740);
            this.Name = "ajoutClient";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ajoutClient";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ajouterclients.ResumeLayout(false);
            this.ajouterclients.PerformLayout();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.imgclient)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnclients;
        private System.Windows.Forms.Button btnventes;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel ajouterclients;
        private System.Windows.Forms.Label label3;
        public System.Windows.Forms.TextBox prenomclient;
        public System.Windows.Forms.Label label7;
        public System.Windows.Forms.Label prixvente;
        public System.Windows.Forms.Label prixachat;
        public System.Windows.Forms.TextBox postnomclient;
        public System.Windows.Forms.Label label5;
        public System.Windows.Forms.TextBox nomclient;
        public System.Windows.Forms.Label label;
        public System.Windows.Forms.TextBox codeclient;
        public System.Windows.Forms.Label label4;
        public System.Windows.Forms.Label label6;
        public System.Windows.Forms.TextBox adresseclient;
        public System.Windows.Forms.Label adresse;
        public System.Windows.Forms.TextBox telclient;
        public System.Windows.Forms.Label label8;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnrechcli;
        private System.Windows.Forms.Button btnmodicli;
        private System.Windows.Forms.Button btnsupcli;
        private System.Windows.Forms.Button btnanncli;
        private System.Windows.Forms.Button btnajoutercli;
        private System.Windows.Forms.PictureBox imgclient;
        public System.Windows.Forms.ComboBox typeclient;
        public System.Windows.Forms.Panel panel3;
        public System.Windows.Forms.ComboBox sexeclient;
        public System.Windows.Forms.DateTimePicker dateclient;
        private System.Windows.Forms.Button btnparcourir;
        private System.Windows.Forms.Label label9;
        public System.Windows.Forms.OpenFileDialog URL;
    }
}