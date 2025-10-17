namespace gestion_projet.PL
{
    partial class FRM_Ajouter_Modifier_fourniss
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnquitter = new Guna.UI.WinForms.GunaButton();
            this.IbITiTre = new Guna.UI.WinForms.GunaLabel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.txtNomFournisseur = new Guna.UI.WinForms.GunaTextBox();
            this.gunaLabel3 = new Guna.UI.WinForms.GunaLabel();
            this.txtTelephoneFournisseur = new Guna.UI.WinForms.GunaTextBox();
            this.gunaLabel4 = new Guna.UI.WinForms.GunaLabel();
            this.txtAdresseFournisseur = new Guna.UI.WinForms.GunaTextBox();
            this.gunaLabel2 = new Guna.UI.WinForms.GunaLabel();
            this.btnactualiser = new Guna.UI.WinForms.GunaButton();
            this.btnenregistrer = new Guna.UI.WinForms.GunaButton();
            this.txtEmail = new Guna.UI.WinForms.GunaTextBox();
            this.gunaLabel1 = new Guna.UI.WinForms.GunaLabel();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(210)))));
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.Location = new System.Drawing.Point(0, 36);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(3, 204);
            this.panel2.TabIndex = 78;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(210)))));
            this.panel1.Controls.Add(this.btnquitter);
            this.panel1.Controls.Add(this.IbITiTre);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(544, 36);
            this.panel1.TabIndex = 77;
            // 
            // btnquitter
            // 
            this.btnquitter.AnimationHoverSpeed = 0.07F;
            this.btnquitter.AnimationSpeed = 0.03F;
            this.btnquitter.BaseColor = System.Drawing.Color.Transparent;
            this.btnquitter.BorderColor = System.Drawing.Color.Black;
            this.btnquitter.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnquitter.FocusedColor = System.Drawing.Color.Empty;
            this.btnquitter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnquitter.ForeColor = System.Drawing.Color.White;
            this.btnquitter.Image = global::gestion_projet.Properties.Resources.clair23;
            this.btnquitter.ImageSize = new System.Drawing.Size(15, 15);
            this.btnquitter.Location = new System.Drawing.Point(511, 5);
            this.btnquitter.Name = "btnquitter";
            this.btnquitter.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.btnquitter.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnquitter.OnHoverForeColor = System.Drawing.Color.White;
            this.btnquitter.OnHoverImage = null;
            this.btnquitter.OnPressedColor = System.Drawing.Color.Black;
            this.btnquitter.Size = new System.Drawing.Size(30, 25);
            this.btnquitter.TabIndex = 24;
            this.btnquitter.Click += new System.EventHandler(this.Btnquitter_Click);
            // 
            // IbITiTre
            // 
            this.IbITiTre.AutoSize = true;
            this.IbITiTre.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IbITiTre.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.IbITiTre.Location = new System.Drawing.Point(3, 9);
            this.IbITiTre.Name = "IbITiTre";
            this.IbITiTre.Size = new System.Drawing.Size(144, 21);
            this.IbITiTre.TabIndex = 21;
            this.IbITiTre.Text = "Ajouter fournisseur";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(210)))));
            this.panel3.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel3.Location = new System.Drawing.Point(542, 36);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(2, 204);
            this.panel3.TabIndex = 81;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(210)))));
            this.panel4.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel4.Location = new System.Drawing.Point(3, 238);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(539, 2);
            this.panel4.TabIndex = 82;
            // 
            // txtNomFournisseur
            // 
            this.txtNomFournisseur.BackColor = System.Drawing.Color.Transparent;
            this.txtNomFournisseur.BaseColor = System.Drawing.Color.White;
            this.txtNomFournisseur.BorderColor = System.Drawing.Color.Silver;
            this.txtNomFournisseur.BorderSize = 1;
            this.txtNomFournisseur.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNomFournisseur.FocusedBaseColor = System.Drawing.Color.White;
            this.txtNomFournisseur.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtNomFournisseur.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.txtNomFournisseur.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNomFournisseur.Location = new System.Drawing.Point(16, 71);
            this.txtNomFournisseur.Name = "txtNomFournisseur";
            this.txtNomFournisseur.PasswordChar = '\0';
            this.txtNomFournisseur.Radius = 10;
            this.txtNomFournisseur.SelectedText = "";
            this.txtNomFournisseur.Size = new System.Drawing.Size(246, 35);
            this.txtNomFournisseur.TabIndex = 90;
            this.txtNomFournisseur.Text = "Nom du fournisseur";
            this.txtNomFournisseur.Enter += new System.EventHandler(this.TxtNom_Enter);
            this.txtNomFournisseur.Leave += new System.EventHandler(this.TxtNomFournisseur_Leave);
            // 
            // gunaLabel3
            // 
            this.gunaLabel3.AutoSize = true;
            this.gunaLabel3.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.gunaLabel3.Location = new System.Drawing.Point(285, 117);
            this.gunaLabel3.Name = "gunaLabel3";
            this.gunaLabel3.Size = new System.Drawing.Size(143, 19);
            this.gunaLabel3.TabIndex = 89;
            this.gunaLabel3.Text = "Telephone fournisseur";
            // 
            // txtTelephoneFournisseur
            // 
            this.txtTelephoneFournisseur.BackColor = System.Drawing.Color.Transparent;
            this.txtTelephoneFournisseur.BaseColor = System.Drawing.Color.White;
            this.txtTelephoneFournisseur.BorderColor = System.Drawing.Color.Silver;
            this.txtTelephoneFournisseur.BorderSize = 1;
            this.txtTelephoneFournisseur.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTelephoneFournisseur.FocusedBaseColor = System.Drawing.Color.White;
            this.txtTelephoneFournisseur.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtTelephoneFournisseur.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.txtTelephoneFournisseur.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTelephoneFournisseur.Location = new System.Drawing.Point(286, 139);
            this.txtTelephoneFournisseur.Name = "txtTelephoneFournisseur";
            this.txtTelephoneFournisseur.PasswordChar = '\0';
            this.txtTelephoneFournisseur.Radius = 10;
            this.txtTelephoneFournisseur.SelectedText = "";
            this.txtTelephoneFournisseur.Size = new System.Drawing.Size(246, 35);
            this.txtTelephoneFournisseur.TabIndex = 88;
            this.txtTelephoneFournisseur.Text = "Telephone du fournisseur";
            this.txtTelephoneFournisseur.Enter += new System.EventHandler(this.TxtTelephoneFournisseur_Enter);
            this.txtTelephoneFournisseur.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtTelephoneFournisseur_KeyPress);
            this.txtTelephoneFournisseur.Leave += new System.EventHandler(this.TxtTelephoneFournisseur_Leave);
            // 
            // gunaLabel4
            // 
            this.gunaLabel4.AutoSize = true;
            this.gunaLabel4.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.gunaLabel4.Location = new System.Drawing.Point(16, 117);
            this.gunaLabel4.Name = "gunaLabel4";
            this.gunaLabel4.Size = new System.Drawing.Size(129, 19);
            this.gunaLabel4.TabIndex = 87;
            this.gunaLabel4.Text = "Adresse fournisseur";
            // 
            // txtAdresseFournisseur
            // 
            this.txtAdresseFournisseur.BackColor = System.Drawing.Color.Transparent;
            this.txtAdresseFournisseur.BaseColor = System.Drawing.Color.White;
            this.txtAdresseFournisseur.BorderColor = System.Drawing.Color.Silver;
            this.txtAdresseFournisseur.BorderSize = 1;
            this.txtAdresseFournisseur.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtAdresseFournisseur.FocusedBaseColor = System.Drawing.Color.White;
            this.txtAdresseFournisseur.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtAdresseFournisseur.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.txtAdresseFournisseur.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAdresseFournisseur.Location = new System.Drawing.Point(16, 139);
            this.txtAdresseFournisseur.Name = "txtAdresseFournisseur";
            this.txtAdresseFournisseur.PasswordChar = '\0';
            this.txtAdresseFournisseur.Radius = 10;
            this.txtAdresseFournisseur.SelectedText = "";
            this.txtAdresseFournisseur.Size = new System.Drawing.Size(246, 35);
            this.txtAdresseFournisseur.TabIndex = 86;
            this.txtAdresseFournisseur.Text = "Adresse du fournisseur";
            this.txtAdresseFournisseur.Enter += new System.EventHandler(this.TxtAdresseFournisseur_Enter);
            this.txtAdresseFournisseur.Leave += new System.EventHandler(this.TxtAdresseFournisseur_Leave);
            // 
            // gunaLabel2
            // 
            this.gunaLabel2.AutoSize = true;
            this.gunaLabel2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.gunaLabel2.Location = new System.Drawing.Point(12, 48);
            this.gunaLabel2.Name = "gunaLabel2";
            this.gunaLabel2.Size = new System.Drawing.Size(111, 19);
            this.gunaLabel2.TabIndex = 83;
            this.gunaLabel2.Text = "Nom fournisseur";
            // 
            // btnactualiser
            // 
            this.btnactualiser.AnimationHoverSpeed = 0.07F;
            this.btnactualiser.AnimationSpeed = 0.03F;
            this.btnactualiser.BackColor = System.Drawing.Color.Transparent;
            this.btnactualiser.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(85)))), ((int)(((byte)(0)))));
            this.btnactualiser.BorderColor = System.Drawing.Color.Black;
            this.btnactualiser.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnactualiser.FocusedColor = System.Drawing.Color.Empty;
            this.btnactualiser.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnactualiser.ForeColor = System.Drawing.Color.White;
            this.btnactualiser.Image = global::gestion_projet.Properties.Resources.bouton_actualiser_1_;
            this.btnactualiser.ImageSize = new System.Drawing.Size(15, 15);
            this.btnactualiser.Location = new System.Drawing.Point(289, 198);
            this.btnactualiser.Name = "btnactualiser";
            this.btnactualiser.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.btnactualiser.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnactualiser.OnHoverForeColor = System.Drawing.Color.White;
            this.btnactualiser.OnHoverImage = null;
            this.btnactualiser.OnPressedColor = System.Drawing.Color.Black;
            this.btnactualiser.Radius = 15;
            this.btnactualiser.Size = new System.Drawing.Size(106, 30);
            this.btnactualiser.TabIndex = 92;
            this.btnactualiser.Text = "   Actualiser";
            this.btnactualiser.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btnactualiser.Click += new System.EventHandler(this.Btnactualiser_Click);
            // 
            // btnenregistrer
            // 
            this.btnenregistrer.AnimationHoverSpeed = 0.07F;
            this.btnenregistrer.AnimationSpeed = 0.03F;
            this.btnenregistrer.BackColor = System.Drawing.Color.Transparent;
            this.btnenregistrer.BaseColor = System.Drawing.Color.Green;
            this.btnenregistrer.BorderColor = System.Drawing.Color.Black;
            this.btnenregistrer.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnenregistrer.FocusedColor = System.Drawing.Color.Empty;
            this.btnenregistrer.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnenregistrer.ForeColor = System.Drawing.Color.White;
            this.btnenregistrer.Image = global::gestion_projet.Properties.Resources.enregistrer_le_fichier_1_;
            this.btnenregistrer.ImageSize = new System.Drawing.Size(15, 15);
            this.btnenregistrer.Location = new System.Drawing.Point(423, 198);
            this.btnenregistrer.Name = "btnenregistrer";
            this.btnenregistrer.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.btnenregistrer.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnenregistrer.OnHoverForeColor = System.Drawing.Color.White;
            this.btnenregistrer.OnHoverImage = null;
            this.btnenregistrer.OnPressedColor = System.Drawing.Color.Black;
            this.btnenregistrer.Radius = 15;
            this.btnenregistrer.Size = new System.Drawing.Size(109, 30);
            this.btnenregistrer.TabIndex = 91;
            this.btnenregistrer.Text = "Enregistrer";
            this.btnenregistrer.Click += new System.EventHandler(this.Btnenregistrer_Click);
            // 
            // txtEmail
            // 
            this.txtEmail.BackColor = System.Drawing.Color.Transparent;
            this.txtEmail.BaseColor = System.Drawing.Color.White;
            this.txtEmail.BorderColor = System.Drawing.Color.Silver;
            this.txtEmail.BorderSize = 1;
            this.txtEmail.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtEmail.FocusedBaseColor = System.Drawing.Color.White;
            this.txtEmail.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtEmail.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmail.Location = new System.Drawing.Point(286, 71);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.PasswordChar = '\0';
            this.txtEmail.Radius = 10;
            this.txtEmail.SelectedText = "";
            this.txtEmail.Size = new System.Drawing.Size(246, 35);
            this.txtEmail.TabIndex = 94;
            this.txtEmail.Text = "Email du fournisseur";
            this.txtEmail.Enter += new System.EventHandler(this.GunaTextBox1_Enter);
            this.txtEmail.Leave += new System.EventHandler(this.TxtEmail_Leave);
            // 
            // gunaLabel1
            // 
            this.gunaLabel1.AutoSize = true;
            this.gunaLabel1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.gunaLabel1.Location = new System.Drawing.Point(282, 48);
            this.gunaLabel1.Name = "gunaLabel1";
            this.gunaLabel1.Size = new System.Drawing.Size(113, 19);
            this.gunaLabel1.TabIndex = 93;
            this.gunaLabel1.Text = "Email fournisseur";
            // 
            // FRM_Ajouter_Modifier_fourniss
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(254)))), ((int)(((byte)(226)))));
            this.ClientSize = new System.Drawing.Size(544, 240);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.gunaLabel1);
            this.Controls.Add(this.btnactualiser);
            this.Controls.Add(this.btnenregistrer);
            this.Controls.Add(this.txtNomFournisseur);
            this.Controls.Add(this.gunaLabel3);
            this.Controls.Add(this.txtTelephoneFournisseur);
            this.Controls.Add(this.gunaLabel4);
            this.Controls.Add(this.txtAdresseFournisseur);
            this.Controls.Add(this.gunaLabel2);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FRM_Ajouter_Modifier_fourniss";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FRM_Ajouter_Modifier_fourniss";
            this.Load += new System.EventHandler(this.FRM_Ajouter_Modifier_fourniss_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel1;
        private Guna.UI.WinForms.GunaButton btnquitter;
        public Guna.UI.WinForms.GunaLabel IbITiTre;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        public Guna.UI.WinForms.GunaTextBox txtNomFournisseur;
        private Guna.UI.WinForms.GunaLabel gunaLabel3;
        public Guna.UI.WinForms.GunaTextBox txtTelephoneFournisseur;
        private Guna.UI.WinForms.GunaLabel gunaLabel4;
        public Guna.UI.WinForms.GunaTextBox txtAdresseFournisseur;
        private Guna.UI.WinForms.GunaLabel gunaLabel2;
        public Guna.UI.WinForms.GunaButton btnactualiser;
        private Guna.UI.WinForms.GunaButton btnenregistrer;
        public Guna.UI.WinForms.GunaTextBox txtEmail;
        private Guna.UI.WinForms.GunaLabel gunaLabel1;
    }
}