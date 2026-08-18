using Microsoft.VisualStudio.TestTools.UnitTesting;
using Quasar.Common.Messages;
using Quasar.Common.Networking;
using System.IO;
using System.Linq;

namespace Quasar.Common.Tests.Networking
{
    [TestClass]
    public class PayloadFramingTests
    {
        [ClassInitialize]
        public static void ClassInitialize(TestContext context)
        {
            TypeRegistry.RegisterKnownTypes();
        }

        [TestMethod, TestCategory("Networking")]
        public void ValidPayloadLengthBounds()
        {
            Assert.IsFalse(ProtocolConstants.IsValidPayloadLength(0));
            Assert.IsFalse(ProtocolConstants.IsValidPayloadLength(-1));
            Assert.IsFalse(ProtocolConstants.IsValidPayloadLength(ProtocolConstants.MaxMessageSize + 1));
            Assert.IsTrue(ProtocolConstants.IsValidPayloadLength(1));
            Assert.IsTrue(ProtocolConstants.IsValidPayloadLength(ProtocolConstants.MaxMessageSize));
        }

        [TestMethod, TestCategory("Networking")]
        public void WriteThenReadRoundtrip()
        {
            var original = new ClientIdentificationResult { Result = true };
            byte[] bytes;
            using (var ms = new MemoryStream())
            using (var writer = new PayloadWriter(ms, true))
            {
                int written = writer.WriteMessage(original);
                bytes = ms.ToArray();
                Assert.AreEqual(bytes.Length, written);
            }

            Assert.IsTrue(bytes.Length > ProtocolConstants.HeaderSize);
            int payloadLength = System.BitConverter.ToInt32(bytes, 0);
            Assert.AreEqual(bytes.Length - ProtocolConstants.HeaderSize, payloadLength);
            Assert.IsTrue(ProtocolConstants.IsValidPayloadLength(payloadLength));

            using (var reader = new PayloadReader(bytes, bytes.Length, true))
            {
                var message = reader.ReadMessage() as ClientIdentificationResult;
                Assert.IsNotNull(message);
                Assert.IsTrue(message.Result);
            }
        }

        [TestMethod, TestCategory("Networking")]
        public void IdentificationRoundtrip()
        {
            var original = new ClientIdentification
            {
                Version = "1.4.0",
                OperatingSystem = "Windows 10",
                AccountType = "User",
                Country = "Lab",
                CountryCode = "LB",
                ImageIndex = 0,
                Id = new string('a', HandshakeRules.HardwareIdLength),
                Username = "demo",
                PcName = "POC-PC",
                Tag = "ConferencePoC",
                EncryptionKey = "KEY",
                Signature = new byte[] { 1, 2, 3 }
            };

            byte[] bytes;
            using (var ms = new MemoryStream())
            using (var writer = new PayloadWriter(ms, true))
            {
                writer.WriteMessage(original);
                bytes = ms.ToArray();
            }

            using (var reader = new PayloadReader(bytes, bytes.Length, true))
            {
                var message = reader.ReadMessage() as ClientIdentification;
                Assert.IsNotNull(message);
                Assert.AreEqual(original.Id, message.Id);
                Assert.AreEqual(original.Tag, message.Tag);
                Assert.AreEqual(original.Version, message.Version);
                CollectionAssert.AreEqual(original.Signature, message.Signature);
            }
        }
    }
}
