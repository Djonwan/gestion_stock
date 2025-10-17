namespace gestion_projet.PL
{
    partial class FRM_Produit_Stock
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
            this.btnEnregistrerValider = new System.Windows.Forms.Button();
            this.grpproduit = new System.Windows.Forms.GroupBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lbliStock = new System.Windows.Forms.Label();
            this.lblijjj = new System.Windows.Forms.Label();
            this.lblprixStock = new System.Windows.Forms.Label();
            this.lblStock = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblnomStock = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtTotalStock = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtQuantiteStock = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.grpproduit.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnEnregistrerValider
            // 
            this.btnEnregistrerValider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(85)))), ((int)(((byte)(0)))));
            this.btnEnregistrerValider.FlatAppearance.BorderSize = 0;
            this.btnEnregistrerValider.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnregistrerValider.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEnregistrerValider.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnEnregistrerValider.Location = new System.Drawing.Point(133, 231);
            this.btnEnregistrerValider.Name = "btnEnregistrerValider";
            this.btnEnregistrerValider.Size = new System.Drawing.Size(169, 30);
            this.btnEnregistrerValider.TabIndex = 34;
            this.btnEnregistrerValider.Text = "Enregistrer";
            this.btnEnregistrerValider.UseVisualStyleBackColor = false;
            this.btnEnregistrerValider.Click += new System.EventHandler(this.BtnEnregistrerValider_Click);
            // 
            // grpproduit
            // 
            this.grpproduit.Controls.Add(this.groupBox1);
            this.grpproduit.Controls.Add(this.txtTotalStock);
            this.grpproduit.Controls.Add(this.txtQuantiteStock);
            this.grpproduit.Controls.Add(this.label4);
            this.grpproduit.Controls.Add(this.label5);
            this.grpproduit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpproduit.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.grpproduit.Location = new System.Drawing.Point(12, 13);
            this.grpproduit.Name = "grpproduit";
            this.grpproduit.Size = new System.Drawing.Size(394, 212);
            this.grpproduit.TabIndex = 33;
            this.grpproduit.TabStop = false;
            this.grpproduit.Text = "Stock Produit";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.panel1);
            this.groupBox1.Controls.Add(this.lbliStock);
            this.groupBox1.Controls.Add(this.lblijjj);
            this.groupBox1.Controls.Add(this.lblprixStock);
            this.groupBox1.Controls.Add(this.lblStock);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.lblnomStock);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.groupBox1.Location = new System.Drawing.Point(6, 25);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(382, 129);
            this.groupBox1.TabIndex = 10;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Detail Produit";
            // 
            // lbliStock
            // 
            this.lbliStock.AutoSize = true;
            this.lbliStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbliStock.ForeColor = System.Drawing.Color.FloralWhite;
            this.lbliStock.Location = new System.Drawing.Point(74, 33);
            this.lbliStock.Name = "lbliStock";
            this.lbliStock.Size = new System.Drawing.Size(20, 16);
            this.lbliStock.TabIndex = 23;
            this.lbliStock.Text = "LI";
            // 
            // lblijjj
            // 
            this.lblijjj.AutoSize = true;
            this.lblijjj.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblijjj.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblijjj.Location = new System.Drawing.Point(6, 33);
            this.lblijjj.Name = "lblijjj";
            this.lblijjj.Size = new System.Drawing.Size(26, 18);
            this.lblijjj.TabIndex = 22;
            this.lblijjj.Text = "Id:";
            // 
            // lblprixStock
            // 
            this.lblprixStock.AutoSize = true;
            this.lblprixStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblprixStock.ForeColor = System.Drawing.Color.FloralWhite;
            this.lblprixStock.Location = new System.Drawing.Point(300, 83);
            this.lblprixStock.Name = "lblprixStock";
            this.lblprixStock.Size = new System.Drawing.Size(25, 16);
            this.lblprixStock.TabIndex = 21;
            this.lblprixStock.Text = "Lp";
            // 
            // lblStock
            // 
            this.lblStock.AutoSize = true;
            this.lblStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStock.ForeColor = System.Drawing.Color.FloralWhite;
            this.lblStock.Location = new System.Drawing.Point(119, 83);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(24, 16);
            this.lblStock.TabIndex = 20;
            this.lblStock.Text = "Ls";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label6.Location = new System.Drawing.Point(201, 83);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(83, 18);
            this.label6.TabIndex = 19;
            this.label6.Text = "Prix achat";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label3.Location = new System.Drawing.Point(6, 81);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(107, 18);
            this.label3.TabIndex = 18;
            this.label3.Text = "Stock actuel:";
            // 
            // lblnomStock
            // 
            this.lblnomStock.AutoSize = true;
            this.lblnomStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblnomStock.ForeColor = System.Drawing.Color.FloralWhite;
            this.lblnomStock.Location = new System.Drawing.Point(301, 33);
            this.lblnomStock.Name = "lblnomStock";
            this.lblnomStock.Size = new System.Drawing.Size(24, 16);
            this.lblnomStock.TabIndex = 17;
            this.lblnomStock.Text = "Ln";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label2.Location = new System.Drawing.Point(201, 31);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 18);
            this.label2.TabIndex = 14;
            this.label2.Text = "Produit:";
            // 
            // txtTotalStock
            // 
            this.txtTotalStock.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtTotalStock.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTotalStock.Enabled = false;
            this.txtTotalStock.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotalStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtTotalStock.Location = new System.Drawing.Point(229, 176);
            this.txtTotalStock.Multiline = true;
            this.txtTotalStock.Name = "txtTotalStock";
            this.txtTotalStock.Size = new System.Drawing.Size(142, 22);
            this.txtTotalStock.TabIndex = 21;
            this.txtTotalStock.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FloralWhite;
            this.label4.Location = new System.Drawing.Point(235, 157);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(124, 16);
            this.label4.TabIndex = 20;
            this.label4.Text = "--Total--------------";
            // 
            // txtQuantiteStock
            // 
            this.txtQuantiteStock.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtQuantiteStock.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtQuantiteStock.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQuantiteStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtQuantiteStock.Location = new System.Drawing.Point(21, 176);
            this.txtQuantiteStock.Multiline = true;
            this.txtQuantiteStock.Name = "txtQuantiteStock";
            this.txtQuantiteStock.Size = new System.Drawing.Size(142, 22);
            this.txtQuantiteStock.TabIndex = 19;
            this.txtQuantiteStock.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtQuantiteStock.TextChanged += new System.EventHandler(this.TxtQuantiteStock_TextChanged);
            this.txtQuantiteStock.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtQuantiteStock_KeyPress);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FloralWhite;
            this.label5.Location = new System.Drawing.Point(27, 157);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(136, 16);
            this.label5.TabIndex = 18;
            this.label5.Text = "--Quantie-------------";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.ForeColor = System.Drawing.Color.White;
            this.panel1.Location = new System.Drawing.Point(176, 9);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1, 120);
            this.panel1.TabIndex = 24;
            // 
            // FRM_Produit_Stock
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(210)))));
            this.ClientSize = new System.Drawing.Size(414, 268);
            this.Controls.Add(this.btnEnregistrerValider);
            this.Controls.Add(this.grpproduit);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "FRM_Produit_Stock";
            this.Text = "FRM_Produit_Stock";
            this.grpproduit.ResumeLayout(false);
            this.grpproduit.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnEnregistrerValider;
        public System.Windows.Forms.GroupBox grpproduit;
        private System.Windows.Forms.GroupBox groupBox1;
        public System.Windows.Forms.Label lbliStock;
        private System.Windows.Forms.Label lblijjj;
        public System.Windows.Forms.Label lblprixStock;
        public System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label3;
        public System.Windows.Forms.Label lblnomStock;
        private System.Windows.Forms.Label label2;
        public System.Windows.Forms.TextBox txtTotalStock;
        private System.Windows.Forms.Label label4;
        public System.Windows.Forms.TextBox txtQuantiteStock;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panel1;
    }
}