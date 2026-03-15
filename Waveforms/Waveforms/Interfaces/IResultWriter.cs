using System.Collections.Generic;
using Waveforms.Models;

namespace Waveforms.Output
{
    public interface IResultWriter
    {
        void WriteResults(IEnumerable<WaveformResult> results);
    }
}