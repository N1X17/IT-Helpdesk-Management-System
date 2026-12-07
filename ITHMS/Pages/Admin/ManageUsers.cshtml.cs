using ITHMS.Models;
using ITHMS.Models.Enums;
using ITHMS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Identity;

namespace ITHMS.Pages.Admin
{
    public class ManageUsersModel : PageModel
    {
        public string? SearchTerm { get; set; }
        public UserRole? FilterRole { get; set; }
        public List<User> Users { get; set; } = new List<User>();

        [BindProperty]
        [StringLength(80)]
        [Required(ErrorMessage ="Full Name is required")]
        public string? FullName { get; set; }

        [BindProperty]
        [StringLength(120)]
        [Required(ErrorMessage ="Email is required")]
        [EmailAddress]
        public string? Email   { get; set; }

        [BindProperty]
        [Required(ErrorMessage ="Password is required")]
        [MinLength(6,ErrorMessage ="Password must be at least 6 characters")]
        public string? Password { get; set; }

        [BindProperty]
        public UserRole Role { get; set; }
        private readonly TicketSql _db;

        public ManageUsersModel(TicketSql db)
        {
            _db = db;
        }

        private List<User> GetUserFromSql()
        {
            List<User> users = new List<User>();
            using( SqlConnection conn = _db.CreateConnection())
            {
                string sql = @"SELECT UserId , FullName , Email, Role
                               FROM dbo.Users ORDER BY UserId;";
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    User user = new User
                    {
                        UserId = (int)reader["UserId"],
                        FullName = (string)reader["FullName"],
                        Email = (string)reader["Email"],
                        Role = (UserRole)reader["Role"]
                    };
                    users.Add(user);
                }
                reader.Close();
            }
            return users;
        }

        private void CreateUserInSql()
        {
            User user = new User
            {
                FullName = FullName!.Trim(),
                Email = Email!.Trim(),
                Role = Role
            };
            PasswordHasher<User> hasher = new PasswordHasher<User>();
            string passwordHash = hasher.HashPassword(user, Password!);
            using(SqlConnection conn = _db.CreateConnection())
            {
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    string sql1 = @"INSERT INTO dbo.Users (FullName, Email, Role)
                                   VALUES (@FullName, @Email, @Role);
                                   SELECT CAST(SCOPE_IDENTITY() AS INT);";
                    SqlCommand cmd1 = new SqlCommand(sql1, conn, transaction);
                    cmd1.Parameters.AddWithValue("@FullName", user.FullName);
                    cmd1.Parameters.AddWithValue("@Email", user.Email);
                    cmd1.Parameters.AddWithValue("@Role", (int)user.Role);
                    int userId = (int)cmd1.ExecuteScalar()!;

                    string sql2 = @"INSERT INTO dbo.UserAccounts (UserId, UserName, Email, PasswordHash)
                                    VALUES (@UserId, @UserName, @Email, @PasswordHash);";
                    SqlCommand cmd2 = new SqlCommand(sql2, conn, transaction);
                    string userName = user.Email.Split('@')[0];
                    cmd2.Parameters.AddWithValue("@UserId", userId);
                    cmd2.Parameters.AddWithValue("@UserName", userName);
                    cmd2.Parameters.AddWithValue("@Email", user.Email);
                    cmd2.Parameters.AddWithValue("@PasswordHash", passwordHash);
                    cmd2.ExecuteNonQuery();
                    transaction.Commit();
                }
            }
        }

        public void OnGet(string? searchTerm, UserRole? filterRole)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                Response.Redirect("/Account/Login");
                return;
            }
            if (HttpContext.Session.GetInt32("UserRole") != 2)
            {
                Response.Redirect("/Account/AccessDenied");
                return;
            }

            SearchTerm = searchTerm;
            FilterRole = filterRole;
            try
            {
                Users = GetUserFromSql();
            }
            catch (SqlException)
            {
                ModelState.AddModelError("", "Unable to retrieve users from database");
                return;
            }

            if (!string.IsNullOrWhiteSpace(SearchTerm))
            {
                //search by name or email
                SearchTerm = SearchTerm.Trim().ToLower();
                Users = Users.Where(u =>
                    u.FullName.ToLower().Contains(SearchTerm) ||
                    u.Email.ToLower().Contains(SearchTerm)).ToList();
            }
            if (FilterRole.HasValue)
            {
                //search by role
                Users = Users.Where(u => u.Role == FilterRole.Value).ToList();
            }
        }

        public void OnPostCreateUser()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                Response.Redirect("/Account/Login");
                return;
            }
            if (HttpContext.Session.GetInt32("UserRole") != 2)
            {
                Response.Redirect("/Account/AccessDenied");
                return;
            }
            if(!Enum.IsDefined(typeof(UserRole), Role))
            {
                ModelState.AddModelError("", "Invalid user role");
            }
            if (!ModelState.IsValid)
            {
                OnGet(null, null);
                return;
            }
            try
            {
                CreateUserInSql();
                Response.Redirect("/Admin/ManageUsers");
            }
            catch (SqlException)
            {
                ModelState.AddModelError("", "Unable to create user. Please try again!");
                OnGet(null, null);
            }
        }

    }
}
