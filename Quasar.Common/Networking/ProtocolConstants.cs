namespace Quasar.Common.Networking
{
    /// <summary>
    /// On-the-wire framing limits shared by client, server, and tests.
    /// </summary>
    public static class ProtocolConstants
    {
        /// <summary>
        /// Size of the little-endian payload length prefix in bytes.
        /// </summary>
        public const int HeaderSize = 4;

        /// <summary>
        /// Maximum protobuf payload size in bytes (5 MB).
        /// </summary>
        public const int MaxMessageSize = (1024 * 1024) * 5;

        public static bool IsValidPayloadLength(int length)
        {
            return length > 0 && length <= MaxMessageSize;
        }
    }
}
