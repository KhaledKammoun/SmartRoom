using System.ComponentModel.DataAnnotations;

namespace SmartRoom.Domain.Entities
{
    public class Laboratory : Room
    {
        [Range(0, 200, ErrorMessage = "Le nombre d'ordinateurs doit être compris entre 0 et 200.")]
        public int NbComputers { get; set; }

        [StringLength(50, ErrorMessage = "La spécialité ne peut pas dépasser 50 caractères.")]
        public string Specialty { get; set; }

        public override string TypeLabel
        {
            get { return "Laboratoire"; }
        }
    }
}
