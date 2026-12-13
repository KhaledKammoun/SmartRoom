using System;
using System.Collections.Generic;
using SmartRoom.Domain.Enums;

namespace SmartRoom.Services.Models
{
    public class ReservationRequest
    {
        public ReservationRequest()
        {
            EquipmentIds = new List<int>();
        }

        public DateTime Date { get; set; }

        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }

        public int RoomId { get; set; }

        public int TeacherId { get; set; }

        public int? GroupId { get; set; }

        public int NumberOfStudents { get; set; }

        public ReservationPurpose Purpose { get; set; }

        public List<int> EquipmentIds { get; set; }
    }
}
