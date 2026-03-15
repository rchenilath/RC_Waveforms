using Moq;
using Waveforms.Analysis;
using Waveforms.IO;
using Waveforms.Models;
using Waveforms.Output;

namespace Waveforms.Tests
{
    [TestFixture]
    public class WaveformProcessorTests
    {
        [Test]
        public void ProcessWaveforms_ThrowsOnNullDependencies()
        {
            var mockReader = new Mock<IWaveformReader>();
            var mockAnalyzer = new Mock<IWaveformAnalyzer>();
            var mockWriter = new Mock<IResultWriter>();

            Assert.Throws<ArgumentNullException>(() =>
                 new WaveformProcessor(null, mockAnalyzer.Object, mockWriter.Object));

            Assert.Throws<ArgumentNullException>(() =>
                new WaveformProcessor(mockReader.Object, null, mockWriter.Object));

            Assert.Throws<ArgumentNullException>(() =>
                new WaveformProcessor(mockReader.Object, mockAnalyzer.Object, null));

        }

        [Test]
        public void ProcessWaveforms_ThrowsOnNullOrEmptyOrWhitespaceInput()
        {
            var mockReader = new Mock<IWaveformReader>();
            var mockAnalyzer = new Mock<IWaveformAnalyzer>();
            var mockWriter = new Mock<IResultWriter>();
            var proc = new WaveformProcessor(mockReader.Object, mockAnalyzer.Object, mockWriter.Object);

            Assert.Throws<ArgumentException>(() => proc.ProcessWaveforms(null));
            Assert.Throws<ArgumentException>(() => proc.ProcessWaveforms(string.Empty));
            Assert.Throws<ArgumentException>(() => proc.ProcessWaveforms("   "));
        }

        [Test]
        public void ProcessWaveforms_ThrowsWhenFolderMissing()
        {
            var mockReader = new Mock<IWaveformReader>();
            var mockAnalyzer = new Mock<IWaveformAnalyzer>();
            var mockWriter = new Mock<IResultWriter>();
            var proc = new WaveformProcessor(mockReader.Object, mockAnalyzer.Object, mockWriter.Object);

            string path = Path.Combine(Path.GetTempPath(), "wf_missing_" + Guid.NewGuid().ToString());
            // Ensure it does not exist
            if (Directory.Exists(path)) Directory.Delete(path, true);

            Assert.Throws<DirectoryNotFoundException>(() => proc.ProcessWaveforms(path));

        }

        [Test]
        public void ProcessWaveforms_WritesResults_ForAllFiles_Success()
        {
            string tempDir = Path.Combine(Path.GetTempPath(), "wf_process_" + Guid.NewGuid().ToString());
            Directory.CreateDirectory(tempDir);

            string file1 = Path.Combine(tempDir, "one.csv");
            string file2 = Path.Combine(tempDir, "two.csv");
            string file3 = Path.Combine(tempDir, "three.csv");

            File.WriteAllText(file1, ""); // contents not used by mock reader
            File.WriteAllText(file2, "");
            File.WriteAllText(file3, "");

            var mockReader = new Mock<IWaveformReader>();
            var mockAnalyzer = new Mock<IWaveformAnalyzer>();
            var mockWriter = new Mock<IResultWriter>();

            // Map filenames to frequencies
            var freqMap = new Dictionary<string, double>()
            {
                { Path.GetFileName(file1), 1.0 },
                { Path.GetFileName(file2), 2.5 },
                { Path.GetFileName(file3), 0.0 }
            };

            string lastPath = null;
            mockReader.Setup(r => r.ReadWaveformCsv(It.IsAny<string>()))
                .Returns((string p) =>
                {
                    lastPath = p;
                    return new List<WavePoint>();
                });

            mockAnalyzer.Setup(a => a.CalculateFrequency(It.IsAny<List<WavePoint>>()))
                .Returns((List<WavePoint> samples) =>
                {
                    string key = Path.GetFileName(lastPath ?? string.Empty);
                    if (freqMap.ContainsKey(key)) return freqMap[key];
                    return 0.0;
                });

            List<WaveformResult> writtenResults = null;
            mockWriter.Setup(w => w.WriteResults(It.IsAny<IEnumerable<WaveformResult>>()))
                .Callback<IEnumerable<WaveformResult>>(r => { writtenResults = new List<WaveformResult>(r); });

            var proc = new WaveformProcessor(mockReader.Object, mockAnalyzer.Object, mockWriter.Object);

            try
            {
                List<string> failed = proc.ProcessWaveforms(tempDir);
                Assert.That(failed.Count, Is.EqualTo(0), "Expected no failures");

                Assert.IsNotNull(writtenResults);
                Assert.That(writtenResults.Count, Is.EqualTo(3));

                // Results should contain entries for the files with expected frequencies
                var dict = new Dictionary<string, double>();
                foreach (WaveformResult r in writtenResults)
                {
                    dict[r.FileName] = r.FrequencyHz;
                }

                Assert.That(dict["one.csv"], Is.EqualTo(1.0));
                Assert.That(dict["two.csv"], Is.EqualTo(2.5));
                Assert.That(dict["three.csv"], Is.EqualTo(0.0));
            }
            finally
            {
                Directory.Delete(tempDir, true); 
            }
        }

        [Test]
        public void ProcessWaveforms_SkipsFileWhenReaderThrows_Success()
        {
            string tempDir = Path.Combine(Path.GetTempPath(), "wf_process_" + Guid.NewGuid().ToString());
            Directory.CreateDirectory(tempDir);

            string good = Path.Combine(tempDir, "good.csv");
            string bad = Path.Combine(tempDir, "bad.csv");
            File.WriteAllText(good, "");
            File.WriteAllText(bad, "");

            var mockReader = new Mock<IWaveformReader>();
            var mockAnalyzer = new Mock<IWaveformAnalyzer>();
            var mockWriter = new Mock<IResultWriter>();

            mockReader.Setup(r => r.ReadWaveformCsv(It.Is<string>(p => Path.GetFileName(p).Equals("bad.csv"))))
                .Throws(new InvalidOperationException("read failed"));

            mockReader.Setup(r => r.ReadWaveformCsv(It.Is<string>(p => !Path.GetFileName(p).Equals("bad.csv"))))
                .Returns(new List<WavePoint>());

            mockAnalyzer.Setup(a => a.CalculateFrequency(It.IsAny<List<WavePoint>>()))
                .Returns(1.23);

            List<WaveformResult> writtenResults = null;
            mockWriter.Setup(w => w.WriteResults(It.IsAny<IEnumerable<WaveformResult>>()))
                .Callback<IEnumerable<WaveformResult>>(r => { writtenResults = new List<WaveformResult>(r); });

            var proc = new WaveformProcessor(mockReader.Object, mockAnalyzer.Object, mockWriter.Object);

            try
            {
                List<string> failed = proc.ProcessWaveforms(tempDir);

                // One failure expected for bad.csv
                Assert.That(failed.Count, Is.EqualTo(1));
                Assert.IsTrue(failed[0].Contains("bad.csv"));

                // Writer should have received the good file only
                Assert.IsNotNull(writtenResults);
                Assert.That(writtenResults.Count, Is.EqualTo(1));
                Assert.That(writtenResults[0].FileName, Is.EqualTo("good.csv"));
            }
            finally
            {
                Directory.Delete(tempDir, true);
            }
        }

       
        [Test]
        public void ProcessWaveforms_IgnoreInvalid_Success()
        {
            string tempDir = Path.Combine(Path.GetTempPath(), "wf_process_" + Guid.NewGuid().ToString());
            Directory.CreateDirectory(tempDir);

            string f = Path.Combine(tempDir, "only.csv");
            File.WriteAllText(f, "");

            var mockReader = new Mock<IWaveformReader>();
            var mockAnalyzer = new Mock<IWaveformAnalyzer>();
            var mockWriter = new Mock<IResultWriter>();

            mockReader.Setup(r => r.ReadWaveformCsv(It.IsAny<string>()))
                .Returns(new List<WavePoint>());

            mockAnalyzer.Setup(a => a.CalculateFrequency(It.IsAny<List<WavePoint>>()))
                .Returns(7.77);

            mockWriter.Setup(w => w.WriteResults(It.IsAny<IEnumerable<WaveformResult>>()))
                .Throws(new InvalidOperationException("Write failure"));

            var proc = new WaveformProcessor(mockReader.Object, mockAnalyzer.Object, mockWriter.Object);

            try
            {
                List<string> failed = proc.ProcessWaveforms(tempDir);

                Assert.That(failed.Count, Is.EqualTo(1));
                Assert.IsTrue(failed[0].StartsWith("Failed to write CSV - Error:"));
                Assert.IsTrue(failed[0].Contains("Write failure"));
            }
            finally
            {
                Directory.Delete(tempDir, true); 
            }
        }
    }
}