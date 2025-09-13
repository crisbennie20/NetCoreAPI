using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace NetCoreAPI.Models;

[Table("ticket_custom_fields")]
public partial class TicketCustomField
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("ticketID")]
    public int TicketId { get; set; }

    [Column("field_name")]
    [StringLength(255)]
    [Unicode(false)]
    public string FieldName { get; set; } = null!;

    [Column("field_value")]
    [Unicode(false)]
    public string? FieldValue { get; set; }

    [ForeignKey("TicketId")]
    [InverseProperty("TicketCustomFields")]
    public virtual Ticket Ticket { get; set; } = null!;
}
