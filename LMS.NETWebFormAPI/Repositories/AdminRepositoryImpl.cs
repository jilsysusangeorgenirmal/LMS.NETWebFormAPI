using LMS.NETWebFormAPI.Models;
using LMS.NETWebFormAPI.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace LMS.NETWebFormAPI.Repositories
{
    public class AdminRepositoryImpl : IAdminRepository
    {
        private readonly LoanManagementDbContext _context;

        public AdminRepositoryImpl(LoanManagementDbContext context)
        {
            _context = context;
        }

        public async Task<ActionResult<IEnumerable<TblCustomer>>> ViewCustomers()
        {
            return await _context.TblCustomers
                .FromSqlRaw("EXEC sp_Admin_ViewCustomers")
                .ToListAsync();
        }

        public async Task<int> UpdateCustomerStatus(int customerId, string status)
        {
            return await _context.Database.ExecuteSqlRawAsync(
                "EXEC sp_Admin_UpdateCustomerStatus @CustomerId, @Status",
                new SqlParameter("@CustomerId", customerId),
                new SqlParameter("@Status", status));
        }

        public async Task<ActionResult<IEnumerable<TblLoanOfficer>>> ViewLoanOfficers()
        {
            return await _context.TblLoanOfficers
                .FromSqlRaw("EXEC sp_Admin_ViewLoanOfficers")
                .ToListAsync();
        }

        public async Task<int> UpdateOfficerStatus(int officerId, string status)
        {
            return await _context.Database.ExecuteSqlRawAsync(
                "EXEC sp_Admin_UpdateOfficerStatus @OfficerId, @Status",
                new SqlParameter("@OfficerId", officerId),
                new SqlParameter("@Status", status));
        }

        public async Task<int> AssignBackgroundVerification(int loanId, int officerId)
        {
            return await _context.Database.ExecuteSqlRawAsync(
                "EXEC sp_Admin_AssignBackgroundVerification @LoanId, @OfficerId",
                new SqlParameter("@LoanId", loanId),
                new SqlParameter("@OfficerId", officerId));
        }

        public async Task<ActionResult<IEnumerable<LoanCustomerViewModel>>> ViewLoanRequests()
        {
            return await _context.Set<LoanCustomerViewModel>()
                .FromSqlRaw("EXEC sp_Admin_ViewLoanRequests")
                .ToListAsync();
        }

        public async Task<ActionResult<IEnumerable<BackgroundVerificationViewModel>>> ViewBackgroundVerification()
        {
            return await _context.Set<BackgroundVerificationViewModel>()
                .FromSqlRaw("EXEC sp_Admin_ViewBackgroundVerification")
                .ToListAsync();
        }

        public async Task<int> UpdateBackgroundVerification(int id, string remarks, string status)
        {
            return await _context.Database.ExecuteSqlRawAsync(
                "EXEC sp_Admin_UpdateBackgroundVerification @VerificationId,@Remarks,@Status",
                new SqlParameter("@VerificationId", id),
                new SqlParameter("@Remarks", remarks),
                new SqlParameter("@Status", status));
        }

        public async Task<int> DeleteBackgroundVerification(int id)
        {
            return await _context.Database.ExecuteSqlRawAsync(
                "EXEC sp_Admin_DeleteBackgroundVerification @VerificationId",
                new SqlParameter("@VerificationId", id));
        }

        public async Task<int> AssignLoanVerification(int loanId, int officerId)
        {
            return await _context.Database.ExecuteSqlRawAsync(
                "EXEC sp_Admin_AssignLoanVerification @LoanId,@OfficerId",
                new SqlParameter("@LoanId", loanId),
                new SqlParameter("@OfficerId", officerId));
        }

        public async Task<ActionResult<IEnumerable<LoanVerificationViewModel>>> ViewLoanVerification()
        {
            return await _context.Set<LoanVerificationViewModel>()
                .FromSqlRaw("EXEC sp_Admin_ViewLoanVerification")
                .ToListAsync();
        }

        public async Task<int> UpdateLoanVerification(int id, string remarks, string status)
        {
            return await _context.Database.ExecuteSqlRawAsync(
                "EXEC sp_Admin_UpdateLoanVerification @LoanVerificationId,@Remarks,@Status",
                new SqlParameter("@LoanVerificationId", id),
                new SqlParameter("@Remarks", remarks),
                new SqlParameter("@Status", status));
        }

        public async Task<int> DeleteLoanVerification(int id)
        {
            return await _context.Database.ExecuteSqlRawAsync(
                "EXEC sp_Admin_DeleteLoanVerification @LoanVerificationId",
                new SqlParameter("@LoanVerificationId", id));
        }

        public async Task<ActionResult<IEnumerable<TblHelp>>> ViewHelp()
        {
            return await _context.TblHelps
                .FromSqlRaw("EXEC sp_Admin_ViewHelp")
                .ToListAsync();
        }

        public async Task<int> UpdateHelp(int helpId, string reply, string status)
        {
            return await _context.Database.ExecuteSqlRawAsync(
                "EXEC sp_Admin_UpdateHelp @HelpId,@Reply,@Status",
                new SqlParameter("@HelpId", helpId),
                new SqlParameter("@Reply", reply),
                new SqlParameter("@Status", status));
        }

        public async Task<int> AddFeedbackQuestion(string question)
        {
            return await _context.Database.ExecuteSqlRawAsync(
                "EXEC sp_Admin_AddFeedbackQuestion @Question",
                new SqlParameter("@Question", question));
        }

        public async Task<ActionResult<IEnumerable<TblFeedbackQuestion>>> ViewFeedbackQuestions()
        {
            return await _context.TblFeedbackQuestions
                .FromSqlRaw("EXEC sp_Admin_ViewFeedbackQuestions")
                .ToListAsync();
        }

        public async Task<ActionResult<IEnumerable<FeedbackViewModel>>> ViewFeedback()
        {
            return await _context.Set<FeedbackViewModel>()
                .FromSqlRaw("EXEC sp_Admin_ViewFeedback")
                .ToListAsync();
        }
    }
}
