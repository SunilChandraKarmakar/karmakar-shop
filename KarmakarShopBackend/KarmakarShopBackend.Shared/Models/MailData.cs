namespace KarmakarShopBackend.Shared.Models
{
    public class MailData
    {
        public string? EmailToId { get; set; }
        public string? EmailToName { get; set; }
        public List<string>? EmailToIds { get; set; }
        public string EmailSubject { get; set; } = string.Empty;
        public string EmailBody { get; set; } = string.Empty;
        public byte[]? AttachmentData { get; set; }
        public string? AttachmentFileName { get; set; }
    }
}