using NetCoreAPI.DTOs;
using NetCoreAPI.Models;
using System.Text.Json;

namespace NetCoreAPI.Services
{
    public class FreshDeskTicketService
    {
        private readonly DataContext _context;
        private readonly ILogger<FreshDeskTicketService> _logger;

        public FreshDeskTicketService(DataContext context, ILogger<FreshDeskTicketService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<Ticket> SaveTicketAsync(FreshdeskWebhookPayload payload)
        {
            var ticket = new Ticket
            {
                ExternalTicketId = payload.Ticket.Id,
                Subject = payload.Ticket.Subject,
                Description = payload.Ticket.Description,
                Status = payload.Ticket.Status,
                Priority = payload.Ticket.Priority,
                
            };

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            return ticket;
        }


    }


}
