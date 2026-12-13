using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SmartRoom.Domain.Entities
{
    public class Equipment
    {
        public Equipment()
        {
            Rooms = new List<Room>();
        }

        public int EquipmentId { get; set; }

        [Required(ErrorMessage = "Le nom de l'équipement est obligatoire.")]
        [StringLength(50, ErrorMessage = "Le nom de l'équipement ne peut pas dépasser 50 caractères.")]
        public string Name { get; set; }

        public virtual ICollection<Room> Rooms { get; set; }
    }
}
