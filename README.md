[README.md](https://github.com/user-attachments/files/35751924/README.md)
# Partner Portal

An ASP.NET Core MVC application for training partners to manage their learner records and shared documents through a partner-specific dashboard.

The application uses ASP.NET Core Identity for user accounts, Entity Framework Core for data access, and SQL Server for persistence.

## Features

### Account management
- Partner registration using an email address and password.
- New registrations create an associated partner record.
- Login and logout using ASP.NET Core Identity.
- Authenticated access to the partner dashboard.

### Partner dashboard
- Displays the total number of learners and documents associated with the signed-in partner.
- Lists that partner's learners and documents, with the newest entries shown first.
- Provides forms to add learners and upload documents.
- Provides a CSV export of the partner's learner records.

### Learner management
Learner records include:
- First name and last name
- Email address
- Date of birth
- Course
- Partner association
- Creation date

The project also contains scaffolded create, view, edit and delete pages for learner records.

### Document management
- Upload documents with a title.
- Store document metadata against a partner record.
- List documents by upload date.
- Delete a document and its stored file.
- Download/open uploaded files from the dashboard.

### Partner records
Partner records contain a name, email address and link to an ASP.NET Core Identity user. The project includes scaffolded partner record create, view, edit and delete pages.

## Technology stack

| Technology | Use |
|---|---|
| .NET 8 / ASP.NET Core | Web application framework |
| ASP.NET Core MVC | Controllers and Razor views |
| ASP.NET Core Identity | User accounts and authentication |
| Entity Framework Core 8 | Object-relational mapping and migrations |
| SQL Server | Application database |
| Bootstrap | Front-end styling |
| jQuery Validation | Client-side form validation |

Key NuGet packages are declared in `PartnerPortal.csproj`, including:
- `Microsoft.AspNetCore.Identity.EntityFrameworkCore`
- `Microsoft.AspNetCore.Identity.UI`
- `Microsoft.EntityFrameworkCore.SqlServer`
- `Microsoft.EntityFrameworkCore.Tools`
- `Microsoft.VisualStudio.Web.CodeGeneration.Design`

## Requirements

To run the application locally, install:

- .NET 8 SDK
- SQL Server LocalDB, SQL Server Express, or another SQL Server instance
- Visual Studio 2022, Visual Studio Code, or another .NET-compatible IDE (optional)

The default connection string uses SQL Server LocalDB.

## Getting started

### 1. Clone the repository

```bash
git clone https://github.com/AdamSmith1988/PartnerPortal.git
cd PartnerPortal
```

### 2. Configure the database connection

The default connection string is in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=PartnerPortal;Trusted_Connection=True;"
  }
}
```

Change `DefaultConnection` to point to your SQL Server instance if you are not using LocalDB.

For example, a local SQL Server Express connection may look like:

```text
Server=.\SQLEXPRESS;Database=PartnerPortal;Trusted_Connection=True;TrustServerCertificate=True;
```

Use an appropriate connection string for your own environment. Do not commit production credentials or secrets to source control; use .NET user secrets or environment-specific configuration instead.

### 3. Restore dependencies

```bash
dotnet restore
```

### 4. Apply database migrations

The repository includes Entity Framework Core migrations for the application and Identity tables.

If the EF Core command-line tool is not installed, install it:

```bash
dotnet tool install --global dotnet-ef
```

If it is already installed, update it if necessary:

```bash
dotnet tool update --global dotnet-ef
```

Apply the migrations:

```bash
dotnet ef database update
```

Run the command from the directory containing `PartnerPortal.csproj`.

### 5. Run the application

```bash
dotnet run
```

Alternatively, open `PartnerPortal.sln` in Visual Studio and run the `PartnerPortal` project.

The actual local URL is displayed in the console or IDE output when the application starts. Open that URL in a browser. The default route directs visitors to the account login page.

### 6. Create an account

Use the **Register** link on the login page to create an account. The registration action creates an ASP.NET Core Identity user and a linked partner record, then signs the user in and redirects to the dashboard.

## Project structure

```text
PartnerPortal/
├── Controllers/
│   ├── AccountController.cs
│   ├── DashboardController.cs
│   ├── DocumentsController.cs
│   ├── HomeController.cs
│   ├── LearnersController.cs
│   └── PartnersController.cs
├── Data/
│   └── AppDbContext.cs
├── Migrations/
│   └── Entity Framework Core migrations
├── Models/
│   ├── DashboardViewModel.cs
│   ├── Documents.cs
│   ├── ErrorViewModel.cs
│   ├── Learner.cs
│   └── Partner.cs
├── Views/
│   ├── Account/
│   ├── Dashboard/
│   ├── Documents/
│   ├── Home/
│   ├── Learners/
│   ├── Partners/
│   └── Shared/
├── wwwroot/
│   ├── css/
│   ├── js/
│   └── uploads/
├── appsettings.json
├── PartnerPortal.csproj
├── PartnerPortal.sln
└── Program.cs
```

## Data model

The Entity Framework Core context (`AppDbContext`) inherits from `IdentityDbContext` and exposes the following application sets:

| Entity | Purpose |
|---|---|
| `Partner` | Partner organisation/contact details and link to an Identity user |
| `Learner` | Learner details associated with a partner |
| `Document` | Uploaded document metadata associated with a partner |
| ASP.NET Core Identity entities | User accounts and authentication data |

A partner can have multiple learners and documents. Learner and document records store a `PartnerId` foreign-key relationship.

## Main routes

| Route | Purpose |
|---|---|
| `/Account/Login` | Sign in |
| `/Account/Register` | Register a partner account |
| `/Dashboard` | View the signed-in partner's dashboard |
| `/Dashboard/AddLearner` | Add a learner (POST) |
| `/Dashboard/UploadDocument` | Upload a document (POST) |
| `/Dashboard/DownloadLearnersCsv` | Export learners as CSV |
| `/Dashboard/DeleteDocument` | Delete a document (POST) |

The project also includes conventional MVC CRUD routes for the `Partners`, `Learners` and `Documents` controllers.

## File uploads

The dashboard upload action writes files to `wwwroot/uploads` and stores a generated filename and relative URL in the database. The dashboard generates a GUID-based filename for uploads.

The separate `DocumentsController` also contains upload and delete actions. Review and consolidate the two upload paths before production use: the latter currently uses the original filename, which can cause filename collisions.

For a production deployment, consider storing uploaded files outside the public web root or in private object storage, enforcing file size and extension/content restrictions, generating safe storage names, and authorising every file access.

## Important implementation notes

This README describes the code currently present in the repository. Before deploying the application to production, review the following:

- **Partner data isolation:** The dashboard filters learner and document queries by the signed-in partner. The scaffolded `PartnersController` and `LearnersController` CRUD actions do not currently show an `[Authorize]` attribute or equivalent partner-ownership checks. Restrict these routes and enforce partner-level access control before production use.
- **Document controller identity lookup:** `DashboardController` finds the partner using the Identity user ID. `DocumentsController` instead looks for a `PartnerId` claim. The account registration code shown does not add that claim, so the separate document-controller actions may not work for newly registered users without additional claim configuration or a consistent lookup method.
- **Upload security:** Validate file size, allowed file types and file contents. Avoid trusting user-supplied filenames. Protect uploaded documents from unauthorised access.
- **Form protection:** Review anti-forgery protection on all state-changing POST actions, including account registration/login and dashboard actions.
- **Validation and error handling:** Add server-side validation and robust handling for missing partner records, database errors and file-system failures.
- **Secrets and deployment settings:** Keep production connection strings and credentials out of committed configuration. Configure HTTPS, logging, error handling and backups for the deployment environment.

## Database migrations

Migrations are stored in the `Migrations/` directory. After changing an entity or the database context, create and apply a migration:

```bash
dotnet ef migrations add DescribeYourChange
dotnet ef database update
```

To review the migration history:

```bash
dotnet ef migrations list
```

## Contributing

1. Create a branch for your change.
2. Make and test the change locally.
3. Add an Entity Framework migration if the data model changes.
4. Submit a pull request with a summary of the change.

## License

No licence file was present in the supplied project files. Unless a licence is added to the repository, the project's reuse and redistribution terms are not explicitly specified.
