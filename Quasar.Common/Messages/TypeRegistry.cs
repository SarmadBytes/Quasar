using ProtoBuf.Meta;
using Quasar.Common.Messages.ReverseProxy;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Quasar.Common.Messages
{
    public static class TypeRegistry
    {
        /// <summary>
        /// Stable protobuf-net subtype tags. Order is part of the wire contract;
        /// append new message types at the end only.
        /// </summary>
        public static readonly Type[] KnownMessageTypes =
        {
            typeof(AskConsent),
            typeof(AskConsentResponse),
            typeof(ClientIdentification),
            typeof(ClientIdentificationResult),
            typeof(DoAskElevate),
            typeof(DoChangeRegistryValue),
            typeof(DoClientDisconnect),
            typeof(DoClientReconnect),
            typeof(DoClientUninstall),
            typeof(DoCloseConnection),
            typeof(DoCreateRegistryKey),
            typeof(DoCreateRegistryValue),
            typeof(DoDeleteRegistryKey),
            typeof(DoDeleteRegistryValue),
            typeof(DoKeyboardEvent),
            typeof(DoLoadRegistryKey),
            typeof(DoMouseEvent),
            typeof(DoPathDelete),
            typeof(DoPathRename),
            typeof(DoProcessEnd),
            typeof(DoProcessResponse),
            typeof(DoProcessStart),
            typeof(DoRenameRegistryKey),
            typeof(DoRenameRegistryValue),
            typeof(DoShellExecute),
            typeof(DoShellExecuteResponse),
            typeof(DoShowMessageBox),
            typeof(DoShutdownAction),
            typeof(DoStartupItemAdd),
            typeof(DoStartupItemRemove),
            typeof(DoVisitWebsite),
            typeof(DoWebcamStop),
            typeof(FileTransferCancel),
            typeof(FileTransferChunk),
            typeof(FileTransferComplete),
            typeof(FileTransferRequest),
            typeof(GetChangeRegistryValueResponse),
            typeof(GetConnections),
            typeof(GetConnectionsResponse),
            typeof(GetCreateRegistryKeyResponse),
            typeof(GetCreateRegistryValueResponse),
            typeof(GetDeleteRegistryKeyResponse),
            typeof(GetDeleteRegistryValueResponse),
            typeof(GetDesktop),
            typeof(GetDesktopResponse),
            typeof(GetDirectory),
            typeof(GetDirectoryResponse),
            typeof(GetDrives),
            typeof(GetDrivesResponse),
            typeof(GetKeyloggerLogsDirectory),
            typeof(GetKeyloggerLogsDirectoryResponse),
            typeof(GetMonitors),
            typeof(GetMonitorsResponse),
            typeof(GetPasswords),
            typeof(GetPasswordsResponse),
            typeof(GetProcesses),
            typeof(GetProcessesResponse),
            typeof(GetRegistryKeysResponse),
            typeof(GetRenameRegistryKeyResponse),
            typeof(GetRenameRegistryValueResponse),
            typeof(GetStartupItems),
            typeof(GetStartupItemsResponse),
            typeof(GetSystemInfo),
            typeof(GetSystemInfoResponse),
            typeof(ReverseProxyConnect),
            typeof(ReverseProxyConnectResponse),
            typeof(ReverseProxyData),
            typeof(ReverseProxyDisconnect),
            typeof(SetStatus),
            typeof(SetStatusFileManager),
            typeof(SetUserStatus)
        };

        /// <summary>
        /// The internal index of the message type.
        /// </summary>
        private static int _typeIndex;

        /// <summary>
        /// Registers every known <see cref="IMessage"/> with protobuf-net using stable tags.
        /// Safe to call more than once.
        /// </summary>
        public static void RegisterKnownTypes()
        {
            AddTypesToSerializer(typeof(IMessage), KnownMessageTypes);
        }

        /// <summary>
        /// Adds a Type to the serializer so a message can be properly serialized.
        /// </summary>
        /// <param name="parent">The parent type, i.e.: IMessage</param>
        /// <param name="type">Type to be added</param>
        public static void AddTypeToSerializer(Type parent, Type type)
        {
            if (type == null || parent == null)
                throw new ArgumentNullException();

            bool isAlreadyAdded = RuntimeTypeModel.Default[parent].GetSubtypes().Any(subType => subType.DerivedType.Type == type);

            if (!isAlreadyAdded)
                RuntimeTypeModel.Default[parent].AddSubType(++_typeIndex, type);
        }

        /// <summary>
        /// Adds Types to the serializer.
        /// </summary>
        /// <param name="parent">The parent type, i.e.: IMessage</param>
        /// <param name="types">Types to add.</param>
        public static void AddTypesToSerializer(Type parent, params Type[] types)
        {
            foreach (Type type in types)
                AddTypeToSerializer(parent, type);
        }

        /// <summary>
        /// Returns the stable set of packet types for the given parent (normally <see cref="IMessage"/>).
        /// </summary>
        public static IEnumerable<Type> GetPacketTypes(Type type)
        {
            if (type == null)
                throw new ArgumentNullException(nameof(type));

            return KnownMessageTypes.Where(p => type.IsAssignableFrom(p) && !p.IsInterface);
        }
    }
}
