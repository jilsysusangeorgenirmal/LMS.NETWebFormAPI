using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace LMS.NETWebFormAPI.Models;

public partial class TblCustomer
{
    public int CustomerId { get; set; }

    public int? UserId { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public string? Address { get; set; }

    public string? Status { get; set; }

    [JsonIgnore]
    public virtual ICollection<TblFeedback> TblFeedbacks { get; set; } = new List<TblFeedback>();

    [JsonIgnore]
    public virtual ICollection<TblLoan> TblLoans { get; set; } = new List<TblLoan>();

    [JsonIgnore]
    public virtual TblLogin? User { get; set; }
}
