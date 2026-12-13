namespace LMS.Application.Common.Options
{
    public class PaymentSettings
    {
        public string SecretKey { get; set; } = string.Empty;
        public string PublicKey { get; set; } = string.Empty;
        public string HmacSecret { get; set; } = string.Empty;
        public string CardIntegrationId { get; set; } = string.Empty;
        public string WalletIntegrationId { get; set; } = string.Empty;
        public string WebhookUrl { get; set; } = string.Empty;
        public string RedirectionUrl { get; set; } = string.Empty;
        public string ApiKey { get; set; } = string.Empty;
        public string BaseUrl { get; set; }  = string.Empty;
    }
}