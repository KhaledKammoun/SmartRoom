using System;
using System.Collections.Generic;
using System.Linq;

namespace SmartRoom.Services
{
    public class RecurringReservationException : BusinessException
    {
        public RecurringReservationException(List<RecurringOccurrenceIssue> issues)
            : base(BuildMessage(issues))
        {
            OccurrenceIssues = issues == null
                ? new List<RecurringOccurrenceIssue>()
                : new List<RecurringOccurrenceIssue>(issues);
        }

        public List<RecurringOccurrenceIssue> OccurrenceIssues { get; private set; }

        public List<DateTime> ConflictingDates
        {
            get
            {
                return OccurrenceIssues
                    .Select(issue => issue.Date.Date)
                    .Distinct()
                    .OrderBy(date => date)
                    .ToList();
            }
        }

        private static string BuildMessage(IEnumerable<RecurringOccurrenceIssue> issues)
        {
            List<RecurringOccurrenceIssue> issueList = issues == null
                ? new List<RecurringOccurrenceIssue>()
                : issues.ToList();
            if (issueList.Count == 0)
            {
                return "Aucune réservation récurrente n'a été enregistrée.";
            }

            List<string> lines = new List<string>
            {
                "Aucune réservation récurrente n'a été enregistrée. Vérifiez les occurrences suivantes :"
            };

            foreach (IGrouping<DateTime, RecurringOccurrenceIssue> dateGroup in
                issueList.GroupBy(issue => issue.Date.Date).OrderBy(group => group.Key))
            {
                lines.Add(string.Format("- {0:dd/MM/yyyy} :", dateGroup.Key));
                lines.AddRange(dateGroup.Select(issue =>
                    string.Format("  [{0}] {1}", issue.RuleCode, issue.Message)));
            }

            return string.Join(Environment.NewLine, lines);
        }
    }

    public class RecurringOccurrenceIssue
    {
        public RecurringOccurrenceIssue(DateTime date, string ruleCode, string message)
        {
            Date = date.Date;
            RuleCode = ruleCode;
            Message = message;
        }

        public DateTime Date { get; private set; }

        public string RuleCode { get; private set; }

        public string Message { get; private set; }
    }
}
