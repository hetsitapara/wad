# UniVolunteer (ASP.NET Core MVC + EF Core)

A simple university-level project demonstrating a role-based volunteering platform:

- Super Admin → manage NGOs, events, and reports
- NGO Admin → manage their events, volunteers, attendance
- Volunteer → browse/register events, see calendar, download certificates

## Prerequisites

- .NET SDK 6.x (we target net6.0 here on macOS)

## Setup

1. Restore and build
```
cd "UniVolunteer.Web"
dotnet restore
dotnet build
```
2. Apply database migrations
```
dotnet ef database update
```
3. Run
```
dotnet run
```

Default login seeded:

- Email: admin@univolunteer.local
- Password: Admin@12345

## Features

- Role hierarchy: SuperAdmin, NgoAdmin, Volunteer (ASP.NET Identity)
- EF Core with SQLite
- Events with capacity and waitlist
- Attendance tracking entity
- Admin dashboards with Chart.js visualizations
- Calendar view via FullCalendar
- PDF certificate generation via PdfSharpCore

## Notes

- For simplicity, NGO selection is numeric in Event create/edi
t. In practice add dropdowns.
- Add proper policies, validations, and error handling as needed for production.
