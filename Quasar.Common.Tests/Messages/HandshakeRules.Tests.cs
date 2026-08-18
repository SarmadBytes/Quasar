using Microsoft.VisualStudio.TestTools.UnitTesting;
using Quasar.Common.Messages;

namespace Quasar.Common.Tests.Messages
{
    [TestClass]
    public class HandshakeRulesTests
    {
        [TestMethod, TestCategory("Messages")]
        public void RejectsNullEmptyAndWrongLength()
        {
            Assert.IsFalse(HandshakeRules.IsValidClientId(null));
            Assert.IsFalse(HandshakeRules.IsValidClientId(""));
            Assert.IsFalse(HandshakeRules.IsValidClientId("abc"));
            Assert.IsFalse(HandshakeRules.IsValidClientId(new string('a', HandshakeRules.HardwareIdLength - 1)));
            Assert.IsFalse(HandshakeRules.IsValidClientId(new string('a', HandshakeRules.HardwareIdLength + 1)));
        }

        [TestMethod, TestCategory("Messages")]
        public void AcceptsSha256HexLength()
        {
            Assert.IsTrue(HandshakeRules.IsValidClientId(new string('a', HandshakeRules.HardwareIdLength)));
            Assert.IsTrue(HandshakeRules.IsValidClientId(new string('F', 64)));
        }
    }
}
