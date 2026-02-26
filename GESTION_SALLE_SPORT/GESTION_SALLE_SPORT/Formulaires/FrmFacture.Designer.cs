namespace GESTION_SALLE_SPORT.Formulaires
{
    partial class FrmFacture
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmFacture));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.cmbPaiement = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cmbAbonne = new System.Windows.Forms.ComboBox();
            this.dtpDateEmission = new System.Windows.Forms.DateTimePicker();
            this.cmbAbonnement = new System.Windows.Forms.ComboBox();
            this.btnImprimerFacture = new System.Windows.Forms.Button();
            this.btnEnregistrer = new System.Windows.Forms.Button();
            this.dgvListeFacture = new System.Windows.Forms.DataGridView();
            this.txtMontant = new System.Windows.Forms.TextBox();
            this.txtId = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListeFacture)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.pictureBox1);
            this.groupBox1.Controls.Add(this.cmbPaiement);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.cmbAbonne);
            this.groupBox1.Controls.Add(this.dtpDateEmission);
            this.groupBox1.Controls.Add(this.cmbAbonnement);
            this.groupBox1.Controls.Add(this.btnImprimerFacture);
            this.groupBox1.Controls.Add(this.btnEnregistrer);
            this.groupBox1.Controls.Add(this.dgvListeFacture);
            this.groupBox1.Controls.Add(this.txtMontant);
            this.groupBox1.Controls.Add(this.txtId);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new System.Drawing.Font("Century Gothic", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(141, 56);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1623, 982);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "FACTURE";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(1340, 102);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(241, 251);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 25;
            this.pictureBox1.TabStop = false;
            // 
            // cmbPaiement
            // 
            this.cmbPaiement.FormattingEnabled = true;
            this.cmbPaiement.Location = new System.Drawing.Point(294, 292);
            this.cmbPaiement.Name = "cmbPaiement";
            this.cmbPaiement.Size = new System.Drawing.Size(638, 42);
            this.cmbPaiement.TabIndex = 24;
            this.cmbPaiement.SelectedIndexChanged += new System.EventHandler(this.comboBox3_SelectedIndexChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Century Gothic", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(6, 295);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(162, 34);
            this.label7.TabIndex = 23;
            this.label7.Text = "Paiement :";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // cmbAbonne
            // 
            this.cmbAbonne.FormattingEnabled = true;
            this.cmbAbonne.Location = new System.Drawing.Point(294, 130);
            this.cmbAbonne.Name = "cmbAbonne";
            this.cmbAbonne.Size = new System.Drawing.Size(638, 42);
            this.cmbAbonne.TabIndex = 22;
            // 
            // dtpDateEmission
            // 
            this.dtpDateEmission.Location = new System.Drawing.Point(294, 375);
            this.dtpDateEmission.Name = "dtpDateEmission";
            this.dtpDateEmission.Size = new System.Drawing.Size(638, 42);
            this.dtpDateEmission.TabIndex = 21;
            // 
            // cmbAbonnement
            // 
            this.cmbAbonnement.FormattingEnabled = true;
            this.cmbAbonnement.Location = new System.Drawing.Point(294, 207);
            this.cmbAbonnement.Name = "cmbAbonnement";
            this.cmbAbonnement.Size = new System.Drawing.Size(638, 42);
            this.cmbAbonnement.TabIndex = 20;
            // 
            // btnImprimerFacture
            // 
            this.btnImprimerFacture.BackColor = System.Drawing.Color.White;
            this.btnImprimerFacture.Image = ((System.Drawing.Image)(resources.GetObject("btnImprimerFacture.Image")));
            this.btnImprimerFacture.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnImprimerFacture.Location = new System.Drawing.Point(1013, 339);
            this.btnImprimerFacture.Name = "btnImprimerFacture";
            this.btnImprimerFacture.Size = new System.Drawing.Size(229, 119);
            this.btnImprimerFacture.TabIndex = 18;
            this.btnImprimerFacture.Text = "            Print";
            this.btnImprimerFacture.UseVisualStyleBackColor = false;
            this.btnImprimerFacture.Click += new System.EventHandler(this.btnImprimerFacture_Click);
            // 
            // btnEnregistrer
            // 
            this.btnEnregistrer.BackColor = System.Drawing.Color.White;
            this.btnEnregistrer.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEnregistrer.Image = ((System.Drawing.Image)(resources.GetObject("btnEnregistrer.Image")));
            this.btnEnregistrer.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEnregistrer.Location = new System.Drawing.Point(1013, 102);
            this.btnEnregistrer.Name = "btnEnregistrer";
            this.btnEnregistrer.Size = new System.Drawing.Size(244, 111);
            this.btnEnregistrer.TabIndex = 17;
            this.btnEnregistrer.Text = "          Enregistrer";
            this.btnEnregistrer.UseVisualStyleBackColor = false;
            this.btnEnregistrer.Click += new System.EventHandler(this.btnEnregistrer_Click);
            // 
            // dgvListeFacture
            // 
            this.dgvListeFacture.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvListeFacture.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvListeFacture.Location = new System.Drawing.Point(60, 549);
            this.dgvListeFacture.Name = "dgvListeFacture";
            this.dgvListeFacture.RowTemplate.Height = 28;
            this.dgvListeFacture.Size = new System.Drawing.Size(1521, 422);
            this.dgvListeFacture.TabIndex = 15;
            this.dgvListeFacture.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvListeFacture_CellContentClick);
            // 
            // txtMontant
            // 
            this.txtMontant.Location = new System.Drawing.Point(294, 458);
            this.txtMontant.Name = "txtMontant";
            this.txtMontant.Size = new System.Drawing.Size(638, 42);
            this.txtMontant.TabIndex = 10;
            // 
            // txtId
            // 
            this.txtId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtId.Enabled = false;
            this.txtId.Location = new System.Drawing.Point(294, 48);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(638, 42);
            this.txtId.TabIndex = 6;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Century Gothic", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(5, 466);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(212, 34);
            this.label5.TabIndex = 4;
            this.label5.Text = "Montant :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Century Gothic", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(6, 210);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(211, 34);
            this.label4.TabIndex = 3;
            this.label4.Text = "Abonnement :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Century Gothic", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(5, 381);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(218, 34);
            this.label3.TabIndex = 2;
            this.label3.Text = "Date Emission :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(5, 138);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(140, 34);
            this.label2.TabIndex = 1;
            this.label2.Text = "Abonne :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(5, 56);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(55, 34);
            this.label1.TabIndex = 0;
            this.label1.Text = "Id :";
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Century Gothic", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Red;
            this.button1.Location = new System.Drawing.Point(1812, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(102, 66);
            this.button1.TabIndex = 25;
            this.button1.Text = "X";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // FrmFacture
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1946, 1050);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmFacture";
            this.Text = "FrmFacture";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmFacture_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListeFacture)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cmbAbonne;
        private System.Windows.Forms.DateTimePicker dtpDateEmission;
        private System.Windows.Forms.ComboBox cmbAbonnement;
        private System.Windows.Forms.Button btnImprimerFacture;
        private System.Windows.Forms.Button btnEnregistrer;
        private System.Windows.Forms.DataGridView dgvListeFacture;
        private System.Windows.Forms.TextBox txtMontant;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbPaiement;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button button1;
    }
}