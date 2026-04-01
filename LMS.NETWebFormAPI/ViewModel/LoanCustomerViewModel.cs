namespace LMS.NETWebFormAPI.ViewModel
{
    public class LoanCustomerViewModel
    {
        public int LoanId { get; set; }
        public decimal LoanAmount { get; set; }
        public string LoanType { get; set; }
        public int DurationMonths { get; set; }
        public string Status { get; set; }
        public string CustomerName { get; set; }
    }
}
