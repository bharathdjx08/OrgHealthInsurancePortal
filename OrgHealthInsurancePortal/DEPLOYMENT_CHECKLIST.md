# Health Insurance Portal - Deployment Checklist

## Pre-Deployment Verification

### ✅ Database Setup
- [ ] SQL Server 2019 or later installed and running
- [ ] Connection string updated in `appsettings.json`
- [ ] Verified connection string with correct server name
- [ ] Test database connection before running app

### ✅ Build Verification
- [ ] Run `dotnet build` - Build Successful
- [ ] Run `dotnet restore` - Packages restored
- [ ] No compilation errors
- [ ] No warning messages

### ✅ Configuration
- [ ] Updated `appsettings.json` with correct connection string
- [ ] Session timeout configured (currently 30 minutes)
- [ ] HTTPS enabled (check Program.cs)

### ✅ Security
- [ ] Password hashing enabled (SHA256)
- [ ] Unique constraints on EmployeeId and Emails
- [ ] Input validation on all forms
- [ ] Session timeout configured

---

## Initial Setup & Testing

### Step 1: Database Creation & Seeding
```bash
# Run application first time (automatic database setup)
dotnet run --project OrgHealthInsurancePortal
```
Expected outcomes:
- [ ] Database "HealthInsuranceDb" created
- [ ] All tables created
- [ ] 4 health insurance plans seeded
- [ ] No errors in console

### Step 2: Create Test Employee Account
1. Navigate to `https://localhost:7xxx/Account/Register`
2. Fill in employee details:
   - First Name: John
   - Last Name: Doe
   - Employee ID: EMP001
   - Mobile: 9876543210
   - Address: 123 Main Street
   - Office Email: john.doe@company.com
   - Personal Email: john.doe@personal.com
   - Salary: 500000
   - Password: Test@1234

3. [ ] Registration successful
4. [ ] Redirected to login page

### Step 3: Test Login
1. Navigate to `/Account/Login`
2. Enter:
   - Employee ID: EMP001
   - Password: Test@1234
3. [ ] Login successful
4. [ ] Redirected to `/Dashboard/Index`

### Step 4: Test Dashboard
1. Verify profile information displayed
2. [ ] No enrollments shown initially
3. [ ] "New Enrollment" button visible

### Step 5: Test Enrollment
1. Click "New Enrollment" button
2. [ ] All 4 plans visible in dropdown
3. Select "Basic Health Plan"
4. [ ] Plan details show in sidebar
5. Set effective date
6. [ ] Add dependent form appears
7. Click "+ Add Dependent"
8. [ ] New dependent form appears
9. Fill dependent details:
   - First Name: Jane
   - Last Name: Doe
   - Relationship: Spouse
   - DOB: 1990-01-15
   - Gender: Female
   - Identification: AADHAR123456
10. [ ] Form fills correctly
11. Click "Complete Enrollment"
12. [ ] Redirected to enrollment details page

### Step 6: Verify Enrollment Details
1. [ ] Plan information displays correctly
2. [ ] Employee information shows
3. [ ] Dependent listed with correct info
4. [ ] Monthly contribution calculated correctly
   - Expected: (500000 × 10) ÷ 12 ÷ 100 = 4,166.67
5. [ ] Annual contribution shown

### Step 7: Test Logout
1. Click "Logout" button
2. [ ] Session cleared
3. [ ] Redirected to login page

---

## Admin Testing

### Step 1: Create Admin Account
1. Navigate to `/Account/Register`
2. Fill details with Employee ID: **ADMIN001**
3. Complete registration

### Step 2: Test Admin Login
1. Login with Employee ID: ADMIN001
2. [ ] Automatically redirected to `/Admin/Report`
3. No need for manual navigation

### Step 3: Verify Admin Report
1. [ ] All enrollments displayed
2. [ ] Previous enrollment visible in table
3. [ ] Statistics show:
   - Total Enrollments: 1
   - Total Monthly Contribution: 4,166.67
   - Total Annual Contribution: 50,000
4. [ ] Print button works
5. [ ] Export to Excel button works

---

## Production Deployment

### Before Going Live

#### Database
- [ ] Backup strategy implemented
- [ ] Connection string uses strong authentication
- [ ] Database growth monitoring enabled
- [ ] Regular maintenance plan established

#### Application
- [ ] appsettings.json updated for production
- [ ] HTTPS certificate obtained and configured
- [ ] CORS configured if needed
- [ ] Logging configured for production
- [ ] Error handling tested thoroughly

#### Security
- [ ] Change default password policy (if any)
- [ ] Implement password complexity requirements
- [ ] Add rate limiting for login attempts
- [ ] Implement account lockout policy
- [ ] Review and update security headers
- [ ] Enable SQL injection protection verification
- [ ] Test for XSS vulnerabilities

#### Performance
- [ ] Database indexes verified
- [ ] Query performance tested
- [ ] Caching strategy implemented if needed
- [ ] Session store configured for production
- [ ] Load testing completed

#### Monitoring & Support
- [ ] Logging system configured
- [ ] Error monitoring enabled
- [ ] Backup and recovery plan documented
- [ ] Support process documented
- [ ] Admin user created for production
- [ ] Test user accounts removed

---

## Deployment Steps

### Option 1: Self-Hosted (IIS on Windows)
```powershell
# Publish for Windows
dotnet publish -c Release -o .\publish

# Install as Windows Service or host on IIS
# Configure app pool for .NET 8
# Copy publish folder to server
# Update connection string on server
# Start application
```

### Option 2: Azure App Service
```bash
# Publish to Azure
dotnet publish -c Release -o .\publish

# Deploy to Azure App Service
# Configure connection string in Application Settings
# Configure HTTPS
# Monitor in Azure Portal
```

### Option 3: Docker
```dockerfile
# Create Dockerfile
# Build: docker build -t health-insurance-portal .
# Run: docker run -p 8080:80 health-insurance-portal
```

---

## Post-Deployment Testing

### Smoke Tests
- [ ] Application starts without errors
- [ ] Database connection successful
- [ ] Login page loads
- [ ] Registration page loads
- [ ] Dashboard accessible after login

### Functional Tests
- [ ] Register new employee
- [ ] Login with credentials
- [ ] View dashboard
- [ ] Create new enrollment
- [ ] View enrollment details
- [ ] Admin can view report
- [ ] Export to Excel works
- [ ] Print functionality works
- [ ] Logout works

### Security Tests
- [ ] Cannot access dashboard without login
- [ ] Cannot access admin report as regular employee
- [ ] Session timeout works after inactivity
- [ ] Password properly hashed (not visible in database)
- [ ] SQL injection attempts blocked
- [ ] XSS attempts blocked

### Performance Tests
- [ ] Report loads within acceptable time (< 5 seconds)
- [ ] Dashboard loads quickly (< 2 seconds)
- [ ] Enrollment form is responsive
- [ ] No database connection pooling issues

---

## Common Production Issues & Solutions

### Issue: Application Won't Start
**Check:**
- [ ] .NET 8 Runtime installed on server
- [ ] Connection string is correct
- [ ] SQL Server is accessible
- [ ] Firewall allows SQL Server port (1433)
- [ ] Logs show specific error message

### Issue: Database Connection Fails
**Check:**
- [ ] SQL Server is running
- [ ] Correct server name in connection string
- [ ] SQL Server authentication if not using Windows auth
- [ ] Firewall and network connectivity
- [ ] SQL Server port (1433) is open

### Issue: Login Fails for All Users
**Check:**
- [ ] Database tables created successfully
- [ ] Users table has records
- [ ] Password hashing algorithm consistent
- [ ] Session configuration correct
- [ ] Check application logs

### Issue: Report Exports Not Working
**Check:**
- [ ] jQuery and XLSX library loaded
- [ ] Browser allows file downloads
- [ ] JavaScript enabled
- [ ] XLSX CDN accessible

---

## Monitoring After Deployment

### Daily
- [ ] Application is running
- [ ] No errors in logs
- [ ] Database is accessible
- [ ] Users can login successfully

### Weekly
- [ ] Review user registrations
- [ ] Monitor database growth
- [ ] Check failed login attempts
- [ ] Review error logs

### Monthly
- [ ] Backup verification
- [ ] Database maintenance
- [ ] Performance analysis
- [ ] Security audit
- [ ] User activity report

---

## Rollback Plan

### If Critical Issues Occur
1. [ ] Stop current application
2. [ ] Restore database backup
3. [ ] Deploy previous version
4. [ ] Test basic functionality
5. [ ] Notify users of service restoration
6. [ ] Document issue and fix
7. [ ] Deploy corrected version after testing

---

## Support Contact Information

### For Database Issues
- SQL Server DBA: ________________
- Database Password: (Securely stored)
- Backup Location: ________________

### For Application Issues
- Application Administrator: ________________
- Support Email: ________________
- Emergency Contact: ________________

### For Reporting Bugs
- Submit to: ________________
- Expected Response Time: ________________

---

## Version Control

- [ ] Source code in Git repository
- [ ] Current version: 1.0.0
- [ ] Release notes documented
- [ ] Previous versions backed up
- [ ] Deployment history logged

---

## Sign-Off

**Deployment Manager**: ________________  
**Date**: ________________  
**Status**: ✅ Ready for Production / ⏳ Pending  

**Approvers**:
- [ ] Database Administrator
- [ ] Security Officer
- [ ] Business Manager
- [ ] IT Operations

---

## Quick Reference

| Item | Value |
|------|-------|
| Application | Health Insurance Portal |
| Framework | ASP.NET Core 8 Razor Pages |
| Database | MS SQL Server |
| Default Port (Dev) | 5000 / 7000 (HTTPS) |
| Session Timeout | 30 minutes |
| Database Name | HealthInsuranceDb |

---

**Deployment Checklist Version**: 1.0  
**Last Updated**: [Current Date]  
**Status**: Ready for Deployment ✅
