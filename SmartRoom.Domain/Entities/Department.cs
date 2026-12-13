using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SmartRoom.Domain.Entities
{
    public class Department
    {
        public Department()
        {
            Teachers = new List<Teacher>();
        }

        public int DepartmentId { get; set; }

        [Required(ErrorMessage = "Le nom du département est obligatoire.")]
        [StringLength(50, ErrorMessage = "Le nom du département ne peut pas dépasser 50 caractères.")]
        public string Name { get; set; }

        public virtual ICollection<Teacher> Teachers { get; set; }
    }
}
