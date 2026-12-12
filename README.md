# Contact Management System

A desktop contact manager built with **F#** and **Windows Forms** for the PL-3 course project.
Users can add, search, edit, and delete contacts through a GUI. The logic is written in a functional style: immutable data, pure functions, pattern matching.

## Features

| Feature         | Description                                       |
| --------------- | ------------------------------------------------- |
| Add contact     | Name, phone number, email, with validation        |
| Search by name  | Case-insensitive, partial match                   |
| Search by phone | Partial match; phone formatting is ignored        |
| Edit contact    | Update any field, re-validated                    |
| Delete contact  | Remove the selected contact (with confirmation)   |
| Persistence     | Contacts are saved to and loaded from a JSON file |

## Tech stack

- F# on .NET (`net10.0-windows`)
- Windows Forms (GUI)
- `Map<int, Contact>` and F# records for data storage
- Git / GitHub for collaboration

## Prerequisites

| Tool              | Version                                                                       | Check              |
| ----------------- | ----------------------------------------------------------------------------- | ------------------ |
| Windows           | 10 / 11 (required for Windows Forms)                                          |                    |
| .NET SDK          | 10.x (includes F#)                                                            | `dotnet --version` |
| Git               | any recent                                                                    | `git --version`    |
| Editor (optional) | Visual Studio 2022+ (".NET desktop development" workload) or VS Code + Ionide |                    |

## Getting started

```bash
git clone <REPO_URL>
cd <REPO_FOLDER>/src/ContactManager
dotnet build
dotnet run
```

The main window opens with the contact list.

## Project structure

```
.
├── README.md
├── CONTRIBUTING.md
├── .gitignore
└── src/
    └── ContactManager/
        ├── ContactManager.fsproj
        ├── Models.fs          # Contact record, ContactBook type, nextId
        ├── Validation.fs      # name / phone / email checks
        ├── AddContact.fs      # add logic
        ├── SearchByName.fs    # search by name
        ├── SearchByPhone.fs   # search by phone
        ├── EditContact.fs     # edit logic
        ├── DeleteContact.fs   # delete logic
        ├── Storage.fs         # save / load JSON
        ├── MainForm.fs        # Windows Forms UI
        └── Program.fs         # entry point
```

> **F# note:** file order in `ContactManager.fsproj` is the compile order. A file can only use files listed above it. New modules go between `Models.fs` and `MainForm.fs`.

## Design

- **Data:** `Contact` is an immutable record. The whole address book is a `Map<int, Contact>` keyed by `Id`.
- **Logic:** every operation is a pure function that takes the current book and returns a new one (or an error message). Nothing is mutated.
- **UI:** `MainForm.fs` holds the current book, calls the pure functions from button handlers, then refreshes the list.

Function contracts:

```fsharp
AddContact.add         : name:string -> phone:string -> email:string -> ContactBook -> Result<ContactBook, string>
EditContact.edit       : id:int -> name:string -> phone:string -> email:string -> ContactBook -> Result<ContactBook, string>
DeleteContact.delete   : id:int -> ContactBook -> Result<ContactBook, string>
SearchByName.search    : query:string -> ContactBook -> Contact list
SearchByPhone.searchByPhone : query:string -> ContactBook -> Contact list
```

## Functional programming concepts used

- Immutable data (records, `Map`)
- First-class functions and higher-order functions (`Map.filter`, `List.map`, lambdas)
- Pattern matching (`match ... with`)
- `Result` type for error handling
- Pipelines (`|>`)

## Team

| Member             | Responsibility                                                                       |
| ------------------ | ------------------------------------------------------------------------------------ |
| @NadaAhmed159      | Skeleton, `Models.fs` ,`Validation.fs`, `Program.fs`, integration, README, PR review |
| @Bo4o0o            | `AddContact.fs`,`Storage.fs`                                                         |
| @YaraHossam1       | `SearchByName.fs`                                                                    |
| @amr-salah-shaheen | `SearchByPhone.fs`                                                                   |
| @Adhvm1            | `EditContact.fs`                                                                     |
| @hania505          | `DeleteContact.fs`                                                                   |
| @mikasa-ackernnan  | `MainForm.fs` (GUI)                                                                  |

## Contributing workflow

1. Never push directly to `main`.
2. Create a branch: `git checkout -b feature/<short-name>`
3. Commit small and often with clear messages: `feat: add search by phone`
4. Sync before pushing: `git pull --rebase origin main`
5. Push and open a Pull Request that references its issue (`Closes #<n>`).
6. Another member reviews, then it is merged into `main`.

Commit prefixes: `feat`, `fix`, `docs`, `refactor`, `test`, `chore`.

## Course info

- Course: PL-3
- Project: #8 Contact Management System
- Language: F# (.NET), Windows Forms
