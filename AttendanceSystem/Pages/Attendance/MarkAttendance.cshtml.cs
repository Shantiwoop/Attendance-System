using AttendanceSystem.Data;
using AttendanceSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace AttendanceSystem.Pages.Attendance
{
    public class MarkAttendanceModel : PageModel
    {
        private readonly AppDbContext _context;

        public MarkAttendanceModel(AppDbContext context)
        {
            _context = context;
        }

        // Students shown in the attendance marking table
        public IList<Student> Students { get; set; } = new List<Student>();

        // Attendance records to display in the new table
        public IList<AttendanceRecord> AttendanceRecords { get; set; } = new List<AttendanceRecord>();

        // BOUND property for the add form
        [BindProperty]
        public Student NewStudent { get; set; } = new Student();

        // Message to show (optional)
        public string Message { get; set; } = string.Empty;

        // Used by the POST handler to bind selected statuses
        public Dictionary<int, string> AttendanceStatuses { get; set; } = new();

        public void OnGet()
        {
            LoadData();
        }

        // This must match asp-page-handler="AddStudent"
        public IActionResult OnPostAddStudent()
        {
            if (!ModelState.IsValid)
            {
                // Reload data to correctly render the page with validation errors
                LoadData();
                return Page();
            }

            _context.Students.Add(NewStudent);
            _context.SaveChanges();

            Message = $"Student {NewStudent.FullName} added successfully.";
            return RedirectToPage(new { message = Message }); // Redirect to GET to avoid repost
        }

        // Handler for saving attendance
        public IActionResult OnPostSaveAttendance(Dictionary<int, string> AttendanceStatuses)
        {
            // Filter out students with no status selected
            var statusesToSave = AttendanceStatuses.Where(item => !string.IsNullOrEmpty(item.Value));

            if (!statusesToSave.Any())
            {
                Message = "No attendance status was selected for saving.";
                LoadData();
                return Page();
            }

            // Get today's date at midnight for comparison
            var today = DateTime.Today;

            // Optional: Prevent double entry for the same day (assuming you want to replace/update)
            // For simplicity here, we'll just add new records.
            // A more robust solution would check if a record already exists for the student/date.
            // For this implementation, we assume we just save new records.

            foreach (var item in statusesToSave)
            {
                var studentId = item.Key;
                var status = item.Value;

                var attendance = new AttendanceRecord
                {
                    StudentId = studentId,
                    Status = status,
                    Date = today // Save attendance for the start of today
                };
                _context.AttendanceRecords.Add(attendance);
            }

            _context.SaveChanges();
            Message = $"Attendance for {statusesToSave.Count()} students saved successfully!";
            LoadData(); // Load all data, including the new records
            return Page();
        }

        private void LoadData()
        {
            // Load all students for the marking table
            Students = _context.Students.OrderBy(s => s.FullName).ToList();

            // Load saved attendance records for today's date for the display table
            var today = DateTime.Today;
            AttendanceRecords = _context.AttendanceRecords
                .Include(ar => ar.Student) // Assuming AttendanceRecord has a Student navigation property
                .Where(ar => ar.Date.Date == today) // Filter by date
                .OrderByDescending(ar => ar.Date) // Sort by time (latest first)
                .ToList();

            // Handle Message after RedirectToPage
            if (TempData.ContainsKey("Message"))
            {
                Message = TempData["Message"].ToString();
            }
            else if (Request.Query.ContainsKey("message"))
            {
                Message = Request.Query["message"];
            }
        }
    }

    // This class is part of your data model and needs to be outside the PageModel class if it's a DbSet model
    // Assuming your Student and AttendanceRecord models are defined elsewhere (e.g., Models folder)
    // If not, you'd need to define them here or better yet, in your Models folder.
    // For this example, let's assume they are defined and include a simple class for the sake of completion:
    /*
    public class Student
    {
        public int StudentId { get; set; }
        public string StudentNumber { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public ICollection<AttendanceRecord> AttendanceRecords { get; set; }
    }

    public class AttendanceRecord
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public Student Student { get; set; }
        public string Status { get; set; } = string.Empty; // "Present" or "Absent"
        public DateTime Date { get; set; }
    }
    */
}