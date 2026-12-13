using System;
using SmartRoom.Domain.Enums;

namespace SmartRoom.Services.Models
{
    public class PlanningItem
    {
        public int ReservationId { get; set; }

        public DateTime Date { get; set; }

        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }

        public int RoomId { get; set; }

        public string RoomName { get; set; }

        public int TeacherId { get; set; }

        public string TeacherName { get; set; }

        public int? GroupId { get; set; }

        public string GroupName { get; set; }

        public int NumberOfStudents { get; set; }

        public ReservationPurpose Purpose { get; set; }
    }
}
