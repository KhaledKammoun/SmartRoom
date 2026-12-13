using System.Collections.Generic;
using SmartRoom.Domain.Entities;

namespace SmartRoom.Services.Models
{
    public class RoomSuggestion
    {
        public RoomSuggestion()
        {
            Reasons = new List<string>();
        }

        public Room Room { get; set; }

        public int Score { get; set; }

        public List<string> Reasons { get; set; }
    }
}
