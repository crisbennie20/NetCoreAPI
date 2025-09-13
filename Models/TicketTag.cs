using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace NetCoreAPI.Models;

[Table("ticket_tags")]
public partial class TicketTag
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("ticketID")]
    public int TicketId { get; set; }

    [Column("tag")]
    [StringLength(100)]
    [Unicode(false)]
    public string Tag { get; set; } = null!;

    [ForeignKey("TicketId")]
    [InverseProperty("TicketTags")]
    public virtual Ticket Ticket { get; set; } = null!;
}
