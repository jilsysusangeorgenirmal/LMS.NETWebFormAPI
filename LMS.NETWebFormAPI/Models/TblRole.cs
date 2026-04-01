using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace LMS.NETWebFormAPI.Models;

public partial class TblRole
{
    public int RoleId { get; set; }

    public string RoleName { get; set; } = null!;

    [JsonIgnore]
    public virtual ICollection<TblLogin> TblLogins { get; set; } = new List<TblLogin>();
}
