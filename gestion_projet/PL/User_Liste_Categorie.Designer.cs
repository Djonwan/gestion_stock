namespace gestion_projet.PL
{
    partial class User_Liste_Categorie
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnajouteproduit = new Guna.UI.WinForms.GunaButton();
            this.btnimprimerSelect = new Guna.UI.WinForms.GunaButton();
            this.btnexcel = new Guna.UI.WinForms.GunaButton();
            this.txtrecherche = new Guna.UI.WinForms.GunaTextBox();
            this.dvgcategorie = new Guna.UI.WinForms.GunaDataGridView();
            this.Column14 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.modifier = new System.Windows.Forms.DataGridViewButtonColumn();
            this.supprimer = new System.Windows.Forms.DataGridViewButtonColumn();
            this.gunaPanel1 = new Guna.UI.WinForms.GunaPanel();
            this.pnlBut = new System.Windows.Forms.Panel();
            this.gunaLabel1 = new Guna.UI.WinForms.GunaLabel();
            ((System.ComponentModel.ISupportInitialize)(this.dvgcategorie)).BeginInit();
            this.SuspendLayout();
            // 
            // btnajouteproduit
            // 
            this.btnajouteproduit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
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
            this.btnajouteproduit.Location = new System.Drawing.Point(784, 3);
            this.btnajouteproduit.Name = "btnajouteproduit";
            this.btnajouteproduit.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(25)))), ((int)(((byte)(78)))));
            this.btnajouteproduit.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnajouteproduit.OnHoverForeColor = System.Drawing.Color.White;
            this.btnajouteproduit.OnHoverImage = null;
            this.btnajouteproduit.OnPressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.btnajouteproduit.OnPressedDepth = 60;
            this.btnajouteproduit.Radius = 10;
            this.btnajouteproduit.Size = new System.Drawing.Size(86, 27);
            this.btnajouteproduit.TabIndex = 37;
            this.btnajouteproduit.Text = "Ajouter";
            this.btnajouteproduit.Click += new System.EventHandler(this.Btnajouteproduit_Click_1);
            // 
            // btnimprimerSelect
            // 
            this.btnimprimerSelect.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnimprimerSelect.AnimationHoverSpeed = 0.07F;
            this.btnimprimerSelect.AnimationSpeed = 0.03F;
            this.btnimprimerSelect.BackColor = System.Drawing.Color.Transparent;
            this.btnimprimerSelect.BaseColor = System.Drawing.Color.Teal;
            this.btnimprimerSelect.BorderColor = System.Drawing.Color.Black;
            this.btnimprimerSelect.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnimprimerSelect.FocusedColor = System.Drawing.Color.Empty;
            this.btnimprimerSelect.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnimprimerSelect.ForeColor = System.Drawing.Color.White;
            this.btnimprimerSelect.Image = global::gestion_projet.Properties.Resources.printer2;
            this.btnimprimerSelect.ImageSize = new System.Drawing.Size(15, 15);
            this.btnimprimerSelect.Location = new System.Drawing.Point(904, 3);
            this.btnimprimerSelect.Name = "btnimprimerSelect";
            this.btnimprimerSelect.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.btnimprimerSelect.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnimprimerSelect.OnHoverForeColor = System.Drawing.Color.White;
            this.btnimprimerSelect.OnHoverImage = null;
            this.btnimprimerSelect.OnPressedColor = System.Drawing.Color.Black;
            this.btnimprimerSelect.Radius = 10;
            this.btnimprimerSelect.Size = new System.Drawing.Size(94, 27);
            this.btnimprimerSelect.TabIndex = 42;
            this.btnimprimerSelect.Text = "Imprimer";
            this.btnimprimerSelect.Click += new System.EventHandler(this.BtnimprimerSelect_Click);
            // 
            // btnexcel
            // 
            this.btnexcel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnexcel.AnimationHoverSpeed = 0.07F;
            this.btnexcel.AnimationSpeed = 0.03F;
            this.btnexcel.BackColor = System.Drawing.Color.Transparent;
            this.btnexcel.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnexcel.BorderColor = System.Drawing.Color.Black;
            this.btnexcel.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnexcel.FocusedColor = System.Drawing.Color.Empty;
            this.btnexcel.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnexcel.ForeColor = System.Drawing.Color.White;
            this.btnexcel.Image = global::gestion_projet.Properties.Resources.excel3;
            this.btnexcel.ImageSize = new System.Drawing.Size(15, 15);
            this.btnexcel.Location = new System.Drawing.Point(1030, 3);
            this.btnexcel.Name = "btnexcel";
            this.btnexcel.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.btnexcel.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnexcel.OnHoverForeColor = System.Drawing.Color.White;
            this.btnexcel.OnHoverImage = null;
            this.btnexcel.OnPressedColor = System.Drawing.Color.Black;
            this.btnexcel.Radius = 10;
            this.btnexcel.Size = new System.Drawing.Size(79, 27);
            this.btnexcel.TabIndex = 44;
            this.btnexcel.Text = "Excel";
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
            this.txtrecherche.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtrecherche.ForeColor = System.Drawing.Color.Silver;
            this.txtrecherche.Location = new System.Drawing.Point(433, 3);
            this.txtrecherche.Name = "txtrecherche";
            this.txtrecherche.PasswordChar = '\0';
            this.txtrecherche.Radius = 10;
            this.txtrecherche.SelectedText = "";
            this.txtrecherche.Size = new System.Drawing.Size(297, 27);
            this.txtrecherche.TabIndex = 45;
            this.txtrecherche.Text = "Recherche";
            this.txtrecherche.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtrecherche.TextChanged += new System.EventHandler(this.Txtrecherche_TextChanged_1);
            this.txtrecherche.Enter += new System.EventHandler(this.Txtrecherche_Enter_1);
            // 
            // dvgcategorie
            // 
            this.dvgcategorie.AllowUserToAddRows = false;
            this.dvgcategorie.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(224)))), ((int)(((byte)(244)))));
            this.dvgcategorie.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dvgcategorie.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dvgcategorie.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dvgcategorie.BackgroundColor = System.Drawing.Color.White;
            this.dvgcategorie.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dvgcategorie.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dvgcategorie.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dvgcategorie.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dvgcategorie.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column14,
            this.Column8,
            this.Column9,
            this.modifier,
            this.supprimer});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(234)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(186)))), ((int)(((byte)(231)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dvgcategorie.DefaultCellStyle = dataGridViewCellStyle4;
            this.dvgcategorie.EnableHeadersVisualStyles = false;
            this.dvgcategorie.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(220)))), ((int)(((byte)(242)))));
            this.dvgcategorie.Location = new System.Drawing.Point(3, 39);
            this.dvgcategorie.Name = "dvgcategorie";
            this.dvgcategorie.ReadOnly = true;
            this.dvgcategorie.RowHeadersVisible = false;
            this.dvgcategorie.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dvgcategorie.Size = new System.Drawing.Size(1106, 590);
            this.dvgcategorie.TabIndex = 47;
            this.dvgcategorie.Theme = Guna.UI.WinForms.GunaDataGridViewPresetThemes.FeterRiver;
            this.dvgcategorie.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(224)))), ((int)(((byte)(244)))));
            this.dvgcategorie.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dvgcategorie.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dvgcategorie.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dvgcategorie.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dvgcategorie.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dvgcategorie.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(220)))), ((int)(((byte)(242)))));
            this.dvgcategorie.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.dvgcategorie.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dvgcategorie.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dvgcategorie.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dvgcategorie.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dvgcategorie.ThemeStyle.HeaderStyle.Height = 23;
            this.dvgcategorie.ThemeStyle.ReadOnly = true;
            this.dvgcategorie.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(234)))), ((int)(((byte)(247)))));
            this.dvgcategorie.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dvgcategorie.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dvgcategorie.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.Black;
            this.dvgcategorie.ThemeStyle.RowsStyle.Height = 22;
            this.dvgcategorie.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(186)))), ((int)(((byte)(231)))));
            this.dvgcategorie.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.Black;
            this.dvgcategorie.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Dvgcategorie_CellContentClick_1);
            // 
            // Column14
            // 
            this.Column14.HeaderText = "Select";
            this.Column14.Name = "Column14";
            this.Column14.ReadOnly = true;
            this.Column14.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Column14.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // Column8
            // 
            this.Column8.HeaderText = "Id";
            this.Column8.Name = "Column8";
            this.Column8.ReadOnly = true;
            // 
            // Column9
            // 
            this.Column9.HeaderText = "Nom";
            this.Column9.Name = "Column9";
            this.Column9.ReadOnly = true;
            // 
            // modifier
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Green;
            this.modifier.DefaultCellStyle = dataGridViewCellStyle3;
            this.modifier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.modifier.HeaderText = "Modifier";
            this.modifier.Name = "modifier";
            this.modifier.ReadOnly = true;
            this.modifier.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.modifier.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.modifier.Text = "Modifier";
            this.modifier.ToolTipText = "Modifier";
            this.modifier.UseColumnTextForButtonValue = true;
            // 
            // supprimer
            // 
            this.supprimer.HeaderText = "Supprimer";
            this.supprimer.Name = "supprimer";
            this.supprimer.ReadOnly = true;
            this.supprimer.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.supprimer.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.supprimer.Text = "Supprimer";
            this.supprimer.ToolTipText = "Supprimer";
            this.supprimer.UseColumnTextForButtonValue = true;
            // 
            // gunaPanel1
            // 
            this.gunaPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gunaPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(85)))), ((int)(((byte)(0)))));
            this.gunaPanel1.Location = new System.Drawing.Point(3, 36);
            this.gunaPanel1.Name = "gunaPanel1";
            this.gunaPanel1.Size = new System.Drawing.Size(1106, 2);
            this.gunaPanel1.TabIndex = 48;
            // 
            // pnlBut
            // 
            this.pnlBut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(85)))), ((int)(((byte)(0)))));
            this.pnlBut.Location = new System.Drawing.Point(3, 36);
            this.pnlBut.Name = "pnlBut";
            this.pnlBut.Size = new System.Drawing.Size(2, 590);
            this.pnlBut.TabIndex = 49;
            // 
            // gunaLabel1
            // 
            this.gunaLabel1.AutoSize = true;
            this.gunaLabel1.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gunaLabel1.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.gunaLabel1.Location = new System.Drawing.Point(3, 9);
            this.gunaLabel1.Name = "gunaLabel1";
            this.gunaLabel1.Size = new System.Drawing.Size(157, 21);
            this.gunaLabel1.TabIndex = 50;
            this.gunaLabel1.Text = "Liste des categories";
            // 
            // User_Liste_Categorie
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gunaLabel1);
            this.Controls.Add(this.pnlBut);
            this.Controls.Add(this.gunaPanel1);
            this.Controls.Add(this.dvgcategorie);
            this.Controls.Add(this.txtrecherche);
            this.Controls.Add(this.btnexcel);
            this.Controls.Add(this.btnimprimerSelect);
            this.Controls.Add(this.btnajouteproduit);
            this.Name = "User_Liste_Categorie";
            this.Size = new System.Drawing.Size(1115, 640);
            this.Load += new System.EventHandler(this.User_Liste_Categorie_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dvgcategorie)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Guna.UI.WinForms.GunaButton btnajouteproduit;
        private Guna.UI.WinForms.GunaButton btnimprimerSelect;
        private Guna.UI.WinForms.GunaButton btnexcel;
        private Guna.UI.WinForms.GunaTextBox txtrecherche;
        public Guna.UI.WinForms.GunaDataGridView dvgcategorie;
        private Guna.UI.WinForms.GunaPanel gunaPanel1;
        private System.Windows.Forms.Panel pnlBut;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Column14;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column8;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column9;
        private System.Windows.Forms.DataGridViewButtonColumn modifier;
        private System.Windows.Forms.DataGridViewButtonColumn supprimer;
        private Guna.UI.WinForms.GunaLabel gunaLabel1;
    }
}
