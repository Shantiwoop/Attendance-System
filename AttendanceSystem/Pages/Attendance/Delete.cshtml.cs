using AttendanceSystem.Data;
using AttendanceSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Linq;
namespace AttendanceSystem.Pages.Attendance
{
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _context;
        public DeleteModel(AppDbContext context)
        {
            _context = context;
        }
        [BindProperty]
        public Student? Student { get; set; }
        public IActionResult OnGet(int id)
        {
            Student = _context.Students.FirstOrDefault(x => x.StudentId == id);

            if (Student == null)
                return RedirectToPage("MarkAttendance");

            return Page();
        }


        public IActionResult OnPost()
        {
            var studentToDelete = _context.Students.FirstOrDefault(x => x.StudentId == Student!.StudentId);
            if (studentToDelete != null)
            {
                _context.Students.Remove(studentToDelete);
                _context.SaveChanges();
            }
            return RedirectToPage("MarkAttendance");
        }
    }
}