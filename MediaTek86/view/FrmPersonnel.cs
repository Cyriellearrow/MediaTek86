using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MediaTek86.controller;
using MediaTek86.model;

namespace MediaTek86.view
{
    /// <summary>
    /// Fenêtre de gestion du personnel : ajouter, modifier, supprimer, accéder aux absences
    /// </summary>
    public partial class FrmPersonnel : Form
    {
        private enum Mode { Aucun, Ajout, Modif }

        private FrmPersonnelController controller;
        private Mode mode = Mode.Aucun;
        private Personnel personnelEnCours = null;

        public FrmPersonnel()
        {
            InitializeComponent();
            Init();
        }

        /// <summary>
        /// Initialisations : contrôleur, grille, événements, listes
        /// </summary>
        private void Init()
        {
            controller = new FrmPersonnelController();

            dgvPersonnels.ReadOnly = true;
            dgvPersonnels.AllowUserToAddRows = false;
            dgvPersonnels.AllowUserToDeleteRows = false;
            dgvPersonnels.MultiSelect = false;
            dgvPersonnels.RowHeadersVisible = false;
            dgvPersonnels.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPersonnels.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            btnAjouter.Click += BtnAjouter_Click;
            btnModifier.Click += BtnModifier_Click;
            btnSupprimer.Click += BtnSupprimer_Click;
            btnAbsence.Click += BtnAbsence_Click;
            btnenregistrer.Click += BtnEnregistrer_Click;
            btnAnnuler.Click += BtnAnnuler_Click;

            cbService.DropDownStyle = ComboBoxStyle.DropDownList;
            cbService.DataSource = controller.GetLesServices();
            cbService.SelectedIndex = -1;

            ChargerListe();
            SetMode(Mode.Aucun);
        }

        /// <summary>
        /// Affiche la liste des personnels dans la grille
        /// </summary>
        private void ChargerListe()
        {
            dgvPersonnels.DataSource = null;
            dgvPersonnels.Columns.Clear();
            dgvPersonnels.DataSource = controller.GetLesPersonnels();
            dgvPersonnels.Columns["Id"].Visible = false;
            dgvPersonnels.Columns["IdService"].Visible = false;
            dgvPersonnels.Columns["Prenom"].HeaderText = "Prénom";
            dgvPersonnels.Columns["Tel"].HeaderText = "Téléphone";
            dgvPersonnels.Columns["NomService"].HeaderText = "Service";
            dgvPersonnels.ClearSelection();
        }

        private Personnel PersonnelSelectionne()
        {
            if (dgvPersonnels.CurrentRow == null) return null;
            return dgvPersonnels.CurrentRow.DataBoundItem as Personnel;
        }

        private void ViderChamps()
        {
            txtNom.Clear();
            txtPrenom.Clear();
            txtTel.Clear();
            txtMail.Clear();
            cbService.SelectedIndex = -1;
        }

        /// <summary>
        /// Active la zone de saisie ou la zone de liste selon le mode
        /// </summary>
        private void SetMode(Mode m)
        {
            mode = m;
            bool saisie = (m != Mode.Aucun);
            gbAjouterPersonnel.Enabled = saisie;
            gbpersonnels.Enabled = !saisie;
            if (m == Mode.Modif) gbAjouterPersonnel.Text = "modifier personnel";
            else gbAjouterPersonnel.Text = "ajouter personnel";
        }

        private void BtnAjouter_Click(object sender, EventArgs e)
        {
            personnelEnCours = null;
            ViderChamps();
            SetMode(Mode.Ajout);
            txtNom.Focus();
        }

        private void BtnModifier_Click(object sender, EventArgs e)
        {
            Personnel p = PersonnelSelectionne();
            if (p == null)
            {
                MessageBox.Show("Veuillez sélectionner un personnel.", "Information");
                return;
            }
            personnelEnCours = p;
            txtNom.Text = p.Nom;
            txtPrenom.Text = p.Prenom;
            txtTel.Text = p.Tel;
            txtMail.Text = p.Mail;
            cbService.SelectedItem = ((List<Service>)cbService.DataSource).Find(s => s.Id == p.IdService);
            SetMode(Mode.Modif);
        }

        private void BtnSupprimer_Click(object sender, EventArgs e)
        {
            Personnel p = PersonnelSelectionne();
            if (p == null)
            {
                MessageBox.Show("Veuillez sélectionner un personnel.", "Information");
                return;
            }
            if (MessageBox.Show("Voulez-vous vraiment supprimer " + p.Prenom + " " + p.Nom + " ?\n(ses absences seront aussi supprimées)",
                "Confirmation de suppression", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                controller.DelPersonnel(p);
                ChargerListe();
            }
        }

        private void BtnAbsence_Click(object sender, EventArgs e)
        {
            Personnel p = PersonnelSelectionne();
            if (p == null)
            {
                MessageBox.Show("Veuillez sélectionner un personnel.", "Information");
                return;
            }
            new FrmAbsence(p).ShowDialog(this);
        }

        private void BtnEnregistrer_Click(object sender, EventArgs e)
        {
            if (txtNom.Text.Trim() == "" || txtPrenom.Text.Trim() == "" || txtTel.Text.Trim() == ""
                || txtMail.Text.Trim() == "" || cbService.SelectedItem == null)
            {
                MessageBox.Show("Tous les champs doivent être remplis.", "Alerte");
                return;
            }
            Service service = (Service)cbService.SelectedItem;
            if (mode == Mode.Ajout)
            {
                controller.AddPersonnel(new Personnel(0, txtNom.Text.Trim(), txtPrenom.Text.Trim(),
                    txtTel.Text.Trim(), txtMail.Text.Trim(), service.Id));
            }
            else if (mode == Mode.Modif)
            {
                if (MessageBox.Show("Confirmer l'enregistrement des modifications ?", "Confirmation",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                controller.UpdPersonnel(new Personnel(personnelEnCours.Id, txtNom.Text.Trim(), txtPrenom.Text.Trim(),
                    txtTel.Text.Trim(), txtMail.Text.Trim(), service.Id));
            }
            ViderChamps();
            ChargerListe();
            SetMode(Mode.Aucun);
        }

        private void BtnAnnuler_Click(object sender, EventArgs e)
        {
            ViderChamps();
            SetMode(Mode.Aucun);
        }
    }
}