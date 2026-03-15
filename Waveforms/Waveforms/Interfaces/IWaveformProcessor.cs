using System.Collections.Generic;
using Waveforms.Models;

namespace Waveforms.IO
{
    public interface IWaveformProcessor
    {
        List<string> ProcessWaveforms(string inputFolder);
    }
}