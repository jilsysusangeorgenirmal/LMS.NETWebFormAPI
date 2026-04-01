using LMS.NETWebFormAPI.Models;
using LMS.NETWebFormAPI.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace LMS.NETWebFormAPI.Services
{
        public class LoanOfficerServiceImpl : ILoanOfficerService
        {
            private readonly ILoanOfficerRepository _loanOfficerRepository;

            // DI
            public LoanOfficerServiceImpl(ILoanOfficerRepository loanOfficerRepository)
            {
                _loanOfficerRepository = loanOfficerRepository;
            }

            #region Loan Management

            public async Task<ActionResult<IEnumerable<TblLoan>>> ViewAssignedLoans(int officerId)
            {
                return await _loanOfficerRepository.ViewAssignedLoans(officerId);
            }

            public async Task<int> UpdateLoanVerification(int loanVerificationId, string remarks, string status)
            {
                return await _loanOfficerRepository.UpdateLoanVerification(loanVerificationId, remarks, status);
            }

            #endregion

            #region Help Section

            public async Task<ActionResult<IEnumerable<TblHelp>>> ViewHelp()
            {
                return await _loanOfficerRepository.ViewHelp();
            }

            #endregion
        }
}

