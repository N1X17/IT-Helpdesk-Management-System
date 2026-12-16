using Microsoft.AspNetCore.Mvc;
using ITHMS.Data;
using ITHMS.Models;
using ITHMS.Models.Enums;
namespace ITHMS.Controllers

{
    public class TicketsController : Controller
    {
        private readonly HelpdeskDbContext _context;

        public TicketsController(HelpdeskDbContext context)
        {
            _context = context;
        }
        
        private IActionResult? CheckAccess()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return Redirect("/Account/Login");

            int? role = HttpContext.Session.GetInt32("UserRole");

            if (role != (int)UserRole.Employee &&
                role != (int)UserRole.Administrator)
                return Redirect("/Account/AccessDenied");

            return null;
        }
        private IQueryable<Ticket> AccessibleTickets()
        {
            var tickets = _context.Tickets.AsQueryable();

            int? role = HttpContext.Session.GetInt32("UserRole");

            if (role == (int)UserRole.Employee)
            {
                int userId = HttpContext.Session.GetInt32("UserId")!.Value;
                tickets = tickets.Where(t => t.UserId == userId);
            }

            return tickets;
        }
        
        public IActionResult Index()
        {
            var denied = CheckAccess();
            if (denied != null) return denied;
            var tickets = AccessibleTickets().ToList();

            return View(tickets);
        }
        
        
        public IActionResult Details(int id)
        {
            var denied = CheckAccess();
            if (denied != null) return denied;
            var ticket = AccessibleTickets()
                .FirstOrDefault(t => t.TicketId == id);

            if (ticket == null)
            {
                return NotFound();
            }

            return View(ticket);
        }
        
        
        
        public IActionResult Search(string? keyword)
        {
            var denied = CheckAccess();
            if (denied != null) return denied;
            var tickets = AccessibleTickets().AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                tickets = tickets.Where(t => t.Title.Contains(keyword));
            }

            return View(tickets.ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
            var denied = CheckAccess();
            if (denied != null) return denied;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Ticket ticket)
        {
            var denied = CheckAccess();
            if (denied != null) return denied;
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return Redirect("/Account/Login");
            }

            ticket.UserId = userId.Value;
            
            ticket.Status = TicketStatus.Open;

            ticket.CreatedAt = DateTimeOffset.Now;

            if (ModelState.IsValid)
            {
                _context.Tickets.Add(ticket);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(ticket);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var denied = CheckAccess();
            if (denied != null) return denied;
            var ticket = AccessibleTickets()
                .FirstOrDefault(t => t.TicketId == id);

            if (ticket == null)
            {
                return NotFound();
            }

            return View(ticket);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int TicketId, string Title,
            string Description, string Category, TicketPriority Priority)
        {
            var denied = CheckAccess();
            if (denied != null) return denied;
            var ticket = AccessibleTickets()
                .FirstOrDefault(t => t.TicketId == TicketId);

            if (ticket == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(Title) ||
                Title.Length < 5 || Title.Length > 100)
            {
                ModelState.AddModelError("Title",
                    "Title must contain 5 to 100 characters.");
            }

            if (string.IsNullOrWhiteSpace(Description) ||
                Description.Length < 10 || Description.Length > 2000)
            {
                ModelState.AddModelError("Description",
                    "Description must contain 10 to 2000 characters.");
            }

            if (string.IsNullOrWhiteSpace(Category))
            {
                ModelState.AddModelError("Category",
                    "Please select a category.");
            }

            if (!Enum.IsDefined(typeof(TicketPriority), Priority))
            {
                ModelState.AddModelError("Priority",
                    "Please select a valid priority.");
            }

            
            if (!ModelState.IsValid)
            {
                ticket.Title = Title;
                ticket.Description = Description;
                ticket.Category = Category;
                ticket.Priority = Priority;

                return View(ticket);
            }


            ticket.Title = Title;
            ticket.Description = Description;
            ticket.Category = Category;
            ticket.Priority = Priority;

            _context.SaveChanges();

            return RedirectToAction("Index");
        }


        [HttpGet]
        public IActionResult Delete(int id)
        {
            var denied = CheckAccess();
            if (denied != null) return denied;
            var ticket = AccessibleTickets()
                .FirstOrDefault(t => t.TicketId == id);

            if (ticket == null)
            {
                return NotFound();
            }

            return View(ticket);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public IActionResult DeleteConfirmed(int TicketId)
        {
            var denied = CheckAccess();
            if (denied != null) return denied;
            var ticket =AccessibleTickets()
                .FirstOrDefault(t => t.TicketId == TicketId);

            if (ticket == null)
            {
                return NotFound();
            }

            _context.Tickets.Remove(ticket);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }



    }
}