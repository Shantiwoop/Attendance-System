using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace AttendanceSystem.Pages.Visitors
{
    public class VisitorRegistrarModel : PageModel
    {
        [BindProperty]
        [Required(ErrorMessage = "Full name is required")]
        [Display(Name = "Full Name")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
        public string FullName { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Please select a purpose for your visit")]
        [Display(Name = "Purpose")]
        public string Purpose { get; set; }

        public bool ShowSuccessMessage { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            {
                ShowSuccessMessage = true;
                return Page();
            }
        }
    }
}
