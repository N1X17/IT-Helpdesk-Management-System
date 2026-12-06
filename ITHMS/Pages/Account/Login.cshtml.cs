using ITHMS.Models.Enums;
using ITHMS.Services;
using Microsoft.AspNetCore.Http.Timeouts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design.Serialization;
using ITHMS.Models;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Identity;
using System.IO.Pipelines;
namespace ITHMS.Pages.Account
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        [Required(ErrorMessage ="Email is required")]
        [EmailAddress]
        public string? Email { get; set; }

        [BindProperty]
        [Required(ErrorMessage ="Passowrd is required")]
        public string? Password { get; set; }

        private readonly TicketSql _db;
        public LoginModel(TicketSql db)
        {
            _db = db;
        }
        public void OnGet()
        {
        }

        public void OnPost()
        {
            if (!ModelState.IsValid) return;

            try
            {
                using (SqlConnection conn = _db.CreateConnection())
                {
                    string sql = @"SELECT u.UserId, u.FullName, u.Email, u.Role, a.PasswordHash
                                    FROM dbo.Users u, dbo.UserAccounts a
                                    WHERE u.UserId = a.UserId AND a.Email = @Email";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@Email", Email!.Trim());
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (!reader.Read())
                    {
                        ModelState.AddModelError("", "Invalid email or passowrd");
                        return;
                    }
                    User user = new User
                    {
                        UserId = (int)reader["UserId"],
                        FullName = (string)reader["FullName"],
                        Email = (string)reader["Email"],
                        Role = (UserRole)(int)reader["Role"]
                    };
                    string passwordHash = (string)reader["PasswordHash"];
                    reader.Close();

                    // Verify the entered password
                    PasswordHasher<User> hasher = new PasswordHasher<User>();
                    var result = hasher.VerifyHashedPassword(user, passwordHash, Password!);
                    if (result == PasswordVerificationResult.Failed)
                    {
                        ModelState.AddModelError("", "Invalid email or passowrd");
                        return;
                    }

                    HttpContext.Session.Clear();
                    HttpContext.Session.SetInt32("UserId", user.UserId);
                    HttpContext.Session.SetString("FullName", user.FullName);
                    HttpContext.Session.SetString("Email", user.Email);
                    HttpContext.Session.SetInt32("UserRole", (int)user.Role);

                    if (user.Role == UserRole.Employee) Response.Redirect("/Employee/Dashboard");
                    else if (user.Role == UserRole.Technician) Response.Redirect("/Technician/Dashboard");
                    else if (user.Role == UserRole.Administrator) Response.Redirect("/Admin/Dashboard");
                }
            }
            catch (SqlException)
            {
                ModelState.AddModelError("", "Unable to connect to the database. Please try again.");
            }
        }
    }
}
