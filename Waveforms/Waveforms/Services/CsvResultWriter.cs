using System.Globalization;
using Waveforms.Models;

namespace Waveforms.Output
{
    public class CsvResultWriter : IResultWriter
    {
        private readonly string _outputPath;
        public CsvResultWriter(string outputPath)
        {
            _outputPath = outputPath;
        }

        public void WriteResults(IEnumerable<WaveformResult> results)
        {
            if (String.IsNullOrEmpty(_outputPath)) 
                throw new ArgumentException("Output path is not provided.", _outputPath);

            if (results == null || results.Count() == 0) 
                throw new ArgumentNullException("No waveform data to process.");

            string directory = Path.GetDirectoryName(_outputPath);

            if (!String.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            List<WaveformResult> sorted = results.OrderBy(r => r.FrequencyHz).ToList();

            using (StreamWriter sw = new StreamWriter(_outputPath, false))
            {
                // Write header
                sw.WriteLine("Filename,FrequencyHz");

                foreach (WaveformResult r in sorted)
                {
                    string freqText = r.FrequencyHz.ToString("F6", CultureInfo.InvariantCulture);
                    string safeFileName = r.FileName ?? String.Empty;

                    // TO-DO Check invalid chars in the file name

                    sw.WriteLine(safeFileName + "," + freqText);
                }
            }
        }
    }
}