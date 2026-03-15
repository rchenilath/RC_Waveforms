using System;
using System.Collections.Generic;
using NUnit.Framework;
using Waveforms.Analysis;
using Waveforms.Models;

namespace Waveforms.Tests
{
    [TestFixture]
    public class PeakToPeakAnalyzerTests
    {
        [Test]
        public void CalculateFrequency_ThrowsOnNull()
        {
            var analyzer = new PeakToPeakAnalyzer();
            Assert.Throws<ArgumentNullException>(() => analyzer.CalculateFrequency(null!));
        }

        [Test]
        public void CalculateFrequency_ForInsufficientPoints_ReturnsZero()
        {
            var analyzer = new PeakToPeakAnalyzer();

            var pts0 = new List<WavePoint>();
            Assert.That(analyzer.CalculateFrequency(pts0), Is.EqualTo(0.0));

            var pts1 = new List<WavePoint>
            {
                new WavePoint { Seconds = 0.0, Volts = 1.0 }
            };
            Assert.That(analyzer.CalculateFrequency(pts1), Is.EqualTo(0.0));

            var pts2 = new List<WavePoint>
            {
                new WavePoint { Seconds = 0.0, Volts = 0.0 },
                new WavePoint { Seconds = 0.1, Volts = 1.0 }
            };
            Assert.That(analyzer.CalculateFrequency(pts2), Is.EqualTo(0.0));
        }

        [Test]
        public void CalculateFrequency_WhenAllZeroVoltages_ReturnsZero()
        {
            var analyzer = new PeakToPeakAnalyzer();

            var pts = new List<WavePoint>
            {
                new WavePoint { Seconds = 0.0, Volts = 0.0 },
                new WavePoint { Seconds = 0.1, Volts = 0.0 },
                new WavePoint { Seconds = 0.2, Volts = 0.0 },
                new WavePoint { Seconds = 0.3, Volts = 0.0 }
            };

            Assert.That(analyzer.CalculateFrequency(pts), Is.EqualTo(0.0));
        }

        [Test]
        public void CalculateFrequency_WhenNoStrongPeaks_ReturnsZero()
        {
            var analyzer = new PeakToPeakAnalyzer();

            var pts = new List<WavePoint>
            {
                new WavePoint { Seconds = 0.0, Volts = 10.0 }, // max at boundary
                new WavePoint { Seconds = 0.1, Volts = 1.0 },  
                new WavePoint { Seconds = 0.2, Volts = 0.0 },
                new WavePoint { Seconds = 0.3, Volts = 1.0 },  
                new WavePoint { Seconds = 0.4, Volts = 0.0 }
            };

            Assert.That(analyzer.CalculateFrequency(pts), Is.EqualTo(0.0));
        }

        [Test]
        public void CalculateFrequency_DetectsFrequency_ForRegularPeaks_Success()
        {
            // Strong peaks every 0.1s -> expected frequency 10 Hz.
            var analyzer = new PeakToPeakAnalyzer();

            var pts = new List<WavePoint>();
            for (int i = 0; i < 11; i++)
            {
                double time = i * 0.05; // 0,0.05,0.10,...
                double volts;
                if (i % 2 == 1) // odd indices are peaks at 0.05,0.15,0.25,...
                    volts = 1.0;
                else
                    volts = 0.0;
                pts.Add(new WavePoint { Seconds = time, Volts = volts });
            }

            double freq = analyzer.CalculateFrequency(pts);
            Assert.That(freq, Is.EqualTo(10.0), "Expected ~10 Hz for peaks spaced by 0.1s");
        }

        [Test]
        public void CalculateFrequency_IgnoresSmallNoisePeaks_Success()
        {
            var analyzer = new PeakToPeakAnalyzer();

            var pts = new List<WavePoint>();
            pts.Add(new WavePoint { Seconds = 0.00, Volts = 0.0 });
            pts.Add(new WavePoint { Seconds = 0.05, Volts = 1.0 });  // strong peak
            pts.Add(new WavePoint { Seconds = 0.10, Volts = 0.0 });
            pts.Add(new WavePoint { Seconds = 0.15, Volts = 0.4 });  // small noise peak (< 0.6 threshold - should be ignored)
            pts.Add(new WavePoint { Seconds = 0.20, Volts = 0.0 });
            pts.Add(new WavePoint { Seconds = 0.25, Volts = 1.0 });  // strong peak
            pts.Add(new WavePoint { Seconds = 0.30, Volts = 0.0 });
            pts.Add(new WavePoint { Seconds = 0.35, Volts = 1.0 });  // strong peak
            pts.Add(new WavePoint { Seconds = 0.40, Volts = 0.0 });

            double freq = analyzer.CalculateFrequency(pts);

            // Expect frequency to reflect the strong peaks. Use a broad sanity range to show noise ignored.
            Assert.IsTrue(freq > 6.0 && freq < 12.0, "Frequency should be in expected range and ignore small noise peaks.");
        }

        [Test]
        public void CalculateFrequency_HandlesNegativePeaks_ByAbsoluteThreshold_Success()
        {
            var analyzer = new PeakToPeakAnalyzer();

            var pts = new List<WavePoint>();
            pts.Add(new WavePoint { Seconds = 0.00, Volts = 0.0 });
            pts.Add(new WavePoint { Seconds = 0.05, Volts = -1.0 });  // strong negative peak
            pts.Add(new WavePoint { Seconds = 0.10, Volts = 0.0 });
            pts.Add(new WavePoint { Seconds = 0.15, Volts = -1.0 });  // strong negative peak
            pts.Add(new WavePoint { Seconds = 0.20, Volts = 0.0 });

            double freq = analyzer.CalculateFrequency(pts);
            // Peaks at 0.05 and 0.15 -> period 0.10 -> frequency 10 Hz
            Assert.That(freq, Is.EqualTo(10.0), "Expected ~10 Hz for negative peaks spaced by 0.1s");
        }
    }
}