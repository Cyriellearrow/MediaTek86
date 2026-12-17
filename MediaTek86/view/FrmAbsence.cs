using System;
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
        private FrmAbsenceController controller;
        private readonly Personnel personnel;
        private bool enModification = false;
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
            ActiverSaisie(false);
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
            if (dgvAbsences.SelectedRows.Count == 0)
            {
                return null;
            }
            return (Absence)dgvAbsences.SelectedRows[0].DataBoundItem;
        }

        /// <summary>
        /// Active la zone de saisie ou la zone de liste
        /// </summary>
        private void ActiverSaisie(bool saisie)
        {
            gbAjouterABS.Enabled = saisie;
            gbAbsence.Enabled = !saisie;
        }

        private void BtnAjouter_Click(object sender, EventArgs e)
        {
            absenceEnCours = null;
            dtpDebut.Value = DateTime.Today;
            dtpFin.Value = DateTime.Today;
            cbMotif.SelectedIndex = -1;
            enModification = false;
            gbAjouterABS.Text = "ajouter absence";
            ActiverSaisie(true);
        }

        private void BtnModifier_Click(object sender, EventArgs e)
        {
            Absence a = AbsenceSelectionnee();
            if (a == null)
            {
                MessageBox.Show("Veuillez sélectionner une absence.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            absenceEnCours = a;
            dtpDebut.Value = a.DateDebut;
            dtpFin.Value = a.DateFin;

            foreach (Motif m in cbMotif.Items)
            {
                if (m.Id == a.IdMotif)
                {
                    cbMotif.SelectedItem = m;
                }
            }
            enModification = true;
            gbAjouterABS.Text = "modifier absence";
            ActiverSaisie(true);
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
            // en ajout, on met une date qui n'existe pas dans la base pour n'exclure aucune absence
            DateTime ancienne = new DateTime(1900, 1, 1);
            if (enModification)
            {
                ancienne = absenceEnCours.DateDebut;
            }
            if (controller.ChevauchementExiste(personnel.Id, debut, fin, ancienne))
            {
                MessageBox.Show("Une absence est déjà programmée dans ce créneau.", "Alerte");
                return;
            }

            Motif motif = (Motif)cbMotif.SelectedItem;
            Absence absence = new Absence(personnel.Id, debut, fin, motif.Id);
            if (enModification == false)
            {
                controller.AddAbsence(absence);
            }
            else
            {
                if (MessageBox.Show("Confirmer l'enregistrement des modifications ?", "Confirmation",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                controller.UpdAbsence(absence, absenceEnCours.DateDebut);
            }
            ChargerListe();
            ActiverSaisie(false);
        }

        private void BtnAnnuler_Click(object sender, EventArgs e)
        {
            ActiverSaisie(false);
        }
    }
}