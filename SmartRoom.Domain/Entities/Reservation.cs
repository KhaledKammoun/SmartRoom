using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SmartRoom.Domain.Enums;

namespace SmartRoom.Domain.Entities
{
    public class Reservation
    {
        public int ReservationId { get; set; }

        public DateTime Date { get; set; }

        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }

        [Range(1, 500, ErrorMessage = "Le nombre d'étudiants doit être compris entre 1 et 500.")]
        public int NumberOfStudents { get; set; }

        public ReservationPurpose Purpose { get; set; }

        public ReservationStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public int TeacherId { get; set; }

        public int RoomId { get; set; }

        public int? GroupId { get; set; }

        [NotMapped]
        public TimeSpan Duration
        {
            get { return EndTime - StartTime; }
        }

        public virtual Teacher Teacher { get; set; }

        public virtual Room Room { get; set; }

        public virtual StudentGroup Group { get; set; }
    }
}
