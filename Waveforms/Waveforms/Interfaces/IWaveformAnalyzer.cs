using System.Collections.Generic;
using Waveforms.Models;

namespace Waveforms.Analysis
{
    public interface IWaveformAnalyzer
    {
        double CalculateFrequency(List<WavePoint> points);
    }
}