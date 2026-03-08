# Health Insurance Portal - Setup Guide

## Overview
This is a comprehensive health insurance portal for organizations that allows employees to register, enroll in health insurance plans, add dependents, and contribute a percentage of their salary towards premiums.

## Features Implemented

### 1. User Registration
- Employee registration with the following details:
  - First Name and Last Name
  - Employee ID (unique)
  - Mobile Number (10 digits validation)
  - Address
  - Office Email (unique)
  - Personal Email (unique)
  - Salary
  - Password (SHA256 hashed)

### 2. Health Insurance Plans
- Multiple pre-configured plans:
  - Basic Health Plan: ₹2,000/month
  - Premium Health Plan: ₹4,000/month
  - Elite Health Plan: ₹6,000/month
  - Family Health Plan: ₹8,000/month
- Each plan includes:
  - Annual and Monthly Premium
  - Coverage Amount
  - Copay Percentage

### 3. Plan Enrollment
- Select from available health insurance plans
- Set effective date for enrollment
- Calculate employee monthly contribution based on:
  - Salary × Contribution Percentage ÷ 12
- Add dependents (Spouse, Child, Parent, or Other)
  - Collect dependent details: Name, Relationship, DOB, Gender, Identification

### 4. Dependent Management
- Add multiple dependents to an enrollment
- Store dependent information:
  - First Name and Last Name
  - Relationship
  - Date of Birth
  - Gender
  - Identification (Aadhar, PAN, etc.)

### 5. User Dashboard
- View profile information
- View all active enrollments
- View detailed enrollment information including:
  - Plan details
  - Monthly and annual contribution
  - List of dependents
- New enrollment quick access

### 6. Authentication
- Login with Employee ID and Password
- Session-based authentication (30-minute timeout)
- Logout functionality
- Admin role detection based on Employee ID (starts with "ADMIN")

### 7. Admin Report
- View all employee enrollments
- Summary statistics:
  - Total number of enrollments
  - Total monthly contributions
  - Total annual contributions
- Print and export to Excel functionality
- Detailed enrollment data table

## Database Structure

### Tables Created by Entity Framework Core:

1. **Users** - Employee information
2. **HealthInsurancePlans** - Available insurance plans
3. **Enrollments** - Employee plan enrollments
4. **Dependents** - Dependent information
5. **EnrollmentDependents** - Junction table for enrollment-dependent relationship

## Setup Instructions

### Prerequisites
- .NET 8 SDK installed
- MS SQL Server 2019 or later
- Visual Studio 2022 or VS Code

### Step 1: Update Connection String
Edit `appsettings.json` and update the connection string:

```json
"ConnectionStrings": {
  "HealthInsuranceDb": "Server=YOUR_SERVER_NAME;Database=HealthInsuranceDb;Integrated Security=true;Encrypt=false;TrustServerCertificate=true;"
}
```

Replace `YOUR_SERVER_NAME` with your SQL Server instance name (e.g., `DESKTOP-ABC123\SQLEXPRESS` or `localhost`).

### Step 2: Restore and Build
```bash
dotnet restore OrgHealthInsurancePortal/OrgHealthInsurancePortal.csproj
dotnet build OrgHealthInsurancePortal/OrgHealthInsurancePortal.csproj
```

### Step 3: Run the Application
```bash
dotnet run --project OrgHealthInsurancePortal/OrgHealthInsurancePortal.csproj
```

The application will:
- Create the database if it doesn't exist
- Create all necessary tables
- Seed default health insurance plans

### Step 4: Access the Application
Open your browser and navigate to:
- `https://localhost:7xxxx` (HTTPS)
- `http://localhost:5xxxx` (HTTP)

The actual ports will be shown in the console output.

## Navigation Flow

### For Employees:
1. **Register** at `/Account/Register`
   - Fill in employee details and set password
2. **Login** at `/Account/Login`
   - Use Employee ID and Password
3. **Dashboard** at `/Dashboard/Index`
   - View profile and current enrollments
4. **Enroll** at `/Enrollment/Enroll`
   - Select a plan
   - Set effective date
   - Add dependents if needed
5. **View Details** at `/Dashboard/EnrollmentDetails/{id}`
   - View comprehensive enrollment information
6. **Logout** at `/Account/Logout`

### For Admin:
1. Login with Employee ID starting with "ADMIN" (e.g., "ADMIN001")
2. Access Admin Report at `/Admin/Report`
3. View all enrollments and statistics
4. Print or export report to Excel

## Test Data / Admin Setup

To create an admin user for testing:

1. Register a new employee using the standard registration form
2. Manually update the database to mark as admin, OR
3. Use Employee ID starting with "ADMIN" in your Employee ID field

Example:
- Employee ID: `ADMIN001`
- Name: John Admin
- Password: (any password)

Then login with these credentials.

## Key Features of the Application

### Security
- Password hashing using SHA256
- Session-based authentication with 30-minute timeout
- Unique constraints on Employee ID and Email addresses
- SQL Server parameterized queries (Entity Framework Core prevents SQL injection)

### Data Validation
- Email format validation
- Mobile number: 10-digit validation
- Salary: Decimal validation
- Contribution percentage: 0-100 range
- Required field validation on all forms

### User Experience
- Responsive Bootstrap UI
- Consistent navigation across all pages
- Form validation with clear error messages
- Success/error notifications
- Plan comparison view during enrollment
- Dynamic dependent form addition

### Report Features
- Print-friendly report layout
- Export to Excel functionality
- Summary statistics dashboard
- Detailed tabular view of all enrollments
- Totals calculation for contributions

## File Structure

```
OrgHealthInsurancePortal/
├── Models/
│   ├── User.cs
│   ├── HealthInsurancePlan.cs
│   ├── Enrollment.cs
│   ├── Dependent.cs
│   └── EnrollmentDependent.cs
├── Data/
│   └── HealthInsuranceDbContext.cs
├── Services/
│   └── DbInitializerService.cs
├── Pages/
│   ├── Account/
│   │   ├── Register.cshtml.cs
│   │   ├── Register.cshtml
│   │   ├── Login.cshtml.cs
│   │   ├── Login.cshtml
│   │   ├── Logout.cshtml.cs
│   │   └── Logout.cshtml
│   ├── Dashboard/
│   │   ├── Index.cshtml.cs
│   │   ├── Index.cshtml
│   │   ├── EnrollmentDetails.cshtml.cs
│   │   └── EnrollmentDetails.cshtml
│   ├── Enrollment/
│   │   ├── Enroll.cshtml.cs
│   │   └── Enroll.cshtml
│   ├── Admin/
│   │   ├── Report.cshtml.cs
│   │   └── Report.cshtml
│   └── Shared/
│       └── _Layout.cshtml
├── Program.cs
├── appsettings.json
└── OrgHealthInsurancePortal.csproj
```

## Future Enhancements

1. **Role-Based Access Control (RBAC)**
   - Implement proper role management
   - Define permissions for Admin and Employee roles

2. **Enrollment Management**
   - Edit enrollment details
   - Cancel or terminate enrollment
   - Renewal reminders

3. **Payment Integration**
   - Integrate payment gateway for premium payments
   - Track payment history
   - Generate invoices

4. **Email Notifications**
   - Enrollment confirmation emails
   - Payment reminders
   - Renewal notifications

5. **Advanced Reporting**
   - Generate PDF reports
   - Data export in multiple formats
   - Charts and analytics

6. **Dependent Management**
   - Edit dependent information
   - Add/remove dependents from existing enrollment
   - Dependent validation

7. **Audit Trail**
   - Log all user actions
   - Track changes to enrollments
   - Compliance reporting

## Support

For issues or questions, refer to the Entity Framework Core documentation:
- https://learn.microsoft.com/en-us/ef/core/

## License

This application is provided as-is for organizational use.
