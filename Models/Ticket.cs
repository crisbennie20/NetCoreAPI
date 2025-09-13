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
    [Column("ticketID")]
    public int TicketId { get; set; }

    [Column("external_ticket_id")]
    public int? ExternalTicketId { get; set; }

    [Column("group_id")]
    public int? GroupId { get; set; }

    [Column("priority")]
    public int? Priority { get; set; }

    [Column("requester_id")]
    public int? RequesterId { get; set; }

    [Column("responder_id")]
    public int? ResponderId { get; set; }

    [Column("source")]
    public int? Source { get; set; }

    [Column("company_id")]
    public int? CompanyId { get; set; }

    [Column("status")]
    public int? Status { get; set; }

    [Column("subject")]
    [StringLength(500)]
    [Unicode(false)]
    public string? Subject { get; set; }

    [Column("type")]
    [StringLength(255)]
    [Unicode(false)]
    public string? Type { get; set; }

    [Column("due_by", TypeName = "datetime")]
    public DateTime? DueBy { get; set; }

    [Column("fr_due_by", TypeName = "datetime")]
    public DateTime? FrDueBy { get; set; }

    [Column("is_escalated")]
    public bool? IsEscalated { get; set; }

    [Column("description")]
    [Unicode(false)]
    public string? Description { get; set; }

    [Column("description_text")]
    [Unicode(false)]
    public string? DescriptionText { get; set; }

    [Column("support_email")]
    [StringLength(255)]
    [Unicode(false)]
    public string? SupportEmail { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    [Column("updated_at", TypeName = "datetime")]
    public DateTime? UpdatedAt { get; set; }

    [Column("associated_tickets_count")]
    public int? AssociatedTicketsCount { get; set; }

    [Column("nr_due_by", TypeName = "datetime")]
    public DateTime? NrDueBy { get; set; }

    [Column("nr_escalated")]
    public bool? NrEscalated { get; set; }

    [InverseProperty("Ticket")]
    public virtual ICollection<TicketBccEmail> TicketBccEmails { get; set; } = new List<TicketBccEmail>();

    [InverseProperty("Ticket")]
    public virtual ICollection<TicketCcEmail> TicketCcEmails { get; set; } = new List<TicketCcEmail>();

    [InverseProperty("Ticket")]
    public virtual ICollection<TicketCustomField> TicketCustomFields { get; set; } = new List<TicketCustomField>();

    [InverseProperty("Ticket")]
    public virtual ICollection<TicketReplyCcEmail> TicketReplyCcEmails { get; set; } = new List<TicketReplyCcEmail>();

    [InverseProperty("Ticket")]
    public virtual ICollection<TicketTag> TicketTags { get; set; } = new List<TicketTag>();

    [InverseProperty("Ticket")]
    public virtual ICollection<TicketToEmail> TicketToEmails { get; set; } = new List<TicketToEmail>();
}
