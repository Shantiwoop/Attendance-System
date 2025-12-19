using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AttendanceSystem.Data;
using AttendanceSystem.Services;
using AttendanceSystem.Models;
using System.Threading.Tasks;
using System;

namespace AttendanceSystem.Pages.Students
{
    public class StudentRegisterModel : PageModel
    {
        private readonly AppDbContext _context;

        // DAPAT ISA LANG ITO:
        public StudentRegisterModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public RegisterInput Input { get; set; } = new();

        // ... susunod na ang OnGet at OnPostAsync

        public string? Message { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                Message = "Please fill all fields correctly.";
                return Page();
            }

            // 1. I-check kung registered na ang Student Number o Email
            var existingStudent = await _context.Students
        .FirstOrDefaultAsync(s => s.Email == Input.Email || s.StudentNumber == Input.StudentNumber);
            if (existingStudent != null && existingStudent.IsVerified)
            {
                Message = "Student already registered!";
                return Page();
            }

            // 2. Generate 6-digit OTP
            string generatedOtp = new Random().Next(100000, 999999).ToString();
            if (existingStudent == null)
            {

            }
                // 3. I-map ang Input sa Student Model
                var student = new Student
            {
                Email = Input.Email,
                StudentNumber = Input.StudentNumber,
                Password = Input.Password, // Paalala: Mas mabuti kung naka-hash ito
                FullName = Input.FullName,
                OTP = generatedOtp,
                IsVerified = false
            };

            try
            {
                _context.Students.Add(student);
                await _context.SaveChangesAsync();

                // 4. I-send ang OTP gamit ang Email Service
                var emailService = new EmailService();
                await emailService.SendOTPAsync(student.Email, generatedOtp);

                // 5. I-redirect sa VerifyOTP page at ipasa ang email
                return RedirectToPage("/Students/VerifyOTP", new { email = student.Email });
            }
            catch (Exception ex)
            {
                Message = "Error saving data: " + ex.Message;
                return Page();
            }
        }

        public class RegisterInput
        {
            public string Email { get; set; } = string.Empty;
            public string StudentNumber { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
            public string FullName { get; set; } = string.Empty;
        }
    }
}