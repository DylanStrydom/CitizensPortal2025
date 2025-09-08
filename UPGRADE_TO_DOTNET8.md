# .NET Core 3.1 to .NET 8 Upgrade Guide

## Overview
This document outlines the comprehensive upgrade of the Citizens Portal project from .NET Core 3.1 to .NET 8, including all necessary changes, package updates, and architectural improvements.

## What Was Upgraded

### 1. Target Framework
- **Before**: `netcoreapp3.1`
- **After**: `net8.0`

### 2. Project Files Updated
- `CitizenPortal/CitizenPortal.csproj`
- `BE-API-CitizenPortal/BE-API-CitizenPortal.csproj`
- `CitizenPortal.sln`

### 3. New Features Enabled
- **Nullable Reference Types**: `<Nullable>enable</Nullable>`
- **Implicit Usings**: `<ImplicitUsings>enable</ImplicitUsings>`
- **Global Usings**: Automatic inclusion of common namespaces

## Package Updates

### CitizenPortal Project
| Package | Old Version | New Version | Notes |
|---------|-------------|-------------|-------|
| Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore | 3.1.17 | 8.0.0 | Core framework upgrade |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | 3.1.15 | 8.0.0 | Identity framework upgrade |
| Microsoft.AspNetCore.Identity.UI | 3.1.15 | 8.0.0 | Identity UI upgrade |
| Microsoft.EntityFrameworkCore.SqlServer | 3.1.15 | 8.0.0 | EF Core upgrade |
| Microsoft.EntityFrameworkCore.Tools | 3.1.15 | 8.0.0 | EF Core tools upgrade |
| Microsoft.VisualStudio.Web.CodeGeneration.Design | 3.1.5 | 8.0.0 | Code generation upgrade |
| RestSharp | 106.12.0 | 110.2.0 | HTTP client upgrade |
| Serilog.Extensions.Logging.File | 2.0.0 | 3.0.0 | Logging upgrade |
| System.ServiceModel.* | 4.7.* | 8.0.0 | WCF services upgrade |

### BE-API-CitizenPortal Project
| Package | Old Version | New Version | Notes |
|---------|-------------|-------------|-------|
| Newtonsoft.Json | 13.0.1 | 13.0.3 | JSON library update |
| RestSharp | 106.12.0 | 110.2.0 | HTTP client upgrade |
| Serilog.Extensions.Logging.File | 2.0.0 | 3.0.0 | Logging upgrade |
| Swashbuckle.AspNetCore | 6.2.2 | 6.5.0 | Swagger upgrade |
| System.Data.SqlClient | 4.8.3 | Microsoft.Data.SqlClient 5.1.4 | SQL client upgrade |

## Architectural Changes

### 1. Program.cs Modernization
- **Before**: Used `Startup.cs` pattern with `IHostBuilder`
- **After**: Modern minimal hosting model with `WebApplication`

### 2. Startup.cs Removal
- Both `CitizenPortal/Startup.cs` and `BE-API-CitizenPortal/Startup.cs` removed
- Configuration moved to `Program.cs` using the new minimal hosting model

### 3. Logging Improvements
- **Before**: Basic file logging with `Serilog.Extensions.Logging.File`
- **After**: Modern Serilog configuration with structured logging and rolling files

### 4. SQL Client Upgrade
- **Before**: `System.Data.SqlClient` (deprecated)
- **After**: `Microsoft.Data.SqlClient` (modern, maintained)

## Code Changes Required

### 1. Using Statements Updated
All controllers updated from:
```csharp
using System.Data.SqlClient;
```
To:
```csharp
using Microsoft.Data.SqlClient;
```

### 2. Namespace Updates
- Updated solution file to Visual Studio 2022
- Updated assembly titles and descriptions

## Build Pipeline Updates

### Azure DevOps Changes
- Updated build descriptions to reflect .NET 8
- Modified version strings from `netcoreapp3.1` to `net8.0`
- Added upgrade documentation

## Benefits of .NET 8

### 1. Performance Improvements
- **Faster Startup**: Improved cold start performance
- **Better Memory Management**: Reduced memory allocations
- **Enhanced JIT Compilation**: Better runtime performance

### 2. Security Enhancements
- **Latest Security Patches**: Up-to-date security fixes
- **Improved Authentication**: Enhanced Identity framework
- **Better Encryption**: Modern cryptographic standards

### 3. Developer Experience
- **Nullable Reference Types**: Catch null reference errors at compile time
- **Implicit Usings**: Cleaner code with automatic namespace inclusion
- **Modern C# Features**: Access to latest C# language features
- **Better Tooling**: Enhanced Visual Studio and VS Code support

### 4. Long-term Support
- **Extended Support**: .NET 8 is a Long Term Support (LTS) release
- **Future Compatibility**: Easier path to future .NET versions
- **Community Support**: Active community and Microsoft support

## Testing Recommendations

### 1. Build Verification
```bash
dotnet restore
dotnet build
dotnet test
```

### 2. Runtime Testing
- Test all API endpoints
- Verify authentication flows
- Check database connectivity
- Validate payment processing
- Test file uploads and downloads

### 3. Performance Testing
- Compare startup times
- Monitor memory usage
- Test under load

## Rollback Plan

If issues arise, you can rollback by:
1. Reverting the project files to .NET Core 3.1
2. Restoring the old package versions
3. Re-adding the Startup.cs files
4. Reverting Program.cs changes

## Next Steps

### 1. Immediate Actions
- [ ] Test the build process
- [ ] Run the application locally
- [ ] Verify all functionality works as expected

### 2. Future Enhancements
- [ ] Consider upgrading to .NET 9 when available
- [ ] Implement modern authentication patterns (JWT)
- [ ] Add health checks and monitoring
- [ ] Implement modern logging patterns

### 3. Documentation Updates
- [ ] Update deployment guides
- [ ] Update development environment setup
- [ ] Update troubleshooting guides

## Support

For any issues during the upgrade process:
1. Check the .NET 8 migration guide: https://docs.microsoft.com/en-us/dotnet/core/migration/
2. Review breaking changes: https://docs.microsoft.com/en-us/dotnet/core/compatibility/breaking-changes
3. Check package compatibility: https://docs.microsoft.com/en-us/dotnet/core/compatibility/breaking-changes

---

**Upgrade Completed**: January 2025  
**Target Version**: .NET 8.0  
**Previous Version**: .NET Core 3.1
