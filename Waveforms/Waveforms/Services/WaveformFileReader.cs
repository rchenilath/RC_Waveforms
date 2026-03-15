using System.Globalization;
using Waveforms.Models;

namespace Waveforms.IO
{
    public class WaveformFileReader : IWaveformReader
    {
        public List<WavePoint> ReadWaveformCsv(string csvPath)
        {
            if (String.IsNullOrEmpty(csvPath)) throw new ArgumentException("Path is required.", csvPath);
            if (!File.Exists(csvPath)) throw new FileNotFoundException("File not found.", csvPath);

            var points = new List<WavePoint>();

            foreach (string rawLine in File.ReadLines(csvPath))
            {
                if (string.IsNullOrWhiteSpace(rawLine)) continue;

                string line = rawLine.Trim();

                // Skip header line like: seconds,Volts
                if (line.StartsWith("seconds", StringComparison.OrdinalIgnoreCase)) continue;

                string[] parts = line.Split(',', ';', '\t');
                if (parts.Length < 2) continue;

                if (double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out double time) &&
                    double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out double volt))
                {
                    points.Add(new WavePoint { Seconds = time, Volts = volt });
                }
            }

            return points;
        }
    }
}