using HospitalManagementSystem.AppointmentManagement.Repositories;
using HospitalManagementSystem.Shared.Models;

namespace HospitalManagementSystem.AppointmentManagement.Services;
public class SlotService
{
    private readonly SlotRepository _repository;
    public SlotService(SlotRepository repository) => _repository = repository;
    public Task<int> GenerateAsync(int doctorId, DateTime start, DateTime end, TimeSpan startTime, TimeSpan endTime, int duration) => _repository.GenerateSlotsAsync(doctorId, start, end, startTime, endTime, duration);
    public async Task<(int Created, int BreakSlotsRemoved)> GenerateWithBreakAsync(int doctorId, DateTime start, DateTime end, TimeSpan startTime, TimeSpan endTime, int duration, TimeSpan? breakStart, TimeSpan? breakEnd)
    {
        var created = await _repository.GenerateSlotsAsync(doctorId, start, end, startTime, endTime, duration);
        var removed = breakStart.HasValue && breakEnd.HasValue && breakEnd > breakStart
            ? await _repository.RemoveBreakSlotsAsync(doctorId, start, end, breakStart.Value, breakEnd.Value)
            : 0;
        return (created, removed);
    }
    public Task<List<SlotRow>> GetAvailableAsync(int doctorId, DateTime date) => _repository.GetAvailableSlotsAsync(doctorId, date);
    public Task<List<SlotRow>> GetWeekAsync(int doctorId, DateTime start, DateTime end) => _repository.GetDoctorSlotsForWeekAsync(doctorId, start, end);
}
