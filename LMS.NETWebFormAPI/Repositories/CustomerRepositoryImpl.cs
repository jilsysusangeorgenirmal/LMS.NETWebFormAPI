using LMS.NETWebFormAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace LMS.NETWebFormAPI.Repositories
{
    public class CustomerRepositoryImpl : ICustomerRepository
    {
            private readonly LoanManagementDbContext _context;

            public CustomerRepositoryImpl(LoanManagementDbContext context)
            {
                _context = context;
            }

            public async Task<int> ApplyLoan(int customerId, decimal amount, string type, int months)
            {
                return await _context.Database.ExecuteSqlRawAsync(
                    "EXEC sp_Customer_ApplyLoan @CustomerId,@LoanAmount,@LoanType,@DurationMonths",
                    new SqlParameter("@CustomerId", customerId),
                    new SqlParameter("@LoanAmount", amount),
                    new SqlParameter("@LoanType", type),
                    new SqlParameter("@DurationMonths", months));
            }

            public async Task<ActionResult<IEnumerable<TblLoan>>> ViewLoans(int customerId)
            {
                return await _context.TblLoans
                    .FromSqlRaw("EXEC sp_Customer_ViewLoans @CustomerId",
                    new SqlParameter("@CustomerId", customerId))
                    .ToListAsync();
            }

            public async Task<ActionResult<IEnumerable<TblHelp>>> ViewHelp()
            {
                return await _context.TblHelps
                    .FromSqlRaw("EXEC sp_Customer_ViewHelp")
                    .ToListAsync();
            }

            public async Task<int> AddFeedback(int customerId, int questionId, string answer)
            {
                return await _context.Database.ExecuteSqlRawAsync(
                    "EXEC sp_Customer_AddFeedback @CustomerId,@QuestionId,@Answer",
                    new SqlParameter("@CustomerId", customerId),
                    new SqlParameter("@QuestionId", questionId),
                    new SqlParameter("@Answer", answer));
            }
        
    }
}
