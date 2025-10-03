namespace NetCoreAPI.DTOs
{
    public class TicketDTO
    {
        public int TicketId { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public string Priority { get; set; }
        public string TicketContactEmail { get; set; }
        public string TicketContactName { get; set; }


    }
}
