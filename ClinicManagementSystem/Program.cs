namespace ClinicManagementSystem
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

            // Log in first. After "Log Out" the Log In screen comes back; closing it exits the program.
            while (true)
            {
                using (FrmLogIn login = new FrmLogIn())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        return;
                }

                using (MainForm main = new MainForm())
                {
                    Application.Run(main);

                    if (!main.LogOutRequested)
                        return;
                }
            }
        }
    }
}