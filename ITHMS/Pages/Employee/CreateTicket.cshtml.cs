
using ITHMS.Data;
using ITHMS.Models;
using ITHMS.Models.Enums;
using ITHMS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace ITHMS.Pages.Employee
{
    public class CreateTicketModel : PageModel
    {
        public string? Message { get; set; }

        private readonly HelpdeskDbContext _context;
        private readonly IMemoryCache _cache;

        public CreateTicketModel(
            HelpdeskDbContext context,
            IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return Redirect("/Account/Login");

            if (HttpContext.Session.GetInt32("UserRole") !=
                (int)UserRole.Employee)
                return Redirect("/Account/AccessDenied");

            return Page();
        }

        public IActionResult OnPost(
            string title,
            string description,
            TicketPriority priority,
            string category)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return Redirect("/Account/Login");

            if (HttpContext.Session.GetInt32("UserRole") !=
                (int)UserRole.Employee)
                return Redirect("/Account/AccessDenied");

            if (!ModelState.IsValid)
            {
                Message = "Invalid form input.";
                return Page();
            }

            if (string.IsNullOrWhiteSpace(title))
                Message = "Ticket title is required.";
            else if (title.Trim().Length < 5 || title.Trim().Length > 100)
                Message = "Title must be between 5 and 100 characters.";
            else if (string.IsNullOrWhiteSpace(description))
                Message = "Ticket Description is required.";
            else if (description.Trim().Length < 10 ||
                     description.Trim().Length > 2000)
                Message = "Description must be between 10 and 2000 characters.";
            else if (!Enum.IsDefined(typeof(TicketPriority), priority))
                Message = "Invalid ticket priority.";
            else if (category != "Hardware" &&
                     category != "Software" &&
                     category != "Network" &&
                     category != "Account")
                Message = "Please select a valid category.";
            else
            {
                try
                {
                    Ticket ticket = new Ticket
                    {
                        Title = title.Trim(),
                        Description = description.Trim(),
                        Category = category,
                        Priority = priority,
                        UserId = userId.Value
                    };

                    _context.Tickets.Add(ticket);
                    _context.SaveChanges();

                    _cache.Remove(HelpdeskAppState.AdminStatsCacheKey);

                    Message = "Ticket created successfully.";
                }
                catch (DbUpdateException)
                {
                    Message = "Error creating ticket.";
                }
            }

            return Page();
        }
    }
}
