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
    public class EvaluationController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EvaluationController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        [Authorize(Roles = "Supervisor,Coordinator,Admin,External")]
        public async Task<IActionResult> CreateEvaluation(CreateEvaluationDto request)
        {
            var evaluation = new Evaluation
            {
                GroupId = request.GroupId,
                EvaluationType = request.EvaluationType,
                InternalExaminerMarks = request.InternalExaminerMarks,
                ExternalExaminerMarks = request.ExternalExaminerMarks,
                SupervisorMarks = request.SupervisorMarks,
                CoordinatorMarks = request.CoordinatorMarks,
                Remarks = request.Remarks,
                EvaluatedAt = DateTime.UtcNow,
                IsPublished = true // Auto-publish for now, or make it a separate step
            };

            // Calculate total marks
            evaluation.TotalMarks = (request.InternalExaminerMarks ?? 0) + 
                                    (request.ExternalExaminerMarks ?? 0) + 
                                    (request.SupervisorMarks ?? 0) + 
                                    (request.CoordinatorMarks ?? 0);

            // Simple grading logic (can be expanded)
            if (evaluation.TotalMarks >= 80) evaluation.Grade = "A";
            else if (evaluation.TotalMarks >= 70) evaluation.Grade = "B";
            else if (evaluation.TotalMarks >= 60) evaluation.Grade = "C";
            else if (evaluation.TotalMarks >= 50) evaluation.Grade = "D";
            else evaluation.Grade = "F";

            _context.Evaluations.Add(evaluation);
            await _context.SaveChangesAsync();

            return Ok("Evaluation submitted successfully.");
        }

        [HttpGet("group/{groupId}")]
        public async Task<ActionResult<List<EvaluationDetailDto>>> GetGroupEvaluations(int groupId)
        {
            var evaluations = await _context.Evaluations
                .Where(e => e.GroupId == groupId)
                .Select(e => new EvaluationDetailDto
                {
                    EvaluationId = e.EvaluationId,
                    EvaluationType = e.EvaluationType,
                    TotalMarks = e.TotalMarks,
                    Grade = e.Grade,
                    Remarks = e.Remarks,
                    IsPublished = e.IsPublished
                })
                .ToListAsync();

            return Ok(evaluations);
        }
    }
}
