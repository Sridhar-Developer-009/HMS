namespace HospitalManagementSystem.UserManagement.Models;
public class LoginAudit { public string Username { get; set; } = string.Empty; public bool IsSuccess { get; set; } public DateTime AttemptedAt { get; set; } = DateTime.Now; }
