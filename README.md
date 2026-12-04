# Music Festival Management System

A desktop application developed using C#, Windows Forms and Microsoft SQL Server for the COMP1551 Application Development coursework.

## 1. Requirements

- Microsoft Windows
- Visual Studio with the .NET desktop development workload
- .NET 10 SDK
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)

## 2. Download the Project

1. Clone the repository or download it as a ZIP file from GitHub.
2. If you download the ZIP file, right-click it and select **Properties**.
3. In the General tab, check **Unblock** (if available), then click Apply and OK.
4. If the **Unblock** option is not available, open the folder containing the ZIP file, type `powershell` in the File Explorer address bar, press Enter, and run the following command:

   ```powershell
   Unblock-File -Path ".\Comp1551_CW-main.zip"
   ```

5. Extract the ZIP file.

This helps prevent build error MSB3821 caused by Windows security restrictions on downloaded files. Only unblock files from trusted sources.

## 3. Database Setup

1. Open SQL Server Management Studio (SSMS).
2. Connect to your SQL Server instance.
3. Execute `databasescheme.sql` to create the database and tables.
4. Execute `sampledata.sql` to insert the sample data.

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
2. If a security warning appears, select **Trust and Continue** if you trust the downloaded project.
3. Restore the NuGet packages if required.
4. Set `Comp1551Coursework.WindowsForm` as the startup project.
5. Select **Build → Rebuild Solution**.
6. Press **F5** to run the application.

The main Windows Forms interface should open and display the sample records from the database.

## 6. Troubleshooting

If build error **MSB3821** occurs:

1. Close Visual Studio.
2. Open the extracted project folder (the folder containing Comp1551Coursework.slnx) in File Explorer.
3. Type `powershell` in the address bar and press Enter.
4. If you trust the project files, run:

   ```powershell
   Get-ChildItem -Path . -Recurse -File | Unblock-File
   ```

5. Open the solution again and rebuild it.