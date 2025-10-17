namespace gestion_projet.PL
{
    partial class USER_Liste_Produit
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.txtrecherche = new Guna.UI.WinForms.GunaTextBox();
            this.btnexcel = new Guna.UI.WinForms.GunaButton();
            this.button1 = new Guna.UI.WinForms.GunaButton();
            this.btnmodifierproduit = new Guna.UI.WinForms.GunaButton();
            this.btnsupprimerproduit = new Guna.UI.WinForms.GunaButton();
            this.btnajouteproduit = new Guna.UI.WinForms.GunaButton();
            this.dvgproduit = new Guna.UI.WinForms.GunaDataGridView();
            this.Column14 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column13 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gunaPanel1 = new Guna.UI.WinForms.GunaPanel();
            this.pnlBut = new System.Windows.Forms.Panel();
            this.btnimprimerTout = new Guna.UI.WinForms.GunaButton();
            this.btnimprimerSelect = new Guna.UI.WinForms.GunaButton();
            this.gunaLabel1 = new Guna.UI.WinForms.GunaLabel();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dvgproduit)).BeginInit();
            this.SuspendLayout();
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
            this.txtrecherche.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtrecherche.ForeColor = System.Drawing.Color.Silver;
            this.txtrecherche.Location = new System.Drawing.Point(290, 3);
            this.txtrecherche.Name = "txtrecherche";
            this.txtrecherche.PasswordChar = '\0';
            this.txtrecherche.Radius = 10;
            this.txtrecherche.SelectedText = "";
            this.txtrecherche.Size = new System.Drawing.Size(290, 27);
            this.txtrecherche.TabIndex = 39;
            this.txtrecherche.Text = "Recherche";
            this.txtrecherche.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtrecherche.TextChanged += new System.EventHandler(this.Txtrecherche_TextChanged_1);
            this.txtrecherche.Enter += new System.EventHandler(this.Txtrecherche_Enter_1);
            // 
            // btnexcel
            // 
            this.btnexcel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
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
            this.btnexcel.Location = new System.Drawing.Point(1003, 600);
            this.btnexcel.Name = "btnexcel";
            this.btnexcel.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.btnexcel.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnexcel.OnHoverForeColor = System.Drawing.Color.White;
            this.btnexcel.OnHoverImage = null;
            this.btnexcel.OnPressedColor = System.Drawing.Color.Black;
            this.btnexcel.Radius = 10;
            this.btnexcel.Size = new System.Drawing.Size(94, 27);
            this.btnexcel.TabIndex = 43;
            this.btnexcel.Text = "Excel";
            this.btnexcel.Click += new System.EventHandler(this.Btnexcel_Click_1);
            // 
            // button1
            // 
            this.button1.AnimationHoverSpeed = 0.07F;
            this.button1.AnimationSpeed = 0.03F;
            this.button1.BackColor = System.Drawing.Color.Transparent;
            this.button1.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(190)))));
            this.button1.BorderColor = System.Drawing.Color.Black;
            this.button1.DialogResult = System.Windows.Forms.DialogResult.None;
            this.button1.FocusedColor = System.Drawing.Color.Empty;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Image = global::gestion_projet.Properties.Resources.bouton_actualiser_1_;
            this.button1.ImageSize = new System.Drawing.Size(15, 15);
            this.button1.Location = new System.Drawing.Point(621, 3);
            this.button1.Name = "button1";
            this.button1.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.button1.OnHoverBorderColor = System.Drawing.Color.Black;
            this.button1.OnHoverForeColor = System.Drawing.Color.White;
            this.button1.OnHoverImage = null;
            this.button1.OnPressedColor = System.Drawing.Color.Black;
            this.button1.Radius = 10;
            this.button1.Size = new System.Drawing.Size(102, 27);
            this.button1.TabIndex = 40;
            this.button1.Text = "Actualiser";
            this.button1.Click += new System.EventHandler(this.Button1_Click_1);
            // 
            // btnmodifierproduit
            // 
            this.btnmodifierproduit.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnmodifierproduit.AnimationHoverSpeed = 0.07F;
            this.btnmodifierproduit.AnimationSpeed = 0.03F;
            this.btnmodifierproduit.BackColor = System.Drawing.Color.Transparent;
            this.btnmodifierproduit.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnmodifierproduit.BorderColor = System.Drawing.Color.Black;
            this.btnmodifierproduit.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnmodifierproduit.FocusedColor = System.Drawing.Color.Empty;
            this.btnmodifierproduit.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnmodifierproduit.ForeColor = System.Drawing.Color.White;
            this.btnmodifierproduit.Image = global::gestion_projet.Properties.Resources.modifier;
            this.btnmodifierproduit.ImageSize = new System.Drawing.Size(15, 15);
            this.btnmodifierproduit.Location = new System.Drawing.Point(882, 3);
            this.btnmodifierproduit.Name = "btnmodifierproduit";
            this.btnmodifierproduit.OnHoverBaseColor = System.Drawing.Color.Green;
            this.btnmodifierproduit.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnmodifierproduit.OnHoverForeColor = System.Drawing.Color.White;
            this.btnmodifierproduit.OnHoverImage = null;
            this.btnmodifierproduit.OnPressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnmodifierproduit.OnPressedDepth = 60;
            this.btnmodifierproduit.Radius = 10;
            this.btnmodifierproduit.Size = new System.Drawing.Size(98, 27);
            this.btnmodifierproduit.TabIndex = 38;
            this.btnmodifierproduit.Text = "Modifier";
            this.btnmodifierproduit.Click += new System.EventHandler(this.Btnmodifierproduit_Click_1);
            // 
            // btnsupprimerproduit
            // 
            this.btnsupprimerproduit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnsupprimerproduit.AnimationHoverSpeed = 0.07F;
            this.btnsupprimerproduit.AnimationSpeed = 0.03F;
            this.btnsupprimerproduit.BackColor = System.Drawing.Color.Transparent;
            this.btnsupprimerproduit.BaseColor = System.Drawing.Color.Maroon;
            this.btnsupprimerproduit.BorderColor = System.Drawing.Color.Black;
            this.btnsupprimerproduit.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnsupprimerproduit.FocusedColor = System.Drawing.Color.Empty;
            this.btnsupprimerproduit.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsupprimerproduit.ForeColor = System.Drawing.Color.White;
            this.btnsupprimerproduit.Image = global::gestion_projet.Properties.Resources.supprimerClient;
            this.btnsupprimerproduit.ImageSize = new System.Drawing.Size(15, 15);
            this.btnsupprimerproduit.Location = new System.Drawing.Point(1006, 3);
            this.btnsupprimerproduit.Name = "btnsupprimerproduit";
            this.btnsupprimerproduit.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnsupprimerproduit.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnsupprimerproduit.OnHoverForeColor = System.Drawing.Color.White;
            this.btnsupprimerproduit.OnHoverImage = null;
            this.btnsupprimerproduit.OnPressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnsupprimerproduit.OnPressedDepth = 60;
            this.btnsupprimerproduit.Radius = 10;
            this.btnsupprimerproduit.Size = new System.Drawing.Size(103, 27);
            this.btnsupprimerproduit.TabIndex = 37;
            this.btnsupprimerproduit.Text = "Supprimer";
            this.btnsupprimerproduit.Click += new System.EventHandler(this.Btnsupprimerproduit_Click_1);
            // 
            // btnajouteproduit
            // 
            this.btnajouteproduit.Anchor = System.Windows.Forms.AnchorStyles.Top;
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
            this.btnajouteproduit.Location = new System.Drawing.Point(755, 3);
            this.btnajouteproduit.Name = "btnajouteproduit";
            this.btnajouteproduit.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(25)))), ((int)(((byte)(78)))));
            this.btnajouteproduit.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnajouteproduit.OnHoverForeColor = System.Drawing.Color.White;
            this.btnajouteproduit.OnHoverImage = null;
            this.btnajouteproduit.OnPressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.btnajouteproduit.OnPressedDepth = 60;
            this.btnajouteproduit.Radius = 10;
            this.btnajouteproduit.Size = new System.Drawing.Size(94, 27);
            this.btnajouteproduit.TabIndex = 36;
            this.btnajouteproduit.Text = "Ajouter";
            this.btnajouteproduit.Click += new System.EventHandler(this.Btnajouteproduit_Click_1);
            // 
            // dvgproduit
            // 
            this.dvgproduit.AllowUserToAddRows = false;
            this.dvgproduit.AllowUserToDeleteRows = false;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(224)))), ((int)(((byte)(244)))));
            this.dvgproduit.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dvgproduit.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dvgproduit.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dvgproduit.BackgroundColor = System.Drawing.Color.White;
            this.dvgproduit.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dvgproduit.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dvgproduit.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dvgproduit.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dvgproduit.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column14,
            this.Column8,
            this.Column9,
            this.Column10,
            this.Column11,
            this.Column12,
            this.Column13});
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(234)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(186)))), ((int)(((byte)(231)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dvgproduit.DefaultCellStyle = dataGridViewCellStyle6;
            this.dvgproduit.EnableHeadersVisualStyles = false;
            this.dvgproduit.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(220)))), ((int)(((byte)(242)))));
            this.dvgproduit.Location = new System.Drawing.Point(7, 36);
            this.dvgproduit.Name = "dvgproduit";
            this.dvgproduit.RowHeadersVisible = false;
            this.dvgproduit.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dvgproduit.Size = new System.Drawing.Size(1106, 558);
            this.dvgproduit.TabIndex = 46;
            this.dvgproduit.Theme = Guna.UI.WinForms.GunaDataGridViewPresetThemes.FeterRiver;
            this.dvgproduit.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(224)))), ((int)(((byte)(244)))));
            this.dvgproduit.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dvgproduit.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dvgproduit.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dvgproduit.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dvgproduit.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dvgproduit.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(220)))), ((int)(((byte)(242)))));
            this.dvgproduit.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.dvgproduit.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dvgproduit.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dvgproduit.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dvgproduit.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dvgproduit.ThemeStyle.HeaderStyle.Height = 23;
            this.dvgproduit.ThemeStyle.ReadOnly = false;
            this.dvgproduit.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(234)))), ((int)(((byte)(247)))));
            this.dvgproduit.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dvgproduit.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dvgproduit.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.Black;
            this.dvgproduit.ThemeStyle.RowsStyle.Height = 22;
            this.dvgproduit.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(186)))), ((int)(((byte)(231)))));
            this.dvgproduit.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.Black;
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
            // Column10
            // 
            this.Column10.HeaderText = "Quantite";
            this.Column10.Name = "Column10";
            // 
            // Column11
            // 
            this.Column11.HeaderText = "Prix";
            this.Column11.Name = "Column11";
            // 
            // Column12
            // 
            this.Column12.HeaderText = "Stock alert";
            this.Column12.Name = "Column12";
            // 
            // Column13
            // 
            this.Column13.HeaderText = "Categorie";
            this.Column13.Name = "Column13";
            // 
            // gunaPanel1
            // 
            this.gunaPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gunaPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(85)))), ((int)(((byte)(0)))));
            this.gunaPanel1.Location = new System.Drawing.Point(7, 36);
            this.gunaPanel1.Name = "gunaPanel1";
            this.gunaPanel1.Size = new System.Drawing.Size(1105, 2);
            this.gunaPanel1.TabIndex = 47;
            // 
            // pnlBut
            // 
            this.pnlBut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(85)))), ((int)(((byte)(0)))));
            this.pnlBut.Location = new System.Drawing.Point(7, 39);
            this.pnlBut.Name = "pnlBut";
            this.pnlBut.Size = new System.Drawing.Size(2, 555);
            this.pnlBut.TabIndex = 48;
            // 
            // btnimprimerTout
            // 
            this.btnimprimerTout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnimprimerTout.AnimationHoverSpeed = 0.07F;
            this.btnimprimerTout.AnimationSpeed = 0.03F;
            this.btnimprimerTout.BackColor = System.Drawing.Color.Transparent;
            this.btnimprimerTout.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnimprimerTout.BorderColor = System.Drawing.Color.Black;
            this.btnimprimerTout.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnimprimerTout.FocusedColor = System.Drawing.Color.Empty;
            this.btnimprimerTout.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnimprimerTout.ForeColor = System.Drawing.Color.White;
            this.btnimprimerTout.Image = global::gestion_projet.Properties.Resources.printer__1_2;
            this.btnimprimerTout.ImageSize = new System.Drawing.Size(15, 15);
            this.btnimprimerTout.Location = new System.Drawing.Point(866, 600);
            this.btnimprimerTout.Name = "btnimprimerTout";
            this.btnimprimerTout.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.btnimprimerTout.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnimprimerTout.OnHoverForeColor = System.Drawing.Color.White;
            this.btnimprimerTout.OnHoverImage = null;
            this.btnimprimerTout.OnPressedColor = System.Drawing.Color.Black;
            this.btnimprimerTout.Radius = 10;
            this.btnimprimerTout.Size = new System.Drawing.Size(105, 27);
            this.btnimprimerTout.TabIndex = 50;
            this.btnimprimerTout.Text = "Imp.Tout";
            this.btnimprimerTout.Click += new System.EventHandler(this.BtnimprimerTout_Click);
            // 
            // btnimprimerSelect
            // 
            this.btnimprimerSelect.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnimprimerSelect.AnimationHoverSpeed = 0.07F;
            this.btnimprimerSelect.AnimationSpeed = 0.03F;
            this.btnimprimerSelect.BackColor = System.Drawing.Color.Transparent;
            this.btnimprimerSelect.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnimprimerSelect.BorderColor = System.Drawing.Color.Black;
            this.btnimprimerSelect.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnimprimerSelect.FocusedColor = System.Drawing.Color.Empty;
            this.btnimprimerSelect.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnimprimerSelect.ForeColor = System.Drawing.Color.White;
            this.btnimprimerSelect.Image = global::gestion_projet.Properties.Resources.printer2;
            this.btnimprimerSelect.ImageSize = new System.Drawing.Size(15, 15);
            this.btnimprimerSelect.Location = new System.Drawing.Point(726, 600);
            this.btnimprimerSelect.Name = "btnimprimerSelect";
            this.btnimprimerSelect.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.btnimprimerSelect.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnimprimerSelect.OnHoverForeColor = System.Drawing.Color.White;
            this.btnimprimerSelect.OnHoverImage = null;
            this.btnimprimerSelect.OnPressedColor = System.Drawing.Color.Black;
            this.btnimprimerSelect.Radius = 10;
            this.btnimprimerSelect.Size = new System.Drawing.Size(101, 27);
            this.btnimprimerSelect.TabIndex = 49;
            this.btnimprimerSelect.Text = "Imprimer";
            this.btnimprimerSelect.Click += new System.EventHandler(this.BtnimprimerSelect_Click);
            // 
            // gunaLabel1
            // 
            this.gunaLabel1.AutoSize = true;
            this.gunaLabel1.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gunaLabel1.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.gunaLabel1.Location = new System.Drawing.Point(3, 9);
            this.gunaLabel1.Name = "gunaLabel1";
            this.gunaLabel1.Size = new System.Drawing.Size(144, 21);
            this.gunaLabel1.TabIndex = 51;
            this.gunaLabel1.Text = "Liste des produits";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(182, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 20);
            this.label1.TabIndex = 52;
            // 
            // USER_Liste_Produit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.gunaLabel1);
            this.Controls.Add(this.btnimprimerTout);
            this.Controls.Add(this.btnimprimerSelect);
            this.Controls.Add(this.pnlBut);
            this.Controls.Add(this.gunaPanel1);
            this.Controls.Add(this.dvgproduit);
            this.Controls.Add(this.btnexcel);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.txtrecherche);
            this.Controls.Add(this.btnmodifierproduit);
            this.Controls.Add(this.btnsupprimerproduit);
            this.Controls.Add(this.btnajouteproduit);
            this.Name = "USER_Liste_Produit";
            this.Size = new System.Drawing.Size(1115, 640);
            this.Load += new System.EventHandler(this.USER_Liste_Produit_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dvgproduit)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Guna.UI.WinForms.GunaTextBox txtrecherche;
        private Guna.UI.WinForms.GunaButton btnmodifierproduit;
        private Guna.UI.WinForms.GunaButton btnsupprimerproduit;
        private Guna.UI.WinForms.GunaButton btnajouteproduit;
        private Guna.UI.WinForms.GunaButton button1;
        private Guna.UI.WinForms.GunaButton btnexcel;
        public Guna.UI.WinForms.GunaDataGridView dvgproduit;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Column14;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column8;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column9;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column10;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column11;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column12;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column13;
        private Bunifu.Framework.UI.BunifuCustomDataGrid bunifuCustomDataGrid2;
        private Guna.UI.WinForms.GunaPanel gunaPanel1;
        private System.Windows.Forms.Panel pnlBut;
        private Guna.UI.WinForms.GunaButton btnimprimerTout;
        private Guna.UI.WinForms.GunaButton btnimprimerSelect;
        private Guna.UI.WinForms.GunaLabel gunaLabel1;
        private System.Windows.Forms.Label label1;
    }
}
