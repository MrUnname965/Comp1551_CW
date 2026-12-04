# Music Festival Management System

A desktop application developed using C#, Windows Forms and Microsoft SQL Server for the COMP1551 Application Development coursework.

## 1. Requirements

- Microsoft Windows
- Visual Studio with the .NET desktop development workload
- .NET 10 SDK
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)

## 2. Download the Project

Clone the repository or download it as a ZIP file from GitHub and extract it.

## 3. Database Setup

1. Open SQL Server Management Studio (SSMS).
2. Connect to your SQL Server instance.
3. Open and execute `databasescheme.sql` to create the database and tables.
4. Open and execute `sampledata.sql` to insert the sample data.

The database name is `Comp1551CwV2`.

The scripts should be executed in this order on a fresh database. The sample data includes two performers, two crew members and two vendors.

## 4. Configure the Database Connection

Open the following file:

`Comp1551Coursework.Data/Common/Configs.cs`

Update the connection string to match your SQL Server configuration:

```csharp
public const string ConnectionString = "Server=.,1433;Database=Comp1551CwV2;User Id=sa;Password='';TrustServerCertificate=True;";
```

Replace the server address, username and password with your own SQL Server connection details.

If you use Windows Authentication, you can use the following connection string instead:

```csharp
public const string ConnectionString = "Server=.;Database=Comp1551CwV2;Integrated Security=True;TrustServerCertificate=True;";
```

## 5. Run the Application

1. Open `Comp1551Coursework.slnx` in Visual Studio.
2. Restore the NuGet packages if required.
3. Set `Comp1551Coursework.WindowsForm` as the startup project.
4. Press **F5** to run the application.

The main Windows Forms interface should open and display the sample records from the database.
