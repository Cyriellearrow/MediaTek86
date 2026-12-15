namespace MediaTek86.view
{
    partial class FrmAbsence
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
            this.gbAbsence = new System.Windows.Forms.GroupBox();
            this.btnAbsSupprimer = new System.Windows.Forms.Button();
            this.btnAbsModifier = new System.Windows.Forms.Button();
            this.btnAbsAjouter = new System.Windows.Forms.Button();
            this.dgvAbsences = new System.Windows.Forms.DataGridView();
            this.gbAjouterABS = new System.Windows.Forms.GroupBox();
            this.cbMotif = new System.Windows.Forms.ComboBox();
            this.lbMotif = new System.Windows.Forms.Label();
            this.dtpFin = new System.Windows.Forms.DateTimePicker();
            this.dtpDebut = new System.Windows.Forms.DateTimePicker();
            this.btnAbsAnnuler = new System.Windows.Forms.Button();
            this.btnAbsEnregistrer = new System.Windows.Forms.Button();
            this.lbFin = new System.Windows.Forms.Label();
            this.lbDebut = new System.Windows.Forms.Label();
            this.gbAbsence.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAbsences)).BeginInit();
            this.gbAjouterABS.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbAbsence
            // 
            this.gbAbsence.Controls.Add(this.btnAbsSupprimer);
            this.gbAbsence.Controls.Add(this.btnAbsModifier);
            this.gbAbsence.Controls.Add(this.btnAbsAjouter);
            this.gbAbsence.Controls.Add(this.dgvAbsences);
            this.gbAbsence.Location = new System.Drawing.Point(12, 22);
            this.gbAbsence.Name = "gbAbsence";
            this.gbAbsence.Size = new System.Drawing.Size(767, 307);
            this.gbAbsence.TabIndex = 1;
            this.gbAbsence.TabStop = false;
            this.gbAbsence.Text = "Absence personnels";
            // 
            // btnAbsSupprimer
            // 
            this.btnAbsSupprimer.Location = new System.Drawing.Point(209, 266);
            this.btnAbsSupprimer.Name = "btnAbsSupprimer";
            this.btnAbsSupprimer.Size = new System.Drawing.Size(95, 25);
            this.btnAbsSupprimer.TabIndex = 3;
            this.btnAbsSupprimer.Text = "supprimer";
            this.btnAbsSupprimer.UseVisualStyleBackColor = true;
            // 
            // btnAbsModifier
            // 
            this.btnAbsModifier.Location = new System.Drawing.Point(108, 266);
            this.btnAbsModifier.Name = "btnAbsModifier";
            this.btnAbsModifier.Size = new System.Drawing.Size(95, 25);
            this.btnAbsModifier.TabIndex = 2;
            this.btnAbsModifier.Text = "modifier";
            this.btnAbsModifier.UseVisualStyleBackColor = true;
            // 
            // btnAbsAjouter
            // 
            this.btnAbsAjouter.Location = new System.Drawing.Point(7, 266);
            this.btnAbsAjouter.Name = "btnAbsAjouter";
            this.btnAbsAjouter.Size = new System.Drawing.Size(95, 25);
            this.btnAbsAjouter.TabIndex = 1;
            this.btnAbsAjouter.Text = "ajouter";
            this.btnAbsAjouter.UseVisualStyleBackColor = true;
            // 
            // dgvAbsences
            // 
            this.dgvAbsences.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAbsences.Location = new System.Drawing.Point(8, 21);
            this.dgvAbsences.Name = "dgvAbsences";
            this.dgvAbsences.RowHeadersWidth = 51;
            this.dgvAbsences.RowTemplate.Height = 24;
            this.dgvAbsences.Size = new System.Drawing.Size(745, 234);
            this.dgvAbsences.TabIndex = 0;
            // 
            // gbAjouterABS
            // 
            this.gbAjouterABS.Controls.Add(this.cbMotif);
            this.gbAjouterABS.Controls.Add(this.lbMotif);
            this.gbAjouterABS.Controls.Add(this.dtpFin);
            this.gbAjouterABS.Controls.Add(this.dtpDebut);
            this.gbAjouterABS.Controls.Add(this.btnAbsAnnuler);
            this.gbAjouterABS.Controls.Add(this.btnAbsEnregistrer);
            this.gbAjouterABS.Controls.Add(this.lbFin);
            this.gbAjouterABS.Controls.Add(this.lbDebut);
            this.gbAjouterABS.Location = new System.Drawing.Point(12, 335);
            this.gbAjouterABS.Name = "gbAjouterABS";
            this.gbAjouterABS.Size = new System.Drawing.Size(767, 160);
            this.gbAjouterABS.TabIndex = 6;
            this.gbAjouterABS.TabStop = false;
            this.gbAjouterABS.Text = "ajouter absence";
            // 
            // cbMotif
            // 
            this.cbMotif.FormattingEnabled = true;
            this.cbMotif.Location = new System.Drawing.Point(62, 71);
            this.cbMotif.Name = "cbMotif";
            this.cbMotif.Size = new System.Drawing.Size(228, 24);
            this.cbMotif.TabIndex = 13;
            // 
            // lbMotif
            // 
            this.lbMotif.AutoSize = true;
            this.lbMotif.Location = new System.Drawing.Point(15, 74);
            this.lbMotif.Name = "lbMotif";
            this.lbMotif.Size = new System.Drawing.Size(35, 16);
            this.lbMotif.TabIndex = 12;
            this.lbMotif.Text = "motif";
            // 
            // dtpFin
            // 
            this.dtpFin.Location = new System.Drawing.Point(344, 34);
            this.dtpFin.Name = "dtpFin";
            this.dtpFin.Size = new System.Drawing.Size(228, 22);
            this.dtpFin.TabIndex = 11;
            // 
            // dtpDebut
            // 
            this.dtpDebut.Location = new System.Drawing.Point(62, 34);
            this.dtpDebut.Name = "dtpDebut";
            this.dtpDebut.Size = new System.Drawing.Size(228, 22);
            this.dtpDebut.TabIndex = 10;
            // 
            // btnAbsAnnuler
            // 
            this.btnAbsAnnuler.Location = new System.Drawing.Point(133, 115);
            this.btnAbsAnnuler.Name = "btnAbsAnnuler";
            this.btnAbsAnnuler.Size = new System.Drawing.Size(109, 24);
            this.btnAbsAnnuler.TabIndex = 6;
            this.btnAbsAnnuler.Text = "annuler";
            this.btnAbsAnnuler.UseVisualStyleBackColor = true;
            // 
            // btnAbsEnregistrer
            // 
            this.btnAbsEnregistrer.Location = new System.Drawing.Point(8, 115);
            this.btnAbsEnregistrer.Name = "btnAbsEnregistrer";
            this.btnAbsEnregistrer.Size = new System.Drawing.Size(109, 24);
            this.btnAbsEnregistrer.TabIndex = 5;
            this.btnAbsEnregistrer.Text = "enregistrer";
            this.btnAbsEnregistrer.UseVisualStyleBackColor = true;
            // 
            // lbFin
            // 
            this.lbFin.AutoSize = true;
            this.lbFin.Location = new System.Drawing.Point(318, 37);
            this.lbFin.Name = "lbFin";
            this.lbFin.Size = new System.Drawing.Size(20, 16);
            this.lbFin.TabIndex = 2;
            this.lbFin.Text = "fin";
            // 
            // lbDebut
            // 
            this.lbDebut.AutoSize = true;
            this.lbDebut.Location = new System.Drawing.Point(15, 37);
            this.lbDebut.Name = "lbDebut";
            this.lbDebut.Size = new System.Drawing.Size(41, 16);
            this.lbDebut.TabIndex = 0;
            this.lbDebut.Text = "debut";
            // 
            // FrmAbsence
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 505);
            this.Controls.Add(this.gbAjouterABS);
            this.Controls.Add(this.gbAbsence);
            this.Name = "FrmAbsence";
            this.Text = "FrmAbsence";
            this.gbAbsence.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAbsences)).EndInit();
            this.gbAjouterABS.ResumeLayout(false);
            this.gbAjouterABS.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbAbsence;
        private System.Windows.Forms.Button btnAbsSupprimer;
        private System.Windows.Forms.Button btnAbsModifier;
        private System.Windows.Forms.Button btnAbsAjouter;
        private System.Windows.Forms.DataGridView dgvAbsences;
        private System.Windows.Forms.GroupBox gbAjouterABS;
        private System.Windows.Forms.Button btnAbsAnnuler;
        private System.Windows.Forms.Button btnAbsEnregistrer;
        private System.Windows.Forms.Label lbFin;
        private System.Windows.Forms.Label lbDebut;
        private System.Windows.Forms.Label lbMotif;
        private System.Windows.Forms.DateTimePicker dtpFin;
        private System.Windows.Forms.DateTimePicker dtpDebut;
        private System.Windows.Forms.ComboBox cbMotif;
    }
}