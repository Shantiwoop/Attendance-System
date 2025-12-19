using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AttendanceSystem.Data;
using System.Threading.Tasks;

namespace AttendanceSystem.Pages.Students
{
    public class VerifyOTPModel : PageModel
    {
        private readonly AppDbContext _context;

        public VerifyOTPModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true)]
        public string Email { get; set; }

        [BindProperty]
        public string OtpInput { get; set; }

        public string Message { get; set; }

        public void OnGet()
        {
            // Tatanggapin nito ang email mula sa URL (e.g. ?email=test@gmail.com)
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // 1. Hanapin ang student sa database gamit ang email
            var student = await _context.Students.FirstOrDefaultAsync(s => s.Email == Email);

            if (student != null)
            {
                // 2. I-check kung tama ang tinype na OTP
                if (student.OTP == OtpInput)
                {
                    // 3. Kapag tama: I-update ang status sa database
                    student.IsVerified = true;
                    student.OTP = null; // Burahin ang OTP para hindi na magamit ulit

                    _context.Students.Update(student);
                    await _context.SaveChangesAsync();

                    // Redirect sa Login page dahil verified na siya
                    return RedirectToPage("/Students/StudentLogin");
                }
            }

            // Kapag mali ang OTP o walang nahanap na student
            Message = "Invalid verification code. Please try again.";
            return Page();
        }
    }
}