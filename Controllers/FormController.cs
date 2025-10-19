using ExamPortalBackend.Data;
using ExamPortalBackend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExamPortalBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FormController : ControllerBase
    {
        private readonly AppDbContext context;

        public FormController(AppDbContext context)
        {
            this.context = context;
        }
        [HttpGet]
        public IActionResult GetForm()
        {
            var forms = context.ExamForms.ToList();
            return Ok(forms);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult CreateForm(ExamForm form)
        {
            context.ExamForms.Add(form);
            context.SaveChanges();
            return Ok("Form created successfully");
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public IActionResult UpdateForm(int id,ExamForm updateForm)
        {
            var form = context.ExamForms.Find(id);
            if(form == null)
            {
                return NotFound();
            }
            form.Title = updateForm.Title;
            form.Description = updateForm.Description;
            form.ExamDate = updateForm.ExamDate;
            form.Fee = updateForm.Fee;

            context.SaveChanges();
            return Ok("Form updated successfully");
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public IActionResult DeleteForm(int id)
        {
            var form = context.ExamForms.Find(id);
            if(form == null)
            {
                return NotFound();
            }

            context.ExamForms.Remove(form);
            context.SaveChanges();
            return Ok("Form deleted successfully");
        }
    }
}
