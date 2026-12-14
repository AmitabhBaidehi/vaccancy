# Setup & Deployment Guide

## Prerequisites
- Windows with IIS / IIS Express and **.NET Framework 4.5**
- Visual Studio (Open Web Site)
- Microsoft SQL Server (with the `ICDS_VACANCY` database and stored procedures)

## Local Setup
1. Clone the repository.
2. Copy `Web.config.example` to `Web.config`.
3. Update `<connectionStrings>` and `<appSettings>` in `Web.config` (see [CONFIGURATION.md](CONFIGURATION.md)).
4. Open the folder in Visual Studio via **File > Open > Web Site...**
5. Run the application using IIS Express (`Default.aspx`).

## Build & Deployment Notes
- This is an ASP.NET Web Site project (no `.sln`/`.csproj`). Compilation is handled by ASP.NET / `aspnet_compiler`.
- Ensure `customErrors mode="RemoteOnly"` (or `On`) and `debug="false"` are set in production.
