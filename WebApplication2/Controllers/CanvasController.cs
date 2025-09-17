using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using WebApplication2.Data;
using WebApplication2.Models;
using WebApplication2.Services;

namespace WebApplication2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CanvasController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly CanvasRenderer _renderer;

        public CanvasController(ApplicationDbContext db, CanvasRenderer renderer)
        {
            _db = db;
            _renderer = renderer;
        }

        // Save a new template
        [HttpPost("save")]
        public async Task<IActionResult> SaveTemplate([FromBody] LabelTemplate template)
        {
            if (string.IsNullOrEmpty(template.TemplateName) || template.JsonData == null)
                return BadRequest("TemplateName and JsonData are required");


            _db.LabelTemplates.Add(template);
            await _db.SaveChangesAsync();
            return Ok(template);
        }

        // Get all templates
        [HttpGet("templates")]
        public async Task<IActionResult> GetTemplates()
        {
            var templates = await _db.LabelTemplates.ToListAsync();
            return Ok(templates);
        }

        // Export template to PDF
        [HttpPost("export")]
        public async Task<IActionResult> Export([FromBody] Guid templateId)
        {
            var template = await _db.LabelTemplates.FindAsync(templateId);
            if (template == null)
                return NotFound("Template not found");

            var jsonString = JsonConvert.SerializeObject(template.JsonData);
            var pdfBytes = _renderer.RenderToPdf(jsonString);
            return File(pdfBytes, "application/pdf", $"{template.TemplateName}.pdf");
        }
    }
}
