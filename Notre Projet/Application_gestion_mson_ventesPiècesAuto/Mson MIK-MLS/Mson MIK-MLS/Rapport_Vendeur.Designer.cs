namespace Mson_MIK_MLS
{
    partial class Rapport_Vendeur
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label2 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.vENDEURSBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.codeVendDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nomVendDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.postnomVendDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.prenomVendDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.motDePasseDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sexeVendDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.etatCiVendDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.adresseVendDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.telVendDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.emailVendDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dateAdVendDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.imageVendDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vENDEURSBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe Marker", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Azure;
            this.label2.Location = new System.Drawing.Point(414, 9);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(290, 38);
            this.label2.TabIndex = 5;
            this.label2.Text = "Rapport des Vendeurs";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.DarkCyan;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.CadetBlue;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Imprint MT Shadow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.DarkCyan;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.MediumSeaGreen;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.DarkSlateGray;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.codeVendDataGridViewTextBoxColumn,
            this.nomVendDataGridViewTextBoxColumn,
            this.postnomVendDataGridViewTextBoxColumn,
            this.prenomVendDataGridViewTextBoxColumn,
            this.motDePasseDataGridViewTextBoxColumn,
            this.sexeVendDataGridViewTextBoxColumn,
            this.etatCiVendDataGridViewTextBoxColumn,
            this.adresseVendDataGridViewTextBoxColumn,
            this.telVendDataGridViewTextBoxColumn,
            this.emailVendDataGridViewTextBoxColumn,
            this.dateAdVendDataGridViewTextBoxColumn,
            this.imageVendDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.vENDEURSBindingSource;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.MediumSpringGreen;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Rockwell", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(90)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.PowderBlue;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Indigo;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.GridColor = System.Drawing.Color.DarkSeaGreen;
            this.dataGridView1.Location = new System.Drawing.Point(0, 66);
            this.dataGridView1.Name = "dataGridView1";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Rockwell", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.DarkCyan;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Honeydew;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView1.Size = new System.Drawing.Size(1086, 492);
            this.dataGridView1.TabIndex = 6;

            // 
            // vENDEURSBindingSource
            // 
            this.vENDEURSBindingSource.DataMember = "VENDEURS";

            // 
            // codeVendDataGridViewTextBoxColumn
            // 
            this.codeVendDataGridViewTextBoxColumn.DataPropertyName = "CodeVend";
            this.codeVendDataGridViewTextBoxColumn.HeaderText = "CodeVend";
            this.codeVendDataGridViewTextBoxColumn.Name = "codeVendDataGridViewTextBoxColumn";
            this.codeVendDataGridViewTextBoxColumn.Width = 81;
            // 
            // nomVendDataGridViewTextBoxColumn
            // 
            this.nomVendDataGridViewTextBoxColumn.DataPropertyName = "NomVend";
            this.nomVendDataGridViewTextBoxColumn.HeaderText = "NomVend";
            this.nomVendDataGridViewTextBoxColumn.Name = "nomVendDataGridViewTextBoxColumn";
            this.nomVendDataGridViewTextBoxColumn.Width = 170;
            // 
            // postnomVendDataGridViewTextBoxColumn
            // 
            this.postnomVendDataGridViewTextBoxColumn.DataPropertyName = "PostnomVend";
            this.postnomVendDataGridViewTextBoxColumn.HeaderText = "Postnom";
            this.postnomVendDataGridViewTextBoxColumn.Name = "postnomVendDataGridViewTextBoxColumn";
            this.postnomVendDataGridViewTextBoxColumn.Width = 140;
            // 
            // prenomVendDataGridViewTextBoxColumn
            // 
            this.prenomVendDataGridViewTextBoxColumn.DataPropertyName = "PrenomVend";
            this.prenomVendDataGridViewTextBoxColumn.HeaderText = "Prenom";
            this.prenomVendDataGridViewTextBoxColumn.Name = "prenomVendDataGridViewTextBoxColumn";
            this.prenomVendDataGridViewTextBoxColumn.Width = 110;
            // 
            // motDePasseDataGridViewTextBoxColumn
            // 
            this.motDePasseDataGridViewTextBoxColumn.DataPropertyName = "Mot_De_Passe";
            this.motDePasseDataGridViewTextBoxColumn.HeaderText = "Password";
            this.motDePasseDataGridViewTextBoxColumn.Name = "motDePasseDataGridViewTextBoxColumn";
            this.motDePasseDataGridViewTextBoxColumn.Width = 105;
            // 
            // sexeVendDataGridViewTextBoxColumn
            // 
            this.sexeVendDataGridViewTextBoxColumn.DataPropertyName = "SexeVend";
            this.sexeVendDataGridViewTextBoxColumn.HeaderText = "SexeVend";
            this.sexeVendDataGridViewTextBoxColumn.Name = "sexeVendDataGridViewTextBoxColumn";
            // 
            // etatCiVendDataGridViewTextBoxColumn
            // 
            this.etatCiVendDataGridViewTextBoxColumn.DataPropertyName = "EtatCiVend";
            this.etatCiVendDataGridViewTextBoxColumn.HeaderText = "EtatCiVend";
            this.etatCiVendDataGridViewTextBoxColumn.Name = "etatCiVendDataGridViewTextBoxColumn";
            this.etatCiVendDataGridViewTextBoxColumn.Width = 130;
            // 
            // adresseVendDataGridViewTextBoxColumn
            // 
            this.adresseVendDataGridViewTextBoxColumn.DataPropertyName = "AdresseVend";
            this.adresseVendDataGridViewTextBoxColumn.HeaderText = "Adresse";
            this.adresseVendDataGridViewTextBoxColumn.Name = "adresseVendDataGridViewTextBoxColumn";
            this.adresseVendDataGridViewTextBoxColumn.Width = 170;
            // 
            // telVendDataGridViewTextBoxColumn
            // 
            this.telVendDataGridViewTextBoxColumn.DataPropertyName = "TelVend";
            this.telVendDataGridViewTextBoxColumn.HeaderText = "TelVend";
            this.telVendDataGridViewTextBoxColumn.Name = "telVendDataGridViewTextBoxColumn";
            this.telVendDataGridViewTextBoxColumn.Width = 150;
            // 
            // emailVendDataGridViewTextBoxColumn
            // 
            this.emailVendDataGridViewTextBoxColumn.DataPropertyName = "EmailVend";
            this.emailVendDataGridViewTextBoxColumn.HeaderText = "EmailVend";
            this.emailVendDataGridViewTextBoxColumn.Name = "emailVendDataGridViewTextBoxColumn";
            this.emailVendDataGridViewTextBoxColumn.Width = 120;
            // 
            // dateAdVendDataGridViewTextBoxColumn
            // 
            this.dateAdVendDataGridViewTextBoxColumn.DataPropertyName = "DateAdVend";
            this.dateAdVendDataGridViewTextBoxColumn.HeaderText = "DateAdhesion";
            this.dateAdVendDataGridViewTextBoxColumn.Name = "dateAdVendDataGridViewTextBoxColumn";
            this.dateAdVendDataGridViewTextBoxColumn.Width = 170;
            // 
            // imageVendDataGridViewTextBoxColumn
            // 
            this.imageVendDataGridViewTextBoxColumn.DataPropertyName = "Image_Vend";
            this.imageVendDataGridViewTextBoxColumn.HeaderText = "Image_Vend";
            this.imageVendDataGridViewTextBoxColumn.Name = "imageVendDataGridViewTextBoxColumn";
            this.imageVendDataGridViewTextBoxColumn.Width = 170;
            // 
            // Rapport_Vendeur
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSeaGreen;
            this.ClientSize = new System.Drawing.Size(1087, 557);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label2);
            this.Font = new System.Drawing.Font("Rockwell", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(90)))));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximumSize = new System.Drawing.Size(1103, 596);
            this.Name = "Rapport_Vendeur";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Rapport_Vendeur";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vENDEURSBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.BindingSource vENDEURSBindingSource;
        private System.Windows.Forms.DataGridViewTextBoxColumn codeVendDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nomVendDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn postnomVendDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn prenomVendDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn motDePasseDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn sexeVendDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn etatCiVendDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn adresseVendDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn telVendDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn emailVendDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dateAdVendDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn imageVendDataGridViewTextBoxColumn;
    }
}