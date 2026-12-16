namespace ITHMS.Models;

    public class TicketSummary
    {
        public int TicketId { get; set; }

        public string Title { get; set; } = "";

        public string Description { get; set; } = "";
        
        public string Category { get; set; } = "";

        public int Priority { get; set; }

        public int Status { get; set; }

        public DateTimeOffset CreatedAt { get; set; }

        public int UserId { get; set; }

        public int? AssignedTechnicianId { get; set; }

        public string CreatedByName { get; set; } = "";

        public string CreatedByEmail { get; set; } = "";

        public string CreatedByUsername { get; set; } = "";
    }
