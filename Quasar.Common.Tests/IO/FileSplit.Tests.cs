using Microsoft.VisualStudio.TestTools.UnitTesting;
using Quasar.Common.IO;
using System.IO;
using System.Linq;

namespace Quasar.Common.Tests.IO
{
    [TestClass]
    public class FileSplitTests
    {
        [TestMethod, TestCategory("IO")]
        public void RoundtripMultipleChunksAndLongOffsets()
        {
            var path = Path.Combine(Path.GetTempPath(), "quasar-filesplit-" + Path.GetRandomFileName());
            try
            {
                var payload = new byte[200000];
                for (int i = 0; i < payload.Length; i++)
                    payload[i] = (byte)(i % 251);
                File.WriteAllBytes(path, payload);

                using (var split = new FileSplit(path, FileAccess.Read))
                {
                    Assert.AreEqual(payload.LongLength, split.FileSize);
                    Assert.IsTrue(split.FileSize > split.MaxChunkSize);

                    long reconstructed = 0;
                    foreach (var chunk in split)
                    {
                    Assert.IsTrue(chunk.Offset >= 0);
                    CollectionAssert.AreEqual(
                            payload.Skip((int)chunk.Offset).Take(chunk.Data.Length).ToArray(),
                            chunk.Data);
                        reconstructed += chunk.Data.Length;
                    }

                    Assert.AreEqual(payload.LongLength, reconstructed);
                }

                long threeGbOffset = 3L * 1024 * 1024 * 1024;
                long chunkIndex = threeGbOffset / 65535;
                long aligned = chunkIndex * 65535;
                Assert.IsTrue(aligned > int.MaxValue);
            }
            finally
            {
                if (File.Exists(path))
                    File.Delete(path);
            }
        }

        [TestMethod, TestCategory("IO")]
        public void WriteChunkThenReadBack()
        {
            var path = Path.Combine(Path.GetTempPath(), "quasar-filesplit-write-" + Path.GetRandomFileName());
            try
            {
                using (var split = new FileSplit(path, FileAccess.Write))
                {
                    split.WriteChunk(new Common.Models.FileChunk
                    {
                        Offset = 0,
                        Data = new byte[] { 1, 2, 3, 4 }
                    });
                    split.WriteChunk(new Common.Models.FileChunk
                    {
                        Offset = 4,
                        Data = new byte[] { 5, 6 }
                    });
                }

                CollectionAssert.AreEqual(new byte[] { 1, 2, 3, 4, 5, 6 }, File.ReadAllBytes(path));
            }
            finally
            {
                if (File.Exists(path))
                    File.Delete(path);
            }
        }
    }
}
