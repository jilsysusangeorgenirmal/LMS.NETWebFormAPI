using LMS.NETWebFormAPI.Models;
using LMS.NETWebFormAPI.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace LMS.NETWebFormAPI.Services
{
    public interface IAdminService
    {
        Task<ActionResult<IEnumerable<TblCustomer>>> ViewCustomers();
        Task<int> UpdateCustomerStatus(int customerId, string status);

        Task<ActionResult<IEnumerable<TblLoanOfficer>>> ViewLoanOfficers();
        Task<int> UpdateOfficerStatus(int officerId, string status);

        Task<int> AssignBackgroundVerification(int loanId, int officerId);

        Task<ActionResult<IEnumerable<LoanCustomerViewModel>>> ViewLoanRequests();

        Task<ActionResult<IEnumerable<BackgroundVerificationViewModel>>> ViewBackgroundVerification();
        Task<int> UpdateBackgroundVerification(int id, string remarks, string status);
        Task<int> DeleteBackgroundVerification(int id);

        Task<int> AssignLoanVerification(int loanId, int officerId);

        Task<ActionResult<IEnumerable<LoanVerificationViewModel>>> ViewLoanVerification();
        Task<int> UpdateLoanVerification(int id, string remarks, string status);
        Task<int> DeleteLoanVerification(int id);

        Task<ActionResult<IEnumerable<TblHelp>>> ViewHelp();
        Task<int> UpdateHelp(int helpId, string reply, string status);

        Task<int> AddFeedbackQuestion(string question);
        Task<ActionResult<IEnumerable<TblFeedbackQuestion>>> ViewFeedbackQuestions();

        Task<ActionResult<IEnumerable<FeedbackViewModel>>> ViewFeedback();
    }
}
