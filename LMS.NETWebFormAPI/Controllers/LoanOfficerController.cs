using LMS.NETWebFormAPI.Models;
using LMS.NETWebFormAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LMS.NETWebFormAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoanOfficerController : ControllerBase
    {
            private readonly ILoanOfficerService _loanOfficerService;

            // DI
            public LoanOfficerController(ILoanOfficerService loanOfficerService)
            {
                _loanOfficerService = loanOfficerService;
            }

            #region 1- View Assigned Loans

            // GET: api/LoanOfficer/loans/5
            [HttpGet("loans/{officerId}")]
            public async Task<ActionResult<IEnumerable<TblLoan>>> ViewAssignedLoans(int officerId)
            {
                var loans = await _loanOfficerService.ViewAssignedLoans(officerId);

                if (loans == null)
                {
                    return NotFound("No assigned loans found");
                }

                return Ok(loans);
            }

            #endregion

            #region 2- Update Loan Verification

            // PUT: api/LoanOfficer/verification
            [HttpPut("verification")]
            public async Task<ActionResult> UpdateLoanVerification(int loanVerificationId, string remarks, string status)
            {
                if (loanVerificationId <= 0 || string.IsNullOrEmpty(status))
                {
                    return BadRequest("Invalid verification data");
                }

                var result = await _loanOfficerService.UpdateLoanVerification(loanVerificationId, remarks, status);

                if (result <= 0)
                {
                    return BadRequest("Update failed");
                }

                return Ok("Loan verification updated successfully");
            }

            #endregion

            #region 3- View Help

            // GET: api/LoanOfficer/help
            [HttpGet("help")]
            public async Task<ActionResult<IEnumerable<TblHelp>>> ViewHelp()
            {
                var helpList = await _loanOfficerService.ViewHelp();

                if (helpList == null)
                {
                    return NotFound("No help records found");
                }

                return Ok(helpList);
            }

            #endregion
    }
}
