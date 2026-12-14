# Royal York Property Management: QA & Test Automation

An academic project from the Software Developer programme at **British College of Sciences** (Prishtina, 2026).
It is a property management web application built with **ASP.NET Core MVC (.NET 8)**, together with the full
quality assurance work around it: requirements analysis, a traceability matrix, manual test cases,
automated UI tests with **Selenium WebDriver**, and static code analysis with **SonarQube**.

> Royal York Property Management is used as a case-study name. All users and data in the app are test data.

## What's in this repository

| Area | Where | Description |
|------|-------|-------------|
| Application | `src/Royal-York-Property-Management/` | ASP.NET Core MVC app (Domain Models, InfraStructure, RealEstate web project) with EF Core and SQLite |
| Automated UI tests | `src/Royal-York-Property-Management.Tests/` | Selenium WebDriver tests in C# with NUnit |
| Test evidence | `outputs/selenium-screenshots/` | Screenshots captured automatically by the passing tests |
| QA documentation | `docs/qa/` | Requirements analysis, RTM, test cases, SonarQube report, security testing report |
| Requirements map | `docs/functional-requirements-map.md` | Functional requirements and the routes that implement them |

## Application features

- Sign up with OTP verification, login and logout
- Separate Owner, Tenant and Staff portals with role-based access (Admin, Manager, Staff)
- Team member management, initial passwords and forced password change
- Property listings, details, search and filtering (location, type, sale/rent, price range)
- Showing requests, maintenance tickets, lease agreements and payment records
- Operations dashboard with portfolio metrics

## QA work

**Requirements analysis:** functional and non-functional requirements plus user stories
([Requirements-Analysis.pdf](docs/qa/Requirements-Analysis.pdf)).

**Requirements Traceability Matrix:** each requirement is mapped to a test scenario and a test case, with priority
and status ([Requirements-Traceability-Matrix.pdf](docs/qa/Requirements-Traceability-Matrix.pdf)).

**Manual test cases:** 18 test cases with preconditions, steps, test data and expected results, covering login,
registration and OTP, staff roles, team management, passwords and property features
([Test-Cases.pdf](docs/qa/Test-Cases.pdf)).

**Automated UI tests (Selenium + NUnit):**

| Test | What it checks |
|------|----------------|
| `LoginLogout_AsOwner_Works` | Owner can log in, lands on the dashboard, and is returned to the login page after logging out |
| `StaffRoleLogin_AsAdmin_Works` | Admin can log in through the Staff portal and sees the admin portal |
| `PropertySearchFiltering_Works` | Search by location, type, offer and price range returns the expected property |
| `Owner_IsBlocked_FromStaffOperations` | An Owner who opens the staff Operations page is redirected back to the Owner portal |

**Static analysis (SonarQube):** Quality Gate passed, 0 new issues, 0 new security hotspots, 11/11 automated tests
passing, with an OpenCover coverage report imported
([SonarQube-Analysis.pdf](docs/qa/SonarQube-Analysis.pdf)).

**Security testing:** an OWASP-based security testing report for an ASP.NET Core MVC authentication system
(authentication, access control, input validation, session handling and password hashing)
([Security-Testing-Report-ASP.NET-Authentication.pdf](docs/qa/Security-Testing-Report-ASP.NET-Authentication.pdf)).

*The QA documents are written in Albanian.*

## How to run

Requirements: [.NET 8 SDK](https://dotnet.microsoft.com/download) and Google Chrome.

1. Start the application:

   ```bash
   cd src/Royal-York-Property-Management/RealEstate
   dotnet run --launch-profile http
   ```

   The app runs at `http://localhost:5172`.

2. In a second terminal, run the Selenium tests:

   ```bash
   cd src/Royal-York-Property-Management.Tests
   dotnet test
   ```

   To test a different address, set the `ROYAL_YORK_BASE_URL` environment variable first.

### Test accounts

| Portal | Email | Password |
|--------|-------|----------|
| Owner | `owner@royalyork.test` | `Password123` |
| Tenant | `tenant@royalyork.test` | `Password123` |
| Staff (Admin) | `admin@royalyork.com` | `Password123` |
| Staff (Manager) | `manager@royalyork.com` | `Password123` |

Sign-up emails (OTP) need SMTP settings in `Smtp:Email` / `Smtp:AppPassword`, or the `ROYALYORK_SMTP_EMAIL` /
`ROYALYORK_SMTP_APP_PASSWORD` environment variables. They are not included in this repository.

## Tech stack

C#, .NET 8, ASP.NET Core MVC, Entity Framework Core, SQLite, Bootstrap, jQuery, Selenium WebDriver, NUnit, SonarQube

## Author

Fleta Kurtaj
