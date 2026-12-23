using System.Windows.Forms;

namespace Cafe_Shop_Management_System
{
    /// <summary>
    /// Shared helpers so every form goes back to the SAME login form
    /// (before, each Logout created a new Form1 and left hidden forms running).
    /// </summary>
    internal static class AppNavigation
    {
        public static void ReturnToLogin(Form current)
        {
            Form1 login = null;
            foreach (Form f in Application.OpenForms)
            {
                if (f is Form1) { login = (Form1)f; break; }
            }
            if (login == null) login = new Form1();

            login.Show();
            current.Close();
        }

        // Call from FormClosed: if the user closed a window without going back to
        // the login form, shut the whole application down.
        public static void ExitIfLoginNotVisible()
        {
            foreach (Form f in Application.OpenForms)
            {
                if (f is Form1 && f.Visible) return;
            }
            Application.Exit();
        }
    }
}
