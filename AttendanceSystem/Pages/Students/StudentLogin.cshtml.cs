using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AttendanceSystem.Data;
using AttendanceSystem.Models;
using System;
using System.Threading.Tasks;

namespace AttendanceSystem.Pages.Students
{
    public class StudentLoginModel : PageModel
    {
        private readonly AppDbContext _context;

        public StudentLoginModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public LoginInput Input { get; set; } = new();

        public string? ErrorMessage { get; set; }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            // 1. Hanapin ang student sa database
            var student = await _context.Students.FirstOrDefaultAsync(s => 
                s.Email == Input.Email && 
                s.StudentNumber == Input.StudentNumber && 
                s.Password == Input.Password);

            // 2. Kung walang nahanap na student
            if (student == null)
            {
                ErrorMessage = "Invalid credentials. Please check your Email, ID, and Password.";
                return Page();
            }

            // 3. Siguraduhin na verified na ang account
            if (!student.IsVerified)
            {
                return RedirectToPage("/Students/VerifyOTP", new { email = student.Email });
            }

            // 4. MAG-ADD NG ATTENDANCE RECORD
            // DITO NA-FIX YUNG ERROR: Ginagamit natin ang 'student.Id' mula sa database
            var newRecord = new AttendanceRecord
            {
                StudentId = student.StudentId, // Ito ang kailangan ng Foreign Key
                StudentNumber = student.StudentNumber,
                FullName = student.FullName,
                TimeIn = DateTime.Now,
                DateString = DateTime.Now.ToString("yyyy-MM-dd"),
                Status = "Present",
                Date = DateTime.Today // Para sa filtering logic
            };

            try 
            {
                _context.AttendanceRecords.Add(newRecord);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // Kung mag-error man ulit sa database, malalaman natin kung bakit
                ErrorMessage = "Database Error: " + ex.Message;
                return Page();
            }

            // 5. SUCCESS! Tuloy na sa Dashboard
            return RedirectToPage("/Students/StudentList");
        }

        public class LoginInput
        {
            public string Email { get; set; } = string.Empty;
            public string StudentNumber { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
        }
    }
}