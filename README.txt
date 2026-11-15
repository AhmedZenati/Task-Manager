1. Run Database.sql in SSMS (Windows Authentication).
2. Edit the Server= value in TaskManager.DAL/Database.cs if not "localhost" (e.g. .\SQLEXPRESS).
3. In this folder:
   dotnet new sln -n TaskManager
   dotnet sln add TaskManager.DAL TaskManager.BLL TaskManager.UI
   dotnet run --project TaskManager.UI
