using LMS.NETWebFormAPI.Models;
using LMS.NETWebFormAPI.Services;
using LMS.NETWebFormAPI.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace LMS.NETWebFormAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
            private readonly IAdminService _adminService;

            // DI
            public AdminController(IAdminService adminService)
            {
                _adminService = adminService;
            }

            #region 1. VIEW CUSTOMERS

            [HttpGet("customers")]
            public async Task<ActionResult<IEnumerable<TblCustomer>>> GetCustomers()
            {
                return await _adminService.ViewCustomers();
            }

            #endregion

            #region 2. APPROVE / REJECT CUSTOMER

            [HttpPut("customers/{id}")]
            public async Task<IActionResult> UpdateCustomerStatus(int id, string status)
            {
                var result = await _adminService.UpdateCustomerStatus(id, status);
                return Ok(result);
            }

            #endregion

            #region 3. VIEW LOAN OFFICERS

            [HttpGet("officers")]
            public async Task<ActionResult<IEnumerable<TblLoanOfficer>>> GetLoanOfficers()
            {
                return await _adminService.ViewLoanOfficers();
            }

            #endregion

            #region 4. APPROVE / REJECT OFFICER

            [HttpPut("officers/{id}")]
            public async Task<IActionResult> UpdateOfficerStatus(int id, string status)
            {
                var result = await _adminService.UpdateOfficerStatus(id, status);
                return Ok(result);
            }

            #endregion

            #region 5. VIEW LOAN REQUESTS

            [HttpGet("loans")]
            public async Task<ActionResult<IEnumerable<LoanCustomerViewModel>>> GetLoanRequests()
            {
                return await _adminService.ViewLoanRequests();
            }

            #endregion

            #region 6. ASSIGN BACKGROUND VERIFICATION

            [HttpPost("background/assign")]
            public async Task<IActionResult> AssignBackground(int loanId, int officerId)
            {
                var result = await _adminService.AssignBackgroundVerification(loanId, officerId);
                return Ok(result);
            }

            #endregion

            #region 7. VIEW BACKGROUND VERIFICATION

            [HttpGet("background")]
            public async Task<ActionResult<IEnumerable<BackgroundVerificationViewModel>>> GetBackgroundVerification()
            {
                return await _adminService.ViewBackgroundVerification();
            }

            #endregion

            #region 8. UPDATE BACKGROUND VERIFICATION

            [HttpPut("background/{id}")]
            public async Task<IActionResult> UpdateBackground(int id, string remarks, string status)
            {
                var result = await _adminService.UpdateBackgroundVerification(id, remarks, status);
                return Ok(result);
            }

            #endregion

            #region 9. DELETE BACKGROUND VERIFICATION

            [HttpDelete("background/{id}")]
            public async Task<IActionResult> DeleteBackground(int id)
            {
                var result = await _adminService.DeleteBackgroundVerification(id);
                return Ok(result);
            }

            #endregion

            #region 10. ASSIGN LOAN VERIFICATION

            [HttpPost("loanverification/assign")]
            public async Task<IActionResult> AssignLoanVerification(int loanId, int officerId)
            {
                var result = await _adminService.AssignLoanVerification(loanId, officerId);
                return Ok(result);
            }

            #endregion

            #region 11. VIEW LOAN VERIFICATION

            [HttpGet("loanverification")]
            public async Task<ActionResult<IEnumerable<LoanVerificationViewModel>>> GetLoanVerification()
            {
                return await _adminService.ViewLoanVerification();
            }

            #endregion

            #region 12. UPDATE LOAN VERIFICATION

            [HttpPut("loanverification/{id}")]
            public async Task<IActionResult> UpdateLoanVerification(int id, string remarks, string status)
            {
                var result = await _adminService.UpdateLoanVerification(id, remarks, status);
                return Ok(result);
            }

            #endregion

            #region 13. DELETE LOAN VERIFICATION

            [HttpDelete("loanverification/{id}")]
            public async Task<IActionResult> DeleteLoanVerification(int id)
            {
                var result = await _adminService.DeleteLoanVerification(id);
                return Ok(result);
            }

            #endregion

            #region 14. VIEW HELP

            [HttpGet("help")]
            public async Task<ActionResult<IEnumerable<TblHelp>>> GetHelp()
            {
                return await _adminService.ViewHelp();
            }

            #endregion

            #region 15. UPDATE HELP (REPLY)

            [HttpPut("help/{id}")]
            public async Task<IActionResult> UpdateHelp(int id, string reply, string status)
            {
                var result = await _adminService.UpdateHelp(id, reply, status);
                return Ok(result);
            }

            #endregion

            #region 16. ADD FEEDBACK QUESTION

            [HttpPost("feedback/questions")]
            public async Task<IActionResult> AddFeedbackQuestion(string question)
            {
                var result = await _adminService.AddFeedbackQuestion(question);
                return Ok(result);
            }

            #endregion

            #region 17. VIEW FEEDBACK QUESTIONS

            [HttpGet("feedback/questions")]
            public async Task<ActionResult<IEnumerable<TblFeedbackQuestion>>> GetFeedbackQuestions()
            {
                return await _adminService.ViewFeedbackQuestions();
            }

            #endregion

            #region 18. VIEW CUSTOMER FEEDBACK

            [HttpGet("feedback")]
            public async Task<ActionResult<IEnumerable<FeedbackViewModel>>> GetFeedback()
            {
                return await _adminService.ViewFeedback();
            }

            #endregion
    }
}
