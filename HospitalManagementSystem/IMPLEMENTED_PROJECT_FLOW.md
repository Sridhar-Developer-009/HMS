# Hospital Management System - Implemented Flow

This document captures the current working console implementation flow and aligns it with the original requirement analysis document. The current version is the working baseline and should be preserved before adding future roles/modules.

## Current Implemented Scope

- Role-based console login for Admin, Doctor, and Patient.
- Patient self-registration with UHID generation through the existing database flow.
- Admin doctor management, doctor profile updates, deactivation, and slot generation.
- Doctor shift configuration with start time, end time, slot duration, and optional break/lunch exclusion.
- Patient appointment booking by department, doctor, date, and slot.
- Patient booking management: view active bookings, cancel booking, and basic reschedule using cancel plus new booking.
- Doctor daily queue management: mark appointment Completed or No-Show.
- Doctor weekly calendar view.
- Doctor leave request handling.
- Admin appointment oversight: all appointments, search by appointment number, filter by date, filter by status, declare holiday.
- Notification log viewing and test notification log creation.
- Admin reports using existing stored procedure-backed report service.
- Spectre.Console based UI: splash screen, headers, metric cards, tables, pagination, validation guidance, and friendly error messages.

## Roles In Current Version

### Admin

Admin is the system controller for hospital operations.

Flow:
1. Open HMS console.
2. Select System Administrator.
3. Login with Admin credentials.
4. View Admin Dashboard metrics:
   - Active Departments
   - Total Active Doctors
   - Registered Patients
   - Booked Appointments
   - Completed Appointments
   - Cancelled Appointments
   - No-Show Appointments
5. Navigate to:
   - Doctor Management
   - Patient Management
   - Appointment Management
   - Notification Management
   - Operational Reports
6. Logout to main menu.

Admin responsibilities implemented:
- Register doctors.
- View/modify doctors.
- Deactivate doctor profiles.
- Configure doctor shift and slots.
- View patient records.
- Monitor appointments.
- Declare hospital holiday.
- View/test notification logs.
- Generate operational reports.

### Doctor

Doctor manages daily clinical workflow.

Flow:
1. Open HMS console.
2. Select Medical Doctor.
3. Login with Doctor credentials.
4. View Doctor Dashboard metrics:
   - Doctor Code
   - Doctor Name
   - Department
   - Today's Appointments
   - Completed Today
   - No-Shows Today
   - Active Status
5. Navigate to:
   - Update Today's Appointment Status
   - View 7-Day Weekly Calendar
   - Self-Service Portal
   - Manage Leave Requests
6. Logout to main menu.

Doctor responsibilities implemented:
- View today's booked appointments.
- Mark appointment as Completed.
- Mark appointment as No-Show.
- Add diagnosis and treatment notes on completion.
- View weekly slot calendar.
- Generate/reconfigure own future slot window.
- Apply for leave.

### Patient

Patient is the online appointment booking user.

Flow:
1. Open HMS console.
2. Select Patient.
3. Choose:
   - Login to existing account
   - Register new patient account
4. After login, view Patient Dashboard metrics:
   - UHID
   - Patient Name
   - Upcoming Bookings
   - Past Completed Visits
   - Account Status
5. Navigate to:
   - Book an Appointment
   - Manage My Scheduled Appointments
   - View Medical History
   - View My Patient Profile
6. Logout to main menu.

Patient responsibilities implemented:
- Self-register.
- Login.
- Select department.
- Select doctor.
- Select date.
- Select available slot.
- Enter reason for visit.
- Confirm booking.
- View active bookings.
- Cancel booking.
- Reschedule by cancelling old booking and booking a new slot.
- View medical history.
- View profile summary.

## Appointment Booking Flow

Patient happy path:
1. Patient logs in.
2. Selects Book an Appointment.
3. Selects department.
4. Selects doctor from active doctors in that department.
5. Enters appointment date.
6. System fetches available slots from database.
7. If no slots exist, standard slots may be generated for the selected date.
8. Patient selects available slot.
9. Patient enters reason for visit.
10. System shows confirmation summary.
11. Patient confirms.
12. Existing booking stored procedure creates appointment.
13. Appointment number is shown to patient.

Important behavior:
- Slot booking still uses the existing database/stored procedure logic.
- Final availability check remains database-backed.
- Cancellation uses the existing cancellation business rule.
- Reschedule is implemented safely as cancellation plus fresh booking because original appointment-ID versioned reschedule is not available in the current DB package.

## Appointment Status Lifecycle

Current statuses aligned with implementation:

- Booked: appointment is active/upcoming.
- Completed: doctor has closed consultation with diagnosis and notes.
- Cancelled: appointment cancelled and slot released through existing DB flow.
- NoShow: doctor marks patient absent.

Planned statuses from requirement document but not fully implemented:

- Rescheduled: current version does not retain original appointment ID with version suffix.
- Pending Confirmation: tele-consultation flow is future scope.

## Admin Appointment Management Flow

Admin appointment oversight menu:

1. View All Appointments
   - Shows latest appointment records from `vw_AppointmentSummary`.
   - Includes appointment number, patient, doctor, department, date, AM/PM time, booking timestamp if present, and status.

2. Search Appointment by Appointment Number
   - Admin enters appointment number.
   - System searches DB view.

3. View Appointments by Date
   - Admin enters date.
   - System filters appointments by appointment date.

4. View Appointments by Status
   - Admin chooses Booked, Completed, Cancelled, or NoShow.
   - System filters appointments by status.

5. Declare Hospital Holiday
   - Admin enters holiday date, name, and reason.
   - System attempts to save into the existing holiday table shape.

0. Back

## Doctor Shift And Slot Flow

Admin flow:
1. Admin opens Doctor Management.
2. Selects Configure Doctor Shift, Break & Slot Duration.
3. Selects active doctor.
4. Enters shift start time.
5. Enters shift end time.
6. Enters slot duration.
7. Optionally enters break/lunch window.
8. Confirms slot generation.
9. System generates slots through existing DB stored procedure.
10. System removes unbooked slots overlapping the break/lunch window.

Current implementation supports:
- Editable start time.
- Editable end time.
- Editable slot duration.
- Optional lunch/break exclusion.

Not fully implemented from original requirement:
- Working day checkbox-style selection.
- Existing appointment conflict review if shift changes affect future appointments.

## Notification Flow

Current implementation:
- Notification logs are stored in database.
- Admin can view recent notification logs.
- Admin can create a test notification log.
- Booking/appointment event hooks exist in code.

Future enhancement:
- Real email/SMS delivery.
- Reminder scheduler.
- Delivery retry/queue service.

## Report Flow

Admin report menu:
1. Appointment Summary Report.
2. Doctor Availability & Utilisation Report.
3. Patient No-Show Analytics Report.

Current implementation:
- Uses stored procedures from existing SQL package.
- Accepts historical date input.
- Exports report output to text file.
- Shows paginated preview.

Future enhancement:
- Revenue report.
- Advanced filters by doctor, department, appointment type.
- Queued report generation for very large datasets.

## Navigation And Input Flow

Current UI behavior:
- Startup splash screen.
- Role-based root menu.
- Every screen has header and navigation hint.
- Input prompts show format and example.
- Invalid input stays on the same prompt.
- `0` returns to previous screen where supported.
- Confirmation prompts use Y/N.
- Tables use Spectre.Console table rendering.
- Large lists use pagination.

## Future Enhancements To Keep Out Of Current Scope

These are valid future items from the requirement document, but they are not part of the current working scope:

- Receptionist role.
- Walk-in booking.
- Tele-consultation.
- Payment/revenue module.
- Real email/SMS delivery.
- OTP and forgot password.
- Account activation links.
- Browser/mobile deployment.
- Backup/recovery automation.
- High-availability infrastructure.

## Current Baseline Preservation Note

The current console project is a working DB-connected baseline. Before adding large future modules, preserve this version. Recommended checkpoint:

```bash
dotnet restore
dotnet build --no-restore
```

If `bin` is locked by a running app, use:

```bash
dotnet build --no-restore -o .build-check
```

Do not redesign the database or replace repository/stored procedure logic unless the SQL package is intentionally updated.
