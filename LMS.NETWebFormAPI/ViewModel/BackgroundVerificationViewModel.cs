namespace LMS.NETWebFormAPI.ViewModel
{
    public class BackgroundVerificationViewModel
    {
        public int VerificationId { get; set; }
        public int LoanId { get; set; }
        public int OfficerId { get; set; }
        public string Remarks { get; set; }
        public string Status { get; set; }
        public string OfficerName { get; set; }
    }
}
