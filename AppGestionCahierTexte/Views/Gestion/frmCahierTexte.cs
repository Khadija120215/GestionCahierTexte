using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using System.Data.Entity;
using AppGestionCahierTexte.Model;

namespace AppGestionCahierTexte.Views.Gestion
{
    public class frmCahierTexte : Form
    {
        private DataGridView dgv;
        private Button btnNew, btnEdit, btnDelete, btnRefresh;

        public frmCahierTexte()
        {
            Text = "Gestion - Cahier de texte";
            Width = 900;
            Height = 500;

            dgv = new DataGridView { Dock = DockStyle.Top, Height = 360, ReadOnly = true, AutoGenerateColumns = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
            Controls.Add(dgv);

            var pnl = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 50, FlowDirection = FlowDirection.LeftToRight };
            btnNew = new Button { Text = "Nouveau", Width = 90 };
            btnEdit = new Button { Text = "Modifier", Width = 90 };
            btnDelete = new Button { Text = "Supprimer", Width = 90 };
            btnRefresh = new Button { Text = "Rafraîchir", Width = 90 };
            pnl.Controls.AddRange(new Control[] { btnNew, btnEdit, btnDelete, btnRefresh });
            Controls.Add(pnl);

            Load += FrmCahierTexte_Load;
            btnNew.Click += BtnNew_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnRefresh.Click += BtnRefresh_Click;
        }

        private void FrmCahierTexte_Load(object sender, EventArgs e)
        {
            ConfigureGrid();
            LoadData();
        }

        private void ConfigureGrid()
        {
            dgv.Columns.Clear();

            // Donner un Name explicite : GetSelectedId se base dessus
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "IdCahierTexte", HeaderText = "Id", DataPropertyName = "IdCahierTexte", Width = 50 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "DateSeance", HeaderText = "Date", DataPropertyName = "DateSeance", Width = 120 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Classe", HeaderText = "Classe", DataPropertyName = "Classe", Width = 120 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Matiere", HeaderText = "Matière", DataPropertyName = "Matiere", Width = 120 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Professeur", HeaderText = "Professeur", DataPropertyName = "Professeur", Width = 140 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "AnneeScolaire", HeaderText = "Année", DataPropertyName = "AnneeScolaire", Width = 80 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Description", HeaderText = "Description", DataPropertyName = "Description", Width = 210 });
        }

        private void LoadData()
        {
            using (var ctx = new BDCahierDeTexteContext())
            {
                var list = ctx.cahierTextes
                    .Include(c => c.Classe)
                    .Include(c => c.Matiere)
                    .Include(c => c.Professeur)
                    .OrderByDescending(c => c.DateSeance)
                    .AsNoTracking()
                    .ToList()
                    .Select(c => new
                    {
                        c.IdCahierTexte,
                        DateSeance = c.DateSeance.ToString("yyyy-MM-dd"),
                        Classe = c.Classe != null ? c.Classe.DesignationClasse : "",
                        Matiere = c.Matiere != null ? c.Matiere.DesignationMatiere : "",
                        Professeur = c.Professeur != null ? (c.Professeur.NomU + " " + c.Professeur.PrenomU).Trim() : "",
                        c.AnneeScolaire,
                        c.Description
                    })
                    .ToList();

                dgv.DataSource = list;
            }
        }

        private int? GetSelectedId()
        {
            if (dgv.CurrentRow == null) return null;
            var cell = dgv.CurrentRow.Cells["IdCahierTexte"];
            if (cell == null || cell.Value == null) return null;
            return Convert.ToInt32(cell.Value);
        }

        private void BtnNew_Click(object sender, EventArgs e)
        {
            using (var frm = new frmCahierTexteEdit())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                }
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // frmCahierTexte
            // 
            this.ClientSize = new System.Drawing.Size(814, 478);
            this.Name = "frmCahierTexte";
            this.ResumeLayout(false);

        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            var id = GetSelectedId();
            if (!id.HasValue) { MessageBox.Show("Sélectionnez une ligne."); return; }

            using (var ctx = new BDCahierDeTexteContext())
            {
                var entity = ctx.cahierTextes.Find(id.Value);
                if (entity == null) { MessageBox.Show("Élément introuvable."); return; }

                using (var frm = new frmCahierTexteEdit(entity))
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        LoadData();
                    }
                }
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            var id = GetSelectedId();
            if (!id.HasValue) { MessageBox.Show("Sélectionnez une ligne."); return; }

            if (MessageBox.Show("Supprimer l'entrée sélectionnée ?", "Confirmation", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            using (var ctx = new BDCahierDeTexteContext())
            {
                var entity = ctx.cahierTextes.Find(id.Value);
                if (entity == null) { MessageBox.Show("Élément introuvable."); return; }
                ctx.cahierTextes.Remove(entity);
                ctx.SaveChanges();
            }
            LoadData();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
