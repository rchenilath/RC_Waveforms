using Waveforms.Analysis;
using Waveforms.IO;
using Waveforms.Output;

namespace Waveforms
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Prompt for input and output folder 
            string inputFolder = PromptForInputFolder("Enter full path to folder containing waveform files: ");
            string outputFolder = PromptForOutputFolder("Enter full path to output folder where CSV will be saved: ");
            string defaultFileName = "waveform-results.csv";
            string outputFilePath = Path.Combine(outputFolder, defaultFileName);
            if (File.Exists(outputFilePath))
            {
                Console.Write("Output file exists. Overwrite? (Y/N): ");
                string resp = Console.ReadLine() ?? String.Empty;
                if (!String.Equals(resp, "Y", StringComparison.OrdinalIgnoreCase))
                {
                    Console.Write("Enter alternate CSV file name (e.g. results.csv): ");
                    string alt = Console.ReadLine() ?? String.Empty;
                    if (String.IsNullOrWhiteSpace(alt))
                    {
                        Console.WriteLine("No filename provided, using default.");
                    }
                    else
                    {
                        outputFilePath = Path.Combine(outputFolder, alt);
                    }
                }
            }

            // Process starts
            Console.WriteLine();
            Console.WriteLine("Processing files...");
            Console.WriteLine();

            IWaveformReader reader = new WaveformFileReader();
            IWaveformAnalyzer analyzer = new PeakToPeakAnalyzer();
            IResultWriter writer = new CsvResultWriter(outputFilePath);

            var processor = new WaveformProcessor(reader, analyzer, writer);
            var results = processor.ProcessWaveforms(inputFolder);
            
            // Check any failed items after processing - Display those messages
            if (results.Count > 0)
            {
                foreach(var item in results)
                {  
                    Console.WriteLine(item); 
                }
            }
            else
            {
                Console.WriteLine($"Process Completed - Please check the output file {outputFilePath}");
            }
        }


        #region private members
        // Prompts the user until they provide an existing folder path.
        private static string PromptForInputFolder(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string path = Console.ReadLine() ?? String.Empty;
                path = path.Trim().Trim('"');

                if (String.IsNullOrWhiteSpace(path))
                {
                    Console.WriteLine("Input required. Please enter a folder path.");
                    continue;
                }

                if (!Directory.Exists(path))
                {
                    Console.WriteLine("Folder does not exist. Please enter a valid folder path.");
                    continue;
                }       

                // Basic check: must contain at least one file
                string[] files = Directory.GetFiles(path);
                if (files.Length == 0)
                {
                    Console.WriteLine("Folder does not contain any files. Please select a folder with waveform files.");
                    continue;
                }

                return path;
            }
        }

        // Prompts the user to create or enter an existing folder.
        private static string PromptForOutputFolder(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string path = Console.ReadLine() ?? String.Empty;
                path = path.Trim().Trim('"');

                if (String.IsNullOrWhiteSpace(path))
                {
                    Console.WriteLine("Output folder path required.");
                    continue;
                }

                if (Directory.Exists(path))
                {
                    return path;
                }

                Console.Write("Folder does not exist. Create it? (Y/N): ");
                string resp = Console.ReadLine() ?? String.Empty;
                if (String.Equals(resp, "Y", StringComparison.OrdinalIgnoreCase))
                {
                    try
                    {
                        Directory.CreateDirectory(path);
                        return path;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Failed to create folder: " + ex.Message);
                    }
                }
            }
        }

        #endregion private members
    }
}
