using LMS.NETWebFormAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace LMS.NETWebFormAPI.Repositories
{
    public interface ILoanOfficerRepository
    {
        Task<ActionResult<IEnumerable<TblLoan>>> ViewAssignedLoans(int officerId);
        Task<int> UpdateLoanVerification(int loanVerificationId, string remarks, string status);
        Task<ActionResult<IEnumerable<TblHelp>>> ViewHelp();
    }
}
