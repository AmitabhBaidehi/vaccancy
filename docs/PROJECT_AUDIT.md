# Project Audit — Vacancy Management System

## 1. Confirmed Facts

### Repository & Project Structure
- **Project Type:** ASP.NET WebForms **Web Site** project (flat directory layout, no `.sln` or `.csproj` file).
- **Target Framework:** `.NET Framework 4.5` (confirmed in `Web.config`: `<compilation debug="true" targetFramework="4.5"/>` and `<httpRuntime targetFramework="4.5" />` in comments).
- **Git Status:** The workspace (`e:\Projects\vaccancy-master\vaccancy-master`) does not contain a `.git` directory.
- **Master Page:** All 23 `.aspx` pages inherit from `CareersMasterPage.master`.
- **Web Service:** `DropdownWebService.asmx` (`DropdownWebService.cs`) provides AJAX/cascading dropdown support.
- **Third-Party Binaries (in root):**
  - `AjaxControlToolkit.dll` (+ `.refresh`)
  - `CSSFriendly.dll` (+ `.pdb`)
  - `itextsharp.dll` (+ `.refresh`)
  - `RJS.Web.WebControl.PopCalendar.dll` (+ `.refresh`)

### Functional Modules Confirmed by Source Code
1. **Landing & Information Pages:** `Default.aspx`, `Welcome.aspx`, `advertisement.aspx`, `Guideline.aspx`, `Help.aspx`, `Tor.aspx`.
2. **OTP Verification:** `GetOTP.aspx`, `GetE_OTP.aspx`, `GetOTPE.aspx` (send OTP via `SMSHttpPostClient.sendOTPMSG`).
3. **Application Submission:** `Applicationform.aspx` (creates/updates `ApplicationEntry`, `AppQualification`, `AppExprience`, uploads photo/signature, sends confirmation SMS via `SMSHttpPostClient.sendSingleSMS`).
4. **Application Editing:** `EditApplication.aspx`, `EditApplicationform.aspx`, `Edit_Application.aspx`, `Editappform.aspx` (multiple variant/duplicate edit pages).
5. **Application Viewing & Printing:** `ViewApplication.aspx`, `AppPrint.aspx`, `ViewPrint.aspx`, `ViewPrint1.aspx`, `ViewPrintam.aspx`, `ViewPrintfinal.aspx`, `Copy of ViewPrintfinal.aspx`.
6. **Merit / Shortlist:** `MList.aspx`, `SList.aspx`.

### Duplicate, Obsolete, or Excluded Files Identified
- `Web.config.exclude` — older/alternate config containing hardcoded SQL Server IP (`192.168.1.8`) and credentials.
- `Default.aspx.2.exclude`, `Default.aspx.cs.2.exclude`, `GetOTP.aspx.2.exclude`, `GetOTP.aspx.cs.2.exclude` — excluded backup/duplicate pages.
- `Copy of ViewPrintfinal.aspx`, `Copy of ViewPrintfinal.aspx.cs` — explicit copy of `ViewPrintfinal`.
- Multiple overlapping edit/print pages (`Editappform`, `EditApplication`, `EditApplicationform`, `Edit_Application`; `ViewPrint`, `ViewPrint1`, `ViewPrintam`, `ViewPrintfinal`).
- `CSSFriendly.pdb` — debug symbol file committed to root.
- `*.dll.refresh` — Visual Studio Web Site reference refresh metadata files.

## 2. Assumptions & Unresolved Questions
- **Database Schema:** No `.sql` schema or migration scripts exist in the repository. Stored procedures (e.g., `USP_CheckStatusForADD_UPDATE`) and tables (`ApplicationEntry`, `AppQualification`, `AppExprience`) are referenced in C# code, but their exact schemas must be obtained from the target SQL Server instance.
- **Referenced `Styles/` Directory:** `CareersMasterPage.master` references `Styles/Site.css`, `Styles/RoundedCorners.css`, and `Styles/Buttonstyle.css`, which are not present in the root listing.
- **Active vs. Legacy Pages:** Without IIS routing logs or user confirmation, it is assumed `Edit_Application.aspx`, `Applicationform.aspx`, `ViewPrintfinal.aspx`, and `GetOTP.aspx` are primary, while `Copy of *` and `*.exclude` are obsolete.
