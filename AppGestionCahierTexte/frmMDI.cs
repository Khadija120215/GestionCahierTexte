using AppGestionCahierTexte.Views.CahierTexte;
using AppGestionCahierTexte.Views.Gestion;
using AppGestionCahierTexte.Views.Parametre;
using AppGestionCahierTexte.Views.Securite;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppGestionCahierTexte
{
    public partial class FrmMDI : Form
    {
        public string Profil { get; set; }

        public FrmMDI()
        {
            InitializeComponent();
        }

        private void quitterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void seDeconnecterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 f = new Form1();
            f.Show();
            this.Close();

        }
        private void fermer()
        {
            Form[] charr = this.MdiChildren;

            //For each child form set the window state to Maximized 
            foreach (Form chform in charr)
            {
                //chform.WindowState = FormWindowState.Maximized;
                chform.Close();
            }
        }

        private void matiereToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fermer();
            //Create a new instance of the MDI child template form
            frmMatiere chForm = new frmMatiere();

            //Set parent form for the child window 
            chForm.MdiParent = this;

            //Display the child window
            chForm.Show();
            chForm.WindowState = FormWindowState.Maximized;

        }

        private void classeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fermer();
            //Create a new instance of the MDI child template form
            frmClasse chForm = new frmClasse();

            //Set parent form for the child window 
            chForm.MdiParent = this;

            //Display the child window
            chForm.Show();
            chForm.WindowState = FormWindowState.Maximized;

        }

        private void professeurToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fermer();
            //Create a new instance of the MDI child template form
            frmProfesseur chForm = new frmProfesseur();

            //Set parent form for the child window 
            chForm.MdiParent = this;

            //Display the child window
            chForm.Show();
            chForm.WindowState = FormWindowState.Maximized;

        }

        private void FrmMDI_Load(object sender, EventArgs e)
        {
            this.Width = Screen.PrimaryScreen.Bounds.Width;
            this.Height = Screen.PrimaryScreen.Bounds.Height;
            this.Location = new Point(0, 0);
            if(Profil=="RespClasse")
            {
                securiteToolStripMenuItem.Visible=false;
                parametreToolStripMenuItem.Visible=false;
            }
        }

        private void responsableClasseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fermer();
            //Create a new instance of the MDI child template form
            frmResponsableClasse chForm = new frmResponsableClasse();

            //Set parent form for the child window 
            chForm.MdiParent = this;

            //Display the child window
            chForm.Show();
            chForm.WindowState = FormWindowState.Maximized;
        }

        private void cahierDeTexteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fermer();
            frmCahierTexte chForm = new frmCahierTexte();
            chForm.MdiParent = this;
            chForm.Show();
            chForm.WindowState = FormWindowState.Maximized;
        }

        private void departementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fermer();
            frmDepartement chForm = new frmDepartement();
            chForm.MdiParent = this;
            chForm.Show();
            chForm.WindowState = FormWindowState.Maximized;
        }

        private void syllabusToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fermer();
            frmSyllabus chForm = new frmSyllabus();
            chForm.MdiParent = this;
            chForm.Show();
            chForm.WindowState = FormWindowState.Maximized;
        }

        private void utilisateurToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fermer();
            frmUtilisateur chForm = new frmUtilisateur();
            chForm.MdiParent = this;
            chForm.Show();
            chForm.WindowState = FormWindowState.Maximized;
        }

        private void chefDepartementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fermer();
            frmChefDepartement chForm = new frmChefDepartement();
            chForm.MdiParent = this;
            chForm.Show();
            chForm.WindowState = FormWindowState.Maximized;
        }
    }
}
