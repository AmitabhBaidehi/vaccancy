# Configuration Guide

## Database Connection Strings
In `Web.config`, configure `iConnectionString` and `iConnectionString1`:
- **Recommended:** Use Windows Integrated Authentication (`Integrated Security=True`).
- If SQL Authentication is required in your environment, inject credentials via deployment transforms or environment-specific config—never commit them.

## SMS / OTP Gateway (`appSettings`)
`SMSHttpPostClient.cs` reads the following keys from `<appSettings>`:
- `SmsGateway:EndpointUrl` — eSMS POST endpoint (default: `https://msdgweb.mgov.gov.in/esms/sendsmsrequest`)
- `SmsGateway:Username` — Registered eSMS username
- `SmsGateway:Password` — eSMS account password
- `SmsGateway:SenderId` — Approved sender ID
- `SmsGateway:SecureKey` — Department secure key
