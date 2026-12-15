namespace MediaTek86.view
{
    partial class FrmPersonnel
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
            this.gbPersonnels = new System.Windows.Forms.GroupBox();
            this.btnAbsence = new System.Windows.Forms.Button();
            this.btnSupprimer = new System.Windows.Forms.Button();
            this.btnModifier = new System.Windows.Forms.Button();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.dgvPersonnels = new System.Windows.Forms.DataGridView();
            this.gbAjouterPersonnel = new System.Windows.Forms.GroupBox();
            this.cbService = new System.Windows.Forms.ComboBox();
            this.txtTel = new System.Windows.Forms.TextBox();
            this.txtMail = new System.Windows.Forms.TextBox();
            this.txtPrenom = new System.Windows.Forms.TextBox();
            this.txtNom = new System.Windows.Forms.TextBox();
            this.btnAnnuler = new System.Windows.Forms.Button();
            this.btnEnregistrer = new System.Windows.Forms.Button();
            this.lbService = new System.Windows.Forms.Label();
            this.lbTel = new System.Windows.Forms.Label();
            this.lbMail = new System.Windows.Forms.Label();
            this.lbPrenom = new System.Windows.Forms.Label();
            this.lbNom = new System.Windows.Forms.Label();
            this.gbPersonnels.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPersonnels)).BeginInit();
            this.gbAjouterPersonnel.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbPersonnels
            // 
            this.gbPersonnels.Controls.Add(this.btnAbsence);
            this.gbPersonnels.Controls.Add(this.btnSupprimer);
            this.gbPersonnels.Controls.Add(this.btnModifier);
            this.gbPersonnels.Controls.Add(this.btnAjouter);
            this.gbPersonnels.Controls.Add(this.dgvPersonnels);
            this.gbPersonnels.Location = new System.Drawing.Point(15, 13);
            this.gbPersonnels.Name = "gbPersonnels";
            this.gbPersonnels.Size = new System.Drawing.Size(767, 307);
            this.gbPersonnels.TabIndex = 0;
            this.gbPersonnels.TabStop = false;
            this.gbPersonnels.Text = "personnels";
            // 
            // btnAbsence
            // 
            this.btnAbsence.Location = new System.Drawing.Point(310, 266);
            this.btnAbsence.Name = "btnAbsence";
            this.btnAbsence.Size = new System.Drawing.Size(95, 25);
            this.btnAbsence.TabIndex = 4;
            this.btnAbsence.Text = "absence";
            this.btnAbsence.UseVisualStyleBackColor = true;
            // 
            // btnSupprimer
            // 
            this.btnSupprimer.Location = new System.Drawing.Point(209, 266);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new System.Drawing.Size(95, 25);
            this.btnSupprimer.TabIndex = 3;
            this.btnSupprimer.Text = "supprimer";
            this.btnSupprimer.UseVisualStyleBackColor = true;
            // 
            // btnModifier
            // 
            this.btnModifier.Location = new System.Drawing.Point(108, 266);
            this.btnModifier.Name = "btnModifier";
            this.btnModifier.Size = new System.Drawing.Size(95, 25);
            this.btnModifier.TabIndex = 2;
            this.btnModifier.Text = "modifier";
            this.btnModifier.UseVisualStyleBackColor = true;
            // 
            // btnAjouter
            // 
            this.btnAjouter.Location = new System.Drawing.Point(7, 266);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new System.Drawing.Size(95, 25);
            this.btnAjouter.TabIndex = 1;
            this.btnAjouter.Text = "ajouter";
            this.btnAjouter.UseVisualStyleBackColor = true;
            // 
            // dgvPersonnels
            // 
            this.dgvPersonnels.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPersonnels.Location = new System.Drawing.Point(8, 21);
            this.dgvPersonnels.Name = "dgvPersonnels";
            this.dgvPersonnels.RowHeadersWidth = 51;
            this.dgvPersonnels.RowTemplate.Height = 24;
            this.dgvPersonnels.Size = new System.Drawing.Size(745, 234);
            this.dgvPersonnels.TabIndex = 0;
            // 
            // gbAjouterPersonnel
            // 
            this.gbAjouterPersonnel.Controls.Add(this.cbService);
            this.gbAjouterPersonnel.Controls.Add(this.txtTel);
            this.gbAjouterPersonnel.Controls.Add(this.txtMail);
            this.gbAjouterPersonnel.Controls.Add(this.txtPrenom);
            this.gbAjouterPersonnel.Controls.Add(this.txtNom);
            this.gbAjouterPersonnel.Controls.Add(this.btnAnnuler);
            this.gbAjouterPersonnel.Controls.Add(this.btnEnregistrer);
            this.gbAjouterPersonnel.Controls.Add(this.lbService);
            this.gbAjouterPersonnel.Controls.Add(this.lbTel);
            this.gbAjouterPersonnel.Controls.Add(this.lbMail);
            this.gbAjouterPersonnel.Controls.Add(this.lbPrenom);
            this.gbAjouterPersonnel.Controls.Add(this.lbNom);
            this.gbAjouterPersonnel.Location = new System.Drawing.Point(15, 336);
            this.gbAjouterPersonnel.Name = "gbAjouterPersonnel";
            this.gbAjouterPersonnel.Size = new System.Drawing.Size(767, 160);
            this.gbAjouterPersonnel.TabIndex = 5;
            this.gbAjouterPersonnel.TabStop = false;
            this.gbAjouterPersonnel.Text = "ajouter personnel";
            // 
            // cbService
            // 
            this.cbService.FormattingEnabled = true;
            this.cbService.Location = new System.Drawing.Point(441, 95);
            this.cbService.Name = "cbService";
            this.cbService.Size = new System.Drawing.Size(147, 24);
            this.cbService.TabIndex = 11;
            // 
            // txtTel
            // 
            this.txtTel.Location = new System.Drawing.Point(441, 62);
            this.txtTel.MaxLength = 15;
            this.txtTel.Name = "txtTel";
            this.txtTel.Size = new System.Drawing.Size(147, 22);
            this.txtTel.TabIndex = 10;
            // 
            // txtMail
            // 
            this.txtMail.Location = new System.Drawing.Point(441, 34);
            this.txtMail.MaxLength = 128;
            this.txtMail.Name = "txtMail";
            this.txtMail.Size = new System.Drawing.Size(291, 22);
            this.txtMail.TabIndex = 9;
            // 
            // txtPrenom
            // 
            this.txtPrenom.Location = new System.Drawing.Point(69, 63);
            this.txtPrenom.MaxLength = 50;
            this.txtPrenom.Name = "txtPrenom";
            this.txtPrenom.Size = new System.Drawing.Size(291, 22);
            this.txtPrenom.TabIndex = 8;
            // 
            // txtNom
            // 
            this.txtNom.Location = new System.Drawing.Point(69, 34);
            this.txtNom.MaxLength = 50;
            this.txtNom.Name = "txtNom";
            this.txtNom.Size = new System.Drawing.Size(291, 22);
            this.txtNom.TabIndex = 7;
            // 
            // btnAnnuler
            // 
            this.btnAnnuler.Location = new System.Drawing.Point(133, 130);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(109, 24);
            this.btnAnnuler.TabIndex = 6;
            this.btnAnnuler.Text = "annuler";
            this.btnAnnuler.UseVisualStyleBackColor = true;
            // 
            // btnEnregistrer
            // 
            this.btnEnregistrer.Location = new System.Drawing.Point(18, 130);
            this.btnEnregistrer.Name = "btnEnregistrer";
            this.btnEnregistrer.Size = new System.Drawing.Size(109, 24);
            this.btnEnregistrer.TabIndex = 5;
            this.btnEnregistrer.Text = "enregistrer";
            this.btnEnregistrer.UseVisualStyleBackColor = true;
            // 
            // lbService
            // 
            this.lbService.AutoSize = true;
            this.lbService.Location = new System.Drawing.Point(391, 98);
            this.lbService.Name = "lbService";
            this.lbService.Size = new System.Drawing.Size(51, 16);
            this.lbService.TabIndex = 4;
            this.lbService.Text = "service";
            // 
            // lbTel
            // 
            this.lbTel.AutoSize = true;
            this.lbTel.Location = new System.Drawing.Point(391, 66);
            this.lbTel.Name = "lbTel";
            this.lbTel.Size = new System.Drawing.Size(21, 16);
            this.lbTel.TabIndex = 3;
            this.lbTel.Text = "tel";
            // 
            // lbMail
            // 
            this.lbMail.AutoSize = true;
            this.lbMail.Location = new System.Drawing.Point(391, 37);
            this.lbMail.Name = "lbMail";
            this.lbMail.Size = new System.Drawing.Size(32, 16);
            this.lbMail.TabIndex = 2;
            this.lbMail.Text = "mail";
            // 
            // lbPrenom
            // 
            this.lbPrenom.AutoSize = true;
            this.lbPrenom.Location = new System.Drawing.Point(15, 66);
            this.lbPrenom.Name = "lbPrenom";
            this.lbPrenom.Size = new System.Drawing.Size(53, 16);
            this.lbPrenom.TabIndex = 1;
            this.lbPrenom.Text = "prenom";
            // 
            // lbNom
            // 
            this.lbNom.AutoSize = true;
            this.lbNom.Location = new System.Drawing.Point(15, 37);
            this.lbNom.Name = "lbNom";
            this.lbNom.Size = new System.Drawing.Size(36, 16);
            this.lbNom.TabIndex = 0;
            this.lbNom.Text = "Nom";
            // 
            // FrmPersonnel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 508);
            this.Controls.Add(this.gbAjouterPersonnel);
            this.Controls.Add(this.gbPersonnels);
            this.Name = "FrmPersonnel";
            this.Text = "FrmPersonnel";
            this.gbPersonnels.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPersonnels)).EndInit();
            this.gbAjouterPersonnel.ResumeLayout(false);
            this.gbAjouterPersonnel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbPersonnels;
        private System.Windows.Forms.GroupBox gbAjouterPersonnel;
        private System.Windows.Forms.Button btnAbsence;
        private System.Windows.Forms.Button btnSupprimer;
        private System.Windows.Forms.Button btnModifier;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.DataGridView dgvPersonnels;
        private System.Windows.Forms.ComboBox cbService;
        private System.Windows.Forms.TextBox txtTel;
        private System.Windows.Forms.TextBox txtMail;
        private System.Windows.Forms.TextBox txtPrenom;
        private System.Windows.Forms.TextBox txtNom;
        private System.Windows.Forms.Button btnAnnuler;
        private System.Windows.Forms.Button btnEnregistrer;
        private System.Windows.Forms.Label lbService;
        private System.Windows.Forms.Label lbTel;
        private System.Windows.Forms.Label lbMail;
        private System.Windows.Forms.Label lbPrenom;
        private System.Windows.Forms.Label lbNom;
    }
}