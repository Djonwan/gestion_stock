namespace gestion_projet.PL
{
    partial class User_Liste_Commande
    {
        /// <summary> 
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur de composants

        /// <summary> 
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas 
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dateD = new System.Windows.Forms.DateTimePicker();
            this.dateF = new System.Windows.Forms.DateTimePicker();
            this.gunaLabel1 = new Guna.UI.WinForms.GunaLabel();
            this.gunaLabel2 = new Guna.UI.WinForms.GunaLabel();
            this.btnRecherche = new Guna.UI.WinForms.GunaCircleButton();
            this.btnimprimerTout = new Guna.UI.WinForms.GunaButton();
            this.btnajouteproduit = new Guna.UI.WinForms.GunaButton();
            this.gunaPanel1 = new Guna.UI.WinForms.GunaPanel();
            this.dvglistecommande = new Guna.UI.WinForms.GunaDataGridView();
            this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column13 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gunaPanel2 = new Guna.UI.WinForms.GunaPanel();
            this.gunaPanel3 = new Guna.UI.WinForms.GunaPanel();
            this.gunaLabel3 = new Guna.UI.WinForms.GunaLabel();
            this.gunaPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dvglistecommande)).BeginInit();
            this.SuspendLayout();
            // 
            // dateD
            // 
            this.dateD.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateD.Location = new System.Drawing.Point(91, 5);
            this.dateD.Name = "dateD";
            this.dateD.Size = new System.Drawing.Size(215, 21);
            this.dateD.TabIndex = 12;
            // 
            // dateF
            // 
            this.dateF.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateF.Location = new System.Drawing.Point(371, 4);
            this.dateF.Name = "dateF";
            this.dateF.Size = new System.Drawing.Size(222, 21);
            this.dateF.TabIndex = 14;
            // 
            // gunaLabel1
            // 
            this.gunaLabel1.AutoSize = true;
            this.gunaLabel1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gunaLabel1.Location = new System.Drawing.Point(12, 6);
            this.gunaLabel1.Name = "gunaLabel1";
            this.gunaLabel1.Size = new System.Drawing.Size(73, 17);
            this.gunaLabel1.TabIndex = 43;
            this.gunaLabel1.Text = "Date debut";
            // 
            // gunaLabel2
            // 
            this.gunaLabel2.AutoSize = true;
            this.gunaLabel2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gunaLabel2.ForeColor = System.Drawing.Color.Green;
            this.gunaLabel2.Location = new System.Drawing.Point(312, 8);
            this.gunaLabel2.Name = "gunaLabel2";
            this.gunaLabel2.Size = new System.Drawing.Size(53, 17);
            this.gunaLabel2.TabIndex = 44;
            this.gunaLabel2.Text = "Date fin";
            // 
            // btnRecherche
            // 
            this.btnRecherche.AnimationHoverSpeed = 0.07F;
            this.btnRecherche.AnimationSpeed = 0.03F;
            this.btnRecherche.BaseColor = System.Drawing.Color.White;
            this.btnRecherche.BorderColor = System.Drawing.Color.Black;
            this.btnRecherche.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnRecherche.FocusedColor = System.Drawing.Color.Empty;
            this.btnRecherche.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnRecherche.ForeColor = System.Drawing.Color.White;
            this.btnRecherche.Image = global::gestion_projet.Properties.Resources.loupe_1_1;
            this.btnRecherche.ImageSize = new System.Drawing.Size(30, 30);
            this.btnRecherche.Location = new System.Drawing.Point(616, 6);
            this.btnRecherche.Name = "btnRecherche";
            this.btnRecherche.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.btnRecherche.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnRecherche.OnHoverForeColor = System.Drawing.Color.White;
            this.btnRecherche.OnHoverImage = null;
            this.btnRecherche.OnPressedColor = System.Drawing.Color.Black;
            this.btnRecherche.Size = new System.Drawing.Size(20, 20);
            this.btnRecherche.TabIndex = 46;
            this.btnRecherche.Click += new System.EventHandler(this.BtnRecherche_Click);
            // 
            // btnimprimerTout
            // 
            this.btnimprimerTout.AnimationHoverSpeed = 0.07F;
            this.btnimprimerTout.AnimationSpeed = 0.03F;
            this.btnimprimerTout.BackColor = System.Drawing.Color.Transparent;
            this.btnimprimerTout.BaseColor = System.Drawing.Color.Teal;
            this.btnimprimerTout.BorderColor = System.Drawing.Color.Black;
            this.btnimprimerTout.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnimprimerTout.FocusedColor = System.Drawing.Color.Empty;
            this.btnimprimerTout.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnimprimerTout.ForeColor = System.Drawing.Color.White;
            this.btnimprimerTout.Image = global::gestion_projet.Properties.Resources.printer2;
            this.btnimprimerTout.ImageSize = new System.Drawing.Size(15, 15);
            this.btnimprimerTout.Location = new System.Drawing.Point(1024, 6);
            this.btnimprimerTout.Name = "btnimprimerTout";
            this.btnimprimerTout.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.btnimprimerTout.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnimprimerTout.OnHoverForeColor = System.Drawing.Color.White;
            this.btnimprimerTout.OnHoverImage = null;
            this.btnimprimerTout.OnPressedColor = System.Drawing.Color.Black;
            this.btnimprimerTout.Radius = 10;
            this.btnimprimerTout.Size = new System.Drawing.Size(88, 27);
            this.btnimprimerTout.TabIndex = 42;
            this.btnimprimerTout.Text = "Imprimer";
            this.btnimprimerTout.Click += new System.EventHandler(this.BtnimprimerTout_Click_1);
            // 
            // btnajouteproduit
            // 
            this.btnajouteproduit.AnimationHoverSpeed = 0.07F;
            this.btnajouteproduit.AnimationSpeed = 0.03F;
            this.btnajouteproduit.BackColor = System.Drawing.Color.Transparent;
            this.btnajouteproduit.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(48)))), ((int)(((byte)(78)))));
            this.btnajouteproduit.BorderColor = System.Drawing.Color.Black;
            this.btnajouteproduit.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnajouteproduit.FocusedColor = System.Drawing.Color.Empty;
            this.btnajouteproduit.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnajouteproduit.ForeColor = System.Drawing.Color.White;
            this.btnajouteproduit.Image = global::gestion_projet.Properties.Resources.ajouterClient2;
            this.btnajouteproduit.ImageSize = new System.Drawing.Size(15, 15);
            this.btnajouteproduit.Location = new System.Drawing.Point(909, 6);
            this.btnajouteproduit.Name = "btnajouteproduit";
            this.btnajouteproduit.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(25)))), ((int)(((byte)(78)))));
            this.btnajouteproduit.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnajouteproduit.OnHoverForeColor = System.Drawing.Color.White;
            this.btnajouteproduit.OnHoverImage = null;
            this.btnajouteproduit.OnPressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.btnajouteproduit.OnPressedDepth = 60;
            this.btnajouteproduit.Radius = 10;
            this.btnajouteproduit.Size = new System.Drawing.Size(87, 27);
            this.btnajouteproduit.TabIndex = 33;
            this.btnajouteproduit.Text = "Ajouter";
            this.btnajouteproduit.Click += new System.EventHandler(this.Btnajouteproduit_Click_1);
            // 
            // gunaPanel1
            // 
            this.gunaPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.gunaPanel1.Controls.Add(this.dateD);
            this.gunaPanel1.Controls.Add(this.btnRecherche);
            this.gunaPanel1.Controls.Add(this.dateF);
            this.gunaPanel1.Controls.Add(this.gunaLabel1);
            this.gunaPanel1.Controls.Add(this.gunaLabel2);
            this.gunaPanel1.Location = new System.Drawing.Point(216, 6);
            this.gunaPanel1.Name = "gunaPanel1";
            this.gunaPanel1.Size = new System.Drawing.Size(667, 30);
            this.gunaPanel1.TabIndex = 47;
            // 
            // dvglistecommande
            // 
            this.dvglistecommande.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(224)))), ((int)(((byte)(244)))));
            this.dvglistecommande.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dvglistecommande.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dvglistecommande.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dvglistecommande.BackgroundColor = System.Drawing.Color.White;
            this.dvglistecommande.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dvglistecommande.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dvglistecommande.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dvglistecommande.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dvglistecommande.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column8,
            this.Column9,
            this.Column10,
            this.Column11,
            this.Column12,
            this.Column13});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(234)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(186)))), ((int)(((byte)(231)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dvglistecommande.DefaultCellStyle = dataGridViewCellStyle3;
            this.dvglistecommande.EnableHeadersVisualStyles = false;
            this.dvglistecommande.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(220)))), ((int)(((byte)(242)))));
            this.dvglistecommande.Location = new System.Drawing.Point(3, 40);
            this.dvglistecommande.Name = "dvglistecommande";
            this.dvglistecommande.RowHeadersVisible = false;
            this.dvglistecommande.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dvglistecommande.Size = new System.Drawing.Size(1109, 589);
            this.dvglistecommande.TabIndex = 48;
            this.dvglistecommande.Theme = Guna.UI.WinForms.GunaDataGridViewPresetThemes.FeterRiver;
            this.dvglistecommande.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(224)))), ((int)(((byte)(244)))));
            this.dvglistecommande.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dvglistecommande.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dvglistecommande.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dvglistecommande.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dvglistecommande.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dvglistecommande.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(220)))), ((int)(((byte)(242)))));
            this.dvglistecommande.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.dvglistecommande.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dvglistecommande.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dvglistecommande.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dvglistecommande.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dvglistecommande.ThemeStyle.HeaderStyle.Height = 23;
            this.dvglistecommande.ThemeStyle.ReadOnly = false;
            this.dvglistecommande.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(234)))), ((int)(((byte)(247)))));
            this.dvglistecommande.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dvglistecommande.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dvglistecommande.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.Black;
            this.dvglistecommande.ThemeStyle.RowsStyle.Height = 22;
            this.dvglistecommande.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(186)))), ((int)(((byte)(231)))));
            this.dvglistecommande.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.Black;
            this.dvglistecommande.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Dvglistecommande_CellContentClick);
            // 
            // Column8
            // 
            this.Column8.HeaderText = "Id";
            this.Column8.Name = "Column8";
            // 
            // Column9
            // 
            this.Column9.HeaderText = "Date";
            this.Column9.Name = "Column9";
            // 
            // Column10
            // 
            this.Column10.HeaderText = "Client";
            this.Column10.Name = "Column10";
            // 
            // Column11
            // 
            this.Column11.HeaderText = "Total HT";
            this.Column11.Name = "Column11";
            // 
            // Column12
            // 
            this.Column12.HeaderText = "TVA%";
            this.Column12.Name = "Column12";
            // 
            // Column13
            // 
            this.Column13.HeaderText = "Total TTC";
            this.Column13.Name = "Column13";
            // 
            // gunaPanel2
            // 
            this.gunaPanel2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gunaPanel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(85)))), ((int)(((byte)(0)))));
            this.gunaPanel2.Location = new System.Drawing.Point(3, 40);
            this.gunaPanel2.Name = "gunaPanel2";
            this.gunaPanel2.Size = new System.Drawing.Size(1109, 2);
            this.gunaPanel2.TabIndex = 49;
            // 
            // gunaPanel3
            // 
            this.gunaPanel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(85)))), ((int)(((byte)(0)))));
            this.gunaPanel3.Location = new System.Drawing.Point(3, 48);
            this.gunaPanel3.Name = "gunaPanel3";
            this.gunaPanel3.Size = new System.Drawing.Size(2, 589);
            this.gunaPanel3.TabIndex = 50;
            this.gunaPanel3.Paint += new System.Windows.Forms.PaintEventHandler(this.GunaPanel3_Paint);
            // 
            // gunaLabel3
            // 
            this.gunaLabel3.AutoSize = true;
            this.gunaLabel3.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gunaLabel3.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.gunaLabel3.Location = new System.Drawing.Point(3, 10);
            this.gunaLabel3.Name = "gunaLabel3";
            this.gunaLabel3.Size = new System.Drawing.Size(172, 21);
            this.gunaLabel3.TabIndex = 51;
            this.gunaLabel3.Text = "Liste des commandes";
            // 
            // User_Liste_Commande
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gunaLabel3);
            this.Controls.Add(this.gunaPanel3);
            this.Controls.Add(this.gunaPanel2);
            this.Controls.Add(this.dvglistecommande);
            this.Controls.Add(this.gunaPanel1);
            this.Controls.Add(this.btnimprimerTout);
            this.Controls.Add(this.btnajouteproduit);
            this.Name = "User_Liste_Commande";
            this.Size = new System.Drawing.Size(1115, 640);
            this.Load += new System.EventHandler(this.User_Liste_Commande_Load);
            this.gunaPanel1.ResumeLayout(false);
            this.gunaPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dvglistecommande)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DateTimePicker dateD;
        private System.Windows.Forms.DateTimePicker dateF;
        private Guna.UI.WinForms.GunaButton btnajouteproduit;
        private Guna.UI.WinForms.GunaButton btnimprimerTout;
        private Guna.UI.WinForms.GunaLabel gunaLabel1;
        private Guna.UI.WinForms.GunaLabel gunaLabel2;
        private Guna.UI.WinForms.GunaCircleButton btnRecherche;
        private Guna.UI.WinForms.GunaPanel gunaPanel1;
        public Guna.UI.WinForms.GunaDataGridView dvglistecommande;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column8;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column9;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column10;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column11;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column12;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column13;
        private Guna.UI.WinForms.GunaPanel gunaPanel2;
        private Guna.UI.WinForms.GunaPanel gunaPanel3;
        private Guna.UI.WinForms.GunaLabel gunaLabel3;
    }
}
