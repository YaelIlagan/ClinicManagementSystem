namespace ClinicManagementSystem.Data
{
    public static class SqlText
    {
        public static string Like(string keyword)
        {
            string text = keyword.Trim()
                .Replace("\\", "\\\\")
                .Replace("%", "\\%")
                .Replace("_", "\\_")
                .Replace("[", "\\[");
            return "%" + text + "%";
        }

        public static string? NullIfEmpty(string? text)
        {
            text = text?.Trim();
            return string.IsNullOrEmpty(text) ? null : text;
        }

        public static string? ToText(object value)
        {
            return value == DBNull.Value ? null : value.ToString();
        }
    }
}
