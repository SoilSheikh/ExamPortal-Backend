using ExamPortalBackend.Data;
using ExamPortalBackend.Models;
using ExamPortalBackend.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace ExamPortalBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly AppDbContext context;

        public PaymentController(AppDbContext context)
        {
            this.context = context;
        }

        [HttpPost("create-fake-order")]
        public IActionResult CreateFakeOrder([FromBody] JsonElement data)
        {
            int amount = data.GetProperty("amount").GetInt32();
            var fakeOrder = new
            {
                id = "order_fake_" + System.Guid.NewGuid().ToString("N"),
                amount = amount,
                currency = "INR",
                receipt = "txn_" + System.Guid.NewGuid().ToString("N")

            };
            return Ok(fakeOrder);

        }
        [HttpPost("verify-fake")]
        public IActionResult VerifyFake([FromBody] object payload)
        {
            return Ok(new { success = true, message = "Fake payment verified successfully" });
        }
        [HttpPost("verify")]
        public IActionResult VerifyPayment([FromBody] Payment payment)
        {
            context.Payments.Add(payment);
            context.SaveChanges();
            return Ok(new { success = true, message = "Payment saved successfully" });
        }

        [HttpGet("receipt/{transactionId}")]
        public IActionResult DownloadReceipt(string transactionId)
        {
            var payment = context.Payments.FirstOrDefault(p => p.TransactionId == transactionId);
            if(payment == null)
            {
                return NotFound("Payment not found");
            }
            var user = context.Users.FirstOrDefault(u => u.Id == payment.UserId);
            if(user == null)
            {
                return NotFound("User Not Found");
            }
            var submission = context.Submissions.FirstOrDefault(s => s.Id == payment.SubmissionId);
            if(submission == null)
            {
                return NotFound("Submission not found");
            }
            var form = context.ExamForms.FirstOrDefault(f => f.Id == submission.FormId);
            if(form == null)
            {
                return NotFound("Form not found");
            }
            PdfService pdf = new PdfService();
            var file = pdf.GenerateReceipt(
                user.Name,
                form.Title,
                payment.Amount,
                payment.TransactionId + " (Simulated Payment)"
                );
            return File(file, "application/pdf", $"Receipt_{payment.TransactionId}.pdf");
        }
    }
}
