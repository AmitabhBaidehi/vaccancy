# Vacancy Management System

An ASP.NET WebForms-based vacancy management application with application workflows, OTP verification and SMS integration.

## Purpose & Problem Solved
This portal digitizes the end-to-end recruitment application workflow—allowing candidates to review advertisements and guidelines, verify their mobile number via OTP, submit and edit applications, upload photos/signatures, and print application receipts.

## Key Features (Confirmed by Source Code)
- **Advertisement & Guidelines:** `advertisement.aspx`, `Guideline.aspx`, `Tor.aspx`, `Help.aspx`
- **OTP Verification:** `GetOTP.aspx`, `GetE_OTP.aspx`, `GetOTPE.aspx` integrated with `SMSHttpPostClient.cs`
- **Application Submission & Editing:** `Applicationform.aspx` and `Edit_Application.aspx` (plus legacy edit variants)
- **View & Print:** `ViewApplication.aspx`, `AppPrint.aspx`, `ViewPrintfinal.aspx`
- **Merit & Shortlist Views:** `MList.aspx`, `SList.aspx`
- **Cascading Dropdowns:** `DropdownWebService.asmx`

## Technology Stack
- **Framework:** ASP.NET WebForms (.NET Framework 4.5)
- **Language:** C#
- **Database:** Microsoft SQL Server (`System.Data.SqlClient`)
- **UI Controls & PDF:** `AjaxControlToolkit`, `RJS.Web.WebControl.PopCalendar`, `CSSFriendly`, `iTextSharp`
- **External Integration:** eSMS HTTP POST Gateway (`SMSHttpPostClient.cs`)

## Architecture Overview
See [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) for the component diagram and layer breakdown.

## Application Screenshots
> *Screenshots are not currently included in this repository. Add screenshots of the Landing, Application Form, and Print views under `docs/images/`.*

## Installation & Setup
See [docs/SETUP.md](docs/SETUP.md) for prerequisites, IIS/Visual Studio Web Site setup, and local configuration.

## Database & SMS/OTP Configuration
See [docs/CONFIGURATION.md](docs/CONFIGURATION.md) for `Web.config.example` usage, SQL Server connection strings, and eSMS gateway `appSettings`.

## Security Considerations
- **No Secrets in Source Control:** `Web.config` and `SMSHttpPostClient.cs` have been cleaned of hardcoded credentials. Always use `Web.config.example` as a template.
- **TLS Validation:** Certificate validation bypass (`MyPolicy`) has been removed from `SMSHttpPostClient.cs`.
- **Full Audit:** See [docs/SECURITY_AUDIT.md](docs/SECURITY_AUDIT.md) and [SECURITY.md](SECURITY.md).

## Project Structure
- `*.aspx` / `*.aspx.cs` — WebForms pages and code-behind
- `CareersMasterPage.master` — Shared layout, navigation, and script manager
- `Styles/modern.css` — Responsive, print-friendly stylesheet
- `SMSHttpPostClient.cs` — eSMS gateway client
- `SqlUtility.cs`, `ClsCS.cs`, `DataBindfn.cs` — Data access and helper utilities
- `converter.cs` — Legacy `RijndaelManaged` encryption/decryption utility
- `docs/` — Audit, architecture, security, setup, and configuration documentation

## Known Limitations & Future Improvements
- No `.sln`/`.csproj` or SQL schema scripts are included in the repository.
- Several `.aspx.cs` files still use string-concatenated SQL queries and should be migrated to parameterized queries/stored procedures.
- Duplicate/excluded pages (`*.exclude`, `Copy of ViewPrintfinal.aspx`) should be reviewed and removed after confirming IIS routing.

## Contributing
See [CONTRIBUTING.md](CONTRIBUTING.md).

## License
No license file is currently included. All rights remain with the repository owner until an explicit open-source license (e.g., MIT or Apache-2.0) is selected.
