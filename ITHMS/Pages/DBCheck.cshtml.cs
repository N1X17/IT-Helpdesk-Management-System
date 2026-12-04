
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace ITHMS.Pages;

public class DatabaseCheckModel : PageModel
{
    private readonly IConfiguration _configuration;

    public DatabaseCheckModel(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public int TicketCount { get; set; }
    public string Message { get; set; } = "";

    public void OnGet()
    {
        try
        {
            string connectionString =
                _configuration.GetConnectionString("HelpdeskDb")!;

            using SqlConnection connection =
                new SqlConnection(connectionString);

            connection.Open();

            string sql =
                "SELECT COUNT(*) FROM dbo.vw_TicketSummary";

            using SqlCommand command =
                new SqlCommand(sql, connection);

            TicketCount = (int)command.ExecuteScalar()!;

            Message = "Database connected successfully!";
        }
        catch (SqlException)
        {
            Message = "Database connection failed.";
        }
    }
}
