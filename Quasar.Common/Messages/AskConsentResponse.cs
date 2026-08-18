using ProtoBuf;
using Quasar.Common.Enums;

namespace Quasar.Common.Messages
{
    [ProtoContract]
    public class AskConsentResponse : IMessage
    {
        [ProtoMember(1)]
        public int RequestId { get; set; }

        [ProtoMember(2)]
        public ConsentFeature Feature { get; set; }

        [ProtoMember(3)]
        public bool Granted { get; set; }
    }
}
