using Microsoft.VisualStudio.TestTools.UnitTesting;
using Quasar.Common.Messages;
using System.Linq;

namespace Quasar.Common.Tests.Messages
{
    [TestClass]
    public class TypeRegistryTests
    {
        [TestMethod, TestCategory("Messages")]
        public void KnownMessageTypesCoverAllIMessageImplementations()
        {
            var reflected = typeof(IMessage).Assembly.GetTypes()
                .Where(t => typeof(IMessage).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract)
                .ToArray();

            CollectionAssert.AreEquivalent(reflected, TypeRegistry.KnownMessageTypes);
        }

        [TestMethod, TestCategory("Messages")]
        public void KnownMessageTypesHaveNoDuplicates()
        {
            Assert.AreEqual(TypeRegistry.KnownMessageTypes.Length,
                TypeRegistry.KnownMessageTypes.Distinct().Count());
        }

        [TestMethod, TestCategory("Messages")]
        public void RegisterKnownTypesIsIdempotent()
        {
            TypeRegistry.RegisterKnownTypes();
            TypeRegistry.RegisterKnownTypes();
            var subtypes = ProtoBuf.Meta.RuntimeTypeModel.Default[typeof(IMessage)].GetSubtypes();
            Assert.AreEqual(TypeRegistry.KnownMessageTypes.Length, subtypes.Length);
        }
    }
}
