using Microsoft.VisualStudio.TestTools.UnitTesting;
using Quasar.Common.Cryptography;
using Quasar.Common.Helpers;
using System.Text;

namespace Quasar.Common.Tests.Cryptography
{
    [TestClass]
    public class SettingsEncryptionTests
    {
        [TestMethod, TestCategory("Cryptography")]
        public void BuilderStyleSettingsRoundtrip()
        {
            var thumbprintKey = "CFCD0759E20F29C399C9D4210BE614E4E020BEE8";
            var aes = new Aes256(thumbprintKey);

            var hosts = "127.0.0.1:4782;";
            var tag = "ConferencePoC";
            var mutex = StringHelper.GetRandomString(16);

            var encryptedHosts = aes.Encrypt(hosts);
            var encryptedTag = aes.Encrypt(tag);
            var encryptedMutex = aes.Encrypt(mutex);

            Assert.AreNotEqual(hosts, encryptedHosts);
            Assert.AreEqual(hosts, aes.Decrypt(encryptedHosts));
            Assert.AreEqual(tag, aes.Decrypt(encryptedTag));
            Assert.AreEqual(mutex, aes.Decrypt(encryptedMutex));
        }

        [TestMethod, TestCategory("Cryptography")]
        public void TamperedCiphertextFails()
        {
            var aes = new Aes256(StringHelper.GetRandomString(20));
            var encrypted = aes.Encrypt(Encoding.UTF8.GetBytes("lab-only"));
            encrypted[encrypted.Length - 1] ^= 0xFF;

            try
            {
                aes.Decrypt(encrypted);
                Assert.Fail("Expected decrypt of tampered data to throw.");
            }
            catch
            {
                // expected
            }
        }
    }
}
