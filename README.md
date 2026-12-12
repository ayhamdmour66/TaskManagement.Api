# Task Management API

ASP.NET Core 10 Web API with JWT auth, EF Core (Code First) and SQL Server.

## Run
1. Edit `ConnectionStrings:DefaultConnection` and `Jwt:Key` in `appsettings.json`.
2. Install EF tool once: `dotnet tool install --global dotnet-ef`
3. Create the database:
   ```
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```
4. `dotnet run`, then open `/swagger`.

## Endpoints
| Method | Route | Notes |
|---|---|---|
| POST | /api/auth/Signup | username, email, password (unique email/username) |
| POST | /api/auth/Login | email, password -> JWT (claims: UserId, Username, Email) |
| GET | /api/tasks/GetByCriteria?title=&statusId= | current user's tasks |
| GET | /api/tasks/GetById/{id} | 400 if owned by another user |
| POST | /api/tasks/Add | FromDate <= ToDate |
| PUT | /api/tasks/Update | 400 if owned by another user |
| DELETE | /api/tasks/Delete/{id} | 400 if owned by another user |

Lookup seed (Id: Major/Minor/Name): 1: 1/0 Task Status, 2: 1/1 Initiated, 3: 1/2 In Progress, 4: 1/3 Completed, 5: 1/4 Cancelled.
So StatusId values are 2-5.
