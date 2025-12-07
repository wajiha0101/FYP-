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
    public class LogbookController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public LogbookController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateEntry(CreateLogbookEntryDto request)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            
            var groupMember = await _context.GroupMembers.FirstOrDefaultAsync(gm => gm.StudentId == userId);
            if (groupMember == null)
            {
                return BadRequest("You are not in a group.");
            }

            var entry = new LogbookEntry
            {
                GroupId = groupMember.GroupId,
                StudentId = userId,
                WeekNumber = request.WeekNumber,
                Progress = request.Progress,
                NextMeetingPlan = request.NextMeetingPlan,
                MeetingDate = request.MeetingDate,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            _context.LogbookEntries.Add(entry);
            await _context.SaveChangesAsync();

            return Ok("Logbook entry created successfully.");
        }

        [HttpGet("group/{groupId}")]
        public async Task<ActionResult<List<LogbookEntryDetailDto>>> GetGroupEntries(int groupId)
        {
            var entries = await _context.LogbookEntries
                .Where(e => e.GroupId == groupId)
                .OrderBy(e => e.WeekNumber)
                .Select(e => new LogbookEntryDetailDto
                {
                    LogbookId = e.LogbookId,
                    WeekNumber = e.WeekNumber,
                    Progress = e.Progress,
                    NextMeetingPlan = e.NextMeetingPlan,
                    SupervisorComments = e.SupervisorComments,
                    Status = e.Status,
                    MeetingDate = e.MeetingDate
                })
                .ToListAsync();

            return Ok(entries);
        }

        [HttpPost("sign")]
        [Authorize(Roles = "Supervisor")]
        public async Task<IActionResult> SignEntry(SignLogbookEntryDto request)
        {
            var entry = await _context.LogbookEntries.FindAsync(request.LogbookId);
            if (entry == null)
            {
                return NotFound("Entry not found.");
            }

            // Verify supervisor owns this group
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var group = await _context.Groups.FindAsync(entry.GroupId);
            if (group == null || group.SupervisorId != userId)
            {
                return Unauthorized("You are not the supervisor of this group.");
            }

            entry.SupervisorComments = request.Comments;
            entry.Status = request.Approved ? "Approved" : "Rejected";
            
            await _context.SaveChangesAsync();

            return Ok("Logbook entry signed.");
        }
    }
}
