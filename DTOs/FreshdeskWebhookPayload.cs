using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace NetCoreAPI.DTOs
{
    public class FreshdeskWebhookPayload
    {
        [JsonPropertyName("freshdesk_webhook")]
        public FreshdeskWebhook FreshdeskWebhook { get; set; }
    }

    public class FreshdeskWebhook
    {
        [JsonPropertyName("ticket_id")]
        public int TicketId { get; set; }

        [JsonPropertyName("ticket_subject")]
        public string? Subject { get; set; }

        [JsonPropertyName("ticket_description")]
        public string? Description { get; set; }

        [JsonPropertyName("ticket_status")]
        public string? Status { get; set; }

        [JsonPropertyName("ticket_priority")]
        public string? Priority { get; set; }

        [JsonPropertyName("ticket_contact_email")]
        public string? TicketContactEmail { get; set; }

        [JsonPropertyName("ticket_contact_name")]
        public string? TicketContactName { get; set; }

    }




}
