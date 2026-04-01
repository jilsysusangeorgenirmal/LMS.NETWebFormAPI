using LMS.NETWebFormAPI.Models;
using LMS.NETWebFormAPI.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace LMS.NETWebFormAPI.Services
{
        public class CustomerServiceImpl : ICustomerService
        {
            private readonly ICustomerRepository _customerRepository;

            // DI
            public CustomerServiceImpl(ICustomerRepository customerRepository)
            {
                _customerRepository = customerRepository;
            }

            #region Loan Management

            public async Task<int> ApplyLoan(int customerId, decimal amount, string type, int months)
            {
                return await _customerRepository.ApplyLoan(customerId, amount, type, months);
            }

            public async Task<ActionResult<IEnumerable<TblLoan>>> ViewLoans(int customerId)
            {
                return await _customerRepository.ViewLoans(customerId);
            }

            #endregion

            #region Help Section

            public async Task<ActionResult<IEnumerable<TblHelp>>> ViewHelp()
            {
                return await _customerRepository.ViewHelp();
            }

            #endregion

            #region Feedback

            public async Task<int> AddFeedback(int customerId, int questionId, string answer)
            {
                return await _customerRepository.AddFeedback(customerId, questionId, answer);
            }

            #endregion
        }
    
}
