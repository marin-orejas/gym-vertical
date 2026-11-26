# Gym Vertical

![Status: archived](https://img.shields.io/badge/status-archived-6e7781?style=flat-square)
[![License](https://img.shields.io/github/license/marin-orejas/gym-vertical?style=flat-square)](LICENSE)

Desktop app for gym members in C# and Windows Forms, with a repository layer over Microsoft SQL Server.
I built it alone for the Software Engineering course at FOI in 2023, so it runs only against the faculty database.

```mermaid
flowchart LR
    Forms["5 Windows Forms"] --> Repository["MemberRepository"]
    Repository --> DBLayer["DBLayer.dll from the course"]
    DBLayer --> Database[("SQL Server, MembersCard table")]
```

## Highlights

- 5 forms cover login, the member list, new members, member details and benefits.
- `MemberRepository` holds all 6 SQL queries, so no form talks to the database directly.
- A golden member gets 1 of 3 benefits, stored in the `MembersCard` table.
- 2 course assignments in `docs/` specify 10 functional requirements, use cases, UML diagrams and the data model.

## App

The app opens with a login form for a single administrator account.

| Form | What it does |
|---|---|
| `FrmLogin` | Checks the administrator name and password |
| `FrmMembers` | Lists all members, finds a member by first name, deletes a member |
| `FrmInsert` | Adds a member with personal data, status and benefit |
| `FrmDetails` | Shows a member's details and sets the golden member status |
| `FrmBenefits` | Gives a golden member a benefit |

## Data

All data sits in a single table, `MembersCard`.
`DBLayer.dll` from the course opens the connection to the faculty's SQL Server.

| Column | Contents |
|---|---|
| `BrojKartice` | Card number, the member's ID |
| `Ime`, `Prezime` | First and last name |
| `MjestoStanovanja` | Town |
| `BrojMobitela` | Phone number |
| `StatusZlatniClan` | Golden member status, `DA` or `NE` |
| `Pogodnost` | Benefit of a golden member |

## Tech stack

| Layer | Tools |
|---|---|
| Database | Microsoft SQL Server |
| Data access | ADO.NET, `DBLayer.dll` |
| Desktop | C#, Windows Forms, .NET Framework 4.8 |

## Project structure

The course asked for the documentation in Croatian.
The requirements describe more than the app does, such as Excel export and card payments.

| Folder | Contents |
|---|---|
| [`Software/GymVertical/`](Software/GymVertical/) | Visual Studio solution with the forms, the model and the repository |
| [`docs/`](docs/) | Requirements, design with UML diagrams and the data model, the course brief |
| [`docs/images/`](docs/images/) | Screen sketches and diagrams |

## License

MIT, see [LICENSE](LICENSE).
