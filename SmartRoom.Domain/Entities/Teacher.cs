using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SmartRoom.Domain.Entities
{
    public class Teacher : User
    {
        public Teacher()
        {
            Reservations = new List<Reservation>();
        }

        [StringLength(20, ErrorMessage = "Le numéro de téléphone ne peut pas dépasser 20 caractères.")]
        public string Phone { get; set; }

        public int DepartmentId { get; set; }

        public virtual Department Department { get; set; }

        public virtual ICollection<Reservation> Reservations { get; set; }
    }
}
