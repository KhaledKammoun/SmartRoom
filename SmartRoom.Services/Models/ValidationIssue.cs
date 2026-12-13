namespace SmartRoom.Services.Models
{
    public class ValidationIssue
    {
        public ValidationIssue(string ruleCode, string message)
        {
            RuleCode = ruleCode;
            Message = message;
        }

        public string RuleCode { get; private set; }

        public string Message { get; private set; }
    }
}
