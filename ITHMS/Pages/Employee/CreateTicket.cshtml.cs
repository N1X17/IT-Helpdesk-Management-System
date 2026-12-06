using ITHMS.Models.Enums;
using ITHMS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ITHMS.Models;
using System.Linq;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Caching.Memory;

namespace ITHMS.Pages.Employee
{
    public class CreateTicketModel : PageModel
    {
        public string? Message { get; set; }
        private readonly TicketSql _db;
        private readonly IMemoryCache _cache;
        public CreateTicketModel(TicketSql db, IMemoryCache cache)
        {
            _db = db;
            _cache = cache;
        }
        public void OnGet()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                Response.Redirect("/Account/Login");
                return;
            }
            if (HttpContext.Session.GetInt32("UserRole") != 0)
            {
                Response.Redirect("/Account/AccessDenied");
                return;
            }
        }

        //in phase 2 user id will be the logged-in user id but for now will keep the drop down menu
        public void OnPost(string title, string description, TicketPriority priority, string category)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                Response.Redirect("/Account/Login");
                return;
            }
            if (HttpContext.Session.GetInt32("UserRole") != 0)
            {
                Response.Redirect("/Account/AccessDenied");
                return;
            }
            if (!ModelState.IsValid)
            {
                Message = "Invalid form input.";
                return;
            }

            if (string.IsNullOrWhiteSpace(title))
            {
                Message = "Ticket title is required.";
            }
            else if (title.Trim().Length < 5 ||title.Trim().Length > 100)
            {
                Message = "Title must be between 5 and 100 characters.";
            }
            else if (string.IsNullOrWhiteSpace(description))
            {
                Message = "Ticket Description is required.";
            }
            else if (description.Trim().Length < 10 || description.Trim().Length > 2000)
            {
                Message = "Description must be between 10 and 2000 characters.";
            }
            else if (!Enum.IsDefined(typeof(TicketPriority), priority))
            {
                Message = "Invalid ticket priority.";
            }
            else if (category != "Hardware" && category != "Software" && category != "Network" && category != "Account")
            {
                Message = "Please select a valid category.";
            }
            else
            {
                try
                {
                    using (SqlConnection conn = _db.CreateConnection())
                    {
                        string sql = @"INSERT INTO dbo.Tickets (Title, Description, Category, Priority, UserId)
                                       VALUES (@Title, @Description, @Category, @Priority, @UserId);";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@Title", title.Trim());
                        cmd.Parameters.AddWithValue("@Description", description.Trim());
                        cmd.Parameters.AddWithValue("@Category", category);
                        cmd.Parameters.AddWithValue("@Priority", (int)priority);
                        cmd.Parameters.AddWithValue("@UserId", userId.Value);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();
                    }
                    //forces the Admin to retrieve statistics from SQL Server
                    _cache.Remove(HelpdeskAppState.AdminStatsCacheKey);
                    Message = "Ticket created successfully.";
                }
                catch (SqlException)
                {
                    Message = "Error creating ticket.";
                }
            }
        }
    }
}
