using ITHMS.Models.Enums;

namespace ITHMS.Services
{
    public class TicketRow
    {
        public int TicketId { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string Category { get; set; } = "";
        public TicketPriority Priority { get; set; }
        public TicketStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public int UserId { get; set; }
        public string CreatedByName { get; set; } = "";
        public int? AssignedTechnicianId { get; set; }
        public string? TechnicianName { get; set; }
    }

    public class CommentRow
    {
        public int CommentId { get; set; }
        public int UserId { get; set; }
        public string AuthorName { get; set; } = "";
        public string Message { get; set; } = "";
        public DateTime CreatedAt { get; set; }
    }
}