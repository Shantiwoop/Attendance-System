using AttendanceSystem.Data;
using AttendanceSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AttendanceSystem.Pages
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        // ? Bind login inputs
        [BindProperty] public string Email { get; set; }
        [BindProperty] public string Password { get; set; }

        // ? Optional: if you still need students list
        public List<Student> Students { get; set; } = new();
        public string? ErrorMessage { get; set; }

        // ? Page Load
        public void OnGet()
        {
            try
            {
                Students = _context.Students.AsNoTracking().ToList();
            }
            catch (Exception ex)
            {
                ErrorMessage = "Database error: " + ex.Message;
            }
        }

        public IActionResult OnPost()
        {
            // ✅ Admin login
            if (Email == "admin" && Password == "1234")
            {
                return RedirectToPage("/Admin/AdminDashboard");
            }

            // ✅ Student login (temporary)
            if (!string.IsNullOrEmpty(Email) && !string.IsNullOrEmpty(Password))
            {
                return RedirectToPage("/Students/StudentList");
            }

            // ❌ Invalid login
            ModelState.AddModelError("", "Invalid email or password");
            return Page();
        }

    }
}
