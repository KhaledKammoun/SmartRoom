using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SmartRoom.Domain.Entities
{
    public class StudentGroup
    {
        public StudentGroup()
        {
            Reservations = new List<Reservation>();
        }

        public int GroupId { get; set; }

        [Required(ErrorMessage = "Le nom du groupe est obligatoire.")]
        [StringLength(50, ErrorMessage = "Le nom du groupe ne peut pas dépasser 50 caractères.")]
        public string Name { get; set; }

        [Range(1, 500, ErrorMessage = "L'effectif doit être compris entre 1 et 500.")]
        public int Size { get; set; }

        public virtual ICollection<Reservation> Reservations { get; set; }
    }
}
