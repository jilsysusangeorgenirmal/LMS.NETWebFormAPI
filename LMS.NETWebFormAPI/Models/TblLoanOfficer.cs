using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace LMS.NETWebFormAPI.Models;

public partial class TblLoanOfficer
{
    public int OfficerId { get; set; }

    public int? UserId { get; set; }

    public string? Name { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public string? Status { get; set; }

    [JsonIgnore]
    public virtual ICollection<TblBackgroundVerification> TblBackgroundVerifications { get; set; } = new List<TblBackgroundVerification>();

    [JsonIgnore]
    public virtual ICollection<TblLoanVerification> TblLoanVerifications { get; set; } = new List<TblLoanVerification>();

    [JsonIgnore]
    public virtual TblLogin? User { get; set; }
}
