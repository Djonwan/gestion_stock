namespace gestion_projet.PL
{
    partial class FRM_Ajouter_Modifier_Categorie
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnquitter = new Guna.UI.WinForms.GunaButton();
            this.lbTitre = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.txtNom = new Guna.UI.WinForms.GunaTextBox();
            this.gunaLabel2 = new Guna.UI.WinForms.GunaLabel();
            this.btnenregistrer = new Guna.UI.WinForms.GunaButton();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(210)))));
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 162);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(336, 3);
            this.panel1.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(210)))));
            this.panel2.Controls.Add(this.btnquitter);
            this.panel2.Controls.Add(this.lbTitre);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(336, 36);
            this.panel2.TabIndex = 1;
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
            this.btnquitter.Location = new System.Drawing.Point(301, 8);
            this.btnquitter.Name = "btnquitter";
            this.btnquitter.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.btnquitter.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnquitter.OnHoverForeColor = System.Drawing.Color.White;
            this.btnquitter.OnHoverImage = null;
            this.btnquitter.OnPressedColor = System.Drawing.Color.Black;
            this.btnquitter.Size = new System.Drawing.Size(30, 25);
            this.btnquitter.TabIndex = 25;
            this.btnquitter.Click += new System.EventHandler(this.Btnquitter_Click);
            // 
            // lbTitre
            // 
            this.lbTitre.AutoSize = true;
            this.lbTitre.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTitre.ForeColor = System.Drawing.Color.FloralWhite;
            this.lbTitre.Location = new System.Drawing.Point(3, 9);
            this.lbTitre.Name = "lbTitre";
            this.lbTitre.Size = new System.Drawing.Size(109, 18);
            this.lbTitre.TabIndex = 6;
            this.lbTitre.Text = "Ajout Categorie";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(210)))));
            this.panel3.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel3.Location = new System.Drawing.Point(0, 36);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(3, 126);
            this.panel3.TabIndex = 1;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(210)))));
            this.panel4.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel4.Location = new System.Drawing.Point(333, 36);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(3, 126);
            this.panel4.TabIndex = 1;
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
            this.txtNom.Location = new System.Drawing.Point(10, 74);
            this.txtNom.Name = "txtNom";
            this.txtNom.PasswordChar = '\0';
            this.txtNom.Radius = 10;
            this.txtNom.SelectedText = "";
            this.txtNom.Size = new System.Drawing.Size(312, 32);
            this.txtNom.TabIndex = 84;
            this.txtNom.Text = "Nom de Categorie";
            this.txtNom.Enter += new System.EventHandler(this.TxtNom_Enter_1);
            this.txtNom.Leave += new System.EventHandler(this.TxtNom_Leave_1);
            // 
            // gunaLabel2
            // 
            this.gunaLabel2.AutoSize = true;
            this.gunaLabel2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gunaLabel2.Location = new System.Drawing.Point(12, 51);
            this.gunaLabel2.Name = "gunaLabel2";
            this.gunaLabel2.Size = new System.Drawing.Size(96, 17);
            this.gunaLabel2.TabIndex = 82;
            this.gunaLabel2.Text = "Nom categorie";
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
            this.btnenregistrer.Location = new System.Drawing.Point(98, 121);
            this.btnenregistrer.Name = "btnenregistrer";
            this.btnenregistrer.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.btnenregistrer.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnenregistrer.OnHoverForeColor = System.Drawing.Color.White;
            this.btnenregistrer.OnHoverImage = null;
            this.btnenregistrer.OnPressedColor = System.Drawing.Color.Black;
            this.btnenregistrer.Radius = 15;
            this.btnenregistrer.Size = new System.Drawing.Size(103, 32);
            this.btnenregistrer.TabIndex = 85;
            this.btnenregistrer.Text = "Enregistrer";
            this.btnenregistrer.Click += new System.EventHandler(this.Btnenregistrer_Click_1);
            // 
            // FRM_Ajouter_Modifier_Categorie
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(254)))), ((int)(((byte)(226)))));
            this.ClientSize = new System.Drawing.Size(336, 165);
            this.Controls.Add(this.btnenregistrer);
            this.Controls.Add(this.txtNom);
            this.Controls.Add(this.gunaLabel2);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FRM_Ajouter_Modifier_Categorie";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FRM_Ajouter_Modifier_Categorie";
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        public System.Windows.Forms.Label lbTitre;
        private Guna.UI.WinForms.GunaButton btnquitter;
        public Guna.UI.WinForms.GunaTextBox txtNom;
        private Guna.UI.WinForms.GunaLabel gunaLabel2;
        private Guna.UI.WinForms.GunaButton btnenregistrer;
    }
}