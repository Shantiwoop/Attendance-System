using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AttendanceSystem.Data;
using AttendanceSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace AttendanceSystem.Pages.Students
{
    public class StudentListModel : PageModel
    {
        private readonly AppDbContext _context;

        public StudentListModel(AppDbContext context)
        {
            _context = context;
        }

        public IList<AttendanceRecord> AttendanceList { get; set; } = new List<AttendanceRecord>();

        // Idinagdag ito para mawala ang error sa SearchTerm
        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        public async Task OnGetAsync()
        {
            var query = _context.AttendanceRecords.AsQueryable();

            // Logic para sa Search bar
            if (!string.IsNullOrEmpty(SearchTerm))
            {
                query = query.Where(s => s.FullName.Contains(SearchTerm) || s.StudentNumber.Contains(SearchTerm));
            }

            AttendanceList = await query.OrderByDescending(a => a.TimeIn).ToListAsync();
        }
    }
}