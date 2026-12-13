using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SmartRoom.Services;
using SmartRoom.WinForms.UI;

namespace SmartRoom.WinForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += Application_ThreadException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            try
            {
                SetupService.InitializeDatabase();
            }
            catch (Exception exception)
            {
                Dialogs.Error(
                    "Impossible de se connecter à la base de données SmartRoomDb. "
                    + "Vérifiez que SQL Server Express ("
                    + @".\SQLEXPRESS"
                    + ") est démarré et que la configuration est correcte."
                    + Environment.NewLine
                    + Environment.NewLine
                    + GetExceptionMessages(exception),
                    "Connexion à la base de données");
                return;
            }

            while (true)
            {
                DialogResult loginResult;
                using (LoginForm loginForm = new LoginForm())
                {
                    loginResult = loginForm.ShowDialog();
                }

                if (loginResult != DialogResult.OK)
                {
                    Session.Logout();
                    return;
                }

                DialogResult mainResult;
                using (MainForm mainForm = new MainForm())
                {
                    mainResult = mainForm.ShowDialog();
                }

                if (mainResult != DialogResult.Retry)
                {
                    Session.Logout();
                    return;
                }
            }
        }

        private static string GetExceptionMessages(Exception exception)
        {
            List<string> messages = new List<string>();
            AppendExceptionMessages(exception, messages);
            return string.Join(Environment.NewLine, messages);
        }

        private static void AppendExceptionMessages(Exception exception, ICollection<string> messages)
        {
            if (exception == null)
            {
                return;
            }

            messages.Add(exception.Message);

            AggregateException aggregateException = exception as AggregateException;
            if (aggregateException != null)
            {
                foreach (Exception innerException in aggregateException.Flatten().InnerExceptions)
                {
                    AppendExceptionMessages(innerException, messages);
                }
            }
            else if (exception.InnerException != null)
            {
                AppendExceptionMessages(exception.InnerException, messages);
            }
        }

        private static void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            Dialogs.Error(
                "Une erreur inattendue s'est produite dans l'application."
                + Environment.NewLine
                + GetExceptionMessages(e.Exception),
                "Erreur inattendue");
        }

        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception exception = e.ExceptionObject as Exception;
            string details = exception == null
                ? Convert.ToString(e.ExceptionObject)
                : GetExceptionMessages(exception);

            Dialogs.Error(
                "Une erreur inattendue a interrompu l'application."
                + Environment.NewLine
                + details,
                "Erreur inattendue");
        }
    }
}
