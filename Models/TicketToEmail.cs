using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace NetCoreAPI.Models;

[Table("ticket_to_emails")]
public partial class TicketToEmail
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("ticketID")]
    public int TicketId { get; set; }

    [Column("email")]
    [StringLength(255)]
    [Unicode(false)]
    public string Email { get; set; } = null!;

    [ForeignKey("TicketId")]
    [InverseProperty("TicketToEmails")]
    public virtual Ticket Ticket { get; set; } = null!;
}
