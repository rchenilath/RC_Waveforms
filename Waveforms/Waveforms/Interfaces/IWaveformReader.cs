using System.Collections.Generic;
using Waveforms.Models;

namespace Waveforms.IO
{
    public interface IWaveformReader
    {
        List<WavePoint> ReadWaveformCsv(string csvPath);
    }
}