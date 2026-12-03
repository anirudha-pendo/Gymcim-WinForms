# GymcimDesktopFormApp

C# DevFramework (N-Layer Architecture) - Gym management desktop (Winform .NET Framework) application.

# Features
- MS SQL Database
- Role based authentication
- Event Log

## Packages
- Entity Framework ORM
- Fluent Validation
- Metro Moden UI
- Ninject (Dependency Injector)

## Run on Windows
1. Install Visual Studio with the **.NET desktop development** workload. Also tick **.NET Framework 4.7.2 targeting pack** and **SQL Server Express LocalDB**.
2. Create the database:
   ```
   sqlcmd -S "(localdb)\MSSQLLocalDB" -i db_gymcim.sql
   ```
3. Open `Gymcim.sln`, set `Gymcim.FormUI` as the startup project and press F5. NuGet packages restore on the first build.

Seeded logins:

| Gym | E-mail | Password | Access |
|---|---|---|---|
| Ironworks Fitness | admin@ironworks.example.com | admin123 | Full |
| Ironworks Fitness | coach@ironworks.example.com | coach123 | View authorities and logs, add and edit customers, add schedules |
| Peak Performance Gym | admin@peak.example.com | admin123 | Full |

## MS SQL Database
[db_gymcim.sql](https://github.com/ahm3tcelik/GymcimDesktopFormApp/blob/main/db_gymcim.sql)

![Db Diagram](https://github.com/ahm3tcelik/GymcimDesktopFormApp/blob/main/db_diagram.png) 
------

## Screenshots

### Login Page
![](https://github.com/ahm3tcelik/GymcimDesktopFormApp/blob/main/screenshot/login.PNG) 
### Home Page
![](https://github.com/ahm3tcelik/GymcimDesktopFormApp/blob/main/screenshot/homepage.PNG) 
### Customers Page
![](https://github.com/ahm3tcelik/GymcimDesktopFormApp/blob/main/screenshot/customers.PNG) 
### Customer Detail Page
![](https://github.com/ahm3tcelik/GymcimDesktopFormApp/blob/main/screenshot/customer%20detail.PNG) 
### Schedule Detail Page
![](https://github.com/ahm3tcelik/GymcimDesktopFormApp/blob/main/screenshot/schedule_detail.PNG) 
### Edit Schedule Page
![](https://github.com/ahm3tcelik/GymcimDesktopFormApp/blob/main/screenshot/edit%20schedule.PNG) 
### Admin Settings Page
![](https://github.com/ahm3tcelik/GymcimDesktopFormApp/blob/main/screenshot/admin%20settings.PNG) 
### Add Admin Page
![](https://github.com/ahm3tcelik/GymcimDesktopFormApp/blob/main/screenshot/new%20admin.PNG) 
### Event Logs Page
![](https://github.com/ahm3tcelik/GymcimDesktopFormApp/blob/main/screenshot/event%20log.png) 
