namespace ITHMS.Models
{
    public class TicketComment
    {
        public int CommentId { get; set; }

        public int TicketId { get; set; }

        public int UserId { get; set; }

        public string Message { get; set; } = "";

        public DateTimeOffset CreatedAt { get; set; }
    }
}