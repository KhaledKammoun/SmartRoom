# SmartRoom

![C#](https://img.shields.io/badge/C%23-Windows%20Forms-239120)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4)
![Entity Framework](https://img.shields.io/badge/Entity%20Framework-6%20Code%20First-blue)
![SQL Server](https://img.shields.io/badge/SQL%20Server-Express-CC2927)

SmartRoom is a desktop application for managing teaching spaces and coordinating room reservations. It brings room, equipment, teacher, student group, and scheduling information together in one place.

## Features

- Manage lecture rooms, laboratories, equipment, teachers, departments, and student groups.
- Create, update, and cancel reservations according to the user's role.
- Check room capacity and availability, and detect scheduling conflicts for rooms, teachers, and student groups.
- Search for available rooms by date, time, capacity, and equipment.
- Suggest suitable alternatives when a requested room is unavailable, including the next available time slot.
- Create weekly recurring reservations, with all requested occurrences validated before they are saved.
- View weekly schedules by room or teacher.
- Review dashboard statistics and export the dashboard or weekly schedule to PDF.

## Technology

- C# and Windows Forms
- .NET Framework 4.7.2
- Entity Framework 6 (Code First)
- SQL Server Express

## Architecture

The solution is organized into four projects:

| Project              | Responsibility                                                                 |
| -------------------- | ------------------------------------------------------------------------------ |
| `SmartRoom.Domain`   | Domain entities, enumerations, and password hashing                            |
| `SmartRoom.Data`     | Entity Framework context, model configuration, repositories, and unit of work  |
| `SmartRoom.Services` | Application services, validation, reservation rules, and scheduling operations |
| `SmartRoom.WinForms` | Desktop interface and PDF export                                               |

The data, service, and user-interface concerns are separated so that reservation rules are handled outside the forms. Entity Framework Code First configures the SQL Server database from the domain model.

## Run locally

### Requirements

- Windows
- Visual Studio 2022 with the **.NET desktop development** workload
- SQL Server Express, with the `SQLEXPRESS` instance running

### Setup

1. Clone the repository:

   ```bash
   git clone https://github.com/KhaledKammoun/SmartRoom.git
   ```

2. Open `SmartRoom.sln` in Visual Studio and restore the NuGet packages if prompted.
3. Check the `SmartRoomContext` connection string in `SmartRoom.WinForms/App.config`. The default points to `.\SQLEXPRESS` and uses Windows Authentication. Update the server value if your SQL Server instance has a different name.
4. Build the solution, then run the `SmartRoom.WinForms` project.

On startup, the application initializes `SmartRoomDb` and inserts sample records when the database is first created.

### Demo accounts

| Role          | Email                     | Password      |
| ------------- | ------------------------- | ------------- |
| Administrator | `admin@isims.tn`          | `Admin@123`   |
| Teacher       | `amine.bensalem@isims.tn` | `Teacher@123` |
| Teacher       | `nour.trabelsi@isims.tn`  | `Teacher@123` |
| Teacher       | `yassine.jlassi@isims.tn` | `Teacher@123` |
| Teacher       | `sarra.gharbi@isims.tn`   | `Teacher@123` |

These credentials are for local evaluation only. Do not use the seeded accounts or default passwords in a deployed environment.

## Data and deployment notes

- The database initializer seeds sample rooms, users, groups, equipment, and reservations. It uses `DropCreateDatabaseIfModelChanges`, which recreates the database if the Entity Framework model changes. Do not use a database containing data you need to preserve when changing the model.
- Passwords in the current implementation are hashed with SHA-256. Before deploying the application for real users, replace this with a password-specific hashing algorithm and review the application's authentication and database configuration.

## Repository layout

```text
SmartRoom/
├── SmartRoom.sln
├── SmartRoom.Domain/
├── SmartRoom.Data/
├── SmartRoom.Services/
└── SmartRoom.WinForms/
```
