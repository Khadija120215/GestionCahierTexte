using AppGestionCahierTexte.Model;
using AppGestionCahierTexte.Utils;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace AppGestionCahierTexte.Views.Securite
{
    public partial class frmChefDepartement : Form
    {
        public frmChefDepartement()
        {
            InitializeComponent();
        }

        BDCahierDeTexteContext db = new BDCahierDeTexteContext();

        private void Effacer()
        {
            LoadData loadData = new LoadData();
            txtNom.Text = string.Empty;
            txtPrenom.Text = string.Empty;
            txtCode.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtAdresse.Text = string.Empty;
            txtTelephone.Text = string.Empty;

            cbDepartement.DataSource = loadData.FillDepartement();
            cbDepartement.DisplayMember = "Text";
            cbDepartement.ValueMember = "Value";

            dgChefDepartement.DataSource = db.chefDepartements.Select(c => new
            {
                c.IdU,
                c.NomU,
                c.PrenomU,
                c.CodeU,
                c.EmailU,
                Departement = c.Departement.DesignationDepartement
            }).ToList();

            txtNom.Focus();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            ChefDepartement c = new ChefDepartement();
            c.NomU = txtNom.Text;
            c.PrenomU = txtPrenom.Text;
            c.CodeU = txtCode.Text;
            c.EmailU = txtEmail.Text;
            c.AdresseU = txtAdresse.Text;
            c.PhoneU = txtTelephone.Text;
            using (MD5 md5Hash = MD5.Create())
            {
                c.MotDePasse = Crypto.GetMd5Hash(md5Hash, "Passer@1");
            }
            c.IdDepartement = db.departements.Where(a => a.CodeDepartement == cbDepartement.SelectedValue.ToString()).FirstOrDefault().idDepartement;
            db.chefDepartements.Add(c);
            db.SaveChanges();
            Effacer();
        }

        private void btnSelectionner_Click(object sender, EventArgs e)
        {
            int id = int.Parse(dgChefDepartement.CurrentRow.Cells[0].Value.ToString());
            var c = db.chefDepartements.Find(id);
            txtNom.Text = c.NomU;
            txtPrenom.Text = c.PrenomU;
            txtCode.Text = c.CodeU;
            txtEmail.Text = c.EmailU;
            txtAdresse.Text = c.AdresseU;
            txtTelephone.Text = c.PhoneU;
            if (c.IdDepartement != null)
            {
                var dep = db.departements.Find(c.IdDepartement);
                if (dep != null)
                    cbDepartement.SelectedValue = dep.CodeDepartement;
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            int id = int.Parse(dgChefDepartement.CurrentRow.Cells[0].Value.ToString());
            var c = db.chefDepartements.Find(id);
            c.NomU = txtNom.Text;
            c.PrenomU = txtPrenom.Text;
            c.CodeU = txtCode.Text;
            c.EmailU = txtEmail.Text;
            c.AdresseU = txtAdresse.Text;
            c.PhoneU = txtTelephone.Text;
            c.IdDepartement = db.departements.Where(a => a.CodeDepartement == cbDepartement.SelectedValue.ToString()).FirstOrDefault().idDepartement;
            db.SaveChanges();
            Effacer();
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            int id = int.Parse(dgChefDepartement.CurrentRow.Cells[0].Value.ToString());
            var c = db.chefDepartements.Find(id);
            db.chefDepartements.Remove(c);
            db.SaveChanges();
            Effacer();
        }

        private void frmChefDepartement_Load(object sender, EventArgs e)
        {
            Effacer();
        }

        private void btnRechercher_Click(object sender, EventArgs e)
        {
            var liste = db.chefDepartements.ToList();
            if (!string.IsNullOrEmpty(txtRNom.Text))
            {
                liste = liste.Where(a => a.NomU.ToUpper().Contains(txtRNom.Text.ToUpper())).ToList();
            }
            dgChefDepartement.DataSource = liste.Select(c => new
            {
                c.IdU,
                c.NomU,
                c.PrenomU,
                c.CodeU,
                c.EmailU,
                Departement = c.Departement != null ? c.Departement.DesignationDepartement : ""
            }).ToList();
        }
    }
}
