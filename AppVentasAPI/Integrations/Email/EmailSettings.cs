namespace AppVentasAPI.Integrations.Email
{
    public sealed class EmailSettings
    {
        public const string SectionName = "NewEmailSettings";
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; }
        public bool EnableSsl { get; set; }
        public EmailSenderSettings From { get; set; } = new();
    }

    public sealed class EmailSenderSettings
    {
        public string User { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
