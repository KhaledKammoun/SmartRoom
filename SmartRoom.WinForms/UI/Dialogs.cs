using System;
using System.Text;
using System.Windows.Forms;
using SmartRoom.Services;

namespace SmartRoom.WinForms.UI
{
    public static class Dialogs
    {
        public static void Info(string message, string title = "Information")
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Error(string message, string title = "Erreur")
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static bool Confirm(string message, string title = "Confirmation")
        {
            return MessageBox.Show(
                message,
                title,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        public static void ShowBusinessError(Exception exception)
        {
            if (exception == null)
            {
                Error("Une erreur inattendue s'est produite.");
                return;
            }

            StringBuilder message = new StringBuilder(exception.Message);
            ReservationConflictException conflict = exception as ReservationConflictException;
            if (conflict != null && conflict.Issues.Count > 0)
            {
                message.AppendLine();
                message.AppendLine();
                message.AppendLine("Règles non respectées :");
                foreach (var issue in conflict.Issues)
                {
                    message.AppendLine(string.Format("• {0} : {1}", issue.RuleCode, issue.Message));
                }
            }
            else if (!(exception is BusinessException) && exception.InnerException != null)
            {
                message.AppendLine();
                message.AppendLine(exception.InnerException.Message);
            }

            Error(message.ToString());
        }
    }
}
