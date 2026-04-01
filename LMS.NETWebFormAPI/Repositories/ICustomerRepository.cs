using LMS.NETWebFormAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace LMS.NETWebFormAPI.Repositories
{
    public interface ICustomerRepository
    {
        Task<int> ApplyLoan(int customerId, decimal amount, string type, int months);
        Task<ActionResult<IEnumerable<TblLoan>>> ViewLoans(int customerId);
        Task<ActionResult<IEnumerable<TblHelp>>> ViewHelp();
        Task<int> AddFeedback(int customerId, int questionId, string answer);
    }
}
