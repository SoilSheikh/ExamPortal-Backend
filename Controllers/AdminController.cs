using ExamPortalBackend.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExamPortalBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly AppDbContext context;

        public AdminController(AppDbContext context)
        {
            this.context = context;
        }
        [HttpGet("stats")]
        public IActionResult GetStats()
        {
            var totalUser = context.Users.Count();
            var totalForms = context.ExamForms.Count();
            var totalPayments = context.Payments.Count();

            return Ok(new { totalUser, totalForms, totalPayments });
        }

        [HttpGet("submissions")]
        public IActionResult GetAllSubmissions() 
        {
            var data = from s in context.Submissions
                       join u in context.Users on s.UserId equals u.Id
                       join f in context.ExamForms on s.FormId equals f.Id
                       select new
                       {
                           UserName = u.Name,
                           FormTitle = f.Title,
                           s.Details,
                           s.CreatedAt
                       };
            return Ok(data.ToList());
        }
        [HttpGet("payments")]
        public IActionResult GetAllPayments()
        {
            var data = from p in context.Payments
                       join u in context.Users on p.UserId equals u.Id
                       select new
                       {
                           UserName = u.Name,
                           p.Amount,
                           p.Status,
                           p.TransactionId,
                           p.CreatedAt
                       };
            return Ok(data.ToList());
        }
    }
}
