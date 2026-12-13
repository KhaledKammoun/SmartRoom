using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartRoom.Domain.Entities
{
    public abstract class Room
    {
        protected Room()
        {
            Equipments = new List<Equipment>();
            Reservations = new List<Reservation>();
        }

        public int RoomId { get; set; }

        [Required(ErrorMessage = "Le nom de la salle est obligatoire.")]
        [StringLength(50, ErrorMessage = "Le nom de la salle ne peut pas dépasser 50 caractères.")]
        public string Name { get; set; }

        [StringLength(30, ErrorMessage = "Le bâtiment ne peut pas dépasser 30 caractères.")]
        public string Building { get; set; }

        [Range(1, 500, ErrorMessage = "La capacité doit être comprise entre 1 et 500.")]
        public int Capacity { get; set; }

        public bool IsActive { get; set; }

        [NotMapped]
        public abstract string TypeLabel { get; }

        public virtual ICollection<Equipment> Equipments { get; set; }

        public virtual ICollection<Reservation> Reservations { get; set; }
    }
}
