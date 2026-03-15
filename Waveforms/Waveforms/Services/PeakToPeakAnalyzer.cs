using Waveforms.Models;

namespace Waveforms.Analysis
{
    public class PeakToPeakAnalyzer : IWaveformAnalyzer
    {
        private const double PEAK_THRESHOLD_FRACTION = 0.60; 

        public double CalculateFrequency(List<WavePoint> points)
        {
            if (points == null) throw new ArgumentNullException("samples");
            if (points.Count < 3) return 0.0;

            // Get highest amplitude in file
            double maxAbs = points.Max(p => Math.Abs(p.Volts));
            if (maxAbs <= 0) return 0.0;

            // Keep only "strong" peaks near the highest amplitude (0.60)
            double peakThreshold = PEAK_THRESHOLD_FRACTION * maxAbs;

            var peakTimes = GetPeakTimes(points, peakThreshold);
            if (peakTimes.Count < 2) return 0.0;

            // Compute peak-to-peak periods
            var periods = GetPeakPeriods(peakTimes);
            if (periods.Count == 0) return 0.0;

            double avgPeriod = periods.Average();
            if (avgPeriod <= 0) return 0.0;

            return 1.0 / avgPeriod;
        }

            private List<double> GetPeakTimes(List<WavePoint> points, double peakThreshold)
            {
            var peakTimes = new List<double>();

            for (int i = 1; i < points.Count - 1; i++)
            {
                double vPrev = Math.Abs(points[i - 1].Volts);
                double vCurr = Math.Abs(points[i].Volts);
                double vNext = Math.Abs(points[i + 1].Volts);

                bool isLocalMax = vCurr > vPrev && vCurr >= vNext;
                bool isStrongPeak = vCurr >= peakThreshold;

                if (isLocalMax && isStrongPeak)
                {
                    peakTimes.Add(points[i].Seconds);
                }
            }
            return peakTimes;

        }
        private List<double> GetPeakPeriods(List<double> peakTimes)
        {
            var periods = new List<double>();
            for (int i = 1; i < peakTimes.Count; i++)
            {
                double dt = peakTimes[i] - peakTimes[i - 1];
                if (dt > 0) periods.Add(dt);
            }

            return periods;
        }
    }
}