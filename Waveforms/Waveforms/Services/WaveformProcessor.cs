using Waveforms.Analysis;
using Waveforms.IO;
using Waveforms.Models;
using Waveforms.Output;

namespace Waveforms
{
    public class WaveformProcessor : IWaveformProcessor
    {
        private readonly IWaveformReader _reader;
        private readonly IWaveformAnalyzer _analyzer;
        private readonly IResultWriter _writer;

        public WaveformProcessor(IWaveformReader reader, IWaveformAnalyzer analyzer, IResultWriter writer) 
        {
            _reader = reader ?? throw new ArgumentNullException(nameof(reader));
            _analyzer = analyzer ?? throw new ArgumentNullException(nameof(analyzer));
            _writer = writer ?? throw new ArgumentNullException(nameof(writer));
        }

        public List<string> ProcessWaveforms(string inputFolder)
        {
            if (string.IsNullOrWhiteSpace(inputFolder)) 
                throw new ArgumentException("Input folder path is required.", nameof(inputFolder));

            if (!Directory.Exists(inputFolder))
                throw new DirectoryNotFoundException($"Input folder does not exist: {inputFolder}");

            var results = new List<string>();

            // Get files from the input folder
            var files = GetFiles(inputFolder, ref results);

            // Process Files
            var waveformList = ProcessFiles(files, ref results);

            // Write Output file
            WriteCsvFile(waveformList, ref results);

            return results;
        }

        private string[] GetFiles(string inputFolder, ref List<string> results)
        {
            var files = Directory.GetFiles(inputFolder);

            // If no files present in the folder - record this to notify the caller
            if (files == null || files.Length == 0)
            {
                results.Add($"No files present in the folder {inputFolder}");
            }
            return files;
        }
        private List<WaveformResult> ProcessFiles(string[] files, ref List<string> results)
        {
            var waveformList = new List<WaveformResult>();

            // Read each file and process waveform data - if some files failed, record it and continue. 
            foreach (var file in files)
            {
                try
                {
                    var samples = _reader.ReadWaveformCsv(file);
                    double frequency = _analyzer.CalculateFrequency(samples);

                    waveformList.Add(new WaveformResult
                    {
                        FileName = Path.GetFileName(file),
                        FrequencyHz = frequency
                    });
                }
                catch (Exception ex)
                {
                    results.Add($"Unable to process {Path.GetFileName(file)}: {ex.Message}");
                }
            }
            if (waveformList.Count == 0)
                results.Add($"No waveform data to process.");

            return waveformList;
        }

        private void WriteCsvFile(List<WaveformResult> waveformList, ref List<string> results)
        {
            try
            {
                _writer.WriteResults(waveformList);

            }
            catch (Exception ex)
            {
                results.Add($"Failed to write CSV - Error: {ex.Message}");
            }
        }

    }
}
