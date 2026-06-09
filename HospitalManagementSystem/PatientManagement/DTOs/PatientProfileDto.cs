namespace HospitalManagementSystem.PatientManagement.DTOs;
public class PatientProfileDto { public int PatientId { get; set; } public string UHID { get; set; } = string.Empty; public string PatientName { get; set; } = string.Empty; public string Email { get; set; } = string.Empty; public string Phone { get; set; } = string.Empty; public string Status { get; set; } = "Active"; }
