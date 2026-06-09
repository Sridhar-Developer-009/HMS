using HospitalManagementSystem.AppointmentManagement.Repositories;
using HospitalManagementSystem.AppointmentManagement.Services;
using HospitalManagementSystem.Database.Connection;
using HospitalManagementSystem.DoctorManagement.Repositories;
using HospitalManagementSystem.DoctorManagement.Services;
using HospitalManagementSystem.Shared.Exceptions;
using HospitalManagementSystem.Shared.Utilities;

namespace HospitalManagementSystem.DoctorManagement.Menus;

public class DoctorMenu
{
    private readonly DoctorService _doctorService;
    private readonly SlotService _slotService;
    private readonly LeaveService _leaveService;

    public DoctorMenu(DbConnectionFactory factory)
    {
        _doctorService = new DoctorService(new DoctorRepository(factory));
        _slotService = new SlotService(new SlotRepository(factory));
        _leaveService = new LeaveService(new LeaveRepository(factory));
    }

    public async Task ShowAdminDoctorManagementAsync()
    {
        while (true)
        {
            ConsoleManager.Clear();
            ConsoleManager.Header("Doctor Management", "Dashboard › Doctor Management");
            Console.WriteLine();
            var docMgmtChoice = InputHelper.SelectFromMenu("Doctor Management:",
                "Register New Doctor Profile",
                "View Doctor Profiles",
                "Modify Doctor Profile",
                "Configure Doctor Shift & Slot Settings",
                "Back");
            if (docMgmtChoice == "Back") return;
            if (docMgmtChoice == "Register New Doctor Profile") await ConsoleManager.RunActionAsync(RegisterDoctorAsync);
            if (docMgmtChoice == "View Doctor Profiles") await ConsoleManager.RunActionAsync(ViewDoctorProfilesAsync);
            if (docMgmtChoice == "Modify Doctor Profile") await ConsoleManager.RunActionAsync(ModifyDoctorProfileAsync);
            if (docMgmtChoice == "Configure Doctor Shift & Slot Settings") await ConsoleManager.RunActionAsync(ConfigureSlotsAsync);
        }
    }

    private async Task RegisterDoctorAsync()
    {
        ConsoleManager.Clear();
        ConsoleManager.Header("Register Doctor", "Dashboard › Doctor Management › Register");
        ConsoleManager.BackHint();

        var name = InputHelper.ReadName("Doctor full name: ");
        var departments = await _doctorService.GetDepartmentsAsync();
        if (!departments.Any())
        {
            ConsoleManager.Warning("No active departments found. Add department seed data first.");
            ConsoleManager.Pause();
            return;
        }

        Console.WriteLine("  Select Department");
        ConsoleManager.PrintTable(
            new[] { "S.No", "Department ID", "Department Name" },
            departments.Select((d, i) => new[] { (i + 1).ToString(), d.DepartmentId.ToString(), d.DepartmentName }));

        var deptChoice = InputHelper.ReadInt("Choose department: ", 1, departments.Count);
        var phone = InputHelper.ReadPhone("Contact number: ");
        var email = InputHelper.ReadEmail("Email address: ");
        var qualification = InputHelper.ReadRequired("Qualification: ");
        var exp = InputHelper.ReadInt("Experience years: ", 0, 70);
        Console.WriteLine("  Set Login Credentials");
        var username = InputHelper.ReadUsername("Username: ");
        var password = InputHelper.ReadPassword("Password: ");

        if (!InputHelper.ConfirmSelection("Save this doctor profile? (Y/N): ")) return;

        var id = await _doctorService.RegisterDoctorAsync(name, departments[deptChoice - 1].DepartmentId, email, phone, qualification, exp, username, password);
        var doctor = await _doctorService.GetDoctorAsync(id);

        ConsoleManager.Clear();
        ConsoleManager.Header("Registration Success", "Dashboard › Doctor Management › Register › Done");
        ConsoleManager.Success("Doctor profile saved successfully.");
        ConsoleManager.Line();
        Console.WriteLine($"  Doctor Code : {doctor?.DoctorCode}");
        Console.WriteLine($"  Name        : {doctor?.DoctorName}");
        Console.WriteLine($"  Department  : {doctor?.DepartmentName}");
        Console.WriteLine("  Status      : ACTIVE");
        ConsoleManager.Pause();
    }

    private async Task ViewDoctorProfilesAsync()
    {
        ConsoleManager.Clear();
        ConsoleManager.Header("View Doctor Profiles", "Dashboard › Doctor Management › View");
        ConsoleManager.BackHint();

        var doctors = await _doctorService.GetDoctorsAsync();
        if (!doctors.Any())
        {
            ConsoleManager.Info("No doctor records found.");
            ConsoleManager.Pause();
            return;
        }

        ConsoleManager.PrintPagedTable(
            new[] { "S.No", "Doctor ID", "Code", "Doctor Name", "Department", "Email", "Contact", "Status" },
            doctors.Select((d, i) => new[]
            {
                (i + 1).ToString(),
                d.DoctorId.ToString(),
                d.DoctorCode,
                d.DoctorName,
                d.DepartmentName,
                d.Email,
                d.Phone,
                d.IsActive ? "ACTIVE" : "INACTIVE"
            }).ToList(),
            10);

        var ix = InputHelper.ReadInt("View doctor serial number (0 to exit): ", 0, doctors.Count);
        if (ix == 0) return;

        var doctor = doctors[ix - 1];

        Console.WriteLine();
        Console.WriteLine("  Doctor Profile (Read-Only)");
        Console.WriteLine($"  Doctor Code    : {doctor.DoctorCode}");
        Console.WriteLine($"  Full Name      : {doctor.DoctorName}");
        Console.WriteLine($"  Department     : {doctor.DepartmentName}");
        Console.WriteLine($"  Qualification  : {doctor.Qualification}");
        Console.WriteLine($"  Experience     : {doctor.ExperienceYears} years");
        Console.WriteLine($"  Contact Number : {doctor.Phone}");
        Console.WriteLine($"  Email Address  : {doctor.Email}");
        Console.WriteLine($"  Account Status : {(doctor.IsActive ? "ACTIVE" : "INACTIVE")}");
        ConsoleManager.Pause();
    }

    private async Task ModifyDoctorProfileAsync()
    {
        while (true)
        {
            ConsoleManager.Clear();
            ConsoleManager.Header("Modify Doctor Profile", "Dashboard › Doctor Management › Modify");
            ConsoleManager.BackHint();

            var doctors = await _doctorService.GetDoctorsAsync();
            if (!doctors.Any())
            {
                ConsoleManager.Info("No doctor records found.");
                ConsoleManager.Pause();
                return;
            }

            ConsoleManager.PrintPagedTable(
                new[] { "S.No", "Doctor ID", "Code", "Doctor Name", "Department", "Email", "Contact", "Status" },
                doctors.Select((d, i) => new[]
                {
                    (i + 1).ToString(),
                    d.DoctorId.ToString(),
                    d.DoctorCode,
                    d.DoctorName,
                    d.DepartmentName,
                    d.Email,
                    d.Phone,
                    d.IsActive ? "ACTIVE" : "INACTIVE"
                }).ToList(),
                10);

            var ix = InputHelper.ReadInt("Choose doctor serial number (0 to exit): ", 0, doctors.Count);
            if (ix == 0) return;

            var doctor = doctors[ix - 1];
            var dId = doctor.DoctorId;

            while (true)
            {
                ConsoleManager.Clear();
                ConsoleManager.Header("Modify Doctor Profile", "Dashboard › Doctor Management › Modify");
                ConsoleManager.BackHint();

                var current = await _doctorService.GetDoctorAsync(dId);
                if (current == null)
                {
                    ConsoleManager.Warning("Doctor record not found.");
                    ConsoleManager.Pause();
                    break;
                }

                Console.WriteLine("  Current Profile");
                Console.WriteLine($"  1. Full Name      : {current.DoctorName}");
                Console.WriteLine($"  2. Department     : {current.DepartmentName}");
                Console.WriteLine($"  3. Contact Number : {current.Phone}");
                Console.WriteLine($"  4. Email Address  : {current.Email}");
                Console.WriteLine($"  5. Account Status : {(current.IsActive ? "ACTIVE" : "INACTIVE")}");
                Console.WriteLine("  6. Deactivate Doctor Profile");
                Console.WriteLine("  7. Back");

                var choice = InputHelper.ReadInt("Choose field/action: ", 0, 7);
                if (choice == 0 || choice == 7) break;

                switch (choice)
                {
                    case 1:
                    {
                        var name = InputHelper.ReadName("Full name: ");
                        if (InputHelper.ConfirmSelection("Update full name? (Y/N): "))
                        {
                            await _doctorService.UpdateDoctorNameAsync(dId, name);
                            ConsoleManager.Success("Full name updated.");
                        }
                        break;
                    }
                    case 2:
                    {
                        var depts = await _doctorService.GetDepartmentsAsync();
                        ConsoleManager.PrintTable(
                            new[] { "S.No", "Department ID", "Department Name" },
                            depts.Select((d, i) => new[] { (i + 1).ToString(), d.DepartmentId.ToString(), d.DepartmentName }));
                        var deptChoice = InputHelper.ReadInt("Choose department: ", 1, depts.Count);
                        if (InputHelper.ConfirmSelection("Update department? (Y/N): "))
                        {
                            await _doctorService.UpdateDoctorDepartmentAsync(dId, depts[deptChoice - 1].DepartmentId);
                            ConsoleManager.Success("Department updated.");
                        }
                        break;
                    }
                    case 3:
                    {
                        var phone = InputHelper.ReadPhone("Contact number: ");
                        if (InputHelper.ConfirmSelection("Update contact number? (Y/N): "))
                        {
                            await _doctorService.UpdateDoctorPhoneAsync(dId, phone);
                            ConsoleManager.Success("Contact number updated.");
                        }
                        break;
                    }
                    case 4:
                    {
                        var email = InputHelper.ReadEmail("Email address: ");
                        if (InputHelper.ConfirmSelection("Update email address? (Y/N): "))
                        {
                            await _doctorService.UpdateDoctorEmailAsync(dId, email);
                            ConsoleManager.Success("Email address updated.");
                        }
                        break;
                    }
                    case 5:
                    {
                        if (current.IsActive)
                        {
                            ConsoleManager.Warning("Set account to INACTIVE? The doctor will not be able to log in.");
                            if (InputHelper.ConfirmSelection("Deactivate account? (Y/N): "))
                            {
                                await _doctorService.UpdateDoctorStatusAsync(dId, false);
                                ConsoleManager.Success("Account set to INACTIVE.");
                            }
                        }
                        else
                        {
                            if (InputHelper.ConfirmSelection("Reactivate account? (Y/N): "))
                            {
                                await _doctorService.UpdateDoctorStatusAsync(dId, true);
                                ConsoleManager.Success("Account set to ACTIVE.");
                            }
                        }
                        break;
                    }
                    case 6:
                    {
                        ConsoleManager.Clear();
                        ConsoleManager.Header("Deactivate Doctor", "Dashboard › Doctor Management › Modify › Deactivate");
                        ConsoleManager.Warning("Inactive doctors cannot log in and will be hidden from patient booking.");
                        if (InputHelper.ConfirmSelection("Deactivate this doctor? (Y/N): "))
                        {
                            await _doctorService.DeactivateDoctorAsync(dId);
                            ConsoleManager.Success("Doctor account deactivated.");
                        }
                        ConsoleManager.Pause();
                        break;
                    }
                }

                if (choice is >= 1 and <= 5) ConsoleManager.Pause();
            }
        }
    }

    private async Task ConfigureSlotsAsync()
    {
        ConsoleManager.Clear();
        ConsoleManager.Header("Configure Shift & Slots", "Dashboard › Doctor Management › Configure Shifts");
        ConsoleManager.BackHint();

        var activeDoctors = (await _doctorService.GetDoctorsAsync()).Where(d => d.IsActive).ToList();
        if (!activeDoctors.Any())
        {
            ConsoleManager.Warning("No active doctors are available for slot configuration.");
            ConsoleManager.Pause();
            return;
        }

        ConsoleManager.PrintPagedTable(
            new[] { "S.No", "Doctor ID", "Code", "Doctor Name", "Department", "Email", "Contact" },
            activeDoctors.Select((d, i) => new[] { (i + 1).ToString(), d.DoctorId.ToString(), d.DoctorCode, d.DoctorName, d.DepartmentName, d.Email, d.Phone }).ToList(),
            10);

        var doctorChoice = InputHelper.ReadInt("Choose doctor: ", 1, activeDoctors.Count);
        var selectedDoctor = activeDoctors[doctorChoice - 1];

        Console.WriteLine("  Time format: HH:MM AM/PM    Example: 09:00 AM");
        var start = InputHelper.ReadTime("Shift start time: ");
        var end = InputHelper.ReadTime("Shift end time: ");
        var shiftError = DateTimeValidationHelper.ValidateShiftTimes(start, end);
        if (!string.IsNullOrEmpty(shiftError))
        {
            ConsoleManager.Warning(shiftError);
            ConsoleManager.Pause();
            return;
        }

        Console.WriteLine("  Duration example: 15, 20, 30, 45, or 60 minutes.");
        var duration = InputHelper.ReadInt("Consultation duration in minutes: ", 5, 120);

        TimeSpan? breakStart = null;
        TimeSpan? breakEnd = null;
        if (InputHelper.ConfirmSelection("Add lunch/break period? (Y/N): "))
        {
            breakStart = InputHelper.ReadTime("Break start time: ");
            breakEnd = InputHelper.ReadTime("Break end time: ");
            var breakError = DateTimeValidationHelper.ValidateBreakTimes(breakStart.Value, breakEnd.Value, start, end);
            if (!string.IsNullOrEmpty(breakError))
            {
                ConsoleManager.Warning(breakError);
                ConsoleManager.Pause();
                return;
            }
        }

        if (!InputHelper.ConfirmSelection("Generate appointment slots for next 7 days? (Y/N): ")) return;

        var result = await _slotService.GenerateWithBreakAsync(selectedDoctor.DoctorId, DateTime.Today, DateTime.Today.AddDays(7), start, end, duration, breakStart, breakEnd);

        ConsoleManager.Clear();
        ConsoleManager.Header("Slot Generation Complete", "Dashboard › Doctor Management › Configure Shifts › Done");
        ConsoleManager.Success("Slot generation finished.");
        ConsoleManager.Line();
        Console.WriteLine($"  Doctor              : {selectedDoctor.DoctorCode} ({selectedDoctor.DoctorName})");
        Console.WriteLine($"  Shift Window        : {FormatTime(start)} - {FormatTime(end)}");
        Console.WriteLine($"  Lunch/Break Window  : {(breakStart.HasValue ? $"{FormatTime(breakStart.Value)} - {FormatTime(breakEnd!.Value)}" : "Not configured")}");
        Console.WriteLine($"  Slot Duration       : {duration} Minutes");
        Console.WriteLine($"  Rows Created        : {result.Created}");
        Console.WriteLine($"  Break Slots Removed : {result.BreakSlotsRemoved}");
        ConsoleManager.Pause();
    }

    public async Task ShowDoctorSelfServiceAsync(int doctorId)
    {
        ConsoleManager.Clear();
        ConsoleManager.Header("Self-Service Portal", "Dashboard › Shift Self-Service");
        Console.WriteLine();
        var selfChoice = InputHelper.SelectFromMenu("Self-Service Portal:",
            "Generate / Reconfigure Future Slot Window",
            "Back");
        if (selfChoice == "Back") return;

        Console.WriteLine("  Time format: HH:MM AM/PM    Example: 09:00 AM");
        var start = InputHelper.ReadTime("Shift start time: ");
        var end = InputHelper.ReadTime("Shift end time: ");
        var shiftError = DateTimeValidationHelper.ValidateShiftTimes(start, end);
        if (!string.IsNullOrEmpty(shiftError))
        {
            ConsoleManager.Warning(shiftError);
            ConsoleManager.Pause();
            return;
        }
        var duration = InputHelper.ReadInt("Consultation duration in minutes: ", 5, 120);
        if (!InputHelper.ConfirmSelection("Save this future slot window? (Y/N): ")) return;

        var result = await _slotService.GenerateWithBreakAsync(doctorId, DateTime.Today.AddDays(1), DateTime.Today.AddDays(7), start, end, duration, null, null);
        ConsoleManager.Success($"Generated {result.Created} future slot rows.");
        ConsoleManager.Pause();
    }

    public async Task ShowDoctorLeaveAsync(int doctorId)
    {
        while (true)
        {
            ConsoleManager.Clear();
            ConsoleManager.Header("Manage Leave Requests", "Dashboard › Leave Management");
            ConsoleManager.BackHint();
            ConsoleManager.Line();

            var leaves = await _leaveService.GetByDoctorAsync(doctorId);
            if (!leaves.Any())
            {
                ConsoleManager.Info("No leave requests found.");
            }
            else
            {
                ConsoleManager.PrintPagedTable(
                    new[] { "S.No", "Leave ID", "Start Date", "End Date", "Status", "Reason" },
                    leaves.Select((l, i) => new[]
                    {
                        (i + 1).ToString(),
                        l.LeaveId.ToString(),
                        l.StartDate.ToString("dd-MMM-yyyy"),
                        l.EndDate.ToString("dd-MMM-yyyy"),
                        l.Status,
                        l.Reason
                    }).ToList(),
                    10);
            }

            Console.WriteLine();
            var leaveChoice = InputHelper.SelectFromMenu("Leave Management:",
                "File New Leave Request",
                "Back");
            if (leaveChoice == "Back") return;
            await ConsoleManager.RunActionAsync(async () =>
            {
                Console.WriteLine("  Date format: DD-MM-YYYY    Example: 25-06-2026");
                var start = InputHelper.ReadDate("Leave start date: ");
                var end = InputHelper.ReadDate("Leave end date: ");
                var reason = InputHelper.ReadRequired("Reason: ");
                if (end < start)
                {
                    ConsoleManager.Warning("End date cannot be earlier than start date.");
                    ConsoleManager.Pause();
                    return;
                }
                if (InputHelper.ConfirmSelection("Submit leave request? (Y/N): "))
                {
                    var leaveId = await _leaveService.ApplyAsync(doctorId, start, end, reason);
                    ConsoleManager.Success($"Leave #{leaveId} submitted as PENDING.");
                    ConsoleManager.Pause();
                }
            });
        }
    }

    private static string FormatTime(TimeSpan time) => DateTime.Today.Add(time).ToString("hh:mm tt");
}
