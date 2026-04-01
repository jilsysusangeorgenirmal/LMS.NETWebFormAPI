using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace LMS.NETWebFormAPI.Models;

public partial class TblBackgroundVerification
{
    public int VerificationId { get; set; }

    public int? LoanId { get; set; }

    public int? OfficerId { get; set; }

    public string? Remarks { get; set; }

    public string? Status { get; set; }

    public DateTime? VerifiedDate { get; set; }

    [JsonIgnore]
    public virtual TblLoan? Loan { get; set; }

    [JsonIgnore]
    public virtual TblLoanOfficer? Officer { get; set; }
}
