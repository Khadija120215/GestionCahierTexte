using System;
using System.Windows.Forms;

namespace AppGestionCahierTexte
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                // Si tu veux démarrer directement sur le MDI, remplace Form1 par frmMDI
                Application.Run(new frmMDI());
            }
            catch (Exception ex)
            {
                // Affiche la pile d'exception pour diagnostiquer
                MessageBox.Show("Exception au démarrage :\n" + ex.ToString(), "Erreur démarrage", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }
    }
}