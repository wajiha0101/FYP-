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
    public class GroupController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public GroupController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateGroup(CreateGroupDto request)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            
            // Check if user is already in a group
            if (await _context.GroupMembers.AnyAsync(gm => gm.StudentId == userId))
            {
                return BadRequest("You are already in a group.");
            }

            var group = new Group
            {
                GroupName = request.GroupName,
                ProjectTitle = request.ProjectTitle,
                SupervisorId = request.SupervisorId,
                Semester = request.Semester,
                Status = "Proposal Submitted", // Initial status
                CreatedAt = DateTime.UtcNow
            };

            _context.Groups.Add(group);
            await _context.SaveChangesAsync();

            // Add creator as member
            var member = new GroupMember
            {
                GroupId = group.GroupId,
                StudentId = userId,
                Role = "Leader",
                JoinedAt = DateTime.UtcNow
            };
            _context.GroupMembers.Add(member);

            // Add other members
            foreach (var memberId in request.MemberIds)
            {
                if (memberId != userId)
                {
                    _context.GroupMembers.Add(new GroupMember
                    {
                        GroupId = group.GroupId,
                        StudentId = memberId,
                        Role = "Member",
                        JoinedAt = DateTime.UtcNow
                    });
                }
            }

            await _context.SaveChangesAsync();

            return Ok(new { Message = "Group created successfully", GroupId = group.GroupId });
        }

        [HttpGet]
        public async Task<ActionResult<List<GroupDetailDto>>> GetGroups()
        {
            var groups = await _context.Groups
                .Include(g => g.Supervisor)
                .Include(g => g.Members)
                .ThenInclude(gm => gm.Student)
                .Select(g => new GroupDetailDto
                {
                    GroupId = g.GroupId,
                    GroupName = g.GroupName,
                    ProjectTitle = g.ProjectTitle,
                    SupervisorName = g.Supervisor.FullName,
                    Status = g.Status,
                    Members = g.Members.Select(m => m.Student.FullName).ToList()
                })
                .ToListAsync();

            return Ok(groups);
        }

        [HttpGet("my-group")]
        public async Task<ActionResult<GroupDetailDto>> GetMyGroup()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            
            var groupMember = await _context.GroupMembers
                .Include(gm => gm.Group)
                .ThenInclude(g => g.Supervisor)
                .Include(gm => gm.Group.Members)
                .ThenInclude(m => m.Student)
                .FirstOrDefaultAsync(gm => gm.StudentId == userId);

            if (groupMember == null)
            {
                return NotFound("You are not in any group.");
            }

            var g = groupMember.Group;
            return Ok(new GroupDetailDto
            {
                GroupId = g.GroupId,
                GroupName = g.GroupName,
                ProjectTitle = g.ProjectTitle,
                SupervisorName = g.Supervisor.FullName,
                Status = g.Status,
                Members = g.Members.Select(m => m.Student.FullName).ToList()
            });
        }
        [HttpPost("upload-proposal")]
        public async Task<IActionResult> UploadProposal(IFormFile file)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            
            var groupMember = await _context.GroupMembers.FirstOrDefaultAsync(gm => gm.StudentId == userId);
            if (groupMember == null)
            {
                return BadRequest("You are not in a group.");
            }

            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }

            // Save file
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "proposals");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var group = await _context.Groups.FindAsync(groupMember.GroupId);
            if (group != null)
            {
                group.ProposalFilePath = "/proposals/" + uniqueFileName;
                group.Status = "Proposal Submitted";
                await _context.SaveChangesAsync();
            }

            return Ok("Proposal uploaded successfully.");
        }
    }
}
