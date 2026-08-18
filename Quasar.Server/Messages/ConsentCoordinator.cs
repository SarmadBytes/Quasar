using Quasar.Common.Enums;
using Quasar.Common.Logging;
using Quasar.Common.Messages;
using Quasar.Common.Networking;
using Quasar.Server.Networking;
using System;
using System.Threading;

namespace Quasar.Server.Messages
{
    /// <summary>
    /// Requests attended-mode consent from a lab client and waits for the reply.
    /// </summary>
    public sealed class ConsentCoordinator : IMessageProcessor, IDisposable
    {
        private static int _nextRequestId = 1;

        private readonly Client _client;
        private readonly int _requestId;
        private readonly ConsentFeature _feature;
        private readonly ManualResetEventSlim _completed = new ManualResetEventSlim(false);
        private volatile bool _granted;

        private ConsentCoordinator(Client client, ConsentFeature feature, int requestId)
        {
            _client = client;
            _feature = feature;
            _requestId = requestId;
        }

        public static bool Request(Client client, ConsentFeature feature, TimeSpan timeout)
        {
            if (client == null)
                throw new ArgumentNullException(nameof(client));

            int requestId = Interlocked.Increment(ref _nextRequestId);
            var coordinator = new ConsentCoordinator(client, feature, requestId);
            MessageHandler.Register(coordinator);
            try
            {
                DemoLogger.Info($"Requesting consent for {feature} from {client.EndPoint} (id {requestId}).");
                client.Send(new AskConsent { RequestId = requestId, Feature = feature });
                if (!coordinator._completed.Wait(timeout))
                {
                    DemoLogger.Warn($"Consent request {requestId} timed out.");
                    return false;
                }
                return coordinator._granted;
            }
            finally
            {
                MessageHandler.Unregister(coordinator);
                coordinator.Dispose();
            }
        }

        public bool CanExecute(IMessage message) => message is AskConsentResponse;

        public bool CanExecuteFrom(ISender sender) => ReferenceEquals(sender, _client) || Equals(sender, _client);

        public void Execute(ISender sender, IMessage message)
        {
            var response = message as AskConsentResponse;
            if (response == null)
                return;
            if (response.RequestId != _requestId || response.Feature != _feature)
                return;

            _granted = response.Granted;
            _completed.Set();
        }

        public void Dispose()
        {
            _completed.Dispose();
        }
    }
}
