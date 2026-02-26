namespace GESTION_SALLE_SPORT.Formulaires
{
    partial class FrmPaiement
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPaiement));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnfacture = new System.Windows.Forms.Button();
            this.cmbStatutPaiement = new System.Windows.Forms.ComboBox();
            this.cmbAbonne = new System.Windows.Forms.ComboBox();
            this.dtpDatePaiement = new System.Windows.Forms.DateTimePicker();
            this.cmbModePaiement = new System.Windows.Forms.ComboBox();
            this.btnSupprimer = new System.Windows.Forms.Button();
            this.btnModifier = new System.Windows.Forms.Button();
            this.btnEnregistrer = new System.Windows.Forms.Button();
            this.dgvListePaiement = new System.Windows.Forms.DataGridView();
            this.txtMontant = new System.Windows.Forms.TextBox();
            this.txtId = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListePaiement)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnfacture);
            this.groupBox1.Controls.Add(this.cmbStatutPaiement);
            this.groupBox1.Controls.Add(this.cmbAbonne);
            this.groupBox1.Controls.Add(this.dtpDatePaiement);
            this.groupBox1.Controls.Add(this.cmbModePaiement);
            this.groupBox1.Controls.Add(this.btnSupprimer);
            this.groupBox1.Controls.Add(this.btnModifier);
            this.groupBox1.Controls.Add(this.btnEnregistrer);
            this.groupBox1.Controls.Add(this.dgvListePaiement);
            this.groupBox1.Controls.Add(this.txtMontant);
            this.groupBox1.Controls.Add(this.txtId);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new System.Drawing.Font("Century Gothic", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(89, 31);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1330, 995);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "PAIEMENT";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // btnfacture
            // 
            this.btnfacture.BackColor = System.Drawing.Color.White;
            this.btnfacture.Image = ((System.Drawing.Image)(resources.GetObject("btnfacture.Image")));
            this.btnfacture.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnfacture.Location = new System.Drawing.Point(983, 402);
            this.btnfacture.Name = "btnfacture";
            this.btnfacture.Size = new System.Drawing.Size(306, 87);
            this.btnfacture.TabIndex = 24;
            this.btnfacture.Text = "Facturation";
            this.btnfacture.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnfacture.UseVisualStyleBackColor = false;
            this.btnfacture.Click += new System.EventHandler(this.btnfacture_Click);
            // 
            // cmbStatutPaiement
            // 
            this.cmbStatutPaiement.FormattingEnabled = true;
            this.cmbStatutPaiement.Location = new System.Drawing.Point(348, 436);
            this.cmbStatutPaiement.Name = "cmbStatutPaiement";
            this.cmbStatutPaiement.Size = new System.Drawing.Size(546, 42);
            this.cmbStatutPaiement.TabIndex = 23;
            // 
            // cmbAbonne
            // 
            this.cmbAbonne.FormattingEnabled = true;
            this.cmbAbonne.Location = new System.Drawing.Point(348, 135);
            this.cmbAbonne.Name = "cmbAbonne";
            this.cmbAbonne.Size = new System.Drawing.Size(546, 42);
            this.cmbAbonne.TabIndex = 22;
            // 
            // dtpDatePaiement
            // 
            this.dtpDatePaiement.Location = new System.Drawing.Point(348, 208);
            this.dtpDatePaiement.Name = "dtpDatePaiement";
            this.dtpDatePaiement.Size = new System.Drawing.Size(546, 42);
            this.dtpDatePaiement.TabIndex = 21;
            // 
            // cmbModePaiement
            // 
            this.cmbModePaiement.FormattingEnabled = true;
            this.cmbModePaiement.Location = new System.Drawing.Point(348, 362);
            this.cmbModePaiement.Name = "cmbModePaiement";
            this.cmbModePaiement.Size = new System.Drawing.Size(546, 42);
            this.cmbModePaiement.TabIndex = 20;
            // 
            // btnSupprimer
            // 
            this.btnSupprimer.BackColor = System.Drawing.Color.White;
            this.btnSupprimer.Image = ((System.Drawing.Image)(resources.GetObject("btnSupprimer.Image")));
            this.btnSupprimer.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSupprimer.Location = new System.Drawing.Point(983, 279);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new System.Drawing.Size(230, 87);
            this.btnSupprimer.TabIndex = 19;
            this.btnSupprimer.Text = "Supprimer";
            this.btnSupprimer.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSupprimer.UseVisualStyleBackColor = false;
            this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click);
            // 
            // btnModifier
            // 
            this.btnModifier.BackColor = System.Drawing.Color.White;
            this.btnModifier.Image = ((System.Drawing.Image)(resources.GetObject("btnModifier.Image")));
            this.btnModifier.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnModifier.Location = new System.Drawing.Point(983, 160);
            this.btnModifier.Name = "btnModifier";
            this.btnModifier.Size = new System.Drawing.Size(230, 87);
            this.btnModifier.TabIndex = 18;
            this.btnModifier.Text = "Modifier";
            this.btnModifier.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnModifier.UseVisualStyleBackColor = false;
            this.btnModifier.Click += new System.EventHandler(this.btnModifier_Click);
            // 
            // btnEnregistrer
            // 
            this.btnEnregistrer.BackColor = System.Drawing.Color.White;
            this.btnEnregistrer.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEnregistrer.Image = ((System.Drawing.Image)(resources.GetObject("btnEnregistrer.Image")));
            this.btnEnregistrer.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEnregistrer.Location = new System.Drawing.Point(983, 45);
            this.btnEnregistrer.Name = "btnEnregistrer";
            this.btnEnregistrer.Size = new System.Drawing.Size(230, 87);
            this.btnEnregistrer.TabIndex = 17;
            this.btnEnregistrer.Text = "Enregistrer";
            this.btnEnregistrer.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnEnregistrer.UseVisualStyleBackColor = false;
            this.btnEnregistrer.Click += new System.EventHandler(this.btnEnregistrer_Click);
            // 
            // dgvListePaiement
            // 
            this.dgvListePaiement.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvListePaiement.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvListePaiement.Location = new System.Drawing.Point(35, 517);
            this.dgvListePaiement.Name = "dgvListePaiement";
            this.dgvListePaiement.RowTemplate.Height = 28;
            this.dgvListePaiement.Size = new System.Drawing.Size(1256, 438);
            this.dgvListePaiement.TabIndex = 15;
            this.dgvListePaiement.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvListePaiement_CellContentClick);
            // 
            // txtMontant
            // 
            this.txtMontant.Location = new System.Drawing.Point(348, 284);
            this.txtMontant.Name = "txtMontant";
            this.txtMontant.Size = new System.Drawing.Size(546, 42);
            this.txtMontant.TabIndex = 10;
            // 
            // txtId
            // 
            this.txtId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtId.Enabled = false;
            this.txtId.Location = new System.Drawing.Point(348, 58);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(546, 42);
            this.txtId.TabIndex = 6;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Century Gothic", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(44, 443);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(250, 34);
            this.label6.TabIndex = 5;
            this.label6.Text = "Statut Paiement :";
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Century Gothic", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(44, 291);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(212, 34);
            this.label5.TabIndex = 4;
            this.label5.Text = "Montant :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Century Gothic", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(45, 369);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(250, 34);
            this.label4.TabIndex = 3;
            this.label4.Text = "Mode Paiement :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Century Gothic", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(44, 213);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(238, 34);
            this.label3.TabIndex = 2;
            this.label3.Text = "Date Paiement :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(44, 142);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(140, 34);
            this.label2.TabIndex = 1;
            this.label2.Text = "Abonne :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(44, 60);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(55, 34);
            this.label1.TabIndex = 0;
            this.label1.Text = "Id :";
            // 
            // FrmPaiement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1502, 1050);
            this.Controls.Add(this.groupBox1);
            this.Name = "FrmPaiement";
            this.Text = "FrmPaiement";
            this.Load += new System.EventHandler(this.FrmPaiement_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListePaiement)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cmbAbonne;
        private System.Windows.Forms.DateTimePicker dtpDatePaiement;
        private System.Windows.Forms.ComboBox cmbModePaiement;
        private System.Windows.Forms.Button btnSupprimer;
        private System.Windows.Forms.Button btnModifier;
        private System.Windows.Forms.Button btnEnregistrer;
        private System.Windows.Forms.DataGridView dgvListePaiement;
        private System.Windows.Forms.TextBox txtMontant;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbStatutPaiement;
        private System.Windows.Forms.Button btnfacture;
    }
}