using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace LMS.NETWebFormAPI.Models;

public partial class TblFeedback
{
    public int FeedbackId { get; set; }

    public int? CustomerId { get; set; }

    public int? QuestionId { get; set; }

    public string? Answer { get; set; }

    [JsonIgnore]
    public virtual TblCustomer? Customer { get; set; }

    [JsonIgnore]
    public virtual TblFeedbackQuestion? Question { get; set; }
}
