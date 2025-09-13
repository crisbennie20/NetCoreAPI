using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NetCoreAPI.DTOs;
using NetCoreAPI.Services;
using System.Text.Json;

namespace NetCoreAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WebhookController : ControllerBase
    {
        private readonly FreshDeskTicketService _service;
        private readonly ILogger<WebhookController> logger;


        public WebhookController(FreshDeskTicketService service, ILogger<WebhookController> logger)
        {
            _service = service;
            this.logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> Receive([FromBody] FreshdeskWebhookPayload payload)
        {
            logger.LogInformation("Webhook hit. Ticket ID: {Id}, Subject: {Subject}",
                payload.Ticket.Id, payload.Ticket.Subject);

            var ticket = await _service.SaveTicketAsync(payload);

            return Ok(new { message = "Ticket saved", ticketID = ticket.TicketId });
        }

    }
}