using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ITHMS.Models;
using ITHMS.Services;
using System.ComponentModel.DataAnnotations;
using ITHMS.Models.Enums;

namespace ITHMS.Pages.Technician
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
            if (HttpContext.Session.GetInt32("UserRole") != 1)
            {
                Response.Redirect("/Account/AccessDenied");
                return;
            }

            // TODO Phase 2:
            // Retrieve the currently logged-in Technician's UserId.
            // Verify that the ticket is assigned to that technician.
            // If not assigned, deny access to the ticket.
            // For now, allow viewing any ticket by its ID to test the page flow.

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
            if (HttpContext.Session.GetInt32("UserRole") != 1)
            {
                Response.Redirect("/Account/AccessDenied");
                return;
            }

            // TODO Phase 2:
            // Get the logged-in Technician's UserId.
            // Automatically use it as the comment author.
            // Remove the manual UserId input from the form.
            // Verify the ticket is assigned to the technician before allowing comments.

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