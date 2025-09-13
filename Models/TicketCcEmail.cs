using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace NetCoreAPI.Models;

[Table("ticket_cc_emails")]
public partial class TicketCcEmail
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Column("ticketID")]
    public int TicketId { get; set; }

    [Column("email")]
    [StringLength(255)]
    [Unicode(false)]
    public string Email { get; set; } = null!;

    [ForeignKey("TicketId")]
    [InverseProperty("TicketCcEmails")]
    public virtual Ticket Ticket { get; set; } = null!;
}
