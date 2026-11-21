using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ITHMS.Pages.Account
{
    public class AccessDeniedModel : PageModel
    {
        public void OnGet()
        {
            // TODO Phase 2:
            // 1. Check the logged-in user's role.
            // 2. Restrict access to role-specific pages.
            // 3. Redirect unauthorized users to this page.
            // 4. Ensure unauthorized operations are blocked,
            //    not just hidden from the navigation menu.
        }
    }
}
