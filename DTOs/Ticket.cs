using Newtonsoft.Json;

namespace NetCoreAPI.DTOs
{
    public class FreshdeskWebhookPayload
    {
        public TicketDto Ticket { get; set; }
    }

    public class TicketDto
    {
        public int? Id { get; set; }           // Freshdesk ticket id
        public string? Subject { get; set; }
        public string? Description { get; set; }
        public int? Status { get; set; }
        public int? Priority { get; set; }
    }




}
