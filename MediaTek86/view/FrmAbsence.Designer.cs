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
            this.gbabsence = new System.Windows.Forms.GroupBox();
            this.btnAbsSupprimer = new System.Windows.Forms.Button();
            this.btnAbsModifier = new System.Windows.Forms.Button();
            this.btnAbsAjouter = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.gbAjouterPersonnel = new System.Windows.Forms.GroupBox();
            this.btnAbsAnnuler = new System.Windows.Forms.Button();
            this.btnAbsEnregistrer = new System.Windows.Forms.Button();
            this.lbFin = new System.Windows.Forms.Label();
            this.lbDebut = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.lbMotif = new System.Windows.Forms.Label();
            this.cbMotif = new System.Windows.Forms.ComboBox();
            this.gbabsence.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.gbAjouterPersonnel.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbabsence
            // 
            this.gbabsence.Controls.Add(this.btnAbsSupprimer);
            this.gbabsence.Controls.Add(this.btnAbsModifier);
            this.gbabsence.Controls.Add(this.btnAbsAjouter);
            this.gbabsence.Controls.Add(this.dataGridView1);
            this.gbabsence.Location = new System.Drawing.Point(12, 22);
            this.gbabsence.Name = "gbabsence";
            this.gbabsence.Size = new System.Drawing.Size(767, 307);
            this.gbabsence.TabIndex = 1;
            this.gbabsence.TabStop = false;
            this.gbabsence.Text = "Absence personnels";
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
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(8, 21);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(745, 234);
            this.dataGridView1.TabIndex = 0;
            // 
            // gbAjouterPersonnel
            // 
            this.gbAjouterPersonnel.Controls.Add(this.cbMotif);
            this.gbAjouterPersonnel.Controls.Add(this.lbMotif);
            this.gbAjouterPersonnel.Controls.Add(this.dateTimePicker2);
            this.gbAjouterPersonnel.Controls.Add(this.dateTimePicker1);
            this.gbAjouterPersonnel.Controls.Add(this.btnAbsAnnuler);
            this.gbAjouterPersonnel.Controls.Add(this.btnAbsEnregistrer);
            this.gbAjouterPersonnel.Controls.Add(this.lbFin);
            this.gbAjouterPersonnel.Controls.Add(this.lbDebut);
            this.gbAjouterPersonnel.Location = new System.Drawing.Point(12, 335);
            this.gbAjouterPersonnel.Name = "gbAjouterPersonnel";
            this.gbAjouterPersonnel.Size = new System.Drawing.Size(767, 160);
            this.gbAjouterPersonnel.TabIndex = 6;
            this.gbAjouterPersonnel.TabStop = false;
            this.gbAjouterPersonnel.Text = "ajouter absence";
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
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(62, 34);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(228, 22);
            this.dateTimePicker1.TabIndex = 10;
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.Location = new System.Drawing.Point(344, 34);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(228, 22);
            this.dateTimePicker2.TabIndex = 11;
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
            // cbMotif
            // 
            this.cbMotif.FormattingEnabled = true;
            this.cbMotif.Location = new System.Drawing.Point(62, 71);
            this.cbMotif.Name = "cbMotif";
            this.cbMotif.Size = new System.Drawing.Size(228, 24);
            this.cbMotif.TabIndex = 13;
            // 
            // FrmAbsence
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 505);
            this.Controls.Add(this.gbAjouterPersonnel);
            this.Controls.Add(this.gbabsence);
            this.Name = "FrmAbsence";
            this.Text = "FrmAbsence";
            this.gbabsence.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.gbAjouterPersonnel.ResumeLayout(false);
            this.gbAjouterPersonnel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbabsence;
        private System.Windows.Forms.Button btnAbsSupprimer;
        private System.Windows.Forms.Button btnAbsModifier;
        private System.Windows.Forms.Button btnAbsAjouter;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.GroupBox gbAjouterPersonnel;
        private System.Windows.Forms.Button btnAbsAnnuler;
        private System.Windows.Forms.Button btnAbsEnregistrer;
        private System.Windows.Forms.Label lbFin;
        private System.Windows.Forms.Label lbDebut;
        private System.Windows.Forms.Label lbMotif;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.ComboBox cbMotif;
    }
}