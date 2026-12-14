# Architecture Overview — Vacancy Management System

## Technology Stack
- **Framework:** ASP.NET WebForms on .NET Framework 4.5
- **Language:** C#
- **Database:** Microsoft SQL Server (`System.Data.SqlClient`)
- **UI & Controls:** ASP.NET WebForms, `AjaxControlToolkit`, `RJS.Web.WebControl.PopCalendar`, `CSSFriendly`, `CareersMasterPage.master`
- **PDF Generation:** `iTextSharp` (`itextsharp.dll`)
- **External Integrations:** eSMS HTTP POST Gateway (`https://msdgweb.mgov.gov.in/esms/sendsmsrequest`) via `SMSHttpPostClient.cs`

## High-Level Architecture

```
[Browser / Applicant]
        │
        ▼
[ASP.NET WebForms (.aspx / .aspx.cs)] ──► [CareersMasterPage.master]
        │
        ├──► [DropdownWebService.asmx] (Cascading dropdowns)
        ├──► [SqlUtility.cs / ClsCS.cs / DataBindfn.cs] ──► [SQL Server (ICDS_VACANCY)]
        ├──► [SMSHttpPostClient.cs] ──► [mGov eSMS Gateway (HTTPS POST)]
        └──► [iTextSharp] (PDF / Print views)
```

## Key Components
- **Presentation Layer:** `.aspx` pages using `CareersMasterPage.master` for shared layout, script management (`ScriptManager`), and styling.
- **Data Access Layer:** `SqlUtility.cs` (stored procedure and reader helpers), `ClsCS.cs` (error logging and data helpers), `DataBindfn.cs` (control binding).
- **Messaging / OTP:** `SMSHttpPostClient.cs` (in namespace `esms_client`) handles `sendOTPMSG`, `sendSingleSMS`, and Unicode/bulk SMS over HTTPS POST.
- **Cryptography Utility:** `converter.cs` provides `Encrypt` and `Decrypt` methods using `RijndaelManaged`.
