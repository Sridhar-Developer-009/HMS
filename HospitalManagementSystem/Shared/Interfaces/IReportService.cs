using HospitalManagementSystem.ReportManagement.Records;
namespace HospitalManagementSystem.Shared.Interfaces;
public interface IReportService
{
    Task<IReadOnlyList<AppointmentReportRecord>> GetDailyAppointmentReportAsync(DateTime date);
    Task<IReadOnlyList<DoctorUtilizationRecord>> GetDoctorUtilizationReportAsync(DateTime from, DateTime to);
    Task<IReadOnlyList<NoShowReportRecord>> GetNoShowReportAsync(DateTime from, DateTime to);
}
