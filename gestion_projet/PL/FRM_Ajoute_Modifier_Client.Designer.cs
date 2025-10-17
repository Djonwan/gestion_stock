namespace gestion_projet.PL
{
    partial class FRM_Ajoute_Modifier_Client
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
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.IbITiTre = new Guna.UI.WinForms.GunaLabel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnquitter = new Guna.UI.WinForms.GunaButton();
            this.btnactualiser = new Guna.UI.WinForms.GunaButton();
            this.btnenregistrer = new Guna.UI.WinForms.GunaButton();
            this.txtNom = new Guna.UI.WinForms.GunaTextBox();
            this.gunaLabel3 = new Guna.UI.WinForms.GunaLabel();
            this.txtTelephone = new Guna.UI.WinForms.GunaTextBox();
            this.gunaLabel4 = new Guna.UI.WinForms.GunaLabel();
            this.txtAdresse = new Guna.UI.WinForms.GunaTextBox();
            this.gunaLabel1 = new Guna.UI.WinForms.GunaLabel();
            this.txtPrenom = new Guna.UI.WinForms.GunaTextBox();
            this.gunaLabel2 = new Guna.UI.WinForms.GunaLabel();
            this.gunaLabel5 = new Guna.UI.WinForms.GunaLabel();
            this.txtPays = new Guna.UI.WinForms.GunaTextBox();
            this.gunaLabel6 = new Guna.UI.WinForms.GunaLabel();
            this.txtVille = new Guna.UI.WinForms.GunaTextBox();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(210)))));
            this.panel3.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel3.Location = new System.Drawing.Point(587, 36);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(2, 306);
            this.panel3.TabIndex = 1;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(210)))));
            this.panel4.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel4.Location = new System.Drawing.Point(3, 340);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(584, 2);
            this.panel4.TabIndex = 1;
            // 
            // IbITiTre
            // 
            this.IbITiTre.AutoSize = true;
            this.IbITiTre.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IbITiTre.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.IbITiTre.Location = new System.Drawing.Point(3, 9);
            this.IbITiTre.Name = "IbITiTre";
            this.IbITiTre.Size = new System.Drawing.Size(105, 21);
            this.IbITiTre.TabIndex = 21;
            this.IbITiTre.Text = "Ajouter Client";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(210)))));
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.Location = new System.Drawing.Point(0, 36);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(3, 306);
            this.panel2.TabIndex = 1;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(210)))));
            this.panel1.Controls.Add(this.btnquitter);
            this.panel1.Controls.Add(this.IbITiTre);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(589, 36);
            this.panel1.TabIndex = 0;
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
            this.btnquitter.Location = new System.Drawing.Point(556, 5);
            this.btnquitter.Name = "btnquitter";
            this.btnquitter.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.btnquitter.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnquitter.OnHoverForeColor = System.Drawing.Color.White;
            this.btnquitter.OnHoverImage = null;
            this.btnquitter.OnPressedColor = System.Drawing.Color.Black;
            this.btnquitter.Size = new System.Drawing.Size(30, 25);
            this.btnquitter.TabIndex = 24;
            this.btnquitter.Click += new System.EventHandler(this.Btnquitter_Click_1);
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
            this.btnactualiser.Location = new System.Drawing.Point(305, 300);
            this.btnactualiser.Name = "btnactualiser";
            this.btnactualiser.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.btnactualiser.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnactualiser.OnHoverForeColor = System.Drawing.Color.White;
            this.btnactualiser.OnHoverImage = null;
            this.btnactualiser.OnPressedColor = System.Drawing.Color.Black;
            this.btnactualiser.Radius = 15;
            this.btnactualiser.Size = new System.Drawing.Size(106, 30);
            this.btnactualiser.TabIndex = 23;
            this.btnactualiser.Text = "   Actualiser";
            this.btnactualiser.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btnactualiser.Click += new System.EventHandler(this.Btnactualiser_Click_1);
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
            this.btnenregistrer.Location = new System.Drawing.Point(457, 300);
            this.btnenregistrer.Name = "btnenregistrer";
            this.btnenregistrer.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.btnenregistrer.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnenregistrer.OnHoverForeColor = System.Drawing.Color.White;
            this.btnenregistrer.OnHoverImage = null;
            this.btnenregistrer.OnPressedColor = System.Drawing.Color.Black;
            this.btnenregistrer.Radius = 15;
            this.btnenregistrer.Size = new System.Drawing.Size(109, 30);
            this.btnenregistrer.TabIndex = 22;
            this.btnenregistrer.Text = "Enregistrer";
            this.btnenregistrer.Click += new System.EventHandler(this.Btnenregistrer_Click_1);
            // 
            // txtNom
            // 
            this.txtNom.BackColor = System.Drawing.Color.Transparent;
            this.txtNom.BaseColor = System.Drawing.Color.White;
            this.txtNom.BorderColor = System.Drawing.Color.Silver;
            this.txtNom.BorderSize = 1;
            this.txtNom.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNom.FocusedBaseColor = System.Drawing.Color.White;
            this.txtNom.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtNom.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.txtNom.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNom.Location = new System.Drawing.Point(10, 77);
            this.txtNom.Name = "txtNom";
            this.txtNom.PasswordChar = '\0';
            this.txtNom.Radius = 10;
            this.txtNom.SelectedText = "";
            this.txtNom.Size = new System.Drawing.Size(245, 35);
            this.txtNom.TabIndex = 81;
            this.txtNom.Text = "Nom de Client";
            this.txtNom.Enter += new System.EventHandler(this.TxtNom_Enter_1);
            this.txtNom.Leave += new System.EventHandler(this.TxtNom_Leave_1);
            // 
            // gunaLabel3
            // 
            this.gunaLabel3.AutoSize = true;
            this.gunaLabel3.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.gunaLabel3.Location = new System.Drawing.Point(301, 135);
            this.gunaLabel3.Name = "gunaLabel3";
            this.gunaLabel3.Size = new System.Drawing.Size(118, 20);
            this.gunaLabel3.TabIndex = 80;
            this.gunaLabel3.Text = "Telephone client";
            // 
            // txtTelephone
            // 
            this.txtTelephone.BackColor = System.Drawing.Color.Transparent;
            this.txtTelephone.BaseColor = System.Drawing.Color.White;
            this.txtTelephone.BorderColor = System.Drawing.Color.Silver;
            this.txtTelephone.BorderSize = 1;
            this.txtTelephone.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTelephone.FocusedBaseColor = System.Drawing.Color.White;
            this.txtTelephone.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtTelephone.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.txtTelephone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTelephone.Location = new System.Drawing.Point(305, 158);
            this.txtTelephone.Name = "txtTelephone";
            this.txtTelephone.PasswordChar = '\0';
            this.txtTelephone.Radius = 10;
            this.txtTelephone.SelectedText = "";
            this.txtTelephone.Size = new System.Drawing.Size(261, 35);
            this.txtTelephone.TabIndex = 79;
            this.txtTelephone.Text = "Telephone du Client";
            this.txtTelephone.Enter += new System.EventHandler(this.TxtTelephone_Enter_1);
            this.txtTelephone.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtTelephone_KeyPress_1);
            this.txtTelephone.Leave += new System.EventHandler(this.TxtTelephone_Leave_1);
            // 
            // gunaLabel4
            // 
            this.gunaLabel4.AutoSize = true;
            this.gunaLabel4.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.gunaLabel4.Location = new System.Drawing.Point(12, 135);
            this.gunaLabel4.Name = "gunaLabel4";
            this.gunaLabel4.Size = new System.Drawing.Size(101, 20);
            this.gunaLabel4.TabIndex = 78;
            this.gunaLabel4.Text = "Adresse client";
            // 
            // txtAdresse
            // 
            this.txtAdresse.BackColor = System.Drawing.Color.Transparent;
            this.txtAdresse.BaseColor = System.Drawing.Color.White;
            this.txtAdresse.BorderColor = System.Drawing.Color.Silver;
            this.txtAdresse.BorderSize = 1;
            this.txtAdresse.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtAdresse.FocusedBaseColor = System.Drawing.Color.White;
            this.txtAdresse.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtAdresse.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.txtAdresse.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAdresse.Location = new System.Drawing.Point(10, 158);
            this.txtAdresse.Name = "txtAdresse";
            this.txtAdresse.PasswordChar = '\0';
            this.txtAdresse.Radius = 10;
            this.txtAdresse.SelectedText = "";
            this.txtAdresse.Size = new System.Drawing.Size(261, 35);
            this.txtAdresse.TabIndex = 77;
            this.txtAdresse.Text = "Adresse du Client";
            this.txtAdresse.Enter += new System.EventHandler(this.TxtAdresse_Enter_1);
            this.txtAdresse.Leave += new System.EventHandler(this.TxtAdresse_Leave_1);
            // 
            // gunaLabel1
            // 
            this.gunaLabel1.AutoSize = true;
            this.gunaLabel1.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.gunaLabel1.Location = new System.Drawing.Point(301, 54);
            this.gunaLabel1.Name = "gunaLabel1";
            this.gunaLabel1.Size = new System.Drawing.Size(100, 20);
            this.gunaLabel1.TabIndex = 76;
            this.gunaLabel1.Text = "Prenom client";
            // 
            // txtPrenom
            // 
            this.txtPrenom.BackColor = System.Drawing.Color.Transparent;
            this.txtPrenom.BaseColor = System.Drawing.Color.White;
            this.txtPrenom.BorderColor = System.Drawing.Color.Silver;
            this.txtPrenom.BorderSize = 1;
            this.txtPrenom.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPrenom.FocusedBaseColor = System.Drawing.Color.White;
            this.txtPrenom.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtPrenom.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.txtPrenom.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPrenom.Location = new System.Drawing.Point(305, 77);
            this.txtPrenom.Name = "txtPrenom";
            this.txtPrenom.PasswordChar = '\0';
            this.txtPrenom.Radius = 10;
            this.txtPrenom.SelectedText = "";
            this.txtPrenom.Size = new System.Drawing.Size(261, 35);
            this.txtPrenom.TabIndex = 75;
            this.txtPrenom.Text = "Prenom de Client";
            this.txtPrenom.Enter += new System.EventHandler(this.TxtPrenom_Enter_1);
            this.txtPrenom.Leave += new System.EventHandler(this.TxtPrenom_Leave_1);
            // 
            // gunaLabel2
            // 
            this.gunaLabel2.AutoSize = true;
            this.gunaLabel2.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gunaLabel2.Location = new System.Drawing.Point(12, 54);
            this.gunaLabel2.Name = "gunaLabel2";
            this.gunaLabel2.Size = new System.Drawing.Size(82, 20);
            this.gunaLabel2.TabIndex = 74;
            this.gunaLabel2.Text = "Nom client";
            // 
            // gunaLabel5
            // 
            this.gunaLabel5.AutoSize = true;
            this.gunaLabel5.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.gunaLabel5.Location = new System.Drawing.Point(301, 221);
            this.gunaLabel5.Name = "gunaLabel5";
            this.gunaLabel5.Size = new System.Drawing.Size(77, 20);
            this.gunaLabel5.TabIndex = 85;
            this.gunaLabel5.Text = "Pays client";
            // 
            // txtPays
            // 
            this.txtPays.BackColor = System.Drawing.Color.Transparent;
            this.txtPays.BaseColor = System.Drawing.Color.White;
            this.txtPays.BorderColor = System.Drawing.Color.Silver;
            this.txtPays.BorderSize = 1;
            this.txtPays.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPays.FocusedBaseColor = System.Drawing.Color.White;
            this.txtPays.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtPays.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.txtPays.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPays.Location = new System.Drawing.Point(305, 244);
            this.txtPays.Name = "txtPays";
            this.txtPays.PasswordChar = '\0';
            this.txtPays.Radius = 10;
            this.txtPays.SelectedText = "";
            this.txtPays.Size = new System.Drawing.Size(261, 35);
            this.txtPays.TabIndex = 84;
            this.txtPays.Text = "Pays du Client";
            this.txtPays.Enter += new System.EventHandler(this.TxtPays_Enter_1);
            this.txtPays.Leave += new System.EventHandler(this.TxtPays_Leave_1);
            // 
            // gunaLabel6
            // 
            this.gunaLabel6.AutoSize = true;
            this.gunaLabel6.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.gunaLabel6.Location = new System.Drawing.Point(12, 221);
            this.gunaLabel6.Name = "gunaLabel6";
            this.gunaLabel6.Size = new System.Drawing.Size(78, 20);
            this.gunaLabel6.TabIndex = 83;
            this.gunaLabel6.Text = "Ville client";
            // 
            // txtVille
            // 
            this.txtVille.BackColor = System.Drawing.Color.Transparent;
            this.txtVille.BaseColor = System.Drawing.Color.White;
            this.txtVille.BorderColor = System.Drawing.Color.Silver;
            this.txtVille.BorderSize = 1;
            this.txtVille.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtVille.FocusedBaseColor = System.Drawing.Color.White;
            this.txtVille.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtVille.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.txtVille.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtVille.Location = new System.Drawing.Point(10, 244);
            this.txtVille.Name = "txtVille";
            this.txtVille.PasswordChar = '\0';
            this.txtVille.Radius = 10;
            this.txtVille.SelectedText = "";
            this.txtVille.Size = new System.Drawing.Size(261, 35);
            this.txtVille.TabIndex = 82;
            this.txtVille.Text = "Ville du Client";
            this.txtVille.Enter += new System.EventHandler(this.TxtVille_Enter);
            this.txtVille.Leave += new System.EventHandler(this.TxtVille_Leave_1);
            // 
            // FRM_Ajoute_Modifier_Client
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(254)))), ((int)(((byte)(226)))));
            this.ClientSize = new System.Drawing.Size(589, 342);
            this.Controls.Add(this.gunaLabel5);
            this.Controls.Add(this.txtPays);
            this.Controls.Add(this.gunaLabel6);
            this.Controls.Add(this.txtVille);
            this.Controls.Add(this.txtNom);
            this.Controls.Add(this.gunaLabel3);
            this.Controls.Add(this.txtTelephone);
            this.Controls.Add(this.gunaLabel4);
            this.Controls.Add(this.txtAdresse);
            this.Controls.Add(this.gunaLabel1);
            this.Controls.Add(this.txtPrenom);
            this.Controls.Add(this.gunaLabel2);
            this.Controls.Add(this.btnactualiser);
            this.Controls.Add(this.btnenregistrer);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FRM_Ajoute_Modifier_Client";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FRM_Ajoute_Modifier_Client";
            this.Load += new System.EventHandler(this.FRM_Ajoute_Modifier_Client_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        public Guna.UI.WinForms.GunaLabel IbITiTre;
        private Guna.UI.WinForms.GunaButton btnenregistrer;
        private Guna.UI.WinForms.GunaButton btnquitter;
        public Guna.UI.WinForms.GunaButton btnactualiser;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel1;
        public Guna.UI.WinForms.GunaTextBox txtNom;
        private Guna.UI.WinForms.GunaLabel gunaLabel3;
        public Guna.UI.WinForms.GunaTextBox txtTelephone;
        private Guna.UI.WinForms.GunaLabel gunaLabel4;
        public Guna.UI.WinForms.GunaTextBox txtAdresse;
        private Guna.UI.WinForms.GunaLabel gunaLabel1;
        public Guna.UI.WinForms.GunaTextBox txtPrenom;
        private Guna.UI.WinForms.GunaLabel gunaLabel2;
        private Guna.UI.WinForms.GunaLabel gunaLabel5;
        public Guna.UI.WinForms.GunaTextBox txtPays;
        private Guna.UI.WinForms.GunaLabel gunaLabel6;
        public Guna.UI.WinForms.GunaTextBox txtVille;
    }
}