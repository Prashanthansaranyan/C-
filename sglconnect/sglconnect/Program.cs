namespace sglconnect
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            //Application.Run(new Grade());
            //Application.Run(new studentadd());
            Application.Run(new studentForm());
            //Application.Run(new Form2());

        }
    }
}