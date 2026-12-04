# UMA – Cruz Vegetable Trading (ASP.NET Core + SQL Server)

## Run in Visual Studio 2026
1. Open `Uma.slnx` (or `Uma/Uma.csproj`) in Visual Studio. You need the "ASP.NET and web development" workload.
2. Press F5. The browser opens at http://localhost:5080.
3. The first run creates the database (`UmaDb`, on SQL Server LocalDB) from the C# classes in `Data/Models.cs`
   and fills it with sample data. To look inside it: View > SQL Server Object Explorer > (localdb)\MSSQLLocalDB > Databases > UmaDb.
4. To start over with fresh sample data, delete UmaDb in SQL Server Object Explorer (right-click > Delete) and press F5 again.

## Deploy to Azure (App Service + Azure SQL)
1. Azure Portal > Create a resource > SQL Database. Create a new server (SQL authentication), pick the Free/serverless option.
   After it is created: SQL server > Networking > tick "Allow Azure services and resources to access this server" > Save.
2. In Visual Studio: right-click the Uma project > Publish > Azure > Azure App Service > Create new (.NET 10) > Finish > Publish.
3. Azure Portal > your App Service > Settings > Environment variables > Connection strings > Add:
   Name: DefaultConnection | Value: the ADO.NET connection string from your SQL database (fill in the password) | Type: SQLAzure.
   Apply, then Restart the app.
4. Open the app's URL. The first visit creates the tables and sample data in Azure SQL.
