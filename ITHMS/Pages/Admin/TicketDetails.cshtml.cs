using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ITHMS.Models;
using ITHMS.Services;
using System.ComponentModel.DataAnnotations;
using ITHMS.Models.Enums;

namespace ITHMS.Pages.Admin
{
    public class TicketDetailsModel : PageModel
    {
        public Ticket? Ticket { get; set; }
        public List<TicketComment> Comments { get; set; } = new();

        [BindProperty]
        public CommentInputModel NewComment { get; set; } = new();

        public class CommentInputModel
        {
            [Required(ErrorMessage = "Please enter a comment message.")]
            [StringLength(1000, ErrorMessage = "The comment must not exceed 1000 characters.")]
            public string Message { get; set; } = string.Empty;

            [Required(ErrorMessage = "User ID is required.")]
            public int UserId { get; set; }
        }

        public void OnGet(int id)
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
            // TODO Phase 2:
            // Verify that the logged-in user is an Administrator before displaying the ticket.

            Ticket = HelpdeskStore.GetTicket(id);

            if (Ticket == null)
            {
                ModelState.AddModelError("", "Ticket does not exist.");
                return;
            }

            Comments = HelpdeskStore.GetComments(id);
        }

        public void OnPostAddComment(int id)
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

            // TODO Phase 2:
            // Verify that the logged-in user is an Administrator.
            // Automatically identify the comment author instead of requiring manual UserId input.

            Ticket = HelpdeskStore.GetTicket(id);

            if (Ticket == null)
            {
                ModelState.AddModelError("", "Ticket does not exist.");
                return;
            }

            Comments = HelpdeskStore.GetComments(id);
            
            if (!ModelState.IsValid)
            {
                return;
            }

            try
            {
                HelpdeskStore.AddComment(id, NewComment.UserId, NewComment.Message);
                Response.Redirect("/Technician/TicketDetails?id=" + id);
                return;
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
        }

       
    }
}