using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ITHMS.Models;
using ITHMS.Models.Enums;
using ITHMS.Services;
using Microsoft.Data.SqlClient;

namespace ITHMS.Pages.Account
{
    public class ProfileModel : PageModel
    {
        public User? CurrentUser { get; set; }
        private readonly TicketSql _db;

        public ProfileModel(TicketSql db)
        {
            _db = db;
        }

        public void OnGet()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                Response.Redirect("/Account/Login");
                return;
            }
            try
            {
                using(SqlConnection conn = _db.CreateConnection())
                {
                    string sql = @"SELECT UserId, FullName, Email, Role
                                   FROM dbo.Users WHERE UserId = @UserId";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        CurrentUser = new User
                        {
                            UserId = (int)reader["UserId"],
                            FullName = (string)reader["FullName"],
                            Email = (string)reader["Email"],
                            Role = (UserRole)(int)reader["Role"]
                        };

                    }
                    reader.Close();
                }
                if(CurrentUser == null)
                {
                    HttpContext.Session.Clear();
                    Response.Redirect("/Account/Login");
                    return;
                }
            }
            catch (SqlException)
            {
                ModelState.AddModelError("", "Unable to  retrieve profile information");
            }
        }
    }
}
