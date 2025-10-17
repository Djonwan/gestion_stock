namespace gestion_projet.PL
{
    partial class User_liste_fournisseur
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
            this.pnlBut = new System.Windows.Forms.Panel();
            this.gunaPanel1 = new Guna.UI.WinForms.GunaPanel();
            this.dvgfournisseur = new Guna.UI.WinForms.GunaDataGridView();
            this.Column14 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtrecherche = new Guna.UI.WinForms.GunaTextBox();
            this.btnmodifierfournisseur = new Guna.UI.WinForms.GunaButton();
            this.btnsupprimerclient = new Guna.UI.WinForms.GunaButton();
            this.btnajouteclient = new Guna.UI.WinForms.GunaButton();
            this.gunaLabel1 = new Guna.UI.WinForms.GunaLabel();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dvgfournisseur)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlBut
            // 
            this.pnlBut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(85)))), ((int)(((byte)(0)))));
            this.pnlBut.Location = new System.Drawing.Point(3, 35);
            this.pnlBut.Name = "pnlBut";
            this.pnlBut.Size = new System.Drawing.Size(2, 588);
            this.pnlBut.TabIndex = 48;
            // 
            // gunaPanel1
            // 
            this.gunaPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gunaPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(85)))), ((int)(((byte)(0)))));
            this.gunaPanel1.Location = new System.Drawing.Point(3, 35);
            this.gunaPanel1.Name = "gunaPanel1";
            this.gunaPanel1.Size = new System.Drawing.Size(1109, 2);
            this.gunaPanel1.TabIndex = 47;
            // 
            // dvgfournisseur
            // 
            this.dvgfournisseur.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(224)))), ((int)(((byte)(244)))));
            this.dvgfournisseur.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dvgfournisseur.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dvgfournisseur.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dvgfournisseur.BackgroundColor = System.Drawing.Color.White;
            this.dvgfournisseur.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dvgfournisseur.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dvgfournisseur.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dvgfournisseur.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dvgfournisseur.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column14,
            this.Column8,
            this.Column9,
            this.Column11,
            this.Column12,
            this.Column1});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(234)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(186)))), ((int)(((byte)(231)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dvgfournisseur.DefaultCellStyle = dataGridViewCellStyle3;
            this.dvgfournisseur.EnableHeadersVisualStyles = false;
            this.dvgfournisseur.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(220)))), ((int)(((byte)(242)))));
            this.dvgfournisseur.Location = new System.Drawing.Point(6, 35);
            this.dvgfournisseur.Name = "dvgfournisseur";
            this.dvgfournisseur.RowHeadersVisible = false;
            this.dvgfournisseur.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dvgfournisseur.Size = new System.Drawing.Size(1106, 591);
            this.dvgfournisseur.TabIndex = 46;
            this.dvgfournisseur.Theme = Guna.UI.WinForms.GunaDataGridViewPresetThemes.FeterRiver;
            this.dvgfournisseur.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(224)))), ((int)(((byte)(244)))));
            this.dvgfournisseur.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dvgfournisseur.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dvgfournisseur.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dvgfournisseur.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dvgfournisseur.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dvgfournisseur.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(220)))), ((int)(((byte)(242)))));
            this.dvgfournisseur.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.dvgfournisseur.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dvgfournisseur.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dvgfournisseur.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dvgfournisseur.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dvgfournisseur.ThemeStyle.HeaderStyle.Height = 23;
            this.dvgfournisseur.ThemeStyle.ReadOnly = false;
            this.dvgfournisseur.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(234)))), ((int)(((byte)(247)))));
            this.dvgfournisseur.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dvgfournisseur.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dvgfournisseur.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.Black;
            this.dvgfournisseur.ThemeStyle.RowsStyle.Height = 22;
            this.dvgfournisseur.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(186)))), ((int)(((byte)(231)))));
            this.dvgfournisseur.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.Black;
            // 
            // Column14
            // 
            this.Column14.HeaderText = "Select";
            this.Column14.Name = "Column14";
            this.Column14.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Column14.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // Column8
            // 
            this.Column8.HeaderText = "Id";
            this.Column8.Name = "Column8";
            // 
            // Column9
            // 
            this.Column9.HeaderText = "Nom";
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
            this.txtrecherche.Location = new System.Drawing.Point(463, 3);
            this.txtrecherche.Name = "txtrecherche";
            this.txtrecherche.PasswordChar = '\0';
            this.txtrecherche.Radius = 10;
            this.txtrecherche.SelectedText = "";
            this.txtrecherche.Size = new System.Drawing.Size(242, 28);
            this.txtrecherche.TabIndex = 45;
            this.txtrecherche.Text = "Recherche";
            this.txtrecherche.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtrecherche.TextChanged += new System.EventHandler(this.Txtrecherche_TextChanged);
            this.txtrecherche.DragEnter += new System.Windows.Forms.DragEventHandler(this.Txtrecherche_DragEnter);
            this.txtrecherche.Enter += new System.EventHandler(this.Txtrecherche_Enter);
            // 
            // btnmodifierfournisseur
            // 
            this.btnmodifierfournisseur.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnmodifierfournisseur.AnimationHoverSpeed = 0.07F;
            this.btnmodifierfournisseur.AnimationSpeed = 0.03F;
            this.btnmodifierfournisseur.BackColor = System.Drawing.Color.Transparent;
            this.btnmodifierfournisseur.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnmodifierfournisseur.BorderColor = System.Drawing.Color.Black;
            this.btnmodifierfournisseur.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnmodifierfournisseur.FocusedColor = System.Drawing.Color.Empty;
            this.btnmodifierfournisseur.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnmodifierfournisseur.ForeColor = System.Drawing.Color.White;
            this.btnmodifierfournisseur.Image = global::gestion_projet.Properties.Resources.modifier;
            this.btnmodifierfournisseur.ImageSize = new System.Drawing.Size(15, 15);
            this.btnmodifierfournisseur.Location = new System.Drawing.Point(891, 3);
            this.btnmodifierfournisseur.Name = "btnmodifierfournisseur";
            this.btnmodifierfournisseur.OnHoverBaseColor = System.Drawing.Color.Green;
            this.btnmodifierfournisseur.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnmodifierfournisseur.OnHoverForeColor = System.Drawing.Color.White;
            this.btnmodifierfournisseur.OnHoverImage = null;
            this.btnmodifierfournisseur.OnPressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnmodifierfournisseur.OnPressedDepth = 60;
            this.btnmodifierfournisseur.Radius = 10;
            this.btnmodifierfournisseur.Size = new System.Drawing.Size(92, 27);
            this.btnmodifierfournisseur.TabIndex = 44;
            this.btnmodifierfournisseur.Text = "Modifier";
            this.btnmodifierfournisseur.Click += new System.EventHandler(this.Btnmodifierfournisseur_Click);
            // 
            // btnsupprimerclient
            // 
            this.btnsupprimerclient.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnsupprimerclient.AnimationHoverSpeed = 0.07F;
            this.btnsupprimerclient.AnimationSpeed = 0.03F;
            this.btnsupprimerclient.BackColor = System.Drawing.Color.Transparent;
            this.btnsupprimerclient.BaseColor = System.Drawing.Color.Maroon;
            this.btnsupprimerclient.BorderColor = System.Drawing.Color.Black;
            this.btnsupprimerclient.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnsupprimerclient.FocusedColor = System.Drawing.Color.Empty;
            this.btnsupprimerclient.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsupprimerclient.ForeColor = System.Drawing.Color.White;
            this.btnsupprimerclient.Image = global::gestion_projet.Properties.Resources.supprimerClient;
            this.btnsupprimerclient.ImageAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btnsupprimerclient.ImageSize = new System.Drawing.Size(15, 15);
            this.btnsupprimerclient.Location = new System.Drawing.Point(1018, 3);
            this.btnsupprimerclient.Name = "btnsupprimerclient";
            this.btnsupprimerclient.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnsupprimerclient.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnsupprimerclient.OnHoverForeColor = System.Drawing.Color.White;
            this.btnsupprimerclient.OnHoverImage = null;
            this.btnsupprimerclient.OnPressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnsupprimerclient.OnPressedDepth = 60;
            this.btnsupprimerclient.Radius = 10;
            this.btnsupprimerclient.Size = new System.Drawing.Size(94, 27);
            this.btnsupprimerclient.TabIndex = 43;
            this.btnsupprimerclient.Text = "Supprimer";
            this.btnsupprimerclient.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btnsupprimerclient.Click += new System.EventHandler(this.Btnsupprimerclient_Click);
            // 
            // btnajouteclient
            // 
            this.btnajouteclient.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnajouteclient.AnimationHoverSpeed = 0.07F;
            this.btnajouteclient.AnimationSpeed = 0.03F;
            this.btnajouteclient.BackColor = System.Drawing.Color.Transparent;
            this.btnajouteclient.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(48)))), ((int)(((byte)(78)))));
            this.btnajouteclient.BorderColor = System.Drawing.Color.Black;
            this.btnajouteclient.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnajouteclient.FocusedColor = System.Drawing.Color.Empty;
            this.btnajouteclient.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnajouteclient.ForeColor = System.Drawing.Color.White;
            this.btnajouteclient.Image = global::gestion_projet.Properties.Resources.ajouterClient2;
            this.btnajouteclient.ImageSize = new System.Drawing.Size(15, 15);
            this.btnajouteclient.Location = new System.Drawing.Point(771, 2);
            this.btnajouteclient.Name = "btnajouteclient";
            this.btnajouteclient.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(25)))), ((int)(((byte)(78)))));
            this.btnajouteclient.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnajouteclient.OnHoverForeColor = System.Drawing.Color.White;
            this.btnajouteclient.OnHoverImage = null;
            this.btnajouteclient.OnPressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.btnajouteclient.OnPressedDepth = 60;
            this.btnajouteclient.Radius = 11;
            this.btnajouteclient.Size = new System.Drawing.Size(87, 27);
            this.btnajouteclient.TabIndex = 42;
            this.btnajouteclient.Text = "Ajouter";
            this.btnajouteclient.Click += new System.EventHandler(this.Btnajouteclient_Click);
            // 
            // gunaLabel1
            // 
            this.gunaLabel1.AutoSize = true;
            this.gunaLabel1.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gunaLabel1.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.gunaLabel1.Location = new System.Drawing.Point(3, 8);
            this.gunaLabel1.Name = "gunaLabel1";
            this.gunaLabel1.Size = new System.Drawing.Size(173, 21);
            this.gunaLabel1.TabIndex = 49;
            this.gunaLabel1.Text = "Liste des fournisseurs";
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Email";
            this.Column1.Name = "Column1";
            // 
            // User_liste_fournisseur
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gunaLabel1);
            this.Controls.Add(this.pnlBut);
            this.Controls.Add(this.gunaPanel1);
            this.Controls.Add(this.dvgfournisseur);
            this.Controls.Add(this.txtrecherche);
            this.Controls.Add(this.btnmodifierfournisseur);
            this.Controls.Add(this.btnsupprimerclient);
            this.Controls.Add(this.btnajouteclient);
            this.Name = "User_liste_fournisseur";
            this.Size = new System.Drawing.Size(1115, 640);
            this.Load += new System.EventHandler(this.User_liste_fournisseur_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dvgfournisseur)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBut;
        private Guna.UI.WinForms.GunaPanel gunaPanel1;
        public Guna.UI.WinForms.GunaDataGridView dvgfournisseur;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Column14;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column8;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column9;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column11;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column12;
        private Guna.UI.WinForms.GunaTextBox txtrecherche;
        private Guna.UI.WinForms.GunaButton btnmodifierfournisseur;
        private Guna.UI.WinForms.GunaButton btnsupprimerclient;
        private Guna.UI.WinForms.GunaButton btnajouteclient;
        private Guna.UI.WinForms.GunaLabel gunaLabel1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
    }
}
