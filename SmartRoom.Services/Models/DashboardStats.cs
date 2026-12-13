using System.Collections.Generic;
using SmartRoom.Domain.Enums;

namespace SmartRoom.Services.Models
{
    public class DashboardStats
    {
        public DashboardStats()
        {
            WeeklyOccupancyByRoom = new List<RoomOccupancyStat>();
            TopRooms = new List<RoomOccupancyStat>();
            ReservationCountsByPurpose = new Dictionary<ReservationPurpose, int>();
        }

        public int ActiveRoomCount { get; set; }

        public int ReservationsToday { get; set; }

        public double CancellationRatePercent { get; set; }

        public List<RoomOccupancyStat> WeeklyOccupancyByRoom { get; set; }

        public List<RoomOccupancyStat> TopRooms { get; set; }

        public Dictionary<ReservationPurpose, int> ReservationCountsByPurpose { get; set; }
    }
}
