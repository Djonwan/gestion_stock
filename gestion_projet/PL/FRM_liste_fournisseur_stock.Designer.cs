namespace gestion_projet.PL
{
    partial class FRM_liste_fournisseur_stock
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dvgfournisseur = new Guna.UI.WinForms.GunaDataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtrechercheFour = new Guna.UI.WinForms.GunaTextBox();
            this.gunaLabel1 = new Guna.UI.WinForms.GunaLabel();
            ((System.ComponentModel.ISupportInitialize)(this.dvgfournisseur)).BeginInit();
            this.SuspendLayout();
            // 
            // dvgfournisseur
            // 
            dataGridViewCellStyle13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(224)))), ((int)(((byte)(244)))));
            this.dvgfournisseur.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle13;
            this.dvgfournisseur.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dvgfournisseur.BackgroundColor = System.Drawing.Color.White;
            this.dvgfournisseur.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dvgfournisseur.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dvgfournisseur.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle14.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            dataGridViewCellStyle14.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle14.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle14.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dvgfournisseur.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle14;
            this.dvgfournisseur.ColumnHeadersHeight = 21;
            this.dvgfournisseur.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column8,
            this.Column10,
            this.Column11});
            dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle15.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(234)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle15.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            dataGridViewCellStyle15.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle15.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(186)))), ((int)(((byte)(231)))));
            dataGridViewCellStyle15.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle15.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dvgfournisseur.DefaultCellStyle = dataGridViewCellStyle15;
            this.dvgfournisseur.EnableHeadersVisualStyles = false;
            this.dvgfournisseur.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(220)))), ((int)(((byte)(242)))));
            this.dvgfournisseur.Location = new System.Drawing.Point(3, 38);
            this.dvgfournisseur.Name = "dvgfournisseur";
            this.dvgfournisseur.RowHeadersVisible = false;
            this.dvgfournisseur.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dvgfournisseur.Size = new System.Drawing.Size(450, 409);
            this.dvgfournisseur.TabIndex = 10;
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
            this.dvgfournisseur.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dvgfournisseur.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dvgfournisseur.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dvgfournisseur.ThemeStyle.HeaderStyle.Height = 21;
            this.dvgfournisseur.ThemeStyle.ReadOnly = false;
            this.dvgfournisseur.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(234)))), ((int)(((byte)(247)))));
            this.dvgfournisseur.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dvgfournisseur.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dvgfournisseur.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.Black;
            this.dvgfournisseur.ThemeStyle.RowsStyle.Height = 22;
            this.dvgfournisseur.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(186)))), ((int)(((byte)(231)))));
            this.dvgfournisseur.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.Black;
            this.dvgfournisseur.DoubleClick += new System.EventHandler(this.Dvgclient_DoubleClick);
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Id";
            this.Column1.Name = "Column1";
            // 
            // Column8
            // 
            this.Column8.HeaderText = "Nom";
            this.Column8.Name = "Column8";
            // 
            // Column10
            // 
            this.Column10.HeaderText = "Adresse";
            this.Column10.Name = "Column10";
            // 
            // Column11
            // 
            this.Column11.HeaderText = "Telephone";
            this.Column11.Name = "Column11";
            // 
            // txtrechercheFour
            // 
            this.txtrechercheFour.BackColor = System.Drawing.Color.Transparent;
            this.txtrechercheFour.BaseColor = System.Drawing.Color.White;
            this.txtrechercheFour.BorderColor = System.Drawing.Color.Silver;
            this.txtrechercheFour.BorderSize = 1;
            this.txtrechercheFour.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtrechercheFour.FocusedBaseColor = System.Drawing.Color.White;
            this.txtrechercheFour.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtrechercheFour.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.txtrechercheFour.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtrechercheFour.ForeColor = System.Drawing.Color.Silver;
            this.txtrechercheFour.Location = new System.Drawing.Point(117, 6);
            this.txtrechercheFour.Name = "txtrechercheFour";
            this.txtrechercheFour.PasswordChar = '\0';
            this.txtrechercheFour.Radius = 10;
            this.txtrechercheFour.SelectedText = "";
            this.txtrechercheFour.Size = new System.Drawing.Size(290, 26);
            this.txtrechercheFour.TabIndex = 40;
            this.txtrechercheFour.Text = "Entrer le nom defournisseur";
            this.txtrechercheFour.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtrechercheFour.TextChanged += new System.EventHandler(this.TxtrechercheFour_TextChanged);
            this.txtrechercheFour.Enter += new System.EventHandler(this.Txtrecherche_Enter);
            // 
            // gunaLabel1
            // 
            this.gunaLabel1.AutoSize = true;
            this.gunaLabel1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gunaLabel1.Location = new System.Drawing.Point(29, 6);
            this.gunaLabel1.Name = "gunaLabel1";
            this.gunaLabel1.Size = new System.Drawing.Size(82, 21);
            this.gunaLabel1.TabIndex = 42;
            this.gunaLabel1.Text = "Recherche";
            // 
            // FRM_liste_fournisseur_stock
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(455, 445);
            this.Controls.Add(this.gunaLabel1);
            this.Controls.Add(this.txtrechercheFour);
            this.Controls.Add(this.dvgfournisseur);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "FRM_liste_fournisseur_stock";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "FRM_liste_fournisseur_stock";
            this.Load += new System.EventHandler(this.FRM_liste_fournisseur_stock_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dvgfournisseur)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public Guna.UI.WinForms.GunaDataGridView dvgfournisseur;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column8;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column10;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column11;
        private Guna.UI.WinForms.GunaTextBox txtrechercheFour;
        private Guna.UI.WinForms.GunaLabel gunaLabel1;
    }
}