using Waveforms.IO;
using Waveforms.Models;

namespace Waveforms.Tests
{
    [TestFixture]
    public class WaveformFileReaderTests
    {
        private string _tempDir;

        [SetUp]
        public void SetUp()
        {
            _tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            Directory.CreateDirectory(_tempDir);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_tempDir))
            {
               Directory.Delete(_tempDir, true);
            }
        }

        #region helper methods
        private string TempFile(string name = "data.csv")
        {
            return Path.Combine(_tempDir, name);
        }

        // Helper to write lines
        private void WriteLines(string path, IEnumerable<string> lines)
        {
            File.WriteAllLines(path, System.Linq.Enumerable.ToArray(lines));
        }
        #endregion


        [Test]
        public void ReadWaveformCsv_NullOrEmptyPath_ThrowsArgumentException()
        {
            var reader = new WaveformFileReader();
            Assert.Throws<ArgumentException>(() => reader.ReadWaveformCsv(null!));
            Assert.Throws<ArgumentException>(() => reader.ReadWaveformCsv(string.Empty));
        }

        [Test]
        public void ReadWaveCsv_FileNotFound_ThrowsFileNotFoundException()
        {
            var reader = new WaveformFileReader();
            string missing = Path.Combine(_tempDir, "does-not-exist.csv");
            Assert.Throws<FileNotFoundException>(() => reader.ReadWaveformCsv(missing));
        }

        [Test]
        public void ReadWaveCsv_HeaderWithTwoColumns_Success()
        {
            string path = TempFile("two_column_with_header.csv");
            var lines = new[]
            {
                "Seconds,Volts",
                "0,0.01",
                "0.000001,0.02"
            };
            WriteLines(path, lines);

            var reader = new WaveformFileReader();
            List<WavePoint> points = reader.ReadWaveformCsv(path);

            Assert.That(points, Is.Not.Null);
            Assert.That(points.Count, Is.EqualTo(2));

            Assert.That(points[0].Seconds, Is.EqualTo(0.0));
            Assert.That(points[0].Volts, Is.EqualTo(0.01));
            Assert.That(points[1].Seconds, Is.EqualTo(0.000001));
            Assert.That(points[1].Volts, Is.EqualTo(0.02));
        }

        [Test]
        public void ReadWaveCsv_NoHeader_ParsesFirstLineAsData_Success()
        {
            string path = TempFile("no_header.csv");
            var lines = new[]
            {
                "0,0.1",
                "0.5,0.2"
            };
            WriteLines(path, lines);

            var reader = new WaveformFileReader();
            List<WavePoint> points = reader.ReadWaveformCsv(path);

            Assert.That(points.Count, Is.EqualTo(2));
            Assert.That(points[0].Seconds, Is.EqualTo(0.0));
            Assert.That(points[0].Volts, Is.EqualTo(0.1));
        }

        [Test]
        public void ReadWaveCsv_TabDelimiter_ParsesData_Success()
        {
            string path = TempFile("tab_delim.csv");
            // Use tab between columns
            var lines = new[]
            {
                "Seconds\tVolts",
                "0\t0.5",
                "1\t1.0"
            };
            WriteLines(path, lines);

            var reader = new WaveformFileReader();
            var points = reader.ReadWaveformCsv(path);

            Assert.That(points.Count, Is.EqualTo(2));
            Assert.That(points[1].Seconds, Is.EqualTo(1.0));
            Assert.That(points[1].Volts, Is.EqualTo(1.0));
        }

        [Test]
        public void ReadWaveCsv_SemicolonDelimiter_ParsesData_Success()
        {
            string path = TempFile("semi_colon.csv");
            var lines = new[]
            {
                "Seconds;Volts",
                "0;0.25",
                "0.1;0.75"
            };
            WriteLines(path, lines);

            var reader = new WaveformFileReader();
            var points = reader.ReadWaveformCsv(path);

            Assert.That(points.Count, Is.EqualTo(2));
            Assert.That(points[0].Volts, Is.EqualTo(0.25));
        }

        [Test]
        public void ReadWaveCsv_ScientificNotation_ParsesValues_Success()
        {
            string path = TempFile("sci.csv");
            // sample like shown in screenshot: scientific notation
            var lines = new[]
            {
                "Seconds,Volts",
                "0,0.0282761",
                "9.280473E-09,0.0282761"
            };
            WriteLines(path, lines);

            var reader = new WaveformFileReader();
            var points = reader.ReadWaveformCsv(path);

            Assert.That(points.Count, Is.EqualTo(2));
            Assert.That(points[1].Seconds, Is.EqualTo(9.280473E-09));
            Assert.That(points[1].Volts, Is.EqualTo(0.0282761));
        }

        [Test]
        public void ReadWaveCsv_IgnoresInvalidOrShortLines_Success()
        {
            string path = TempFile("invalid_lines.csv");
            var lines = new[]
            {
                "Seconds,Volts",
                "",                     // blank
                "garbage",              // single value - ignored
                "0.0,notanumber",       // second value invalid - ignored
                "0.0,0.5",              // valid
                "1.0,1.5,extra"         // extra columns - method uses first two -> valid
            };
            WriteLines(path, lines);

            var reader = new WaveformFileReader();
            var points = reader.ReadWaveformCsv(path);

            Assert.That(points.Count, Is.EqualTo(2));
            Assert.That(points[0].Volts, Is.EqualTo(0.5));
            Assert.That(points[1].Seconds, Is.EqualTo(1.0));
            Assert.That(points[1].Volts, Is.EqualTo(1.5));
        }

        [Test]
        public void ReadWaveCsv_ExtraColumns_UsesFirstTwoColumns_Success()
        {
            string path = TempFile("extra_cols.csv");
            var lines = new[]
            {
                "Seconds,Volts,Meta",
                "0,0.11,foo",
                "0.1,0.22,bar"
            };
            WriteLines(path, lines);

            var reader = new WaveformFileReader();
            var points = reader.ReadWaveformCsv(path);

            Assert.That(points.Count, Is.EqualTo(2));
            Assert.That(points[0].Volts, Is.EqualTo(0.11));
            Assert.That(points[1].Volts, Is.EqualTo(0.22));
        }

        [Test]
        public void ReadWaveCsv_EmptyFile_ReturnsEmptyList()
        {
            string path = TempFile("empty.csv");
            File.WriteAllText(path, string.Empty);

            var reader = new WaveformFileReader();
            var points = reader.ReadWaveformCsv(path);

            Assert.That(points, Is.Not.Null);
            Assert.That(points.Count, Is.EqualTo(0));
        }
    }
}