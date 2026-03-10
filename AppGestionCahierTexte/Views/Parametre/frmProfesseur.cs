using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AppGestionCahierTexte.Model;
using AppGestionCahierTexte.Utils;

namespace AppGestionCahierTexte.Views.Parametre
{
    public partial class frmProfesseur : Form
    {
        public frmProfesseur()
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
            txtSpecialite.Text = string.Empty;

            dgProfesseur.DataSource = db.professeurs.Select(p => new
            {
                p.IdU,
                p.NomU,
                p.PrenomU,
                p.CodeU,
                p.EmailU,
                p.Specialite
            }).ToList();

            txtNom.Focus();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            Professeur p = new Professeur();
            p.NomU = txtNom.Text;
            p.PrenomU = txtPrenom.Text;
            p.CodeU = txtCode.Text;
            p.EmailU = txtEmail.Text;
            p.AdresseU = txtAdresse.Text;
            p.PhoneU = txtTelephone.Text;
            p.Specialite = txtSpecialite.Text;
            using (MD5 md5Hash = MD5.Create())
            {
                p.MotDePasse = Crypto.GetMd5Hash(md5Hash, "Passer@1");
            }
            db.professeurs.Add(p);
            db.SaveChanges();
            Effacer();
        }

        private void btnSelectionner_Click(object sender, EventArgs e)
        {
            int id = int.Parse(dgProfesseur.CurrentRow.Cells[0].Value.ToString());
            var p = db.professeurs.Find(id);
            txtNom.Text = p.NomU;
            txtPrenom.Text = p.PrenomU;
            txtCode.Text = p.CodeU;
            txtEmail.Text = p.EmailU;
            txtAdresse.Text = p.AdresseU;
            txtTelephone.Text = p.PhoneU;
            txtSpecialite.Text = p.Specialite;
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            int id = int.Parse(dgProfesseur.CurrentRow.Cells[0].Value.ToString());
            var p = db.professeurs.Find(id);
            p.NomU = txtNom.Text;
            p.PrenomU = txtPrenom.Text;
            p.CodeU = txtCode.Text;
            p.EmailU = txtEmail.Text;
            p.AdresseU = txtAdresse.Text;
            p.PhoneU = txtTelephone.Text;
            p.Specialite = txtSpecialite.Text;
            db.SaveChanges();
            Effacer();
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            int id = int.Parse(dgProfesseur.CurrentRow.Cells[0].Value.ToString());
            var p = db.professeurs.Find(id);
            db.professeurs.Remove(p);
            db.SaveChanges();
            Effacer();
        }

        private void frmProfesseur_Load(object sender, EventArgs e)
        {
            Effacer();
        }

        private void btnRechercher_Click(object sender, EventArgs e)
        {
            var liste = db.professeurs.ToList();
            if (!string.IsNullOrEmpty(txtRNom.Text))
            {
                liste = liste.Where(a => a.NomU.ToUpper().Contains(txtRNom.Text.ToUpper())).ToList();
            }
            if (!string.IsNullOrEmpty(txtRSpecialite.Text))
            {
                liste = liste.Where(a => a.Specialite.ToUpper().Contains(txtRSpecialite.Text.ToUpper())).ToList();
            }
            dgProfesseur.DataSource = liste.Select(p => new
            {
                p.IdU,
                p.NomU,
                p.PrenomU,
                p.CodeU,
                p.EmailU,
                p.Specialite
            }).ToList();
        }
    }
}
