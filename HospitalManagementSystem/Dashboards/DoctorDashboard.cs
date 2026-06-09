using HospitalManagementSystem.AppointmentManagement.Repositories;
using HospitalManagementSystem.AppointmentManagement.Services;
using HospitalManagementSystem.Database.Connection;
using HospitalManagementSystem.DoctorManagement.Menus;
using HospitalManagementSystem.DoctorManagement.Repositories;
using HospitalManagementSystem.DoctorManagement.Services;
using HospitalManagementSystem.NotificationManagement.Repositories;
using HospitalManagementSystem.Shared.Utilities;
using HospitalManagementSystem.UserManagement.DTOs;

namespace HospitalManagementSystem.Dashboards;

public class DoctorDashboard
{
    private readonly DbConnectionFactory _factory;
    private readonly LoginResponse _user;
    private readonly DashboardService _dashboardService;

    public DoctorDashboard(DbConnectionFactory factory, LoginResponse user)
    {
        _factory = factory;
        _user = user;
        _dashboardService = new DashboardService(factory);
    }

    public async Task ShowAsync()
    {
        if (_user.DoctorId == null)
        {
            ConsoleManager.Error("Doctor profile was not found for this login.");
            ConsoleManager.Pause();
            return;
        }

        while (true)
        {
            var m = await ConsoleManager.WithStatusAsync("Loading doctor dashboard metrics...", () => _dashboardService.GetDoctorMetricsAsync(_user.DoctorId.Value));
            ConsoleManager.Clear();
            ConsoleManager.Header("Doctor Clinical Dashboard", $"{_user.DisplayName} › {_user.DepartmentName}");
            Console.WriteLine($"  System Date : {DateTime.Now:dd-MMM-yyyy hh:mm tt}");
            ConsoleManager.Line();
            ConsoleManager.PrintMetricCards(
                ("Doctor Code", _user.CodeOrUhid),
                ("Doctor Name", _user.DisplayName),
                ("Department", _user.DepartmentName),
                ("Today's Appointments", m.PendingConsultations.ToString("N0")),
                ("Completed Today", m.CompletedTreatments.ToString("N0")),
                ("No-Shows Today", m.UnresolvedNoShows.ToString("N0")),
                ("Active Status", m.ActiveProfileStatus));
            ConsoleManager.Line();
            var choice = InputHelper.SelectFromMenu("Doctor Menu:",
                "My Profile",
                "Update Today's Appointment Status",
                "View 7-Day Weekly Calendar",
                "Self-Service Portal",
                "Manage Leave Requests",
                "View Notifications",
                "Logout");
            if (choice == "Logout") { Logout(); return; }
            if (choice == "My Profile") await ConsoleManager.RunActionAsync(ShowMyProfileAsync);
            if (choice == "Update Today's Appointment Status") await ConsoleManager.RunActionAsync(UpdateAppointmentStatusAsync);
            if (choice == "View 7-Day Weekly Calendar") await ConsoleManager.RunActionAsync(ShowWeeklyCalendarAsync);
            if (choice == "Self-Service Portal") await ConsoleManager.RunActionAsync(() => new DoctorMenu(_factory).ShowDoctorSelfServiceAsync(_user.DoctorId.Value));
            if (choice == "Manage Leave Requests") await ConsoleManager.RunActionAsync(() => new DoctorMenu(_factory).ShowDoctorLeaveAsync(_user.DoctorId.Value));
            if (choice == "View Notifications") await ConsoleManager.RunActionAsync(ShowMyNotificationsAsync);
        }
    }

    private async Task UpdateAppointmentStatusAsync()
    {
        var service = new AppointmentService(new AppointmentRepository(_factory));
        var apps = (await ConsoleManager.WithStatusAsync("Fetching today's appointment queue...", () => service.GetDoctorAppointmentsAsync(_user.DoctorId!.Value, DateTime.Today, DateTime.Today)))
            .Where(a => a.Status == "Booked")
            .ToList();

        ConsoleManager.Clear();
        ConsoleManager.Header("Today's Appointment Queue", "Dashboard › Status Manager › Queue");
        ConsoleManager.BackHint();
        ConsoleManager.Line();

        if (!apps.Any())
        {
            ConsoleManager.Info("No active appointments remain for today.");
            ConsoleManager.Pause();
            return;
        }

        ConsoleManager.PrintTable(
            new[] { "S.No", "Appointment No", "Patient Name", "Time", "Status" },
            apps.Select((a, i) => new[]
            {
                (i + 1).ToString(),
                a.AppointmentNumber,
                a.PatientName,
                $"{FormatTime(a.StartTime)} - {FormatTime(a.EndTime)}",
                a.Status
            }));

        var ix = InputHelper.ReadInt("Choose appointment: ", 0, apps.Count);
        if (ix == 0) return;
        var selected = apps[ix - 1];

        ConsoleManager.Clear();
        ConsoleManager.Header("Update Appointment Status", "Dashboard › Status Manager › Update");
        Console.WriteLine($"  Appointment : {selected.AppointmentNumber}");
        Console.WriteLine($"  Patient     : {selected.PatientName} ({selected.UHID})");
        Console.WriteLine($"  Time        : {FormatTime(selected.StartTime)} - {FormatTime(selected.EndTime)}");
        ConsoleManager.Line();
        Console.WriteLine("  1. Mark as Completed");
        Console.WriteLine("  2. Mark as No-Show");
        Console.WriteLine("  0. Back");
        var status = InputHelper.ReadInt("Choose status action: ", 0, 2);
        if (status == 0) return;

        if (status == 2)
        {
            if (!InputHelper.ConfirmSelection("Are you sure you want to mark this appointment as No-Show? (Y/N): "))
            {
                ConsoleManager.Info("Action cancelled.");
                ConsoleManager.Pause();
                return;
            }

            await ConsoleManager.WithStatusAsync("Updating appointment status...", () => service.MarkNoShowAsync(selected));
            ConsoleManager.Success("Appointment marked as No-Show.");
            ConsoleManager.Pause();
            return;
        }

        ConsoleManager.Clear();
        ConsoleManager.Header("Clinical Case Details", "Dashboard › Status Manager › Complete");
        Console.WriteLine($"  Appointment : {selected.AppointmentNumber}");
        Console.WriteLine($"  Visit Date  : {selected.AppointmentDate:dd-MMM-yyyy}");
        Console.WriteLine($"  Patient     : {selected.PatientName} ({selected.UHID})");
        ConsoleManager.Line();
        var diagnosis = InputHelper.ReadRequired("Primary diagnosis: ");
        var notes = InputHelper.ReadRequired("Treatment details: ");
        if (!InputHelper.ConfirmSelection("Are you sure you want to complete this appointment? (Y/N): ")) return;

        var historyId = await ConsoleManager.WithStatusAsync("Completing appointment...", () => service.CompleteAsync(selected, diagnosis, notes));

        ConsoleManager.Clear();
        ConsoleManager.Header("Record Committed", "Dashboard › Status Manager › Complete › Done");
        ConsoleManager.Success("Clinical record saved and appointment completed.");
        ConsoleManager.Line();
        Console.WriteLine($"  Appointment Number : {selected.AppointmentNumber}");
        Console.WriteLine($"  Generated Case ID  : HISTORY-{historyId:D4}");
        Console.WriteLine("  Final Status       : COMPLETED");
        ConsoleManager.Pause();
    }

    private async Task ShowWeeklyCalendarAsync()
    {
        var slotService = new SlotService(new SlotRepository(_factory));
        var slots = await ConsoleManager.WithStatusAsync("Loading weekly calendar...", () => slotService.GetWeekAsync(_user.DoctorId!.Value, DateTime.Today, DateTime.Today.AddDays(6)));
        ConsoleManager.Clear();
        ConsoleManager.Header("7-Day Weekly Calendar", "Dashboard › Weekly Calendar");
        Console.WriteLine($"  Range: {DateTime.Today:dd-MMM-yyyy} to {DateTime.Today.AddDays(6):dd-MMM-yyyy}");
        ConsoleManager.Line();

        var rows = Enumerable.Range(0, 7).Select(i =>
        {
            var date = DateTime.Today.AddDays(i);
            var daySlots = slots.Where(s => s.SlotDate.Date == date.Date).ToList();
            var booked = daySlots.Count(s => s.IsBooked);
            var status = daySlots.Count == 0 ? "OFF" : booked == daySlots.Count ? "FULL" : "OPEN";
            return new[]
            {
                (i + 1).ToString(),
                date.ToString("dd-MMM-yyyy"),
                date.ToString("dddd"),
                booked.ToString("N0"),
                daySlots.Count.ToString("N0"),
                status
            };
        });

        ConsoleManager.PrintTable(new[] { "S.No", "Date", "Day", "Booked", "Total Slots", "Status" }, rows);
        ConsoleManager.Pause();
    }

    private async Task ShowMyNotificationsAsync()
    {
        var repo = new NotificationRepository(_factory);
        var notifications = await repo.GetByDoctorIdAsync(_user.DoctorId!.Value);
        ConsoleManager.Clear();
        ConsoleManager.Header("System Notifications", "Dashboard › Notifications › System-Generated");
        ConsoleManager.Line();
        Console.WriteLine("  Notifications below are automatically logged when appointments are");
        Console.WriteLine("  booked, completed, or cancelled in this system.");
        ConsoleManager.Line();
        if (!notifications.Any())
        {
            ConsoleManager.Info("No notifications found.");
            ConsoleManager.Pause();
        }
        else
        {
            ConsoleManager.PrintPagedTable(
                new[] { "S.No", "Date/Time", "Source", "Patient UHID", "Category", "Details" },
                notifications.Select((n, i) =>
                {
                    string timeStr = n.StartTime.HasValue
                        ? DateTime.Today.Add(n.StartTime.Value).ToString("hh:mm tt")
                        : "-";
                    string details = $"{n.Message} | {n.AppointmentDate:dd-MMM-yyyy} at {timeStr}";
                    return new[]
                    {
                        (i + 1).ToString(),
                        n.SentDate?.ToString("dd-MMM-yyyy hh:mm tt") ?? "-",
                        n.NotificationType,
                        n.UHID,
                        n.Status,
                        details
                    };
                }).ToList());
        }
    }

    private async Task ShowMyProfileAsync()
    {
        var svc = new DoctorService(new DoctorRepository(_factory));
        var doctor = await svc.GetDoctorAsync(_user.DoctorId!.Value);
        if (doctor == null)
        {
            ConsoleManager.Error("Doctor profile not found.");
            return;
        }
        ConsoleManager.Clear();
        ConsoleManager.Header("My Profile", $"{_user.DisplayName} › Profile");
        ConsoleManager.Line();
        ConsoleManager.PrintMetricCards(
            ("Doctor Code", doctor.DoctorCode),
            ("Full Name", doctor.DoctorName),
            ("Department", doctor.DepartmentName),
            ("Qualification", doctor.Qualification),
            ("Experience", $"{doctor.ExperienceYears} years"),
            ("Email", doctor.Email),
            ("Phone", doctor.Phone),
            ("Profile Status", doctor.IsActive ? "ACTIVE" : "INACTIVE"));
        ConsoleManager.Line();
        ConsoleManager.Pause();
    }

    private void Logout()
    {
        if (!InputHelper.ConfirmSelection(" Are you sure you want to logout?"))
        {
            ConsoleManager.Info("Logout cancelled.");
            ConsoleManager.Pause();
            return;
        }

        ConsoleManager.Clear();
        ConsoleManager.Header("Logging Out", "Dashboard › Logout");
        ConsoleManager.Info($"Physician session closed for {_user.CodeOrUhid}.");
        ConsoleManager.Pause();
    }

    private static string FormatTime(TimeSpan time) => DateTime.Today.Add(time).ToString("hh:mm tt");
}
