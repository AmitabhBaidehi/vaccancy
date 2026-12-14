# Security Audit — Vacancy Management System

## 1. Critical Findings

### 1.1 Hardcoded SMS Gateway Credentials (`SMSHttpPostClient.cs`)
- **Finding:** `SMSHttpPostClient.cs` contained hardcoded `username`, `password`, `senderid`, and `secureKey` in `sendOTPMSG`, `sendSingleSMS`, and other methods.
- **Risk:** Anyone with repository access can hijack the government eSMS gateway account, send unauthorized SMS/OTP messages, or exhaust SMS credits.
- **Remediation:** Move all SMS credentials to `Web.config` `<appSettings>` (loaded via `ConfigurationManager.AppSettings`) and provide placeholders in `Web.config.example`.
- **Action Required:** Rotate/revoke the exposed SMS gateway password and `secureKey` immediately.

### 1.2 TLS Certificate Validation Bypass (`SMSHttpPostClient.cs`)
- **Finding:** `System.Net.ServicePointManager.CertificatePolicy = new MyPolicy();` where `MyPolicy.CheckValidationResult` unconditionally returns `true`.
- **Risk:** Disables X.509 certificate validation globally for the AppDomain, enabling Man-in-the-Middle (MitM) attacks on HTTPS connections.
- **Remediation:** Remove `MyPolicy` and `CertificatePolicy` override so .NET performs standard OS/framework TLS certificate validation.

### 1.3 Exposed Database Credentials (`Web.config`, `Web.config.exclude`)
- **Finding:** `Web.config` (commented out) and `Web.config.exclude` (active) contained a hardcoded SQL Server IP, `User ID`, and `Password`.
- **Risk:** Exposure of database credentials in source control.
- **Remediation:** Remove hardcoded credentials from `Web.config`, use `Integrated Security=True` (or environment-specific transforms) with placeholders in `Web.config.example`, and exclude `Web.config.exclude` from tracking.
- **Action Required:** Rotate the SQL Server `log` account password if still in use.

### 1.4 Debug Mode & Detailed Errors Enabled (`Web.config`)
- **Finding:** `<customErrors mode="Off"/>` and `<compilation debug="true" targetFramework="4.5"/>`.
- **Risk:** Exposes stack traces, source snippets, and internal paths to end users in production.
- **Remediation:** Set `<customErrors mode="RemoteOnly"/>` (or `On`) and `debug="false"` in production `Web.config.example` / deployment transforms.

## 2. High / Medium Findings

### 2.1 SQL Injection via String Concatenation
- **Finding:** Multiple `.aspx.cs` files (`Applicationform.aspx.cs`, `Editappform.aspx.cs`, `EditApplication.aspx.cs`, etc.) construct SQL `INSERT`, `UPDATE`, `DELETE`, and `exec` statements using string concatenation (`+`) with user input.
- **Recommendation:** Migrate all dynamic SQL statements to parameterized `SqlCommand` queries or stored procedures via `SqlUtility.cs`.

### 2.2 Weak Legacy Encryption (`converter.cs`)
- **Finding:** `converter.cs` uses `RijndaelManaged` with a hardcoded password (`"CSC"`), static salt derived from `Password.Length.ToString()`, and `PasswordDeriveBytes` (PBKDF1-based).
- **Backward Compatibility:** Changing the key or algorithm blindly would break decryption of any existing persisted data.
- **Recommendation:** Retain `converter.cs` for backward-compatible decryption if legacy data exists, and introduce AES-256-GCM / `Rfc2898DeriveBytes` (PBKDF2) with an externalized key for new data.

### 2.3 Resource Disposal & Null-Safety (`SMSHttpPostClient.cs`, `SqlUtility.cs`)
- **Finding:** `SMSHttpPostClient.cs` manually calls `.Close()` on streams/responses without `using` blocks, and calls `responseFromServer.Substring(0, 3)` without checking for null or length `< 3`.
- **Remediation:** Wrap `Stream`, `StreamReader`, and `WebResponse` in `using` blocks, and validate `responseFromServer` length before `Substring`.
