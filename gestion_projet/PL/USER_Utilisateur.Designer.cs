namespace gestion_projet.PL
{
    partial class USER_Utilisateur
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
            this.dvgutilisateur = new Guna.UI.WinForms.GunaDataGridView();
            this.Column14 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Column9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column13 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtrecherche = new Guna.UI.WinForms.GunaTextBox();
            this.comborecherche = new System.Windows.Forms.ComboBox();
            this.gunaPanel1 = new Guna.UI.WinForms.GunaPanel();
            this.pnlBut = new System.Windows.Forms.Panel();
            this.btnmodifierutilisateur = new Guna.UI.WinForms.GunaButton();
            this.btnsupprimerutilisateur = new Guna.UI.WinForms.GunaButton();
            this.btnutilisateur = new Guna.UI.WinForms.GunaButton();
            this.gunaLabel1 = new Guna.UI.WinForms.GunaLabel();
            ((System.ComponentModel.ISupportInitialize)(this.dvgutilisateur)).BeginInit();
            this.SuspendLayout();
            // 
            // dvgutilisateur
            // 
            this.dvgutilisateur.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(224)))), ((int)(((byte)(244)))));
            this.dvgutilisateur.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dvgutilisateur.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dvgutilisateur.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dvgutilisateur.BackgroundColor = System.Drawing.Color.White;
            this.dvgutilisateur.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dvgutilisateur.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dvgutilisateur.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dvgutilisateur.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dvgutilisateur.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column14,
            this.Column9,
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
            this.dvgutilisateur.DefaultCellStyle = dataGridViewCellStyle3;
            this.dvgutilisateur.EnableHeadersVisualStyles = false;
            this.dvgutilisateur.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(220)))), ((int)(((byte)(242)))));
            this.dvgutilisateur.Location = new System.Drawing.Point(3, 36);
            this.dvgutilisateur.Name = "dvgutilisateur";
            this.dvgutilisateur.RowHeadersVisible = false;
            this.dvgutilisateur.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dvgutilisateur.Size = new System.Drawing.Size(1109, 590);
            this.dvgutilisateur.TabIndex = 39;
            this.dvgutilisateur.Theme = Guna.UI.WinForms.GunaDataGridViewPresetThemes.FeterRiver;
            this.dvgutilisateur.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(224)))), ((int)(((byte)(244)))));
            this.dvgutilisateur.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dvgutilisateur.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dvgutilisateur.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dvgutilisateur.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dvgutilisateur.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dvgutilisateur.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(220)))), ((int)(((byte)(242)))));
            this.dvgutilisateur.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.dvgutilisateur.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dvgutilisateur.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dvgutilisateur.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dvgutilisateur.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dvgutilisateur.ThemeStyle.HeaderStyle.Height = 23;
            this.dvgutilisateur.ThemeStyle.ReadOnly = false;
            this.dvgutilisateur.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(234)))), ((int)(((byte)(247)))));
            this.dvgutilisateur.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dvgutilisateur.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dvgutilisateur.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.Black;
            this.dvgutilisateur.ThemeStyle.RowsStyle.Height = 22;
            this.dvgutilisateur.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(186)))), ((int)(((byte)(231)))));
            this.dvgutilisateur.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.Black;
            // 
            // Column14
            // 
            this.Column14.HeaderText = "Select";
            this.Column14.Name = "Column14";
            this.Column14.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Column14.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // Column9
            // 
            this.Column9.HeaderText = "Nom et Prenom";
            this.Column9.Name = "Column9";
            // 
            // Column11
            // 
            this.Column11.HeaderText = "Adresse";
            this.Column11.Name = "Column11";
            // 
            // Column12
            // 
            this.Column12.HeaderText = "Telephone";
            this.Column12.Name = "Column12";
            // 
            // Column13
            // 
            this.Column13.HeaderText = "Type Utlisateur";
            this.Column13.Name = "Column13";
            // 
            // txtrecherche
            // 
            this.txtrecherche.BackColor = System.Drawing.Color.Transparent;
            this.txtrecherche.BaseColor = System.Drawing.Color.White;
            this.txtrecherche.BorderColor = System.Drawing.Color.Silver;
            this.txtrecherche.BorderSize = 1;
            this.txtrecherche.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtrecherche.FocusedBaseColor = System.Drawing.Color.White;
            this.txtrecherche.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtrecherche.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.txtrecherche.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtrecherche.ForeColor = System.Drawing.Color.Silver;
            this.txtrecherche.Location = new System.Drawing.Point(504, 2);
            this.txtrecherche.Name = "txtrecherche";
            this.txtrecherche.PasswordChar = '\0';
            this.txtrecherche.Radius = 10;
            this.txtrecherche.SelectedText = "";
            this.txtrecherche.Size = new System.Drawing.Size(250, 28);
            this.txtrecherche.TabIndex = 44;
            this.txtrecherche.Text = "Recherche";
            this.txtrecherche.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // comborecherche
            // 
            this.comborecherche.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comborecherche.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comborecherche.FormattingEnabled = true;
            this.comborecherche.Items.AddRange(new object[] {
            "Nom",
            "Prenom",
            "Telephone",
            "Email",
            "Ville",
            "Pays"});
            this.comborecherche.Location = new System.Drawing.Point(196, 4);
            this.comborecherche.Name = "comborecherche";
            this.comborecherche.Size = new System.Drawing.Size(278, 26);
            this.comborecherche.TabIndex = 40;
            // 
            // gunaPanel1
            // 
            this.gunaPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gunaPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(85)))), ((int)(((byte)(0)))));
            this.gunaPanel1.Location = new System.Drawing.Point(3, 36);
            this.gunaPanel1.Name = "gunaPanel1";
            this.gunaPanel1.Size = new System.Drawing.Size(1109, 2);
            this.gunaPanel1.TabIndex = 45;
            // 
            // pnlBut
            // 
            this.pnlBut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(85)))), ((int)(((byte)(0)))));
            this.pnlBut.Location = new System.Drawing.Point(3, 36);
            this.pnlBut.Name = "pnlBut";
            this.pnlBut.Size = new System.Drawing.Size(2, 590);
            this.pnlBut.TabIndex = 46;
            // 
            // btnmodifierutilisateur
            // 
            this.btnmodifierutilisateur.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnmodifierutilisateur.AnimationHoverSpeed = 0.07F;
            this.btnmodifierutilisateur.AnimationSpeed = 0.03F;
            this.btnmodifierutilisateur.BackColor = System.Drawing.Color.Transparent;
            this.btnmodifierutilisateur.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnmodifierutilisateur.BorderColor = System.Drawing.Color.Black;
            this.btnmodifierutilisateur.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnmodifierutilisateur.FocusedColor = System.Drawing.Color.Empty;
            this.btnmodifierutilisateur.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnmodifierutilisateur.ForeColor = System.Drawing.Color.White;
            this.btnmodifierutilisateur.Image = global::gestion_projet.Properties.Resources.modifier;
            this.btnmodifierutilisateur.ImageSize = new System.Drawing.Size(15, 15);
            this.btnmodifierutilisateur.Location = new System.Drawing.Point(896, 3);
            this.btnmodifierutilisateur.Name = "btnmodifierutilisateur";
            this.btnmodifierutilisateur.OnHoverBaseColor = System.Drawing.Color.Green;
            this.btnmodifierutilisateur.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnmodifierutilisateur.OnHoverForeColor = System.Drawing.Color.White;
            this.btnmodifierutilisateur.OnHoverImage = null;
            this.btnmodifierutilisateur.OnPressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnmodifierutilisateur.OnPressedDepth = 60;
            this.btnmodifierutilisateur.Radius = 10;
            this.btnmodifierutilisateur.Size = new System.Drawing.Size(95, 27);
            this.btnmodifierutilisateur.TabIndex = 43;
            this.btnmodifierutilisateur.Text = "Modifier";
            // 
            // btnsupprimerutilisateur
            // 
            this.btnsupprimerutilisateur.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnsupprimerutilisateur.AnimationHoverSpeed = 0.07F;
            this.btnsupprimerutilisateur.AnimationSpeed = 0.03F;
            this.btnsupprimerutilisateur.BackColor = System.Drawing.Color.Transparent;
            this.btnsupprimerutilisateur.BaseColor = System.Drawing.Color.Maroon;
            this.btnsupprimerutilisateur.BorderColor = System.Drawing.Color.Black;
            this.btnsupprimerutilisateur.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnsupprimerutilisateur.FocusedColor = System.Drawing.Color.Empty;
            this.btnsupprimerutilisateur.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsupprimerutilisateur.ForeColor = System.Drawing.Color.White;
            this.btnsupprimerutilisateur.Image = global::gestion_projet.Properties.Resources.supprimerClient;
            this.btnsupprimerutilisateur.ImageSize = new System.Drawing.Size(15, 15);
            this.btnsupprimerutilisateur.Location = new System.Drawing.Point(1017, 3);
            this.btnsupprimerutilisateur.Name = "btnsupprimerutilisateur";
            this.btnsupprimerutilisateur.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnsupprimerutilisateur.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnsupprimerutilisateur.OnHoverForeColor = System.Drawing.Color.White;
            this.btnsupprimerutilisateur.OnHoverImage = null;
            this.btnsupprimerutilisateur.OnPressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnsupprimerutilisateur.OnPressedDepth = 60;
            this.btnsupprimerutilisateur.Radius = 10;
            this.btnsupprimerutilisateur.Size = new System.Drawing.Size(95, 27);
            this.btnsupprimerutilisateur.TabIndex = 42;
            this.btnsupprimerutilisateur.Text = "Supprimer";
            // 
            // btnutilisateur
            // 
            this.btnutilisateur.AnimationHoverSpeed = 0.07F;
            this.btnutilisateur.AnimationSpeed = 0.03F;
            this.btnutilisateur.BackColor = System.Drawing.Color.Transparent;
            this.btnutilisateur.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(48)))), ((int)(((byte)(78)))));
            this.btnutilisateur.BorderColor = System.Drawing.Color.Black;
            this.btnutilisateur.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnutilisateur.FocusedColor = System.Drawing.Color.Empty;
            this.btnutilisateur.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnutilisateur.ForeColor = System.Drawing.Color.White;
            this.btnutilisateur.Image = global::gestion_projet.Properties.Resources.ajouterClient2;
            this.btnutilisateur.ImageSize = new System.Drawing.Size(15, 15);
            this.btnutilisateur.Location = new System.Drawing.Point(780, 3);
            this.btnutilisateur.Name = "btnutilisateur";
            this.btnutilisateur.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(25)))), ((int)(((byte)(78)))));
            this.btnutilisateur.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnutilisateur.OnHoverForeColor = System.Drawing.Color.White;
            this.btnutilisateur.OnHoverImage = null;
            this.btnutilisateur.OnPressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.btnutilisateur.OnPressedDepth = 60;
            this.btnutilisateur.Radius = 10;
            this.btnutilisateur.Size = new System.Drawing.Size(90, 27);
            this.btnutilisateur.TabIndex = 41;
            this.btnutilisateur.Text = "Ajouter";
            this.btnutilisateur.Click += new System.EventHandler(this.Btnutilisateur_Click);
            // 
            // gunaLabel1
            // 
            this.gunaLabel1.AutoSize = true;
            this.gunaLabel1.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gunaLabel1.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.gunaLabel1.Location = new System.Drawing.Point(3, 9);
            this.gunaLabel1.Name = "gunaLabel1";
            this.gunaLabel1.Size = new System.Drawing.Size(160, 21);
            this.gunaLabel1.TabIndex = 50;
            this.gunaLabel1.Text = "Liste des utilisateurs";
            // 
            // USER_Utilisateur
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gunaLabel1);
            this.Controls.Add(this.pnlBut);
            this.Controls.Add(this.gunaPanel1);
            this.Controls.Add(this.txtrecherche);
            this.Controls.Add(this.btnmodifierutilisateur);
            this.Controls.Add(this.btnsupprimerutilisateur);
            this.Controls.Add(this.btnutilisateur);
            this.Controls.Add(this.comborecherche);
            this.Controls.Add(this.dvgutilisateur);
            this.Name = "USER_Utilisateur";
            this.Size = new System.Drawing.Size(1115, 640);
            this.Load += new System.EventHandler(this.USER_Utilisateur_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dvgutilisateur)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public Guna.UI.WinForms.GunaDataGridView dvgutilisateur;
        private Guna.UI.WinForms.GunaTextBox txtrecherche;
        private Guna.UI.WinForms.GunaButton btnmodifierutilisateur;
        private Guna.UI.WinForms.GunaButton btnsupprimerutilisateur;
        private Guna.UI.WinForms.GunaButton btnutilisateur;
        private System.Windows.Forms.ComboBox comborecherche;
        private Guna.UI.WinForms.GunaPanel gunaPanel1;
        private System.Windows.Forms.Panel pnlBut;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Column14;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column9;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column11;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column12;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column13;
        private Guna.UI.WinForms.GunaLabel gunaLabel1;
    }
}
