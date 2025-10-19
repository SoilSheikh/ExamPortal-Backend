using ExamPortalBackend.Data;
using ExamPortalBackend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExamPortalBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubmissionController : ControllerBase
    {
        private readonly AppDbContext context;

        public SubmissionController(AppDbContext context)
        {
            this.context = context;
        }

        [Authorize(Roles = "User")]
        [HttpGet("my")]
        public IActionResult GetMySubmissions()
        {
            var email = User.Identity.Name;
            var user = context.Users.FirstOrDefault(u => u.Email == email);
            if(user == null)
            {
                return NotFound();
            }

            var submissions = context.Submissions
                .Where(s => s.UserId == user.Id)
                .ToList();
            return Ok(submissions);
        }

        [Authorize(Roles = "User")]
        [HttpPost]
        public IActionResult SubmitForm(Submission submission)
        {
            context.Submissions.Add(submission);
            context.SaveChanges();
            return Ok(new { submission.Id, message = "Form submitted successfully" });
        }
    }
}
