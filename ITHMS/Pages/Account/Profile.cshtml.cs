using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ITHMS.Pages.Account
{
    public class ProfileModel : PageModel
    {
        public void OnGet()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                Response.Redirect("/Account/Login");
                return;
            }
            // TODO Phase 2:
            // 1. Identify the currently logged-in user.
            // 2. Retrieve their information from HelpdeskStore.
            // 3. Display their name, email, and role.
            // 4. Allow users to update their own profile.
            // 5. Validate changes before saving.
        }
    }
}
