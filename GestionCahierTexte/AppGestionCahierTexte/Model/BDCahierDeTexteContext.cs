using MySql.Data.EntityFramework;
using System.Data.Entity;

namespace AppGestionCahierTexte.Model
{
    [DbConfigurationType(typeof(MySqlEFConfiguration))]
    public class BDCahierDeTexteContext : DbContext
    {
        public BDCahierDeTexteContext() : base("ConnCahierDeTexte")
        {

        }
        public DbSet<Classe> classes { get; set; }
        public DbSet<Matiere> matieres { get; set; }

        // Nouveaux DbSet
        public DbSet<CahierTexte> cahierTextes { get; set; }
        public DbSet<Professeur> professeurs { get; set; }
        public DbSet<Utilisateur> utilisateurs { get; set; }


    }
}
