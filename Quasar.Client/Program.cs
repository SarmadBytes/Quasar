using Quasar.Common.Logging;
using System;
using System.Diagnostics;
using System.Net;
using System.Threading;
using System.Windows.Forms;

namespace Quasar.Client
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            // enable TLS 1.2
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            // Set the unhandled exception mode to force all Windows Forms errors to go through our handler
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

            // Add the event handler for handling UI thread exceptions
            Application.ThreadException += HandleThreadException;

            // Add the event handler for handling non-UI thread exceptions
            AppDomain.CurrentDomain.UnhandledException += HandleUnhandledException;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new QuasarApplication());
        }

        private static void HandleThreadException(object sender, ThreadExceptionEventArgs e)
        {
            DemoLogger.Error("UI thread exception", e.Exception);
            ShowFatalErrorAndExit(e.Exception);
        }

        /// <summary>
        /// Handles unhandled exceptions. Conference PoC builds surface the error instead of
        /// silently restarting via a hidden batch file.
        /// </summary>
        private static void HandleUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            var ex = e.ExceptionObject as Exception;
            DemoLogger.Error("Unhandled exception", ex);
            if (e.IsTerminating)
                ShowFatalErrorAndExit(ex);
        }

        private static void ShowFatalErrorAndExit(Exception ex)
        {
            try
            {
                MessageBox.Show(
                    "Quasar Client encountered an error and will exit.\n\n" +
                    (ex != null ? ex.Message : "Unknown error") +
                    "\n\nThis is the conference PoC crash policy (no hidden restart).",
                    "Quasar Client",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception exception)
            {
                Debug.WriteLine(exception);
            }
            finally
            {
                Environment.Exit(1);
            }
        }
    }
}
