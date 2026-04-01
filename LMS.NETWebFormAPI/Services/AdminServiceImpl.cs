using LMS.NETWebFormAPI.Models;
using LMS.NETWebFormAPI.Repositories;
using LMS.NETWebFormAPI.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace LMS.NETWebFormAPI.Services
{
    public class AdminServiceImpl : IAdminService
    {
        private readonly IAdminRepository _adminRepository;

        // DI
        public AdminServiceImpl(IAdminRepository adminRepository)
        {
            _adminRepository = adminRepository;
        }

        #region Customer Management

        public async Task<ActionResult<IEnumerable<TblCustomer>>> ViewCustomers()
        {
            return await _adminRepository.ViewCustomers();
        }

        public async Task<int> UpdateCustomerStatus(int customerId, string status)
        {
            return await _adminRepository.UpdateCustomerStatus(customerId, status);
        }

        #endregion

        #region Loan Officer Management

        public async Task<ActionResult<IEnumerable<TblLoanOfficer>>> ViewLoanOfficers()
        {
            return await _adminRepository.ViewLoanOfficers();
        }

        public async Task<int> UpdateOfficerStatus(int officerId, string status)
        {
            return await _adminRepository.UpdateOfficerStatus(officerId, status);
        }

        #endregion

        #region Background Verification

        public async Task<int> AssignBackgroundVerification(int loanId, int officerId)
        {
            return await _adminRepository.AssignBackgroundVerification(loanId, officerId);
        }

        public async Task<ActionResult<IEnumerable<BackgroundVerificationViewModel>>> ViewBackgroundVerification()
        {
            return await _adminRepository.ViewBackgroundVerification();
        }

        public async Task<int> UpdateBackgroundVerification(int id, string remarks, string status)
        {
            return await _adminRepository.UpdateBackgroundVerification(id, remarks, status);
        }

        public async Task<int> DeleteBackgroundVerification(int id)
        {
            return await _adminRepository.DeleteBackgroundVerification(id);
        }

        #endregion

        #region Loan Management

        public async Task<ActionResult<IEnumerable<LoanCustomerViewModel>>> ViewLoanRequests()
        {
            return await _adminRepository.ViewLoanRequests();
        }

        public async Task<int> AssignLoanVerification(int loanId, int officerId)
        {
            return await _adminRepository.AssignLoanVerification(loanId, officerId);
        }

        public async Task<ActionResult<IEnumerable<LoanVerificationViewModel>>> ViewLoanVerification()
        {
            return await _adminRepository.ViewLoanVerification();
        }

        public async Task<int> UpdateLoanVerification(int id, string remarks, string status)
        {
            return await _adminRepository.UpdateLoanVerification(id, remarks, status);
        }

        public async Task<int> DeleteLoanVerification(int id)
        {
            return await _adminRepository.DeleteLoanVerification(id);
        }

        #endregion

        #region Help Section

        public async Task<ActionResult<IEnumerable<TblHelp>>> ViewHelp()
        {
            return await _adminRepository.ViewHelp();
        }

        public async Task<int> UpdateHelp(int helpId, string reply, string status)
        {
            return await _adminRepository.UpdateHelp(helpId, reply, status);
        }

        #endregion

        #region Feedback

        public async Task<int> AddFeedbackQuestion(string question)
        {
            return await _adminRepository.AddFeedbackQuestion(question);
        }

        public async Task<ActionResult<IEnumerable<TblFeedbackQuestion>>> ViewFeedbackQuestions()
        {
            return await _adminRepository.ViewFeedbackQuestions();
        }

        public async Task<ActionResult<IEnumerable<FeedbackViewModel>>> ViewFeedback()
        {
            return await _adminRepository.ViewFeedback();
        }

        #endregion
    }
}