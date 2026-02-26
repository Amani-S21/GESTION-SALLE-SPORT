namespace GESTION_SALLE_SPORT.Formulaires
{
    partial class FrmRapportAbonne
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmRapportAbonne));
            this.btnListePaiement = new System.Windows.Forms.Button();
            this.btnListeAbonnement = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnActualisr = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTotalAbonnes = new System.Windows.Forms.Label();
            this.lblTotalPaiement = new System.Windows.Forms.Label();
            this.lblTotalUtilisateurs = new System.Windows.Forms.Label();
            this.btnListeAbonnes = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnListePaiement
            // 
            this.btnListePaiement.BackColor = System.Drawing.Color.White;
            this.btnListePaiement.Font = new System.Drawing.Font("Century Gothic", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnListePaiement.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnListePaiement.Location = new System.Drawing.Point(64, 46);
            this.btnListePaiement.Name = "btnListePaiement";
            this.btnListePaiement.Size = new System.Drawing.Size(378, 149);
            this.btnListePaiement.TabIndex = 18;
            this.btnListePaiement.Text = "Liste Paiement";
            this.btnListePaiement.UseVisualStyleBackColor = false;
            this.btnListePaiement.Click += new System.EventHandler(this.btnListePaiement_Click);
            // 
            // btnListeAbonnement
            // 
            this.btnListeAbonnement.BackColor = System.Drawing.Color.White;
            this.btnListeAbonnement.Font = new System.Drawing.Font("Century Gothic", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnListeAbonnement.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnListeAbonnement.Location = new System.Drawing.Point(64, 252);
            this.btnListeAbonnement.Name = "btnListeAbonnement";
            this.btnListeAbonnement.Size = new System.Drawing.Size(378, 149);
            this.btnListeAbonnement.TabIndex = 19;
            this.btnListeAbonnement.Text = "Liste Abonnement";
            this.btnListeAbonnement.UseVisualStyleBackColor = false;
            this.btnListeAbonnement.Click += new System.EventHandler(this.btnListeAbonnement_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnActualisr);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.lblTotalAbonnes);
            this.groupBox1.Controls.Add(this.lblTotalPaiement);
            this.groupBox1.Controls.Add(this.lblTotalUtilisateurs);
            this.groupBox1.Font = new System.Drawing.Font("Century Gothic", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(64, 446);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(838, 555);
            this.groupBox1.TabIndex = 20;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Statistiques";
            // 
            // btnActualisr
            // 
            this.btnActualisr.Location = new System.Drawing.Point(491, 404);
            this.btnActualisr.Name = "btnActualisr";
            this.btnActualisr.Size = new System.Drawing.Size(240, 96);
            this.btnActualisr.TabIndex = 6;
            this.btnActualisr.Text = "Actualiser";
            this.btnActualisr.UseVisualStyleBackColor = true;
            this.btnActualisr.Click += new System.EventHandler(this.btnActualisr_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Century Gothic", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(41, 300);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(313, 43);
            this.label3.TabIndex = 5;
            this.label3.Text = "Total Paiements :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(41, 205);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(287, 43);
            this.label2.TabIndex = 4;
            this.label2.Text = "Total abonnes :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(41, 109);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(309, 43);
            this.label1.TabIndex = 3;
            this.label1.Text = "Total utilisateurs :";
            // 
            // lblTotalAbonnes
            // 
            this.lblTotalAbonnes.AutoSize = true;
            this.lblTotalAbonnes.Font = new System.Drawing.Font("Century Gothic", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalAbonnes.Location = new System.Drawing.Point(360, 190);
            this.lblTotalAbonnes.Name = "lblTotalAbonnes";
            this.lblTotalAbonnes.Size = new System.Drawing.Size(398, 58);
            this.lblTotalAbonnes.TabIndex = 2;
            this.lblTotalAbonnes.Text = "lblTotalAbonnes";
            // 
            // lblTotalPaiement
            // 
            this.lblTotalPaiement.AutoSize = true;
            this.lblTotalPaiement.Font = new System.Drawing.Font("Century Gothic", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalPaiement.Location = new System.Drawing.Point(360, 287);
            this.lblTotalPaiement.Name = "lblTotalPaiement";
            this.lblTotalPaiement.Size = new System.Drawing.Size(171, 58);
            this.lblTotalPaiement.TabIndex = 1;
            this.lblTotalPaiement.Text = "label1";
            // 
            // lblTotalUtilisateurs
            // 
            this.lblTotalUtilisateurs.AutoSize = true;
            this.lblTotalUtilisateurs.Font = new System.Drawing.Font("Century Gothic", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalUtilisateurs.Location = new System.Drawing.Point(360, 94);
            this.lblTotalUtilisateurs.Name = "lblTotalUtilisateurs";
            this.lblTotalUtilisateurs.Size = new System.Drawing.Size(171, 58);
            this.lblTotalUtilisateurs.TabIndex = 0;
            this.lblTotalUtilisateurs.Text = "label1";
            // 
            // btnListeAbonnes
            // 
            this.btnListeAbonnes.BackColor = System.Drawing.Color.White;
            this.btnListeAbonnes.Font = new System.Drawing.Font("Century Gothic", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnListeAbonnes.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnListeAbonnes.Location = new System.Drawing.Point(505, 46);
            this.btnListeAbonnes.Name = "btnListeAbonnes";
            this.btnListeAbonnes.Size = new System.Drawing.Size(378, 149);
            this.btnListeAbonnes.TabIndex = 22;
            this.btnListeAbonnes.Text = "Liste Abonnes";
            this.btnListeAbonnes.UseVisualStyleBackColor = false;
            this.btnListeAbonnes.Click += new System.EventHandler(this.btnListeAbonnes_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(990, 23);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(552, 548);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 21;
            this.pictureBox1.TabStop = false;
            // 
            // FrmRapportAbonne
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1600, 1050);
            this.Controls.Add(this.btnListeAbonnes);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnListeAbonnement);
            this.Controls.Add(this.btnListePaiement);
            this.Name = "FrmRapportAbonne";
            this.Text = "FrmRapportAbonne";
            this.Load += new System.EventHandler(this.FrmRapportAbonne_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnListePaiement;
        private System.Windows.Forms.Button btnListeAbonnement;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTotalAbonnes;
        private System.Windows.Forms.Label lblTotalPaiement;
        private System.Windows.Forms.Label lblTotalUtilisateurs;
        private System.Windows.Forms.Button btnActualisr;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnListeAbonnes;
    }
}