# CampusDesk – Student & Teacher Portal (A3: EF Core **DB First** + React)

ASP.NET Core 9 Web API · EF Core DB First (Scaffold-DbContext) · SQL Server · JWT + role-based auth ·
React + Axios · xUnit + Moq · Jest + React Testing Library · IIS Express

| Role    | Can do                                   |
|---------|------------------------------------------|
| Student | Register, log in, **read** student list  |
| Teacher | Register, log in, **Create / Read / Update / Delete** students |

```
database/01-create-database.sql      <- DB FIRST: schema is created in SQL Server first
backend/StudentTeacher.Api           <- Web API (Models + DbContext are scaffolded from the DB)
   Controllers/ Services/ Repositories/ DTOs/ Models/ Data/
backend/StudentTeacher.Tests         <- xUnit + Moq (35 test methods)
frontend/                            <- React (Vite) + Jest/RTL (37 tests)
scripts/                             <- run-all-tests.ps1, deploy-iisexpress.ps1
```

## 0. Prerequisites
Visual Studio 2022 Community (ASP.NET workload), .NET 9 SDK, SQL Server / LocalDB + SSMS, Node.js 20+, Git.

```powershell
dotnet --version ; node --version ; npm --version
dotnet tool install --global dotnet-ef --version 9.0.0     # skip if already installed
```

## 1. Create the database (DB First – step 1)
SSMS: connect to `(localdb)\MSSQLLocalDB` → open `database/01-create-database.sql` → **Execute**.
Or from a terminal:
```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -i database\01-create-database.sql
```
Creates `StudentTeacherA3Db` with tables `Users` and `Students` (+ 3 sample students).
If you use full SQL Server, change `ConnectionStrings:DefaultConnection` in `backend/StudentTeacher.Api/appsettings.json`.

## 2. Scaffold the EF models (DB First – step 2)
The scaffolded files are already included so the project builds immediately. To regenerate them from the DB
(do this again whenever you change the schema in SQL Server):

**Package Manager Console (Visual Studio):**
```powershell
Scaffold-DbContext "Name=ConnectionStrings:DefaultConnection" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -ContextDir Data -Context StudentTeacherA3Context -NoOnConfiguring -Force -Project StudentTeacher.Api -StartupProject StudentTeacher.Api
```
**Terminal equivalent:**
```powershell
dotnet ef dbcontext scaffold "Name=ConnectionStrings:DefaultConnection" Microsoft.EntityFrameworkCore.SqlServer --project backend\StudentTeacher.Api --startup-project backend\StudentTeacher.Api --output-dir Models --context-dir Data --context StudentTeacherA3Context --no-onconfiguring --force
```
Note: no migrations are used in DB First – **the database is the source of truth**.

## 3. Configure the JWT secret (never commit it)
```powershell
cd backend\StudentTeacher.Api
dotnet user-secrets set "Jwt:Key" "REPLACE-WITH-A-LONG-RANDOM-SECRET-AT-LEAST-32-CHARS"
cd ..\..
```

## 4. Run in development (two terminals)
```powershell
# Terminal 1 – API on http://localhost:5073  (Swagger: /swagger)
dotnet run --project backend\StudentTeacher.Api --launch-profile StudentTeacher.Api

# Terminal 2 – React on http://localhost:5173 (proxies /api to the API)
cd frontend
npm install
npm run dev
```
Open http://localhost:5173 → **Create account** (register one Teacher and one Student) → sign in.

## 5. Run ALL tests
```powershell
.\scripts\run-all-tests.ps1          # backend + frontend
```
Or individually:
```powershell
dotnet test backend\StudentTeacher.Tests                 # xUnit + Moq
cd frontend ; npm install ; npm test                     # Jest + React Testing Library
npm run test:coverage                                    # optional coverage report
```
In Visual Studio: **Test → Test Explorer → Run All** (backend). Re-run all tests after every code change (regression testing)
and before deploying.

### What is tested
**Backend (xUnit + Moq, DbContext/repository mocked – no database touched, AAA pattern)**
- `StudentServiceTests` – CRUD valid inputs; edge cases (null request, blank name, invalid id ≤ 0, future DOB); duplicate email; `DbUpdateException` handling.
- `StudentsControllerTests` – 200/201/204/400/404/409/500 results; teacher id read from JWT claim; **role-based access**: write endpoints require `Roles="Teacher"`, read endpoints have no role restriction (Student can read).
- `AuthServiceTests` – password stored hashed (BCrypt), invalid role / short password, duplicate email, login success/failure.

**Frontend (Jest + RTL, API mocked with Jest mocks)**
- `studentService`, `authService`, `apiInterceptor` – successful API response, error/failure response, JWT header, 401 handling.
- `StudentTable`, `Dashboard`, `AuthForm`, `App` – rendering, user interactions, **role-based UI**: Teacher sees Add/Edit/Delete; Student sees read-only table + notice.

## 6. Deploy on IIS Express (local)
**Option A – Visual Studio (recommended)**
1. Build the UI into the API: `cd frontend ; npm install ; npm run build` (outputs to `backend\StudentTeacher.Api\wwwroot`).
2. Open `StudentTeacherManagement.sln`, set `StudentTeacher.Api` as startup project, choose the **IIS Express** profile, press **Ctrl+F5**.
3. Site: `http://localhost:60203/` (React UI) and `http://localhost:60203/swagger` (API). The JWT key comes from user-secrets (Development).

**Option B – command line**
```powershell
$env:Jwt__Key = "REPLACE-WITH-A-LONG-RANDOM-SECRET-AT-LEAST-32-CHARS"
.\scripts\deploy-iisexpress.ps1 -Port 8080      # -> http://localhost:8080/
```
(If Option B reports a missing ASP.NET Core module, use Option A – Visual Studio registers it for IIS Express.)

## 7. Git + GitHub
```powershell
git init
git checkout -b feature/student-teacher-management-a3
git add .
git commit -m "A3: EF Core DB First + React student/teacher portal with unit tests"
git remote add origin https://github.com/<your-user>/<your-repo>.git
git push -u origin feature/student-teacher-management-a3
git pull origin feature/student-teacher-management-a3     # pull later / on another machine
```

## Security notes
JWT (2 h expiry) · BCrypt password hashes · `[Authorize(Roles="Teacher")]` on write endpoints · no secrets in the repo.
Self-registration allows choosing Teacher to match the assignment; in a real system teacher accounts should be admin-approved.

## API summary
`POST /api/auth/register` · `POST /api/auth/login` · `GET /api/students` · `GET /api/students/{id}` ·
`POST|PUT|DELETE /api/students[/{id}]` (Teacher only)
