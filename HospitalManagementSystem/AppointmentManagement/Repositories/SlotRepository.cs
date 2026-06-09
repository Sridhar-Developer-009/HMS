using HospitalManagementSystem.AppointmentManagement.Models;
using HospitalManagementSystem.Database.Connection;
using HospitalManagementSystem.Database.Helpers;
using HospitalManagementSystem.Database.StoredProcedures;
using HospitalManagementSystem.Shared.Models;
using HospitalManagementSystem.Shared.Repositories;

namespace HospitalManagementSystem.AppointmentManagement.Repositories;

public class SlotRepository : GenericRepository<Slot>
{
    public SlotRepository(DbConnectionFactory factory) : base(factory) { }

    public async Task<int> GenerateSlotsAsync(int doctorId, DateTime startDate, DateTime endDate, TimeSpan startTime, TimeSpan endTime, int duration)
    {
        await using var cmd = await CreateStoredProcedureCommandAsync(StoredProcedureNames.GenerateDoctorSlots);
        cmd.Parameters.Add(SqlParameterHelper.Param("@DoctorId", doctorId));
        cmd.Parameters.Add(SqlParameterHelper.Param("@StartDate", startDate));
        cmd.Parameters.Add(SqlParameterHelper.Param("@EndDate", endDate));
        cmd.Parameters.Add(SqlParameterHelper.Param("@StartTime", startTime));
        cmd.Parameters.Add(SqlParameterHelper.Param("@EndTime", endTime));
        cmd.Parameters.Add(SqlParameterHelper.Param("@SlotDurationMinutes", duration));
        var list = await ReadListAsync(cmd, r => r.Int("RowsCreated"));
        return list.FirstOrDefault();
    }

    public async Task<List<SlotRow>> GetAvailableSlotsAsync(int doctorId, DateTime date)
    {
        await using var cmd = await CreateStoredProcedureCommandAsync(StoredProcedureNames.GetAvailableSlots);
        cmd.Parameters.Add(SqlParameterHelper.Param("@DoctorId", doctorId));
        cmd.Parameters.Add(SqlParameterHelper.Param("@SlotDate", date));
        return await ReadListAsync(cmd, r => new SlotRow(r.Int("SlotId"), r.Int("DoctorId"), r.Date("SlotDate"), r.Time("StartTime"), r.Time("EndTime"), r.Bool("IsBooked")));
    }

    public async Task<List<SlotRow>> GetDoctorSlotsForWeekAsync(int doctorId, DateTime start, DateTime end)
    {
        await using var cmd = await CreateTextCommandAsync("SELECT SlotId, DoctorId, SlotDate, StartTime, EndTime, IsBooked FROM Slots WHERE DoctorId=@DoctorId AND SlotDate BETWEEN @Start AND @End ORDER BY SlotDate, StartTime");
        cmd.Parameters.Add(SqlParameterHelper.Param("@DoctorId", doctorId));
        cmd.Parameters.Add(SqlParameterHelper.Param("@Start", start));
        cmd.Parameters.Add(SqlParameterHelper.Param("@End", end));
        return await ReadListAsync(cmd, r => new SlotRow(r.Int("SlotId"), r.Int("DoctorId"), r.Date("SlotDate"), r.Time("StartTime"), r.Time("EndTime"), r.Bool("IsBooked")));
    }

    public async Task<int> RemoveBreakSlotsAsync(int doctorId, DateTime startDate, DateTime endDate, TimeSpan breakStart, TimeSpan breakEnd)
    {
        await using var cmd = await CreateTextCommandAsync("""
DELETE FROM Slots
WHERE DoctorId=@DoctorId
  AND SlotDate BETWEEN @StartDate AND @EndDate
  AND IsBooked=0
  AND StartTime < @BreakEnd
  AND EndTime > @BreakStart
""");
        cmd.Parameters.Add(SqlParameterHelper.Param("@DoctorId", doctorId));
        cmd.Parameters.Add(SqlParameterHelper.Param("@StartDate", startDate));
        cmd.Parameters.Add(SqlParameterHelper.Param("@EndDate", endDate));
        cmd.Parameters.Add(SqlParameterHelper.Param("@BreakStart", breakStart));
        cmd.Parameters.Add(SqlParameterHelper.Param("@BreakEnd", breakEnd));
        return await ExecuteNonQueryAsync(cmd);
    }
}
