namespace OilChangeReminder
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Login -> Main -> (Logout) -> Login ... until the user exits
            while (true)
            {
                using (frmLogin login = new frmLogin())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        break; // Exit button or window closed
                }

                frmMain main = new frmMain();
                Application.Run(main);

                if (!main.LoggedOut)
                    break; // window closed with X, not Logout
            }
        }
    }
}
