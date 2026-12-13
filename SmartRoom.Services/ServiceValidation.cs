namespace SmartRoom.Services
{
    internal static class ServiceValidation
    {
        public static string RequiredText(string value, string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new BusinessException(errorMessage);
            }

            return value.Trim();
        }
    }
}
