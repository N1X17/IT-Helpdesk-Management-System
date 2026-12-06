using System.ComponentModel.DataAnnotations;
using ITHMS.Models.Enums;
using ITHMS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace ITHMS.Pages.Admin
{
    public class TicketDetailsModel : PageModel
    {
        private readonly TicketSql _db;

        public TicketDetailsModel(TicketSql db)
        {
            _db = db;
        }

        public TicketRow? Ticket { get; set; }
        public List<CommentRow> Comments { get; set; } = new();

        [BindProperty]
        [Required(ErrorMessage = "Please enter a comment message.")]
        [StringLength(1000, ErrorMessage = "The comment must not exceed 1000 characters.")]
        public string? Message { get; set; }

        [TempData]
        public string? SuccessMessage { get; set; }

        //id comes from the Query String
        public IActionResult OnGet(int id)
        {
            var denied = AccessGuard.Require(this, 2);
            if (denied != null) return denied;

            LoadTicket(id);
            return Page();
        }

        public IActionResult OnPostAddComment(int id)
        {
            var denied = AccessGuard.Require(this, 2);
            if (denied != null) return denied;

            int userId = HttpContext.Session.GetInt32("UserId")!.Value;

            try
            {
                Ticket = _db.GetTicket(id);
                if (Ticket == null)
                    return Page();

                Comments = _db.GetComments(id);

                if (Ticket.Status == TicketStatus.Closed)
                {
                    ModelState.AddModelError("", "Comments cannot be added to a closed ticket.");
                    return Page();
                }

                if (!ModelState.IsValid)
                    return Page();

                _db.AddComment(id, userId, Message!.Trim());
                SuccessMessage = "Comment added successfully.";
                return RedirectToPage(new { id });
            }
            catch (SqlException)
            {
                ModelState.AddModelError("", "A database error occurred. Please try again.");
                return Page();
            }
        }

        private void LoadTicket(int id)
        {
            try
            {
                Ticket = _db.GetTicket(id);
                if (Ticket != null)
                    Comments = _db.GetComments(id);
            }
            catch (SqlException)
            {
                ModelState.AddModelError("", "Could not load the ticket from the database.");
            }
        }
    }
}