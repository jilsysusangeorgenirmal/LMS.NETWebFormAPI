using LMS.NETWebFormAPI.Models;
using LMS.NETWebFormAPI.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace LMS.NETWebFormAPI.Repositories
{
    public interface IAdminRepository
    {
        
        Task<ActionResult<IEnumerable<TblCustomer>>> ViewCustomers();
        Task<int> UpdateCustomerStatus(int customerId, string status);

        Task<ActionResult<IEnumerable<TblLoanOfficer>>> ViewLoanOfficers();
        Task<int> UpdateOfficerStatus(int officerId, string status);

        Task<int> AssignBackgroundVerification(int loanId, int officerId);
        public Task<ActionResult<IEnumerable<LoanCustomerViewModel>>> ViewLoanRequests();

        public Task<ActionResult<IEnumerable<BackgroundVerificationViewModel>>> ViewBackgroundVerification();

        Task<int> UpdateBackgroundVerification(int verificationId, string remarks, string status);
        Task<int> DeleteBackgroundVerification(int verificationId);

        Task<int> AssignLoanVerification(int loanId, int officerId);
        public Task<ActionResult<IEnumerable<LoanVerificationViewModel>>> ViewLoanVerification();
        Task<int> UpdateLoanVerification(int loanVerificationId, string remarks, string status);
        Task<int> DeleteLoanVerification(int loanVerificationId);

        Task<ActionResult<IEnumerable<TblHelp>>> ViewHelp();
        Task<int> UpdateHelp(int helpId, string reply, string status);

        Task<int> AddFeedbackQuestion(string question);
        Task<ActionResult<IEnumerable<TblFeedbackQuestion>>> ViewFeedbackQuestions();

        public Task<ActionResult<IEnumerable<FeedbackViewModel>>> ViewFeedback();
    }
}

