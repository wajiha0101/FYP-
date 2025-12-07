using FYPBackend.Core.DTOs;
using FYPBackend.Core.Entities;
using FYPBackend.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FYPBackend.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class VivaController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public VivaController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        [Authorize(Roles = "Coordinator,Admin")]
        public async Task<IActionResult> ScheduleViva(CreateVivaScheduleDto request)
        {
            var viva = new VivaSchedule
            {
                GroupId = request.GroupId,
                VivaType = request.VivaType,
                ScheduledDateTime = request.ScheduledDateTime,
                Location = request.Location,
                IsCompleted = false
            };

            _context.VivaSchedules.Add(viva);
            await _context.SaveChangesAsync();

            return Ok("Viva scheduled successfully.");
        }

        [HttpGet]
        public async Task<ActionResult<List<VivaScheduleDetailDto>>> GetAllSchedules()
        {
            var schedules = await _context.VivaSchedules
                .Include(v => v.Group)
                .Select(v => new VivaScheduleDetailDto
                {
                    VivaId = v.VivaId,
                    GroupName = v.Group.GroupName,
                    VivaType = v.VivaType,
                    ScheduledDateTime = v.ScheduledDateTime,
                    Location = v.Location,
                    IsCompleted = v.IsCompleted
                })
                .ToListAsync();

            return Ok(schedules);
        }

        [HttpGet("group/{groupId}")]
        public async Task<ActionResult<List<VivaScheduleDetailDto>>> GetGroupSchedules(int groupId)
        {
            var schedules = await _context.VivaSchedules
                .Include(v => v.Group)
                .Where(v => v.GroupId == groupId)
                .Select(v => new VivaScheduleDetailDto
                {
                    VivaId = v.VivaId,
                    GroupName = v.Group.GroupName,
                    VivaType = v.VivaType,
                    ScheduledDateTime = v.ScheduledDateTime,
                    Location = v.Location,
                    IsCompleted = v.IsCompleted
                })
                .ToListAsync();

            return Ok(schedules);
        }
    }
}
