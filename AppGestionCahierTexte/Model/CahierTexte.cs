using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppGestionCahierTexte.Model
{
    public class CahierTexte
    {
        [Key]
        public int IdCahierTexte { get; set; }

        [Required]
        public DateTime DateSeance { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        [MaxLength(20)]
        public string AnneeScolaire { get; set; }

        // Foreign keys et navigations
        public int ClasseId { get; set; }
        public virtual Classe Classe { get; set; }

        public int MatiereId { get; set; }
        public virtual Matiere Matiere { get; set; }

        public int? ProfesseurId { get; set; }
        public virtual Professeur Professeur { get; set; }
    }
}