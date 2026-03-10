using AppGestionCahierTexte.Model;
using AppGestionCahierTexte.Utils;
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
using AppGestionCahierTexte; // ou le namespace correct où frmMDI est défini

namespace AppGestionCahierTexte
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnQuitter_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnConnecter_Click(object sender, EventArgs e)
        {
            try
            {
                FrmMDI f = new FrmMDI();
                f.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Impossible de se connecter.\n" + ex.Message, 
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnDemarrerMySQL_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("net", "start mysql");
        }
    }
}
