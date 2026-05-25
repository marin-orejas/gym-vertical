![C#](https://img.shields.io/badge/C%23-239120?style=flat&logo=csharp&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework%204.8-512BD4?style=flat&logo=dotnet&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Windows%20Forms-0078D6?style=flat&logo=windows&logoColor=white)
![MySQL](https://img.shields.io/badge/MySQL-4479A1?style=flat&logo=mysql&logoColor=white)
![Google Cloud SQL](https://img.shields.io/badge/Google%20Cloud%20SQL-4285F4?style=flat&logo=googlecloud&logoColor=white)
![Visual Studio](https://img.shields.io/badge/Visual%20Studio-5C2D91?style=flat&logo=visualstudio&logoColor=white)

# gym-vertical

Windows Forms desktop application for managing a gym, built as a student project at the Faculty of Organization and Informatics (FOI). Replaces a paper and Excel based system with a database-backed app for member registration, attendance tracking, pricing, and "golden member" status assignment.

> The project documentation (wiki, requirements, use cases, screen mockups) is in Croatian, as required by the university course.

---

## Context

| | |
|---|---|
| Course | Programsko inženjerstvo (Software Engineering) |
| Year | 2023 |
| Type | Solo student project |
| Origin | GitHub Classroom |

## Features

- Member registration and management (CRUD)
- Member details view with personal data and subscription info
- Attendance tracking
- "Golden member" status assignment based on visit history
- Price management (membership tiers)
- Subscription pause with reason
- Card and cash payment handling
- Excel export of member tables
- Login and admin authentication
- Charts and basic statistics on attendance

## Architecture

Classic three-layer Windows Forms app, backed by a remote Google Cloud SQL (MySQL) database.

```
GymVertical (WinForms UI) -> Repositories -> DBLayer.dll -> Google Cloud SQL (MySQL)
```

### Project layout

| Folder | Role |
|---|---|
| `Software/GymVertical/` | Visual Studio solution |
| `Software/GymVertical/` (Frm*.cs) | Windows Forms screens (Login, Members, Insert, Details, Benefits) |
| `Software/GymVertical/Models/` | Domain model (`Member.cs`) |
| `Software/GymVertical/Repositories/` | Data access via repository pattern (`MemberRepository.cs`) |
| `Software/GymVertical/DLLs/` | External `DBLayer.dll` for low-level DB access |
| `Documentation/` | ER diagram, screen mockups, supporting images |

### Forms

| Form | Purpose |
|---|---|
| `FrmLogin` | Admin login |
| `FrmMembers` | Member list, search, Excel export |
| `FrmInsert` | Add a new member |
| `FrmDetails` | View and edit member details |
| `FrmBenefits` | Manage "golden member" status and benefits |

## Tech stack

| Layer | Technology |
|---|---|
| UI | Windows Forms (.NET Framework 4.8) |
| Language | C# |
| Data access | Repository pattern, `DBLayer.dll` |
| Database | MySQL on Google Cloud SQL |
| IDE | Visual Studio |

## Running the project

1. Clone this repository
2. Open `Software/GymVertical/GymVertical.sln` in Visual Studio (2019 or newer)
3. Configure the database connection in `App.config`
4. Build and run the `GymVertical` project

A MySQL database (local or Google Cloud SQL) is required for the app to work, with the schema matching the ER diagram in `Documentation/`.

## Documentation

The full project documentation is on the GitHub Wiki:

- [Zadaća 1 — Functional and non-functional requirements](../../wiki/Zadaća-1---Sustav-upravljanja-teretanom-Gym-vertical)
- [Zadaća 2 — Design specification (use cases, sequence and class diagrams, data model)](../../wiki/Zadaća-2---Sustav-upravljanja-teretanom-Gym-vertical)

Supporting diagrams and mockups are in the [`Documentation/`](./Documentation/) folder.

Original assignment specification: [`Korisnički zahtjevi - Teretana.pdf`](./Korisnički%20zahtjevi%20-%20Teretana.pdf).
