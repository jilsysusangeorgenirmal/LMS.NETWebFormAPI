using LMS.NETWebFormAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace LMS.NETWebFormAPI.Repositories
{
    public class LoanOfficerRepositoryImpl : ILoanOfficerRepository
        {
            private readonly LoanManagementDbContext _context;

            public LoanOfficerRepositoryImpl(LoanManagementDbContext context)
            {
                _context = context;
            }

            public async Task<ActionResult<IEnumerable<TblLoan>>> ViewAssignedLoans(int officerId)
            {
                return await _context.TblLoans
                    .FromSqlRaw("EXEC sp_Officer_ViewAssignedLoans @OfficerId",
                    new SqlParameter("@OfficerId", officerId))
                    .ToListAsync();
            }

            public async Task<int> UpdateLoanVerification(int id, string remarks, string status)
            {
                return await _context.Database.ExecuteSqlRawAsync(
                    "EXEC sp_Officer_UpdateLoanVerification @LoanVerificationId,@Remarks,@Status",
                    new SqlParameter("@LoanVerificationId", id),
                    new SqlParameter("@Remarks", remarks),
                    new SqlParameter("@Status", status));
            }

            public async Task<ActionResult<IEnumerable<TblHelp>>> ViewHelp()
            {
                return await _context.TblHelps
                    .FromSqlRaw("EXEC sp_Officer_ViewHelp")
                    .ToListAsync();
            }
        
    }
}
