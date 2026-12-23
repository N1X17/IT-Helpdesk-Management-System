using System.ComponentModel.DataAnnotations;

namespace ITHMS.Remote.Models;

public class LoginInput
{
    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = "";
}

public class TokenResponse
{
    public string AccessToken { get; set; } = "";
}

public enum TicketPriority { Low, Medium, High, Critical }
public enum TicketStatus { Open, InProgress, Resolved, Closed }

public class TicketInput
{
    [Required, StringLength(100, MinimumLength = 5)]
    public string Title { get; set; } = "";

    [Required, StringLength(2000, MinimumLength = 10)]
    public string Description { get; set; } = "";

    [Required, RegularExpression("Hardware|Software|Network|Account|Other")]
    public string Category { get; set; } = "";

    [Required, EnumDataType(typeof(TicketPriority))]
    public TicketPriority? Priority { get; set; }
}

public class TicketRow
{
    public int TicketId { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Category { get; set; } = "";
    public TicketPriority Priority { get; set; }
    public TicketStatus Status { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
