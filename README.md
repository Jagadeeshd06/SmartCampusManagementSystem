# 🎓 Smart Campus Management System

An ASP.NET Web Forms application that digitises campus operations. Its main module is an **Infrastructure Complaint system** with a full multi-level approval chain, supported by role-based dashboards, student records, placement drives and email-verified sign-up.

![ASP.NET](https://img.shields.io/badge/ASP.NET-Web%20Forms-512BD4)
![C#](https://img.shields.io/badge/C%23-.NET%20Framework%204.8-239120)
![SQL Server](https://img.shields.io/badge/SQL%20Server-Express-CC2927)
![PWA](https://img.shields.io/badge/PWA-installable-5A0FC8)

---

## ✨ Features

### Complaint workflow
A complaint moves through six levels, and every transition is logged and notified to the student:

```
Student → Dept In-charge (Faculty) → HOD → Principal → Chief Executor (CE) → Admin → Completed
```

- Students submit complaints with category, location, priority and a photo
- Each role sees every complaint in its scope, with **Show Description** and **Show Tracking** views
- Tracking timeline of completed and current stages, with remarks from each approver
- Any approver can reject with a reason
- CE uploads a **photo as proof of completed work**
- Admin verifies and marks **Completed**; the student can then **rate 1–5 stars**
- In-app notifications to the student at every step

### Roles

| Role | Can do |
|---|---|
| **Student** | Self-register, raise and track complaints, rate resolved ones, view attendance/CGPA, see placements |
| **Faculty** (Dept In-charge) | Review department complaints, update students' attendance and CGPA |
| **HOD** | Approve department complaints, manage department students |
| **Principal** | Approve complaints college-wide, post placement drives |
| **CE** (Chief Executor) | Execute work, upload completion proof |
| **Admin** | Create staff accounts, activate/deactivate users, final verification, post placements |

### Other modules
- 🔐 Login with CAPTCHA, lockout after 5 failed attempts, forced password change on temporary passwords
- ✉️ Email-verified student registration (6-digit OTP, 10-minute expiry, 5 attempts)
- 🔑 OTP-based forgot-password flow that doesn't reveal which emails exist
- 💼 Placements: Admin/Principal post drives, everyone views
- ⏱️ 5-minute inactivity auto-logout
- 📱 Installable **PWA** with offline fallback page

---

## 🛠️ Tech Stack

| Layer | Technology |
|---|---|
| Frontend | ASP.NET Web Forms, Bootstrap, JavaScript |
| Backend | C#, .NET Framework 4.8 |
| Database | Microsoft SQL Server (ADO.NET, parameterised queries) |
| Email | SMTP (Gmail app password) |
| IDE | Visual Studio 2022 |

---

## 📁 Project Structure

```
SmartCampusSystem/
├── SmartCampusSystem.sln
├── SmartCampusSystem.csproj
├── Web.config               # placeholders only - no real secrets
├── secrets.config.example   # copy to secrets.config (git-ignored)
├── Site.Master              # shared layout and role-based nav
├── Login / Register / ForgotPassword / ChangePassword .aspx
├── BusinessLogic/           # AuthHelper, SecurePage, ComplaintHelper
├── Dashboards/              # one dashboard per role + ManageDepartment
├── Complaints/              # NewComplaint, ComplaintDetails
├── Placements/
├── Scripts/                 # pwa.js, idle-timeout.js
├── Database/                # schema, seed and migration scripts
├── Uploads/Complaints/      # uploaded photos (git-ignored)
├── manifest.json, sw.js, offline.html   # PWA files
└── screenshots/
```

---

## 🚀 Getting Started

### Prerequisites
- Visual Studio 2019/2022 with the **ASP.NET and web development** workload
- .NET Framework 4.8
- SQL Server Express and SQL Server Management Studio (SSMS)

### Setup

1. **Clone the repository**
   ```bash
   git clone https://github.com/<your-username>/SmartCampusSystem.git
   ```

2. **Create the database.** In SSMS, run these scripts in order:
   1. `Database/SmartCampusDB_Schema.sql`
   2. `Database/seed_admin.sql`
   3. *(Optional)* `Database/seed_departments_extended.sql`

   If you are upgrading an older database, also run `migrate_v2_workflow.sql` and `migrate_v3_placements.sql`.

3. **Configure the app**
   - Set the `SmartCampusDB` connection string in `Web.config` to your SQL Server instance (default: `.\SQLEXPRESS`, Windows authentication, so no password is stored).
   - Copy `secrets.config.example` to **`secrets.config`** and enter your Gmail address and [app password](https://support.google.com/accounts/answer/185833). Registration and password reset need working SMTP.

   > `secrets.config` is listed in `.gitignore`, so your real credentials never reach GitHub.

4. **Run.** Open `SmartCampusSystem.sln` in Visual Studio and press **F5**.

### First login

| Field | Value |
|---|---|
| Email | `admin@smartcampus.local` |
| Password | `Admin@123` |

You are forced to change this password on first login. Use the Admin Dashboard to create Faculty, HOD, Principal and CE accounts. Students sign up on `Register.aspx`.

### Try the full workflow
1. **Student** submits a complaint
2. **Faculty** → Forward to HOD
3. **HOD** → Forward to Principal
4. **Principal** → Forward to Chief Executor
5. **CE** → uploads work-proof photo and forwards to Admin
6. **Admin** → Verified / Completed
7. **Student** → rates the resolution

---

## 📸 Screenshots

_Add screenshots to the `screenshots/` folder and link them here._

```md
![Login](screenshots/login.png)
![Student Dashboard](screenshots/student-dashboard.png)
![Complaint Tracking](screenshots/tracking.png)
```

---

## 🔒 Security

Built-in protections:

- Passwords hashed with **PBKDF2-SHA256** and a per-user salt (older SHA-256 hashes are upgraded automatically at login)
- Parameterised SQL everywhere (no string-built queries)
- Image uploads limited to JPG/PNG/GIF/WEBP, 5 MB, verified by file content, saved under random names, and `Uploads/` is configured to serve static files only
- All user-entered text is HTML-encoded before display (XSS protection)
- Every complaint action is re-checked on the server against the user's role, department and the complaint's current stage
- OTPs generated with a cryptographically secure RNG, expire after 10 minutes, and lock after 5 wrong attempts
- Login lockout (5 failures → 10 minutes), generic error messages, security response headers, `debug="false"`

Known limitations (good next steps before any real deployment):

- Serve the site over **HTTPS** and set `requireSSL` on cookies
- Login lockout and sessions are held in memory (InProc), so they reset when the app restarts
- Temporary passwords for new staff accounts are shown once on the Admin Dashboard instead of being emailed
- The seeded admin password (`Admin@123`) is public. Change it immediately; the app forces this on first login
- Pages still reference `/Scripts/...` with root-relative paths, so host the app at a site root (not a virtual directory)

---

## 🗺️ Roadmap

- Email notifications for complaint status changes
- Reports and analytics dashboard
- Hostel, library, transport and events modules
- Unit tests for the workflow logic

---

## 👨‍💻 Author

**<Your Name>**
GitHub: [@Jagadeeshd06](https://github.com/Jagadeeshd06) · LinkedIn: [Jagadeesh Babu Daggupati]([https://linkedin.com/in/your-profile](https://www.linkedin.com/in/jagadeesh-babu-daggupati-179513273/))

## 📄 License

MIT License
