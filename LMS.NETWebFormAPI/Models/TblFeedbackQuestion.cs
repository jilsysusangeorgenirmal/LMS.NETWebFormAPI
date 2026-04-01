using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace LMS.NETWebFormAPI.Models;

public partial class TblFeedbackQuestion
{
    public int QuestionId { get; set; }

    public string? Question { get; set; }

    [JsonIgnore]
    public virtual ICollection<TblFeedback> TblFeedbacks { get; set; } = new List<TblFeedback>();
}
