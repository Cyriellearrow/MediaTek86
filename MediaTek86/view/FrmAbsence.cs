using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MediaTek86.controller;
using MediaTek86.model;

namespace MediaTek86.view
{
    /// <summary>
    /// Fenêtre de gestion des absences d'un personnel : afficher, ajouter, modifier, supprimer
    /// </summary>
    public partial class FrmAbsence : Form
    {
        private enum Mode { Aucun, Ajout, Modif }

        private FrmAbsenceController controller;
        private readonly Personnel personnel;
        private Mode mode = Mode.Aucun;
        private Absence absenceEnCours = null;

        /// <summary>
        /// Le personnel dont on gère les absences est transmis par FrmPersonnel
        /// </summary>
        public FrmAbsence(Personnel personnel)
        {
            InitializeComponent();
            this.personnel = personnel;
            Init();
        }

        private void Init()
        {
            controller = new FrmAbsenceController();
            Text = "Absences de " + personnel.Prenom + " " + personnel.Nom;

            dgvAbsences.ReadOnly = true;
            dgvAbsences.AllowUserToAddRows = false;
            dgvAbsences.AllowUserToDeleteRows = false;
            dgvAbsences.MultiSelect = false;
            dgvAbsences.RowHeadersVisible = false;
            dgvAbsences.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAbsences.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            btnAbsAjouter.Click += BtnAjouter_Click;
            btnAbsModifier.Click += BtnModifier_Click;
            btnAbsSupprimer.Click += BtnSupprimer_Click;
            btnAbsEnregistrer.Click += BtnEnregistrer_Click;
            btnAbsAnnuler.Click += BtnAnnuler_Click;

            dtpDebut.Format = DateTimePickerFormat.Short;
            dtpFin.Format = DateTimePickerFormat.Short;
            cbMotif.DropDownStyle = ComboBoxStyle.DropDownList;
            cbMotif.DataSource = controller.GetLesMotifs();
            cbMotif.SelectedIndex = -1;

            ChargerListe();
            SetMode(Mode.Aucun);
        }

        /// <summary>
        /// Affiche les absences du personnel, de la plus récente à la plus ancienne
        /// </summary>
        private void ChargerListe()
        {
            dgvAbsences.DataSource = null;
            dgvAbsences.Columns.Clear();
            dgvAbsences.DataSource = controller.GetLesAbsences(personnel.Id);
            dgvAbsences.Columns["IdPersonnel"].Visible = false;
            dgvAbsences.Columns["IdMotif"].Visible = false;
            dgvAbsences.Columns["DateDebut"].HeaderText = "Début";
            dgvAbsences.Columns["DateDebut"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvAbsences.Columns["DateFin"].HeaderText = "Fin";
            dgvAbsences.Columns["DateFin"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvAbsences.ClearSelection();
        }

        private Absence AbsenceSelectionnee()
        {
            if (dgvAbsences.CurrentRow == null) return null;
            return dgvAbsences.CurrentRow.DataBoundItem as Absence;
        }

        private void SetMode(Mode m)
        {
            mode = m;
            bool saisie = (m != Mode.Aucun);
            gbAjouterABS.Enabled = saisie;
            gbAbsence.Enabled = !saisie;
            if (m == Mode.Modif) gbAjouterABS.Text = "modifier absence";
            else gbAjouterABS.Text = "ajouter absence";
        }

        private void BtnAjouter_Click(object sender, EventArgs e)
        {
            absenceEnCours = null;
            dtpDebut.Value = DateTime.Today;
            dtpFin.Value = DateTime.Today;
            cbMotif.SelectedIndex = -1;
            SetMode(Mode.Ajout);
        }

        private void BtnModifier_Click(object sender, EventArgs e)
        {
            Absence a = AbsenceSelectionnee();
            if (a == null)
            {
                MessageBox.Show("Veuillez sélectionner une absence.", "Information");
                return;
            }
            absenceEnCours = a;
            dtpDebut.Value = a.DateDebut;
            dtpFin.Value = a.DateFin;
            cbMotif.SelectedItem = ((List<Motif>)cbMotif.DataSource).Find(m => m.Id == a.IdMotif);
            SetMode(Mode.Modif);
        }

        private void BtnSupprimer_Click(object sender, EventArgs e)
        {
            Absence a = AbsenceSelectionnee();
            if (a == null)
            {
                MessageBox.Show("Veuillez sélectionner une absence.", "Information");
                return;
            }
            if (MessageBox.Show("Voulez-vous vraiment supprimer cette absence ?", "Confirmation de suppression",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                controller.DelAbsence(a);
                ChargerListe();
            }
        }

        private void BtnEnregistrer_Click(object sender, EventArgs e)
        {
            if (cbMotif.SelectedItem == null)
            {
                MessageBox.Show("Tous les champs doivent être remplis (motif manquant).", "Alerte");
                return;
            }
            DateTime debut = dtpDebut.Value.Date;
            DateTime fin = dtpFin.Value.Date;
            if (fin < debut)
            {
                MessageBox.Show("La date de fin ne peut pas être antérieure à la date de début.", "Alerte");
                return;
            }
            DateTime? ancienne = (mode == Mode.Modif) ? absenceEnCours.DateDebut : (DateTime?)null;
            if (controller.ChevauchementExiste(personnel.Id, debut, fin, ancienne))
            {
                MessageBox.Show("Une absence est déjà programmée dans ce créneau.", "Alerte");
                return;
            }

            Motif motif = (Motif)cbMotif.SelectedItem;
            Absence absence = new Absence(personnel.Id, debut, fin, motif.Id);
            if (mode == Mode.Ajout)
            {
                controller.AddAbsence(absence);
            }
            else if (mode == Mode.Modif)
            {
                if (MessageBox.Show("Confirmer l'enregistrement des modifications ?", "Confirmation",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                controller.UpdAbsence(absence, absenceEnCours.DateDebut);
            }
            ChargerListe();
            SetMode(Mode.Aucun);
        }

        private void BtnAnnuler_Click(object sender, EventArgs e)
        {
            SetMode(Mode.Aucun);
        }
    }
}