using System.ComponentModel.DataAnnotations;

namespace SmartRoom.Domain.Entities
{
    public class Administrator : User
    {
        [StringLength(20, ErrorMessage = "Le matricule ne peut pas dépasser 20 caractères.")]
        public string Matricule { get; set; }
    }
}
