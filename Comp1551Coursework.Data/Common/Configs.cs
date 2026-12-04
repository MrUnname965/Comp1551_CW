namespace Comp1551Coursework.Data.Common
{
    // Database connection configuration for the data layer.
    public static class Configs
    {
        // PersonService uses this connection string for SQL Server operations.
        // The connection settings must match the SQL Server instance used to run the application.
        // Change the server name, database name, and password as needed for your environment.
        public const string ConnectionString = "Server=., 1433;Database=Comp1551CwV2;User Id=sa;Password='';TrustServerCertificate=True;";

    }
}
