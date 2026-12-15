using MediaTek86.controller;
using MediaTek86.model;
using System;
using System.Windows.Forms;

namespace MediaTek86.view
{
    /// <summary>
    /// Fenêtre d'authentification (seul un responsable peut accéder à l'application)
    /// </summary>
    public partial class FrmAuthentification : Form
    {
        private FrmAuthentificationController controller;

        public FrmAuthentification()
        {
            InitializeComponent();
            Init();
        }

        private void Init()
        {
            controller = new FrmAuthentificationController();
            btnConnection.Click += BtnConnect_Click;
            txtPwd.UseSystemPasswordChar = true;
            AcceptButton = btnConnection;
        }

        private void BtnConnect_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string pwd = txtPwd.Text;
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(pwd))
            {
                MessageBox.Show("Tous les champs doivent être remplis.", "Information");
                return;
            }
            if (controller.ControleAuthentification(new Responsable(login, pwd)))
            {
                Hide();
                new FrmPersonnel().ShowDialog();
                Close();
            }
            else
            {
                MessageBox.Show("Login et/ou mot de passe incorrect(s).", "Alerte");
                txtPwd.Clear();
                txtPwd.Focus();
            }
        }
    }
}