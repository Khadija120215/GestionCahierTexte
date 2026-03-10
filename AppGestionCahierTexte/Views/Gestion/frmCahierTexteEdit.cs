using AppGestionCahierTexte.Model;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;
using CahierTexteEntity = AppGestionCahierTexte.Model.CahierTexte;

namespace AppGestionCahierTexte.Views.Gestion
{
    public class frmCahierTexteEdit : Form
    {
        private readonly DateTimePicker dtpDate;
        private readonly ComboBox cbClasse, cbMatiere, cbProf;
        private readonly TextBox txtDescription, txtAnnee;
        private readonly Button btnSave, btnCancel;
        private readonly CahierTexteEntity current;

        public frmCahierTexteEdit(CahierTexteEntity entity = null)
        {
            current = entity;
            Text = entity == null ? "Nouveau - Cahier de texte" : "Modifier - Cahier de texte";
            Width = 480;
            Height = 360;

            dtpDate = new DateTimePicker { Left = 120, Top = 20, Width = 150 };
            cbClasse = new ComboBox { Left = 120, Top = 60, Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
            cbMatiere = new ComboBox { Left = 120, Top = 100, Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
            cbProf = new ComboBox { Left = 120, Top = 140, Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
            txtAnnee = new TextBox { Left = 120, Top = 180, Width = 120 };
            txtDescription = new TextBox { Left = 120, Top = 220, Width = 320, Height = 60, Multiline = true };

            var lblDate = new Label { Text = "Date :", Left = 20, Top = 24, Width = 100 };
            var lblClasse = new Label { Text = "Classe :", Left = 20, Top = 64, Width = 100 };
            var lblMatiere = new Label { Text = "Matière :", Left = 20, Top = 104, Width = 100 };
            var lblProf = new Label { Text = "Professeur :", Left = 20, Top = 144, Width = 100 };
            var lblAnnee = new Label { Text = "Année :", Left = 20, Top = 184, Width = 100 };
            var lblDesc = new Label { Text = "Description :", Left = 20, Top = 224, Width = 100 };

            btnSave = new Button { Text = "Enregistrer", Left = 120, Top = 300, Width = 100 };
            btnCancel = new Button { Text = "Annuler", Left = 240, Top = 300, Width = 100 };

            Controls.AddRange(new Control[] { lblDate, dtpDate, lblClasse, cbClasse, lblMatiere, cbMatiere, lblProf, cbProf, lblAnnee, txtAnnee, lblDesc, txtDescription, btnSave, btnCancel });

            Load += FrmCahierTexteEdit_Load;
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;
        }

        private void FrmCahierTexteEdit_Load(object sender, EventArgs e)
        {
            using (var ctx = new BDCahierDeTexteContext())
            {
                var classes = ctx.classes.OrderBy(c => c.DesignationClasse).AsNoTracking().ToList();
                cbClasse.DisplayMember = "DesignationClasse";
                cbClasse.ValueMember = "IdClasse";
                cbClasse.DataSource = classes;

                var matieres = ctx.matieres.OrderBy(m => m.DesignationMatiere).AsNoTracking().ToList();
                cbMatiere.DisplayMember = "DesignationMatiere";
                cbMatiere.ValueMember = "IdMatiere";
                cbMatiere.DataSource = matieres;

                var profs = ctx.professeurs.OrderBy(p => p.NomU).AsNoTracking().ToList();
                var profItems = profs.Select(p => new { IdU = p.IdU, FullName = (p.NomU + " " + (p.PrenomU ?? "")).Trim() }).ToList();
                profItems.Insert(0, new { IdU = 0, FullName = "" });
                cbProf.DisplayMember = "FullName";
                cbProf.ValueMember = "IdU";
                cbProf.DataSource = profItems;
            }

            if (current != null)
            {
                dtpDate.Value = current.DateSeance;
                txtAnnee.Text = current.AnneeScolaire;
                txtDescription.Text = current.Description;
                cbClasse.SelectedValue = current.ClasseId;
                cbMatiere.SelectedValue = current.MatiereId;
                cbProf.SelectedValue = current.ProfesseurId ?? 0;
            }
            else
            {
                dtpDate.Value = DateTime.Today;
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            int classeId = cbClasse.SelectedValue != null ? Convert.ToInt32(cbClasse.SelectedValue) : 0;
            int matiereId = cbMatiere.SelectedValue != null ? Convert.ToInt32(cbMatiere.SelectedValue) : 0;
            int profId = cbProf.SelectedValue != null ? Convert.ToInt32(cbProf.SelectedValue) : 0;

            if (classeId == 0 || matiereId == 0)
            {
                MessageBox.Show("Sélectionnez une classe et une matière.");
                return;
            }

            using (var ctx = new BDCahierDeTexteContext())
            {
                CahierTexteEntity ent;
                if (current == null)
                {
                    ent = new CahierTexteEntity();
                    ctx.cahierTextes.Add(ent);
                }
                else
                {
                    ent = ctx.cahierTextes.Find(current.IdCahierTexte);
                    if (ent == null) { MessageBox.Show("Élément introuvable."); return; }
                }

                ent.DateSeance = dtpDate.Value;
                ent.ClasseId = classeId;
                ent.MatiereId = matiereId;
                ent.ProfesseurId = profId == 0 ? (int?)null : profId;
                ent.AnneeScolaire = string.IsNullOrWhiteSpace(txtAnnee.Text) ? null : txtAnnee.Text.Trim();
                ent.Description = string.IsNullOrWhiteSpace(txtDescription.Text) ? null : txtDescription.Text.Trim();

                ctx.SaveChanges();
                DialogResult = DialogResult.OK;
            }
        }
    }
}