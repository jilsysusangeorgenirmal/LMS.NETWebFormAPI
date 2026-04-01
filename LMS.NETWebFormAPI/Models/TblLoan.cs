using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace LMS.NETWebFormAPI.Models;

public partial class TblLoan
{
    public int LoanId { get; set; }

    public int? CustomerId { get; set; }

    public decimal? LoanAmount { get; set; }

    public string? LoanType { get; set; }

    public int? DurationMonths { get; set; }

    public decimal? InterestRate { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedDate { get; set; }

    [JsonIgnore]
    public virtual TblCustomer? Customer { get; set; }

    [JsonIgnore]
    public virtual ICollection<TblBackgroundVerification> TblBackgroundVerifications { get; set; } = new List<TblBackgroundVerification>();

    [JsonIgnore]
    public virtual ICollection<TblLoanVerification> TblLoanVerifications { get; set; } = new List<TblLoanVerification>();
}
