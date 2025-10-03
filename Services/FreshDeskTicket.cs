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

        public async Task<Ticket> SaveTicketAsync(TicketDTO payload)
        {
            var ticket = new Ticket
            {
                FreshdeskTicketID = payload.TicketId,
                Subject = payload.Subject,
                Description = payload.Description,
                Status = payload.Status,
                Priority = payload.Priority,
                CustomerEmail = payload.TicketContactEmail,
                CustomerName = payload.TicketContactName


            };

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            return ticket;
        }


    }


}
