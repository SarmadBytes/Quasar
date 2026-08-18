using Quasar.Client.Config;
using Quasar.Common.Enums;
using Quasar.Common.Logging;
using Quasar.Common.Messages;
using Quasar.Common.Networking;
using System;
using System.Windows.Forms;

namespace Quasar.Client.Messages
{
    /// <summary>
    /// Prompts the local user before granting remote desktop, shell, or file access.
    /// Unattended workshop builds auto-grant.
    /// </summary>
    public class ConsentHandler : IMessageProcessor
    {
        private readonly Form _uiForm;

        public ConsentHandler(Form uiForm)
        {
            _uiForm = uiForm ?? throw new ArgumentNullException(nameof(uiForm));
        }

        public bool CanExecute(IMessage message) => message is AskConsent;

        public bool CanExecuteFrom(ISender sender) => true;

        public void Execute(ISender sender, IMessage message)
        {
            if (message is AskConsent ask)
                Execute(sender, ask);
        }

        private void Execute(ISender sender, AskConsent message)
        {
            bool granted;
            try
            {
                if (Settings.UNATTENDEDMODE)
                {
                    granted = true;
                    DemoLogger.Info($"Auto-granted consent for {message.Feature} (unattended mode).");
                }
                else
                {
                    granted = PromptOnUiThread(message.Feature);
                    DemoLogger.Info($"Consent for {message.Feature}: {(granted ? "granted" : "denied")}.");
                }
            }
            catch (Exception ex)
            {
                DemoLogger.Error("Consent prompt failed", ex);
                granted = false;
            }

            sender.Send(new AskConsentResponse
            {
                RequestId = message.RequestId,
                Feature = message.Feature,
                Granted = granted
            });
        }

        private bool PromptOnUiThread(ConsentFeature feature)
        {
            bool granted = false;
            void Show()
            {
                granted = MessageBox.Show(
                    _uiForm,
                    "The operator requested " + Describe(feature) + ".\n\nAllow this session?\n\nAuthorized lab use only.",
                    "Quasar consent",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2) == DialogResult.Yes;
            }

            if (_uiForm.InvokeRequired)
                _uiForm.Invoke((MethodInvoker)Show);
            else
                Show();

            return granted;
        }

        private static string Describe(ConsentFeature feature)
        {
            switch (feature)
            {
                case ConsentFeature.RemoteDesktop:
                    return "remote desktop (screen view and optional input)";
                case ConsentFeature.RemoteShell:
                    return "remote shell";
                case ConsentFeature.FileManager:
                    return "file manager access";
                default:
                    return feature.ToString();
            }
        }
    }
}
