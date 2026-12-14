# Configuration Guide

## Important: .NET Framework 4.5 Configuration Behavior
Unlike ASP.NET Core, **.NET Framework 4.5 does not automatically bind environment variables into `ConfigurationManager.AppSettings` or `ConfigurationManager.ConnectionStrings`**.

Use one of the following .NET Framework 4.5-compatible approaches to keep secrets out of source control:
1. **Externalized config files (`file` / `configSource`):**
   Reference an untracked local file (e.g., `<appSettings file="AppSettings.secrets.config">` or `<connectionStrings configSource="ConnectionStrings.secrets.config" />`) and ensure `*.secrets.config` is listed in `.gitignore`.
2. **Web.config transformations:**
   Apply environment-specific `Web.Release.config` transforms during CI/CD deployment.
3. **IIS Application Settings & `aspnet_regiis`:**
   Configure settings directly in IIS Manager or encrypt `<appSettings>` and `<connectionStrings>` on the target server using `aspnet_regiis -pef`.

## Database Connection Strings
In `Web.config` (copied from `Web.config.example`), configure `iConnectionString` and `iConnectionString1`:
- **Recommended:** Use Windows Integrated Authentication (`Integrated Security=True`) with your target SQL Server (`Data Source=YOUR_SQL_SERVER`).
- Never commit real SQL Server hostnames, usernames, or passwords.

## SMS / OTP Gateway (`appSettings`)
`SMSHttpPostClient.cs` reads the following keys from `<appSettings>`:
- `SmsGateway:EndpointUrl` — eSMS POST endpoint (default: `https://msdgweb.mgov.gov.in/esms/sendsmsrequest`)
- `SmsGateway:Username` — Registered eSMS username
- `SmsGateway:Password` — eSMS account password
- `SmsGateway:SenderId` — Approved sender ID
- `SmsGateway:SecureKey` — Department secure key
