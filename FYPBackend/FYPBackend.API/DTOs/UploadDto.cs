using Microsoft.AspNetCore.Http;

namespace FYPBackend.API.DTOs
{
    public class SubmitAssignmentRequest
    {
        public int AssignmentId { get; set; }
        public IFormFile File { get; set; }
    }
}
