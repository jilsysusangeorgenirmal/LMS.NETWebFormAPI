using LMS.NETWebFormAPI.Models;
using LMS.NETWebFormAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LMS.NETWebFormAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
            private readonly ICustomerService _customerService;

            // DI
            public CustomerController(ICustomerService customerService)
            {
                _customerService = customerService;
            }

            #region 1- Apply Loan

            // POST: api/customers/apply-loan
            [HttpPost("apply-loan")]
            public async Task<ActionResult> ApplyLoan(int customerId, decimal amount, string type, int months)
            {
                if (customerId <= 0 || amount <= 0 || string.IsNullOrEmpty(type) || months <= 0)
                {
                    return BadRequest("Invalid loan details");
                }

                var result = await _customerService.ApplyLoan(customerId, amount, type, months);

                if (result <= 0)
                {
                    return BadRequest("Loan application failed");
                }

                return Ok("Loan applied successfully");
            }

            #endregion

            #region 2- View Loans by Customer

            // GET: api/customers/loans/5
            [HttpGet("loans/{customerId}")]
            public async Task<ActionResult<IEnumerable<TblLoan>>> ViewLoans(int customerId)
            {
                var loans = await _customerService.ViewLoans(customerId);

                if (loans == null)
                {
                    return NotFound("No loans found");
                }

                return Ok(loans);
            }

            #endregion

            #region 3- View Help

            // GET: api/customers/help
            [HttpGet("help")]
            public async Task<ActionResult<IEnumerable<TblHelp>>> ViewHelp()
            {
                var helpList = await _customerService.ViewHelp();

                if (helpList == null)
                {
                    return NotFound("No help records found");
                }

                return Ok(helpList);
            }

            #endregion

            #region 4- Add Feedback

            // POST: api/customers/feedback
            [HttpPost("feedback")]
            public async Task<ActionResult> AddFeedback(int customerId, int questionId, string answer)
            {
                if (customerId <= 0 || questionId <= 0 || string.IsNullOrEmpty(answer))
                {
                    return BadRequest("Invalid feedback data");
                }

                var result = await _customerService.AddFeedback(customerId, questionId, answer);

                if (result <= 0)
                {
                    return BadRequest("Feedback not submitted");
                }

                return Ok("Feedback submitted successfully");
            }

            #endregion
    }
}
