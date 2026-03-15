using System.Globalization;
using Waveforms.Models;
using Waveforms.Output;

namespace Waveforms.Tests
{
    [TestFixture]
    public class CsvResultWriterTests
    {
        [Test]
        public void WriteResults_ThrowsOnEmptyOutputPath()
        {
            var writerEmpty = new CsvResultWriter(string.Empty);
            Assert.Throws<ArgumentException>(() => writerEmpty.WriteResults(new List<WaveformResult>()));
        }

        [Test]
        public void WriteResults_ThrowsOnNullResults()
        {
            var writerNull = new CsvResultWriter(null);
            Assert.Throws<ArgumentException>(() => writerNull.WriteResults(new List<WaveformResult>()));
        }

        [Test]
        public void WriteResults_WritesHeaderAndSortedRows_Success()
        {
            string path = Path.Combine(Path.GetTempPath(), "csvwriter_sorted_" + Guid.NewGuid().ToString() + ".csv");
            var writer = new CsvResultWriter(path);

            var results = new List<WaveformResult>
            {
                new WaveformResult { FileName = "b.txt", FrequencyHz = 200.0 },
                new WaveformResult { FileName = "a.txt", FrequencyHz = 100.123456 },
                new WaveformResult { FileName = "c.txt", FrequencyHz = 300.5 }
            };

            try
            {
                writer.WriteResults(results);

                string[] lines = File.ReadAllLines(path);
                Assert.That(lines.Length, Is.EqualTo(4), "Expected header + 3 rows");
                Assert.That(lines[0], Is.EqualTo("Filename,FrequencyHz"));

                Assert.That(lines[1], Is.EqualTo("a.txt" + "," + 100.123456.ToString("F6", CultureInfo.InvariantCulture)));
                Assert.That(lines[2], Is.EqualTo("b.txt" + "," + 200.0.ToString("F6", CultureInfo.InvariantCulture)));
                Assert.That(lines[3], Is.EqualTo("c.txt" + "," + 300.5.ToString("F6", CultureInfo.InvariantCulture)));
            }
            finally
            {
                if (File.Exists(path)) File.Delete(path);
            }
        }

        [Test]
        public void WriteResults_CreatesDirectoryIfMissing_Success()
        {
            string dir = Path.Combine(Path.GetTempPath(), "csvwriter_dir_" + Guid.NewGuid().ToString());
            string path = Path.Combine(dir, "out.csv");
            var writer = new CsvResultWriter(path);

            var results = new List<WaveformResult>
            {
                new WaveformResult { FileName = "one.txt", FrequencyHz = 9.99 }
            };

            try
            {
                // Ensure directory does not exist initially
                if (Directory.Exists(dir)) Directory.Delete(dir, true);

                writer.WriteResults(results);

                Assert.IsTrue(Directory.Exists(dir), "Expected writer to create missing directory");
                Assert.IsTrue(File.Exists(path), "Expected output file to be created");

                // Write again to ensure overwrite behavior
                // Put some different content first
                File.WriteAllText(path, "OLD_CONTENT");
                writer.WriteResults(results);

                string[] lines = File.ReadAllLines(path);
                Assert.That(lines[0], Is.EqualTo("Filename,FrequencyHz"));
            }
            finally
            {
                if (Directory.Exists(dir)) Directory.Delete(dir, true);
            }
        }
    }
}