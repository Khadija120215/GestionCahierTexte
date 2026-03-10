using System;
using System.Linq;
using System.Windows.Forms;
using AppGestionCahierTexte.Model;

namespace AppGestionCahierTexte.Views.Parametre
{
    public partial class frmSyllabus : Form
    {
        public frmSyllabus()
        {
            InitializeComponent();
        }

        BDCahierDeTexteContext db = new BDCahierDeTexteContext();

        private void Effacer()
        {
            txtObjectif.Text = string.Empty;
            txtModeEvaluation.Text = string.Empty;
            txtDuree.Text = string.Empty;
            dgSyllabus.DataSource = db.syllabus.ToList();
            txtObjectif.Focus();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            Syllabus s = new Syllabus();
            s.Objectif = txtObjectif.Text;
            s.ModeEvaluation = txtModeEvaluation.Text;
            s.Duree = txtDuree.Text;
            db.syllabus.Add(s);
            db.SaveChanges();
            Effacer();
        }

        private void btnSelectionner_Click(object sender, EventArgs e)
        {
            txtObjectif.Text = dgSyllabus.CurrentRow.Cells[1].Value.ToString();
            txtModeEvaluation.Text = dgSyllabus.CurrentRow.Cells[2].Value.ToString();
            txtDuree.Text = dgSyllabus.CurrentRow.Cells[3].Value.ToString();
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            int id = int.Parse(dgSyllabus.CurrentRow.Cells[0].Value.ToString());
            var s = db.syllabus.Find(id);
            s.Objectif = txtObjectif.Text;
            s.ModeEvaluation = txtModeEvaluation.Text;
            s.Duree = txtDuree.Text;
            db.SaveChanges();
            Effacer();
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            int id = int.Parse(dgSyllabus.CurrentRow.Cells[0].Value.ToString());
            var s = db.syllabus.Find(id);
            db.syllabus.Remove(s);
            db.SaveChanges();
            Effacer();
        }

        private void frmSyllabus_Load(object sender, EventArgs e)
        {
            Effacer();
        }

        private void btnRechercher_Click(object sender, EventArgs e)
        {
            var liste = db.syllabus.ToList();
            if (!string.IsNullOrEmpty(txtRObjectif.Text))
            {
                liste = liste.Where(a => a.Objectif.ToUpper().Contains(txtRObjectif.Text.ToUpper())).ToList();
            }
            dgSyllabus.DataSource = liste;
        }
    }
}
