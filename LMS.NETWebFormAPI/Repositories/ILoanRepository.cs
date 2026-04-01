using LMS.NETWebFormAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace LMS.NETWebFormAPI.Repositories
{
    public interface ILoanRepository
    {
        Task<ActionResult<IEnumerable<TblLoan>>> GetAllLoans();
        Task<int> ApplyLoan(TblLoan loan);
        Task<ActionResult<TblLoan>> UpdateLoan(int id, TblLoan loan);
        Task<bool> DeleteLoan(int id);
    }
}
