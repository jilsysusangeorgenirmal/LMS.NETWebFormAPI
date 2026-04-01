using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace LMS.NETWebFormAPI.Models;

public partial class TblLogin
{
    public int UserId { get; set; }

    public string UserName { get; set; } = null!;

    public string UserPassword { get; set; } = null!;

    public int RoleId { get; set; }

    public bool? IsActive { get; set; }

    [JsonIgnore]
    public virtual TblRole Role { get; set; } = null!;

    [JsonIgnore]
    public virtual TblCustomer? TblCustomer { get; set; }

    [JsonIgnore]
    public virtual ICollection<TblHelp> TblHelps { get; set; } = new List<TblHelp>();

    [JsonIgnore]
    public virtual TblLoanOfficer? TblLoanOfficer { get; set; }
}
