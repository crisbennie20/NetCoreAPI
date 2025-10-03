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
        public async Task<IActionResult> Receive([FromBody] FreshdeskWebhookPayload envelope)
        {
          
            var payload = envelope.FreshdeskWebhook;
            logger.LogInformation($"Freshdesk raw payload was here,  {payload.TicketId}");
            logger.LogInformation($"Freshdesk raw payload was here,  {payload.Subject}");
            logger.LogInformation($"Freshdesk raw payload was here,  {payload.Description}");
            logger.LogInformation($"Freshdesk raw payload was here,  {payload.Status}");
            logger.LogInformation($"Freshdesk raw payload was here,  {payload.Priority}");
            logger.LogInformation($"Freshdesk raw payload was here,  {payload.TicketContactEmail}");
            logger.LogInformation($"Freshdesk raw payload was here,  {payload.TicketContactName}");


            TicketDTO ticketDTO = new TicketDTO
            {
                TicketId = payload.TicketId,
                Subject = payload.Subject,
                Description = payload.Description,
                Status = payload.Status,
                Priority = payload.Priority,
                TicketContactEmail = payload.TicketContactEmail,
                TicketContactName = payload.TicketContactName

            };

            
            var ticket = await _service.SaveTicketAsync(ticketDTO);

            return Ok();
            
        }

        //[HttpPost]
        //public async Task<IActionResult> Receive()
        //{
          

        //    using var reader = new StreamReader(Request.Body);
        //    var raw = await reader.ReadToEndAsync();
        //    logger.LogInformation("Freshdesk raw payload: {Payload}", raw);
        

        //    return Ok();
        //    //logger.LogInformation("Webhook hit. Ticket ID: {Id}, Subject: {Subject}",
        //    //    payload.TicketId, payload.Subject);

        //    //var ticket = await _service.SaveTicketAsync(payload);

        //    //return Ok(new { message = "Ticket saved", ticketID = ticket.TicketId });
        //}



    }
}