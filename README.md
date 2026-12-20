# LearnSharp

**A Windows desktop app that teaches C# step by step with interactive slides, quizzes, XP and progress charts.**

Students learn with slides, take a quiz for every lesson, earn XP, levels, streaks and badges, and follow
their progress on a dashboard. An administrator works in a separate Admin console: manages lessons, slides,
questions, categories and users, reads the activity log and creates reports (Excel and PDF).

Course project for **Visual Programming**. Author: **SIDI MOHAMED SAGHIR**

![Student dashboard](docs/screenshots/03-student-dashboard.png)

---

## Contents

1. [Features](#features)
2. [Screenshots](#screenshots)
3. [Tech stack](#tech-stack)
4. [How to build and run](#how-to-build-and-run)
5. [First start and where data is stored](#first-start-and-where-data-is-stored)
6. [How to run the security tests](#how-to-run-the-security-tests)
7. [Project structure](#project-structure)
8. [Database diagram](#database-diagram)
9. [Course requirements checklist](#course-requirements-checklist)

---

## Features

**For students**
- **Home dashboard** – stat cards, course-completion ring, scores-over-time line chart, average per category, *Continue learning* card, recent activity.
- **Learn** – course map with category cards, progress rings and a lesson path (locked / available / completed).
- **Slide player** – 5–7 slides per lesson, slide animation, ←/→ keys, code slides with syntax colors and *Copy code*, interactive *Check* slides with instant feedback.
- **Quiz** – one question at a time, option cards, countdown, must answer before *Next*, result ring, review of every answer, *Retry*.
- **My Progress** – date and category filters, line chart, grid with colored score badges, Excel export.
- **Gamification** – XP, levels, daily streak and 8 badges.
- **Settings** – light / dark theme, compact sidebar, change password, data folder.

**For administrators** (separate window with its own accent color)
- **Overview** – totals, average per category, attempts per day, recent activity.
- **Lessons & Slides** – lesson CRUD plus a slide editor (new, save, delete, move up/down) with live preview.
- **Questions** – per lesson, 4 options, correct answer chosen with RadioButtons.
- **Categories** – CRUD; a category that still has lessons can not be deleted (friendly message).
- **Users** – add user, change role, activate / deactivate, unlock, reset password, delete (type the username to confirm).
- **Reports** – date range, 4 charts, top students, hardest lessons, **Export to Excel**, **Print / Save as PDF**.
- **Activity log** – who did what and when, with filters.

**Security**
- No default password: the first start creates the administrator account.
- Passwords stored as **PBKDF2** (HMAC-SHA256, 100,000 iterations) with a random salt per user.
- Parameterized SQL everywhere (no SQL injection).
- Account lock-out after 5 wrong passwords, automatic logout after 15 minutes without activity.
- Role-based access checked again on every admin page; the last admin can not be removed.
- 60 automated security checks (see [How to run the security tests](#how-to-run-the-security-tests)).

**Built-in course** – 5 categories, 10 lessons, 68 slides, 40 quiz questions:

| Category | Lessons |
|----------|---------|
| C# Basics | Variables & Data Types · Input/Output & Operators |
| Control Flow | if/else & switch · Loops |
| Object-Oriented Programming | Classes & Objects · Inheritance & Polymorphism |
| Collections | Arrays · List&lt;T&gt; & Dictionary |
| Exception Handling | try/catch/finally · Custom Exceptions |

**Keyboard shortcuts:** Ctrl+F search · Ctrl+S save (admin pages) · Ctrl+T theme · Ctrl+B sidebar ·
←/→ slides · Esc closes dialogs · F1 list of shortcuts.

---

## Screenshots

The screenshots use demo accounts on a temporary database.

| Login | First-run setup |
|-------|-----------------|
| ![Login](docs/screenshots/01-login.png) | ![First-run setup](docs/screenshots/02-first-run-setup.png) |

**Student dashboard**

![Student dashboard](docs/screenshots/03-student-dashboard.png)

**Slide player**

![Slide player](docs/screenshots/04-slide-player.png)

**Quiz**

![Quiz](docs/screenshots/05-quiz.png)

**Admin dashboard**

![Admin dashboard](docs/screenshots/06-admin-dashboard.png)

**Reports**

![Reports](docs/screenshots/07-reports.png)

---

## Tech stack

| Part | Technology |
|------|------------|
| Language / runtime | C#, .NET 10 (LTS), `net10.0-windows` |
| User interface | Windows Forms, every form designer-compatible (`XxxForm.cs` + `XxxForm.Designer.cs`) |
| Database | SQLite through `Microsoft.Data.Sqlite` 10.0.16 (plain ADO.NET, parameterized queries) |
| Excel export | `ClosedXML` 0.105.1 |
| Print / PDF | `PrintDocument` + `PrintPreviewDialog` (print to *Microsoft Print to PDF*) |
| Charts and controls | 19 custom controls drawn with GDI+ (no chart package) |
| IDE | Visual Studio 2026 with the **.NET desktop development** workload |

No Entity Framework, no dependency injection, no async/await: the code is kept simple on purpose.

---

## How to build and run

**Requirements:** Windows 10 or 11 and the .NET 10 SDK (or Visual Studio 2026 with the
*.NET desktop development* workload).

**Visual Studio**
1. Open `LearnSharp.sln`.
2. Build once (**Ctrl+Shift+B**). NuGet packages are restored automatically. The Designer needs the
   compiled custom controls, so build **before** opening a form in the Designer.
3. Press **F5**.

**Command line** (from the solution folder)
```
dotnet build LearnSharp.sln
dotnet run --project LearnSharp
```

**Ready-to-run Release build**
```
dotnet publish LearnSharp -c Release -r win-x64 --self-contained false -o Publish\LearnSharp-1.0
```
Start `Publish\LearnSharp-1.0\LearnSharp.exe`. It needs the .NET 10 desktop runtime.

Note: `dotnet build` can not overwrite `LearnSharp.exe` while the app is open, so close the app first.

---

## First start and where data is stored

**There are no built-in accounts and no default password.**

1. **First-run setup.** On the very first start the app asks you to create the administrator account
   (password: at least 8 characters with a letter and a digit, and not a well-known password such as `admin123`).
2. **Sign in** with that account to open the Admin console.
3. **Students** create their own account with *Create an account* on the login screen
   (new accounts are always students).
4. **More users** (for example a second admin) are added in *Admin console ▸ Users ▸ Add user*.

The data is stored in `%LocalAppData%\LearnSharp\`:

| File | Content |
|------|---------|
| `learnsharp.db` | the SQLite database (8 tables), created automatically with the built-in course |
| `settings.ini` | light/dark theme, compact sidebar, remembered username (never a password) |

**Start again from zero:** close the app and delete the folder `%LocalAppData%\LearnSharp`.
On the next start the database is created again and the first-run setup appears.

---

## How to run the security tests

`LearnSharp.SecurityTests` is a console project in the same solution. It references the real `LearnSharp`
project, so it attacks the **real** `AuthService`, repositories and forms. It never touches your data: it
creates a fresh database in a temporary folder and deletes that folder when it is finished.

```
dotnet run --project LearnSharp.SecurityTests
```

In Visual Studio: right-click `LearnSharp.SecurityTests` ▸ *Set as Startup Project*, then **Ctrl+F5**.

It prints one PASS/FAIL line per check (60 checks) and the totals. Exit code `0` = every check passed.

| # | Group | What is checked |
|---|-------|-----------------|
| 1 | Login injection | `' OR '1'='1`, `admin'--`, `' OR 1=1 --`, `x' UNION SELECT * FROM Users--` (and more) as username and as password → login fails |
| 2 | Stored injection | Register / add category / add lesson / search with `Robert'); DROP TABLE Users;--` → stored literally, all 8 tables still exist |
| 3 | Search injection | Lesson search with `%' OR 1=1 --`, `%` and `_` → no extra rows |
| 4 | Lock-out | 5 wrong passwords → locked; correct password during the lock → refused; after the lock time → works |
| 5 | Username enumeration | Unknown username and wrong password → identical message and similar answer time |
| 6 | Password storage | Stored as `pbkdf2$100000$…`, never as plain text; same password → different hashes; an old SHA-256 hash is upgraded at login |
| 7 | Role-based access | Self-registered accounts are Students; a student session can not open any admin page |
| 8 | Admin protection | Nobody can demote / deactivate / delete themselves or the last active admin |
| 9 | Admin password policy | `admin123`, `password`, `12345678` (and more) are rejected for admin accounts |

---

## Project structure

```
LearnSharp.sln
LearnSharp/
  Program.cs     entry point, global error handlers, first-run setup, Login -> Student / Admin window
  Models/        BaseEntity (abstract) + User, Category, Lesson, LessonSlide, Question,
                 QuizAttempt, ActivityLogEntry, Badge
  Data/          Database (connection, tables, upgrade, built-in course), SeedData / SlideSeedData,
                 IRepository<T>, 8 repositories, DatabaseException
  Services/      AuthService, Session, Validator, ExportService, ActivityLogger, GamificationService,
                 LearningPathService, AppSettings, AppPaths, IdleMonitor, AccessGuard, UserRules
  Theme/         Theme (colors, fonts, spacing), ThemeManager (applies the theme), AppIcon
  Controls/      the custom controls and the 3 charts (BarChartControl, LineChartControl, DonutChartControl)
  Forms/         FirstRunSetupForm, LoginForm, ShellForm + StudentShellForm + AdminShellForm,
                 PageForm (base of all pages), the student and admin pages, ConfirmDialog, AddUserDialog
LearnSharp.SecurityTests/
  Program.cs         creates a temporary database, runs the tests, deletes it again
  SecurityTests.cs   the 9 groups of attacks (60 checks)
  TestReport.cs      collects the results and prints the PASS/FAIL table
docs/screenshots/    the pictures used in this README
```

**Layers:** Forms → Services / Repositories → SQLite. Forms never contain SQL; they call a repository or a service.

---

## Database diagram

SQLite, 8 tables, `PRAGMA foreign_keys = ON`.

```mermaid
erDiagram
    Categories ||--o{ Lessons : "has"
    Lessons ||--o{ LessonSlides : "has (cascade)"
    Lessons ||--o{ Questions : "has (cascade)"
    Lessons ||--o{ QuizAttempts : "is taken in (cascade)"
    Users ||--o{ QuizAttempts : "takes (cascade)"
    Users ||--o{ UserBadges : "earns (cascade)"
    Users |o--o{ ActivityLog : "does (set null)"

    Users {
        int Id PK
        text Username UK
        text PasswordHash
        text Salt
        text FullName
        text Role "Admin or Student"
        int IsActive
        text CreatedAt
        int Xp
        int StreakDays
        text LastActiveDate
        int FailedAttempts
        text LockedUntil
    }
    Categories {
        int Id PK
        text Name UK
        text Description
    }
    Lessons {
        int Id PK
        int CategoryId FK
        text Title
        text Content
        text CodeExample
        text Difficulty
        int OrderNo
    }
    LessonSlides {
        int Id PK
        int LessonId FK
        int OrderNo
        text SlideType
        text Title
        text Body
        text CodeExample
        text CheckQuestion
        text CheckAnswer
    }
    Questions {
        int Id PK
        int LessonId FK
        text QuestionText
        text OptionA
        text OptionB
        text OptionC
        text OptionD
        text CorrectOption "A to D"
    }
    QuizAttempts {
        int Id PK
        int UserId FK
        int LessonId FK
        int Score
        int Total
        text AttemptDate
    }
    UserBadges {
        int Id PK
        int UserId FK
        text BadgeCode
        text EarnedAt
    }
    ActivityLog {
        int Id PK
        int UserId FK
        text Action
        text Details
        text CreatedAt
    }
```

- **Categories → Lessons** has no cascade: a category that still has lessons can not be deleted.
- Deleting a **lesson** also deletes its slides, questions and quiz attempts (`ON DELETE CASCADE`).
- Deleting a **user** deletes their attempts and badges, but the activity log rows stay with `UserId = NULL` (`ON DELETE SET NULL`).

---

## Course requirements checklist

- [x] **Windows Forms, designer-compatible** – every form and page is `XxxForm.cs` + `XxxForm.Designer.cs` in `Forms/`
- [x] **Many different controls** – TextBox, CheckBox, RadioButton, LinkLabel, Button, Label, MenuStrip, StatusStrip, Panel, FlowLayoutPanel, TableLayoutPanel, RichTextBox, DataGridView, DateTimePicker, ComboBox, NumericUpDown, ToolTip, Timer, SaveFileDialog, PrintPreviewDialog
- [x] **Custom controls (GDI+)** – 19 controls in `Controls/`, for example `RoundedButton`, `StatCard`, `CircularProgress`, and abstract `ChartBase` → `BarChartControl`, `LineChartControl`, `DonutChartControl`
- [x] **Visual inheritance** – `ShellForm` → `StudentShellForm`, `AdminShellForm`; `PageForm` → `AdminPageForm` → admin pages
- [x] **Relational database** – SQLite, 8 tables, foreign keys, `ON DELETE CASCADE` / `SET NULL` (`Data/Database.cs`)
- [x] **CRUD** – lessons, slides, questions, categories and users (admin pages)
- [x] **Parameterized SQL** – every repository in `Data/` uses `@parameters`
- [x] **Login and secure passwords** – `Services/AuthService.cs` (PBKDF2 + salt, lock-out, first-run setup)
- [x] **Role-based access** – different windows for students and admins (`Program.cs`) + `Services/AccessGuard.cs` on every admin page
- [x] **Validation** – `Services/Validator.cs`, `Validate()` in every model, inline error messages
- [x] **Error handling** – `try/catch` in every repository → `DatabaseException`; global handlers in `Program.cs`
- [x] **Reports and charts** – `Forms/ReportsForm` with bar, line and donut charts, top students, hardest lessons
- [x] **Export to Excel** – `Services/ExportService.ExportToExcel` (ClosedXML, formatted header)
- [x] **Print / PDF** – `Services/ExportService.ShowPrintPreview` (`PrintDocument` + `PrintPreviewDialog`)
- [x] **OOP: abstraction** – `abstract class BaseEntity`, `interface IRepository<T>`, abstract `ChartBase`
- [x] **OOP: inheritance** – models inherit `BaseEntity`, repositories implement `IRepository<T>`, controls inherit `Control`
- [x] **OOP: polymorphism** – `Validate()` and `ToString()` overrides, `OnPaint` overrides, `ShellForm.CreatePage` overridden by each window
- [x] **OOP: encapsulation** – private fields with checked properties (`Question.CorrectOption` accepts only A–D), read-only `Session.CurrentUser`, private hashing in `AuthService`
- [x] **Security tests** – `LearnSharp.SecurityTests`, 60 checks, all passing
