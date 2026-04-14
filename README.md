# PlantMed

PlantMed is a clean ASP.NET Core MVC starter project for a medicinal plant information system.

## Features
- User registration and login
- Password hashing
- Cookie authentication
- Role-based authorization
- Plants CRUD module
- Articles module
- Dashboard
- Profile management
- Image upload
- Responsive futuristic UI

## Demo Accounts
These are seeded automatically on first run:
- Admin: `admin@plantmed.local` / `Admin123!`
- User: `user@plantmed.local` / `User123!`

## How to Run
1. Open the project in Visual Studio 2022.
2. Restore NuGet packages.
3. Update `appsettings.json` if needed.
4. Open Package Manager Console.
5. Run:
   - `Add-Migration InitialCreate`
   - `Update-Database`
6. Press `F5`.

## Notes
This container could not compile the project because the .NET SDK is not installed here, so the project files were generated directly and packaged as a starter zip.
