namespace Mson_MIK_MLS
{
    partial class rapportVentes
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
            this.vENTESBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.vENTESBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.codeVenteDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nOMVendDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.codeCliDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nomCliDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.telCliDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.adresseCliDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nomPieceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.catPieceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.stockPieceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.prixUnitDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.quantCommandDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pTDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rEMDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tVADataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nAPDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dateVenteDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.imagePieceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vENTESBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vENTESBindingSource1)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe Marker", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Azure;
            this.label2.Location = new System.Drawing.Point(441, 9);
            this.label2.MaximumSize = new System.Drawing.Size(1103, 596);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(257, 38);
            this.label2.TabIndex = 2;
            this.label2.Text = "Rapport des Ventes";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.DarkCyan;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.CadetBlue;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Rockwell", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.DarkCyan;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.MediumSeaGreen;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.DarkSlateGray;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.codeVenteDataGridViewTextBoxColumn,
            this.nOMVendDataGridViewTextBoxColumn,
            this.codeCliDataGridViewTextBoxColumn,
            this.nomCliDataGridViewTextBoxColumn,
            this.telCliDataGridViewTextBoxColumn,
            this.adresseCliDataGridViewTextBoxColumn,
            this.nomPieceDataGridViewTextBoxColumn,
            this.catPieceDataGridViewTextBoxColumn,
            this.stockPieceDataGridViewTextBoxColumn,
            this.prixUnitDataGridViewTextBoxColumn,
            this.quantCommandDataGridViewTextBoxColumn,
            this.pTDataGridViewTextBoxColumn,
            this.rEMDataGridViewTextBoxColumn,
            this.tVADataGridViewTextBoxColumn,
            this.nAPDataGridViewTextBoxColumn,
            this.dateVenteDataGridViewTextBoxColumn,
            this.imagePieceDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.vENTESBindingSource1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.MediumSpringGreen;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Rockwell", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(60)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.PowderBlue;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Indigo;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.GridColor = System.Drawing.Color.DarkSeaGreen;
            this.dataGridView1.Location = new System.Drawing.Point(2, 66);
            this.dataGridView1.Name = "dataGridView1";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Rockwell", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.DarkCyan;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Honeydew;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView1.Size = new System.Drawing.Size(1083, 491);
            this.dataGridView1.TabIndex = 6;

            // 
            // vENTESBindingSource
            // 
            this.vENTESBindingSource.DataMember = "VENTES";
            // 
            // vENTESBindingSource1
            // 
            this.vENTESBindingSource1.DataMember = "VENTES";
            // 
            // codeVenteDataGridViewTextBoxColumn
            // 
            this.codeVenteDataGridViewTextBoxColumn.DataPropertyName = "Code_Vente";
            this.codeVenteDataGridViewTextBoxColumn.HeaderText = "Code_Vente";
            this.codeVenteDataGridViewTextBoxColumn.Name = "codeVenteDataGridViewTextBoxColumn";
            this.codeVenteDataGridViewTextBoxColumn.Width = 90;
            // 
            // nOMVendDataGridViewTextBoxColumn
            // 
            this.nOMVendDataGridViewTextBoxColumn.DataPropertyName = "NOM_Vend";
            this.nOMVendDataGridViewTextBoxColumn.HeaderText = "NOM_Vendeur";
            this.nOMVendDataGridViewTextBoxColumn.Name = "nOMVendDataGridViewTextBoxColumn";
            this.nOMVendDataGridViewTextBoxColumn.Width = 170;
            // 
            // codeCliDataGridViewTextBoxColumn
            // 
            this.codeCliDataGridViewTextBoxColumn.DataPropertyName = "Code_Cli";
            this.codeCliDataGridViewTextBoxColumn.HeaderText = "Code_Cli";
            this.codeCliDataGridViewTextBoxColumn.Name = "codeCliDataGridViewTextBoxColumn";
            this.codeCliDataGridViewTextBoxColumn.Width = 85;
            // 
            // nomCliDataGridViewTextBoxColumn
            // 
            this.nomCliDataGridViewTextBoxColumn.DataPropertyName = "Nom_Cli";
            this.nomCliDataGridViewTextBoxColumn.HeaderText = "Nom_Client";
            this.nomCliDataGridViewTextBoxColumn.Name = "nomCliDataGridViewTextBoxColumn";
            this.nomCliDataGridViewTextBoxColumn.Width = 180;
            // 
            // telCliDataGridViewTextBoxColumn
            // 
            this.telCliDataGridViewTextBoxColumn.DataPropertyName = "Tel_Cli";
            this.telCliDataGridViewTextBoxColumn.HeaderText = "Tel_Client";
            this.telCliDataGridViewTextBoxColumn.Name = "telCliDataGridViewTextBoxColumn";
            this.telCliDataGridViewTextBoxColumn.Width = 155;
            // 
            // adresseCliDataGridViewTextBoxColumn
            // 
            this.adresseCliDataGridViewTextBoxColumn.DataPropertyName = "Adresse_Cli";
            this.adresseCliDataGridViewTextBoxColumn.HeaderText = "Adresse_Cli";
            this.adresseCliDataGridViewTextBoxColumn.Name = "adresseCliDataGridViewTextBoxColumn";
            this.adresseCliDataGridViewTextBoxColumn.Width = 200;
            // 
            // nomPieceDataGridViewTextBoxColumn
            // 
            this.nomPieceDataGridViewTextBoxColumn.DataPropertyName = "Nom_Piece";
            this.nomPieceDataGridViewTextBoxColumn.HeaderText = "Nom_Piece";
            this.nomPieceDataGridViewTextBoxColumn.Name = "nomPieceDataGridViewTextBoxColumn";
            this.nomPieceDataGridViewTextBoxColumn.Width = 170;
            // 
            // catPieceDataGridViewTextBoxColumn
            // 
            this.catPieceDataGridViewTextBoxColumn.DataPropertyName = "Cat_Piece";
            this.catPieceDataGridViewTextBoxColumn.HeaderText = "Cat_Piece";
            this.catPieceDataGridViewTextBoxColumn.Name = "catPieceDataGridViewTextBoxColumn";
            // 
            // stockPieceDataGridViewTextBoxColumn
            // 
            this.stockPieceDataGridViewTextBoxColumn.DataPropertyName = "Stock_Piece";
            this.stockPieceDataGridViewTextBoxColumn.HeaderText = "Stock_Piec";
            this.stockPieceDataGridViewTextBoxColumn.Name = "stockPieceDataGridViewTextBoxColumn";
            // 
            // prixUnitDataGridViewTextBoxColumn
            // 
            this.prixUnitDataGridViewTextBoxColumn.DataPropertyName = "Prix_Unit";
            this.prixUnitDataGridViewTextBoxColumn.HeaderText = "Prix_Unit";
            this.prixUnitDataGridViewTextBoxColumn.Name = "prixUnitDataGridViewTextBoxColumn";
            // 
            // quantCommandDataGridViewTextBoxColumn
            // 
            this.quantCommandDataGridViewTextBoxColumn.DataPropertyName = "Quant_Command";
            this.quantCommandDataGridViewTextBoxColumn.HeaderText = "QteComd.";
            this.quantCommandDataGridViewTextBoxColumn.Name = "quantCommandDataGridViewTextBoxColumn";
            this.quantCommandDataGridViewTextBoxColumn.Width = 75;
            // 
            // pTDataGridViewTextBoxColumn
            // 
            this.pTDataGridViewTextBoxColumn.DataPropertyName = "PT";
            this.pTDataGridViewTextBoxColumn.HeaderText = "PT";
            this.pTDataGridViewTextBoxColumn.Name = "pTDataGridViewTextBoxColumn";
            // 
            // rEMDataGridViewTextBoxColumn
            // 
            this.rEMDataGridViewTextBoxColumn.DataPropertyName = "REM";
            this.rEMDataGridViewTextBoxColumn.HeaderText = "REM";
            this.rEMDataGridViewTextBoxColumn.Name = "rEMDataGridViewTextBoxColumn";
            // 
            // tVADataGridViewTextBoxColumn
            // 
            this.tVADataGridViewTextBoxColumn.DataPropertyName = "TVA";
            this.tVADataGridViewTextBoxColumn.HeaderText = "TVA";
            this.tVADataGridViewTextBoxColumn.Name = "tVADataGridViewTextBoxColumn";
            // 
            // nAPDataGridViewTextBoxColumn
            // 
            this.nAPDataGridViewTextBoxColumn.DataPropertyName = "NAP";
            this.nAPDataGridViewTextBoxColumn.HeaderText = "NAP";
            this.nAPDataGridViewTextBoxColumn.Name = "nAPDataGridViewTextBoxColumn";
            // 
            // dateVenteDataGridViewTextBoxColumn
            // 
            this.dateVenteDataGridViewTextBoxColumn.DataPropertyName = "Date_Vente";
            this.dateVenteDataGridViewTextBoxColumn.HeaderText = "Date_Vente";
            this.dateVenteDataGridViewTextBoxColumn.Name = "dateVenteDataGridViewTextBoxColumn";
            this.dateVenteDataGridViewTextBoxColumn.Width = 130;
            // 
            // imagePieceDataGridViewTextBoxColumn
            // 
            this.imagePieceDataGridViewTextBoxColumn.DataPropertyName = "Image_Piece";
            this.imagePieceDataGridViewTextBoxColumn.HeaderText = "Image_Piece";
            this.imagePieceDataGridViewTextBoxColumn.Name = "imagePieceDataGridViewTextBoxColumn";
            this.imagePieceDataGridViewTextBoxColumn.Width = 140;
            // 
            // rapportVentes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSeaGreen;
            this.ClientSize = new System.Drawing.Size(1087, 557);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label2);
            this.Font = new System.Drawing.Font("Rockwell", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(60)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimumSize = new System.Drawing.Size(1103, 596);
            this.Name = "rapportVentes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "rapportVentes";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vENTESBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vENTESBindingSource1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.BindingSource vENTESBindingSource;
        private System.Windows.Forms.BindingSource vENTESBindingSource1;
        private System.Windows.Forms.DataGridViewTextBoxColumn codeVenteDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nOMVendDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn codeCliDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nomCliDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn telCliDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn adresseCliDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nomPieceDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn catPieceDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn stockPieceDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn prixUnitDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn quantCommandDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn pTDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn rEMDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tVADataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nAPDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dateVenteDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn imagePieceDataGridViewTextBoxColumn;
    }
}