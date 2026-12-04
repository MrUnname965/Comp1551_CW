namespace Comp1551Coursework.WindowsForm
{
    internal static class Program
    {
        // Entry point of the Windows Forms application.
        // Initializes the application settings and opens the main form.
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            var formMain = new FormMain();
            Application.Run(formMain);
        }
    }
}