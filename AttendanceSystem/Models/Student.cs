using System.ComponentModel.DataAnnotations;

namespace AttendanceSystem.Models
{
    public class Student {
    public int StudentId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string StudentNumber { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty; // Check spelling!
    public string? OTP { get; set; }                    // Check spelling!
    public bool IsVerified { get; set; } = false;        // Check spelling!
}
}