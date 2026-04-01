using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace LMS.NETWebFormAPI.Models;

public partial class TblHelp
{
    public int HelpId { get; set; }

    public int? UserId { get; set; }

    public string? Message { get; set; }

    public string? Reply { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedDate { get; set; }

    [JsonIgnore]
    public virtual TblLogin? User { get; set; }
}
