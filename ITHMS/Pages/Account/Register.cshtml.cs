using ITHMS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Identity;
using ITHMS.Models;
using ITHMS.Models.Enums;

namespace ITHMS.Pages.Account
{
    public class RegisterModel : PageModel
    {
        [BindProperty]
        [StringLength(80)]
        [Required (ErrorMessage="Full name is required")]
        public string? FullName { get; set; }

        [BindProperty]
        [StringLength(120)]
        [Required(ErrorMessage ="Email is required")]
        [EmailAddress (ErrorMessage ="Enter a valid email address")]
        public string? Email { get; set; }

        [BindProperty]
        [Required (ErrorMessage ="Password is required")]
        [MinLength(6, ErrorMessage ="Password must be at least 6 characters")]
        public string? Password { get; set; }

        [BindProperty]
        [Required (ErrorMessage ="Please confirm your password")]
        [Compare("Password", ErrorMessage ="Passwords do not match")]
        public string? ConfirmPassword { get; set; }

        private readonly TicketSql _db;
        public RegisterModel(TicketSql db)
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
                User user = new User
                {
                    FullName = FullName!.Trim(),
                    Email = Email!.Trim(),
                    Role = UserRole.Employee
                };
                PasswordHasher<User> hasher = new PasswordHasher<User>();
                string passwordHash = hasher.HashPassword(user, Password!);
                using (SqlConnection conn = _db.CreateConnection())
                {
                    conn.Open();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        //insert in Users
                        string sql1 = @"INSERT INTO dbo.Users (FullName, Email, Role)
                                       VALUES (@FullName, @Email, 0);
                                       SELECT CAST(SCOPE_IDENTITY() AS INT);";//retrieves the new UserId
                        SqlCommand cmd1 = new SqlCommand(sql1, conn, transaction);
                        cmd1.Parameters.AddWithValue("@FullName", user.FullName);
                        cmd1.Parameters.AddWithValue("@Email", user.Email);
                        int userId = (int)cmd1.ExecuteScalar();

                        //insert in UsrAccount
                        string sql2 = @"INSERT INTO dbo.UserAccounts (UserId, Username, Email, PasswordHash)
                                       VALUES (@UserId, @Username, @Email, @PasswordHash);";
                        SqlCommand cmd2 = new SqlCommand(sql2, conn, transaction);
                        cmd2.Parameters.AddWithValue("@UserId", userId);
                        string username = user.Email.Split('@')[0];
                        cmd2.Parameters.AddWithValue("@Username", username);
                        cmd2.Parameters.AddWithValue("@Email", user.Email);
                        cmd2.Parameters.AddWithValue("@PasswordHash", passwordHash);
                        cmd2.ExecuteNonQuery();
                        transaction.Commit();
                    }
                }
                TempData["SuccessMsg"] = "Registration successful!";
                Response.Redirect("/Account/Login");
            }
            catch (SqlException)
            {
                ModelState.AddModelError("", "Registration failed. Please try again.");
            }
        }
    }
}
