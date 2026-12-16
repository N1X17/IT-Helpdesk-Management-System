using Microsoft.AspNetCore.Mvc;
using ITHMS.Data;
using ITHMS.Models;
using ITHMS.Models.Enums;

using Microsoft.AspNetCore.Identity;


namespace ITHMS.Controllers
{
    public class UsersController : Controller
    {
        private readonly HelpdeskDbContext _context;

        public UsersController(HelpdeskDbContext context)
        {
            _context = context;
        }
        
        
        public override void OnActionExecuting(
            Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext context)
        {
            int? role = HttpContext.Session.GetInt32("UserRole");

            if (role == null)
            {
                context.Result = Redirect("/Account/Login");
                return;
            }

            
            if (role != (int)UserRole.Administrator)
            {
                context.Result = StatusCode(403, "Access Denied");
                return;
            }


            base.OnActionExecuting(context);
        }

        
        [HttpGet]
        public IActionResult Index()
        {
            var users = _context.Users.ToList();

            return View(users);
        }

        public IActionResult Details(int id)
        {
            var user = _context.Users
                .FirstOrDefault(u => u.UserId == id);

            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }
        
        
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        
        public IActionResult Create(
            [Bind("FullName,Email,Role")] User user,
            string password)

        {
            if (string.IsNullOrWhiteSpace(user.FullName) ||
                string.IsNullOrWhiteSpace(user.Email))
            {
                ModelState.AddModelError("", "Full name and email are required.");
            }
            
            if (!Enum.IsDefined(typeof(UserRole), user.Role))
            {
                ModelState.AddModelError("Role", "Please select a valid role.");
            }


            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            {
                ModelState.AddModelError("", "Password must be at least 6 characters.");
            }
            
            if (!string.IsNullOrWhiteSpace(user.Email) &&
                !new System.ComponentModel.DataAnnotations.EmailAddressAttribute()
                    .IsValid(user.Email))
            {
                ModelState.AddModelError("Email", "Enter a valid email address.");
            }


            if (!string.IsNullOrWhiteSpace(user.Email) &&
                _context.Users.Any(u => u.Email == user.Email.Trim()))
            {
                ModelState.AddModelError("Email", "This email is already registered.");
            }

            if (!string.IsNullOrWhiteSpace(user.Email) &&
                user.Email.Contains('@'))
            {
                string username = user.Email.Trim().Split('@')[0];

                if (_context.UserAccounts.Any(a => a.Username == username))
                {
                    ModelState.AddModelError(
                        "Email",
                        "This username is already taken."
                    );
                }
            }

            if (!ModelState.IsValid)
            {
                return View(user);
            }
            
            user.FullName = user.FullName.Trim();
            user.Email = user.Email.Trim();

            
            PasswordHasher<User> hasher = new PasswordHasher<User>();

            string passwordHash = hasher.HashPassword(user, password);

            UserAccount account = new UserAccount
            {
                Username = user.Email.Trim().Split('@')[0],
                Email = user.Email.Trim(),
                PasswordHash = passwordHash
            };


           
            try
            {
                using (var transaction = _context.Database.BeginTransaction())
                {
                    _context.Users.Add(user);
                    _context.SaveChanges();

                    account.UserId = user.UserId;

                    _context.UserAccounts.Add(account);
                    _context.SaveChanges();

                    transaction.Commit();
                }
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                ModelState.AddModelError(
                    "",
                    "Could not create user. Please check the details and try again."
                );

                return View(user);
            }


            
            return RedirectToAction("Index");

        }



        [HttpGet]
        public IActionResult Edit(int id)
        {
            var user = _context.Users
                .FirstOrDefault(u => u.UserId == id);

            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }
        
        
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("FullName,Email,Role")] User user)
        {
            var existingUser = _context.Users
                .FirstOrDefault(u => u.UserId == id);

            if (existingUser == null)
            {
                return NotFound();
            }
            
            if (!Enum.IsDefined(typeof(UserRole), user.Role))
            {
                ModelState.AddModelError("Role", "Please select a valid role.");
            }

            if (!string.IsNullOrWhiteSpace(user.Email) &&
                !new System.ComponentModel.DataAnnotations.EmailAddressAttribute()
                    .IsValid(user.Email))
            {
                ModelState.AddModelError("Email", "Enter a valid email address.");
            }

            if (!string.IsNullOrWhiteSpace(user.Email) &&
                _context.Users.Any(u =>
                    u.Email == user.Email.Trim() &&
                    u.UserId != id))
            {
                ModelState.AddModelError(
                    "Email",
                    "This email is already registered."
                );
            }

            if (!string.IsNullOrWhiteSpace(user.Email) &&
                user.Email.Contains('@'))
            {
                string username = user.Email.Trim().Split('@')[0];

                if (_context.UserAccounts.Any(a =>
                        a.Username == username &&
                        a.UserId != id))
                {
                    ModelState.AddModelError(
                        "Email",
                        "This username is already taken."
                    );
                }
            }

            if (string.IsNullOrWhiteSpace(user.FullName) ||
                string.IsNullOrWhiteSpace(user.Email))
            {
                ModelState.AddModelError(
                    "",
                    "Full name and email are required."
                );
            }

            if (!ModelState.IsValid)
            {
                return View(user);
            }
            
            user.FullName = user.FullName.Trim();
            user.Email = user.Email.Trim();
            existingUser.FullName = user.FullName;
            existingUser.Role = user.Role;
            var existingAccount = _context.UserAccounts
                .FirstOrDefault(a => a.UserId == id);

            if (existingAccount == null)
            {
                ModelState.AddModelError(
                    "",
                    "User account was not found."
                );

                return View(user);
            }

            existingUser.Email = user.Email;
            existingAccount.Email = user.Email;
            existingAccount.Username = user.Email.Split('@')[0];

            
            try
            {
                _context.SaveChanges();
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                ModelState.AddModelError(
                    "",
                    "Could not update user. Please try again."
                );

                return View(user);
            }





            return RedirectToAction("Index");
        }



        [HttpGet]
        public IActionResult Delete(int id)
        {
            var user = _context.Users
                .FirstOrDefault(u => u.UserId == id);

            if (user == null)
            {
                return NotFound();
            }

            return View(user);
              }
            [HttpPost]
            [ValidateAntiForgeryToken]
            [ActionName("Delete")]
            public IActionResult DeleteConfirmed(int id)
            {
                
                int? currentUserId = HttpContext.Session.GetInt32("UserId");

                if (currentUserId == null)
                {
                    return Redirect("/Account/Login");
                }

                
                var user = _context.Users.FirstOrDefault(u => u.UserId == id);

                if (user == null)
                {
                    return NotFound();
                }
                
                if (currentUserId == id)
                {
                    ModelState.AddModelError(
                        "",
                        "You cannot delete your own account."
                    );

                    return View("Delete", user);
                }


                if (_context.UserAccounts.Count(a => a.UserId == id) > 1)
                {
                    ModelState.AddModelError(
                        "",
                        "Cannot delete this user because they have multiple accounts."
                    );

                    return View("Delete", user);
                }

                var account = _context.UserAccounts.FirstOrDefault(a => a.UserId == id);

                if (account == null)
                {
                    ModelState.AddModelError("", "User account was not found.");
                    return View("Delete", user);
                }

                if (user.Role == UserRole.Administrator &&
                    _context.Users.Count(u => u.Role == UserRole.Administrator) <= 1)
                {
                    ModelState.AddModelError(
                        "",
                        "Cannot delete the last administrator."
                    );

                    return View("Delete", user);
                }

                bool hasTickets = _context.Tickets.Any(t => t.UserId == id);

                if (hasTickets)
                {
                    ModelState.AddModelError(
                        "",
                        "Cannot delete this user because they have tickets."
                    );

                    return View("Delete", user);
                }


                bool hasAssignedTickets = _context.Tickets.Any(t => t.AssignedTechnicianId == id);

                if (hasAssignedTickets)
                {
                    ModelState.AddModelError(
                        "",
                        "Cannot delete this user because they have assigned tickets."
                    );

                    return View("Delete", user);
                }
                
                bool hasComments = _context.TicketComments.Any(c => c.UserId == id);

                if (hasComments)
                {
                    ModelState.AddModelError(
                        "",
                        "Cannot delete this user because they have comments."
                    );

                    return View("Delete", user);
                }

                try
                {
                    _context.UserAccounts.Remove(account);
                    _context.Users.Remove(user);
                    _context.SaveChanges();
                }
                catch (Microsoft.EntityFrameworkCore.DbUpdateException)
                {
                    
                    _context.ChangeTracker.Clear();

                    ModelState.AddModelError(
                        "",
                        "Could not delete this user. Please try again."
                    );

                    return View("Delete", user);
                }



                return RedirectToAction("Index");
            }

        }



    }
