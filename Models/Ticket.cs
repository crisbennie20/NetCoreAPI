using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace NetCoreAPI.Models;

[Table("tickets")]
public partial class Ticket
{
    [Key]
    public int TicketId { get; set; }

    public int? FreshdeskTicketID { get; set; }

    public int? GroupID { get; set; }

    public string? Priority { get; set; }

    public int? RequestedID { get; set; }

    public int? ResponderID { get; set; }

    public string? CustomerEmail { get; set; }

    public string? CustomerName { get; set; }

    public string? Status { get; set; }
    public string? Subject { get; set; }

    public string? Type { get; set; }

    public DateTime? DueBy { get; set; }

    public bool? IsEscalated { get; set; }
    public string? Description { get; set; }

    public string? SupportEmail { get; set; }
    public DateTime? DateCreated { get; set; }
    public DateTime? DateUpdated { get; set; }
    public int? AssociatedTicketsCount { get; set; }

   
}
