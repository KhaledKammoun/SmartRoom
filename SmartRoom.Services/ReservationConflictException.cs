using System.Collections.Generic;
using System.Linq;
using SmartRoom.Services.Models;

namespace SmartRoom.Services
{
    public class ReservationConflictException : BusinessException
    {
        public ReservationConflictException(
            IEnumerable<ValidationIssue> issues,
            IEnumerable<RoomSuggestion> suggestions)
            : base(BuildMessage(issues))
        {
            Issues = issues == null ? new List<ValidationIssue>() : issues.ToList();
            Suggestions = suggestions == null ? new List<RoomSuggestion>() : suggestions.ToList();
        }

        public List<ValidationIssue> Issues { get; private set; }

        public List<RoomSuggestion> Suggestions { get; private set; }

        private static string BuildMessage(IEnumerable<ValidationIssue> issues)
        {
            List<string> messages = issues == null
                ? new List<string>()
                : issues.Select(issue => issue.Message).ToList();

            return messages.Count == 0
                ? "La réservation entre en conflit avec une réservation existante."
                : string.Join(System.Environment.NewLine, messages);
        }
    }
}
