namespace gestion_projet.PL
{
    partial class USER_Liste_Client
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
            this.comborecherche = new System.Windows.Forms.ComboBox();
            this.txtrecherche = new Guna.UI.WinForms.GunaTextBox();
            this.dvgclient = new Guna.UI.WinForms.GunaDataGridView();
            this.Column14 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column13 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gunaPanel1 = new Guna.UI.WinForms.GunaPanel();
            this.pnlBut = new System.Windows.Forms.Panel();
            this.btnmodifierclient1 = new Guna.UI.WinForms.GunaButton();
            this.btnsupprimerclient = new Guna.UI.WinForms.GunaButton();
            this.btnajouteclient = new Guna.UI.WinForms.GunaButton();
            this.gunaLabel1 = new Guna.UI.WinForms.GunaLabel();
            ((System.ComponentModel.ISupportInitialize)(this.dvgclient)).BeginInit();
            this.SuspendLayout();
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
            this.comborecherche.Location = new System.Drawing.Point(251, 5);
            this.comborecherche.Name = "comborecherche";
            this.comborecherche.Size = new System.Drawing.Size(241, 26);
            this.comborecherche.TabIndex = 6;
            this.comborecherche.SelectedIndexChanged += new System.EventHandler(this.Comborecherche_SelectedIndexChanged);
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
            this.txtrecherche.Location = new System.Drawing.Point(513, 2);
            this.txtrecherche.Name = "txtrecherche";
            this.txtrecherche.PasswordChar = '\0';
            this.txtrecherche.Radius = 10;
            this.txtrecherche.SelectedText = "";
            this.txtrecherche.Size = new System.Drawing.Size(242, 28);
            this.txtrecherche.TabIndex = 35;
            this.txtrecherche.Text = "Recherche";
            this.txtrecherche.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtrecherche.TextChanged += new System.EventHandler(this.Txtrecherche1_TextChanged);
            // 
            // dvgclient
            // 
            this.dvgclient.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(224)))), ((int)(((byte)(244)))));
            this.dvgclient.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dvgclient.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dvgclient.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dvgclient.BackgroundColor = System.Drawing.Color.White;
            this.dvgclient.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dvgclient.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dvgclient.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dvgclient.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dvgclient.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column14,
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
            this.dvgclient.DefaultCellStyle = dataGridViewCellStyle3;
            this.dvgclient.EnableHeadersVisualStyles = false;
            this.dvgclient.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(220)))), ((int)(((byte)(242)))));
            this.dvgclient.Location = new System.Drawing.Point(6, 36);
            this.dvgclient.Name = "dvgclient";
            this.dvgclient.RowHeadersVisible = false;
            this.dvgclient.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dvgclient.Size = new System.Drawing.Size(1106, 591);
            this.dvgclient.TabIndex = 38;
            this.dvgclient.Theme = Guna.UI.WinForms.GunaDataGridViewPresetThemes.FeterRiver;
            this.dvgclient.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(224)))), ((int)(((byte)(244)))));
            this.dvgclient.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dvgclient.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dvgclient.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dvgclient.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dvgclient.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dvgclient.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(220)))), ((int)(((byte)(242)))));
            this.dvgclient.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.dvgclient.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dvgclient.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dvgclient.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dvgclient.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dvgclient.ThemeStyle.HeaderStyle.Height = 23;
            this.dvgclient.ThemeStyle.ReadOnly = false;
            this.dvgclient.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(234)))), ((int)(((byte)(247)))));
            this.dvgclient.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dvgclient.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dvgclient.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.Black;
            this.dvgclient.ThemeStyle.RowsStyle.Height = 22;
            this.dvgclient.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(186)))), ((int)(((byte)(231)))));
            this.dvgclient.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.Black;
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
            this.Column10.HeaderText = "Prenom";
            this.Column10.Name = "Column10";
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
            this.Column13.HeaderText = "Pays";
            this.Column13.Name = "Column13";
            // 
            // gunaPanel1
            // 
            this.gunaPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gunaPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(85)))), ((int)(((byte)(0)))));
            this.gunaPanel1.Location = new System.Drawing.Point(3, 36);
            this.gunaPanel1.Name = "gunaPanel1";
            this.gunaPanel1.Size = new System.Drawing.Size(1109, 2);
            this.gunaPanel1.TabIndex = 39;
            // 
            // pnlBut
            // 
            this.pnlBut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(85)))), ((int)(((byte)(0)))));
            this.pnlBut.Location = new System.Drawing.Point(3, 36);
            this.pnlBut.Name = "pnlBut";
            this.pnlBut.Size = new System.Drawing.Size(2, 588);
            this.pnlBut.TabIndex = 40;
            this.pnlBut.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlBut_Paint);
            // 
            // btnmodifierclient1
            // 
            this.btnmodifierclient1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnmodifierclient1.AnimationHoverSpeed = 0.07F;
            this.btnmodifierclient1.AnimationSpeed = 0.03F;
            this.btnmodifierclient1.BackColor = System.Drawing.Color.Transparent;
            this.btnmodifierclient1.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnmodifierclient1.BorderColor = System.Drawing.Color.Black;
            this.btnmodifierclient1.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnmodifierclient1.FocusedColor = System.Drawing.Color.Empty;
            this.btnmodifierclient1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnmodifierclient1.ForeColor = System.Drawing.Color.White;
            this.btnmodifierclient1.Image = global::gestion_projet.Properties.Resources.modifier;
            this.btnmodifierclient1.ImageSize = new System.Drawing.Size(15, 15);
            this.btnmodifierclient1.Location = new System.Drawing.Point(900, 3);
            this.btnmodifierclient1.Name = "btnmodifierclient1";
            this.btnmodifierclient1.OnHoverBaseColor = System.Drawing.Color.Green;
            this.btnmodifierclient1.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnmodifierclient1.OnHoverForeColor = System.Drawing.Color.White;
            this.btnmodifierclient1.OnHoverImage = null;
            this.btnmodifierclient1.OnPressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnmodifierclient1.OnPressedDepth = 60;
            this.btnmodifierclient1.Radius = 10;
            this.btnmodifierclient1.Size = new System.Drawing.Size(92, 27);
            this.btnmodifierclient1.TabIndex = 34;
            this.btnmodifierclient1.Text = "Modifier";
            this.btnmodifierclient1.Click += new System.EventHandler(this.Btnmodifierclient1_Click);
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
            this.btnsupprimerclient.TabIndex = 33;
            this.btnsupprimerclient.Text = "Supprimer";
            this.btnsupprimerclient.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btnsupprimerclient.Click += new System.EventHandler(this.Btnsupprimerclient1_Click);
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
            this.btnajouteclient.Location = new System.Drawing.Point(781, 2);
            this.btnajouteclient.Name = "btnajouteclient";
            this.btnajouteclient.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(25)))), ((int)(((byte)(78)))));
            this.btnajouteclient.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnajouteclient.OnHoverForeColor = System.Drawing.Color.White;
            this.btnajouteclient.OnHoverImage = null;
            this.btnajouteclient.OnPressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.btnajouteclient.OnPressedDepth = 60;
            this.btnajouteclient.Radius = 11;
            this.btnajouteclient.Size = new System.Drawing.Size(87, 27);
            this.btnajouteclient.TabIndex = 32;
            this.btnajouteclient.Text = "Ajouter";
            this.btnajouteclient.Click += new System.EventHandler(this.Btnajouteclient1_Click);
            // 
            // gunaLabel1
            // 
            this.gunaLabel1.AutoSize = true;
            this.gunaLabel1.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gunaLabel1.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.gunaLabel1.Location = new System.Drawing.Point(12, 9);
            this.gunaLabel1.Name = "gunaLabel1";
            this.gunaLabel1.Size = new System.Drawing.Size(129, 21);
            this.gunaLabel1.TabIndex = 50;
            this.gunaLabel1.Text = "Liste des clients";
            // 
            // USER_Liste_Client
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.gunaLabel1);
            this.Controls.Add(this.pnlBut);
            this.Controls.Add(this.gunaPanel1);
            this.Controls.Add(this.dvgclient);
            this.Controls.Add(this.txtrecherche);
            this.Controls.Add(this.btnmodifierclient1);
            this.Controls.Add(this.btnsupprimerclient);
            this.Controls.Add(this.btnajouteclient);
            this.Controls.Add(this.comborecherche);
            this.Name = "USER_Liste_Client";
            this.Size = new System.Drawing.Size(1115, 640);
            this.Load += new System.EventHandler(this.USER_Liste_Client_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dvgclient)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ComboBox comborecherche;
        private Guna.UI.WinForms.GunaButton btnajouteclient;
        private Guna.UI.WinForms.GunaButton btnsupprimerclient;
        private Guna.UI.WinForms.GunaButton btnmodifierclient1;
        private Guna.UI.WinForms.GunaTextBox txtrecherche;
        private Bunifu.Framework.UI.BunifuCustomDataGrid bunifuCustomDataGrid2;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Column14;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column8;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column9;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column10;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column11;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column12;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column13;
        public Guna.UI.WinForms.GunaDataGridView dvgclient;
        private Guna.UI.WinForms.GunaPanel gunaPanel1;
        private System.Windows.Forms.Panel pnlBut;
        private Guna.UI.WinForms.GunaLabel gunaLabel1;
    }
}
