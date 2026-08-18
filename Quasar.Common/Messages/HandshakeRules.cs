namespace Quasar.Common.Messages
{
    /// <summary>
    /// Shared identification checks used by the server handshake and unit tests.
    /// </summary>
    public static class HandshakeRules
    {
        /// <summary>
        /// Hardware ids are SHA-256 hex strings (64 characters).
        /// </summary>
        public const int HardwareIdLength = 64;

        public static bool IsValidClientId(string id)
        {
            return !string.IsNullOrEmpty(id) && id.Length == HardwareIdLength;
        }
    }
}
