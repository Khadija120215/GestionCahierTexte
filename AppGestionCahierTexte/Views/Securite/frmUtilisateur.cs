using AppGestionCahierTexte.Model;
using AppGestionCahierTexte.Utils;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace AppGestionCahierTexte.Views.Securite
{
    public partial class frmUtilisateur : Form
    {
        public frmUtilisateur()
        {
            InitializeComponent();
        }

        BDCahierDeTexteContext db = new BDCahierDeTexteContext();

        private void Effacer()
        {
            txtNom.Text = string.Empty;
            txtPrenom.Text = string.Empty;
            txtCode.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtAdresse.Text = string.Empty;
            txtTelephone.Text = string.Empty;

            dgUtilisateur.DataSource = db.utilisateurs.Select(u => new
            {
                u.IdU,
                u.NomU,
                u.PrenomU,
                u.CodeU,
                u.EmailU,
                u.PhoneU
            }).ToList();

            txtNom.Focus();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            Utilisateur u = new Utilisateur();
            u.NomU = txtNom.Text;
            u.PrenomU = txtPrenom.Text;
            u.CodeU = txtCode.Text;
            u.EmailU = txtEmail.Text;
            u.AdresseU = txtAdresse.Text;
            u.PhoneU = txtTelephone.Text;
            using (MD5 md5Hash = MD5.Create())
            {
                u.MotDePasse = Crypto.GetMd5Hash(md5Hash, "Passer@1");
            }
            db.utilisateurs.Add(u);
            db.SaveChanges();
            Effacer();
        }

        private void btnSelectionner_Click(object sender, EventArgs e)
        {
            int id = int.Parse(dgUtilisateur.CurrentRow.Cells[0].Value.ToString());
            var u = db.utilisateurs.Find(id);
            txtNom.Text = u.NomU;
            txtPrenom.Text = u.PrenomU;
            txtCode.Text = u.CodeU;
            txtEmail.Text = u.EmailU;
            txtAdresse.Text = u.AdresseU;
            txtTelephone.Text = u.PhoneU;
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            int id = int.Parse(dgUtilisateur.CurrentRow.Cells[0].Value.ToString());
            var u = db.utilisateurs.Find(id);
            u.NomU = txtNom.Text;
            u.PrenomU = txtPrenom.Text;
            u.CodeU = txtCode.Text;
            u.EmailU = txtEmail.Text;
            u.AdresseU = txtAdresse.Text;
            u.PhoneU = txtTelephone.Text;
            db.SaveChanges();
            Effacer();
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            int id = int.Parse(dgUtilisateur.CurrentRow.Cells[0].Value.ToString());
            var u = db.utilisateurs.Find(id);
            db.utilisateurs.Remove(u);
            db.SaveChanges();
            Effacer();
        }

        private void frmUtilisateur_Load(object sender, EventArgs e)
        {
            Effacer();
        }

        private void btnRechercher_Click(object sender, EventArgs e)
        {
            var liste = db.utilisateurs.ToList();
            if (!string.IsNullOrEmpty(txtRNom.Text))
            {
                liste = liste.Where(a => a.NomU.ToUpper().Contains(txtRNom.Text.ToUpper())).ToList();
            }
            if (!string.IsNullOrEmpty(txtRPrenom.Text))
            {
                liste = liste.Where(a => a.PrenomU.ToUpper().Contains(txtRPrenom.Text.ToUpper())).ToList();
            }
            dgUtilisateur.DataSource = liste.Select(u => new
            {
                u.IdU,
                u.NomU,
                u.PrenomU,
                u.CodeU,
                u.EmailU,
                u.PhoneU
            }).ToList();
        }
    }
}
