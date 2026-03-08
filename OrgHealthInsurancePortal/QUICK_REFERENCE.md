# Health Insurance Portal - Quick Reference

## Connection String Configuration

Update `appsettings.json` before running the application.

### For Local Development (SQL Server Express):
```json
"ConnectionStrings": {
  "HealthInsuranceDb": "Server=.\\SQLEXPRESS;Database=HealthInsuranceDb;Integrated Security=true;Encrypt=false;TrustServerCertificate=true;"
}
```

### For Named Instance:
```json
"ConnectionStrings": {
  "HealthInsuranceDb": "Server=DESKTOP-ABC123\\INSTANCE_NAME;Database=HealthInsuranceDb;Integrated Security=true;Encrypt=false;TrustServerCertificate=true;"
}
```

### For SQL Server Authentication:
```json
"ConnectionStrings": {
  "HealthInsuranceDb": "Server=SERVER_NAME;Database=HealthInsuranceDb;User Id=sa;Password=YourPassword;Encrypt=false;TrustServerCertificate=true;"
}
```

## Database Initialization

The application automatically:
1. Creates the database if it doesn't exist
2. Creates all required tables via Entity Framework Core
3. Seeds default health insurance plans

**No manual database creation or migrations needed!**

## Default Health Insurance Plans

Automatically created on first run:

| Plan Name | Monthly | Annual | Coverage | Copay |
|-----------|---------|--------|----------|-------|
| Basic | ₹2,000 | ₹24,000 | ₹500,000 | 20% |
| Premium | ₹4,000 | ₹48,000 | ₹1,000,000 | 15% |
| Elite | ₹6,000 | ₹72,000 | ₹2,000,000 | 10% |
| Family | ₹8,000 | ₹96,000 | ₹3,000,000 | 10% |

## Default Employee Contribution

All employees by default contribute **10%** of their salary.

Example:
- Annual Salary: ₹5,00,000
- Contribution: 10%
- Annual Contribution: ₹50,000
- Monthly Contribution: ₹4,167

## Page Routes

### Employee Routes
| Page | Route |
|------|-------|
| Home | `/` |
| Register | `/Account/Register` |
| Login | `/Account/Login` |
| Logout | `/Account/Logout` |
| Dashboard | `/Dashboard/Index` |
| Enroll | `/Enrollment/Enroll` |
| Enrollment Details | `/Dashboard/EnrollmentDetails/{id}` |

### Admin Routes
| Page | Route |
|------|-------|
| Report | `/Admin/Report` |

## User Types

### Regular Employee
- Employee ID: Any format except starting with "ADMIN"
- Access: Dashboard, Enrollment, Profile

### Admin User
- Employee ID: Must start with "ADMIN" (e.g., ADMIN001, ADMIN_John)
- Access: Admin Report page

## Session Timeout
- Idle Timeout: 30 minutes
- Automatic logout after inactivity

## Form Validations

### Registration Form
- **First Name**: Required, max 50 characters
- **Last Name**: Required, max 50 characters
- **Employee ID**: Required, max 20 characters, UNIQUE
- **Mobile**: Required, must be 10 digits
- **Address**: Required, max 500 characters
- **Office Email**: Required, valid email format, UNIQUE
- **Personal Email**: Required, valid email format
- **Salary**: Required, decimal number
- **Password**: Required, min 8 characters recommended
- **Confirm Password**: Must match password field

### Enrollment Form
- **Plan**: Required dropdown selection
- **Effective Date**: Required date field
- **Dependents**: Optional, can add multiple

## Data Models Overview

### User
- UserId (Primary Key)
- FirstName, LastName
- EmployeeId (Unique)
- Mobile, Address
- OfficeEmail, PersonalEmail (Unique)
- PasswordHash (SHA256)
- Salary, ContributionPercentage
- CreatedDate, IsActive

### HealthInsurancePlan
- PlanId (Primary Key)
- PlanName (Unique)
- Description
- AnnualPremium, MonthlyPremium
- CoverageAmount
- CopayPercentage
- IsActive, CreatedDate

### Enrollment
- EnrollmentId (Primary Key)
- UserId (Foreign Key)
- PlanId (Foreign Key)
- EnrollmentDate, EffectiveDate, EndDate
- Status (Active/Suspended/Terminated)
- EmployeeMonthlyContribution
- Notes

### Dependent
- DependentId (Primary Key)
- FirstName, LastName
- Relationship (Spouse/Child/Parent/Other)
- DateOfBirth
- Gender
- Identification
- CreatedDate

### EnrollmentDependent
- EnrollmentDependentId (Primary Key)
- EnrollmentId (Foreign Key)
- DependentId (Foreign Key)
- AddedDate

## Common Issues & Solutions

### Issue: "Connection string 'HealthInsuranceDb' not found"
**Solution**: Check `appsettings.json` has the connection string configured correctly.

### Issue: Database connection fails
**Solution**: 
- Verify SQL Server is running
- Check server name in connection string
- Verify SQL Server login credentials if using SQL authentication
- Check firewall allows SQL Server connections

### Issue: Login page shows but database error occurs
**Solution**: Database might not have been initialized. The application creates it automatically on startup.

### Issue: Cannot add dependents in enrollment
**Solution**: Dependents must have all required fields filled (Name, Relationship, DOB, Gender).

## Dependency Packages

The project uses:
- **Microsoft.EntityFrameworkCore** (v8.0.0) - ORM
- **Microsoft.EntityFrameworkCore.SqlServer** (v8.0.0) - SQL Server Provider
- **Bootstrap 5** (CDN) - UI Framework

## Build & Run Commands

```bash
# Restore packages
dotnet restore OrgHealthInsurancePortal/OrgHealthInsurancePortal.csproj

# Build
dotnet build OrgHealthInsurancePortal/OrgHealthInsurancePortal.csproj

# Run
dotnet run --project OrgHealthInsurancePortal/OrgHealthInsurancePortal.csproj

# Run with specific configuration
dotnet run --project OrgHealthInsurancePortal/OrgHealthInsurancePortal.csproj --configuration Release
```

## Performance Considerations

1. **Database**: Ensure SQL Server is properly indexed
2. **Session**: Default 30-minute timeout - adjust in Program.cs if needed
3. **Reports**: Large datasets in admin report may need pagination (future enhancement)

## Security Best Practices

1. ✅ Passwords are hashed with SHA256
2. ✅ Session-based authentication with timeout
3. ✅ Unique constraints on sensitive fields
4. ✅ Input validation on all forms
5. ⚠️ Consider: Add HTTPS enforcement in production
6. ⚠️ Consider: Implement password complexity requirements
7. ⚠️ Consider: Add two-factor authentication for admin

## Useful SQL Queries

### View all users
```sql
SELECT UserId, FirstName, LastName, EmployeeId, OfficeEmail, CreatedDate 
FROM Users 
ORDER BY CreatedDate DESC;
```

### View active enrollments
```sql
SELECT e.EnrollmentId, u.FirstName, u.LastName, p.PlanName, e.EnrollmentDate, e.Status
FROM Enrollments e
JOIN Users u ON e.UserId = u.UserId
JOIN HealthInsurancePlans p ON e.PlanId = p.PlanId
WHERE e.Status = 'Active'
ORDER BY e.EnrollmentDate DESC;
```

### View enrollments with dependents
```sql
SELECT e.EnrollmentId, u.FirstName, u.LastName, 
       COUNT(ed.DependentId) AS DependentCount
FROM Enrollments e
JOIN Users u ON e.UserId = u.UserId
LEFT JOIN EnrollmentDependents ed ON e.EnrollmentId = ed.EnrollmentId
WHERE e.Status = 'Active'
GROUP BY e.EnrollmentId, u.FirstName, u.LastName
ORDER BY DependentCount DESC;
```

## Support & Documentation

- **Entity Framework Core**: https://learn.microsoft.com/en-us/ef/core/
- **ASP.NET Core Razor Pages**: https://learn.microsoft.com/en-us/aspnet/core/razor-pages/
- **Bootstrap 5**: https://getbootstrap.com/docs/5.0/
- **.NET 8**: https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-8
