using Microsoft.AspNetCore.Hosting;
using FYPBackend.API.DTOs;
using FYPBackend.Core.DTOs;
using FYPBackend.Core.Entities;
using FYPBackend.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FYPBackend.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SubmissionController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public SubmissionController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [HttpPost]
        public async Task<IActionResult> Submit([FromForm] SubmitAssignmentRequest request)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            
            var groupMember = await _context.GroupMembers.FirstOrDefaultAsync(gm => gm.StudentId == userId);
            if (groupMember == null)
            {
                return BadRequest("You are not in a group.");
            }

            if (request.File == null || request.File.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }

            // Save file
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var uniqueFileName = Guid.NewGuid().ToString() + "_" + request.File.FileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await request.File.CopyToAsync(stream);
            }

            var submission = new Submission
            {
                GroupId = groupMember.GroupId,
                AssignmentId = request.AssignmentId,
                StudentId = userId,
                FilePath = "/uploads/" + uniqueFileName,
                SubmittedAt = DateTime.UtcNow,
                Status = "Submitted"
            };

            _context.Submissions.Add(submission);
            await _context.SaveChangesAsync();

            return Ok("Assignment submitted successfully.");
        }

        [HttpGet("group/{groupId}")]
        public async Task<ActionResult<List<SubmissionDetailDto>>> GetGroupSubmissions(int groupId)
        {
            var submissions = await _context.Submissions
                .Include(s => s.Assignment)
                .Include(s => s.Student)
                .Where(s => s.GroupId == groupId)
                .Select(s => new SubmissionDetailDto
                {
                    SubmissionId = s.SubmissionId,
                    AssignmentTitle = s.Assignment.Title,
                    StudentName = s.Student.FullName,
                    FilePath = s.FilePath,
                    SubmittedAt = s.SubmittedAt,
                    Status = s.Status
                })
                .ToListAsync();

            return Ok(submissions);
        }
    }
}
