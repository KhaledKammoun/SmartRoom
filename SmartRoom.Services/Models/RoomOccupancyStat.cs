namespace SmartRoom.Services.Models
{
    public class RoomOccupancyStat
    {
        public int RoomId { get; set; }

        public string RoomName { get; set; }

        public int BookedMinutes { get; set; }

        public double OccupancyRatePercent { get; set; }
    }
}
