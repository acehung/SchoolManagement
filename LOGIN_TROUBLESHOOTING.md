## School Management System - Login Troubleshooting Guide

### Quick Start - Add Test User

1. **Open SQL Server Management Studio (SSMS)**
   - Server: `DESKTOP-HUG7FS8\SQLEXPRESS`
   - Database: `SchoolManagementDB`

2. **Run this SQL command**:
```sql
INSERT INTO USERS (Username, Password, FullName, Role) 
VALUES ('admin', 'admin123', 'Administrator', 'Admin');
```

3. **Verify user was added**:
```sql
SELECT * FROM USERS;
```

4. **Test Login in Application**:
   - Username: `admin`
   - Password: `admin123`

---

### How the Login System Works

```
Login Form
    ?
Userservice.Login()
    ?
Userrepository.GetUserByUsernameAndPasswordAsync()
    ?
SchoolContext ? SQL Server Database
    ?
Returns User object if found, NULL if not found
```

### Database Connection Details

- **Server**: DESKTOP-HUG7FS8\SQLEXPRESS
- **Database**: SchoolManagementDB
- **Table**: USERS
- **Columns**: UserId, Username, Password, FullName, Role
- **Connection String**: 
  ```
  Server=DESKTOP-HUG7FS8\SQLEXPRESS;Database=SchoolManagementDB;Trusted_Connection=True;TrustServerCertificate=True;
  ```

### Troubleshooting Steps

#### 1. Check Database Connection
Run this query in SSMS:
```sql
SELECT 'Database is connected' as Status;
```

#### 2. Check if USERS table exists
```sql
SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'USERS';
```

#### 3. Check users in database
```sql
SELECT UserId, Username, Password, FullName, Role FROM USERS;
```

#### 4. Add test user if table is empty
```sql
INSERT INTO USERS (Username, Password, FullName, Role) 
VALUES 
  ('admin', 'admin123', 'Administrator', 'Admin'),
  ('hung', '4856', 'Hung Nguyen', 'Teacher');
```

#### 5. Test exact credentials
Make sure you're entering EXACTLY what's in the database (case-sensitive):
- Check for extra spaces before/after username or password
- Check for different character cases (a vs A)

---

### Common Issues and Solutions

| Issue | Solution |
|-------|----------|
| "No users in database" message | Run the INSERT statement above to add test users |
| "Username doesn't exist" message | Check that username is spelled exactly as in database |
| "Password incorrect" message | Check password is exactly as in database (case-sensitive) |
| Database connection error | Check connection string and SQL Server is running |
| Application freezes on login | Check Event Viewer for database errors |

---

### Test User Credentials

After running the INSERT statements above, use these to test:

**Admin User:**
- Username: `admin`
- Password: `admin123`

**Teacher User:**
- Username: `hung`
- Password: `4856`

**Student User:**
- Username: `student1`
- Password: `pass123`

---

### Next Steps After Login

1. Go to **Form1** - Main menu
2. Available options:
   - **Giáo viên** (Teachers) - Manage teachers
   - **Môn h?c** (Subjects) - Manage subjects
   - **L?p** (Classes) - Manage classes
   - **H?c sinh** (Students) - Manage students
   - **Th?ng kê** (Statistics) - View score statistics

---

### For Developers

The login flow:
1. `Program.cs` ? Starts with `frmlogin`
2. `Login.cs` ? User enters username/password
3. `Userservice.cs` ? Validates credentials
4. `Userrepository.cs` ? Queries database
5. If valid ? Opens `Form1` (main menu)
6. `Usersession.CurrentUser` stores logged-in user info

All code is in:
- UI: `School.UI/Login.cs`
- BLL: `School.BLL/Userservice.cs`
- DAL: `School.DAL/Userrepository.cs`
