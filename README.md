**Waveforms - Key Objectives**

  Provided a set of random waveforms in CSV format, the key objective of this task is to write a C# application that calculate the frequency of the highest amplitude wave in each file.
  
  Each CSV file has got a list of waveform data for “Seconds” and “Volts”.
  
  The output of this application should be a CSV file contains result data (frequency) with columns “Filename” and Frequency”. 
  
  The output data should be sorted by ascending frequency.


**Design Considerations**

  The application will be written as a Windows Console application.

  On running the application, the user will be prompted to enter:
  
    Input folder name (folder containing waveform files)
    
    Output folder name (to save the result file) 

  Once the user selected valid folders, the application starts process the waveform files and notifies once the process completed successfully. 

  The system designed to process all valid files/data and skips any files that failed (partial success). 

  Unsuccessful files (with any other errors) will be reported back on completion of the process. 

  Below are the main design components:

  IWaveformProcessor: 
  
    •	Provide a façade to process waveform data to read, process and write results data. 
    
    •	Accepts the input folder name as parameter (from user input) and process waveform data by delegating read, process, write responsibilities to corresponding services.

  IWaveformReader: 
  
    •	Responsible for reading a CSV file and return a collection of extracted waveform data (Seconds and Volts) – consumed by IWaveformProcessor. 

  IWaveformAnalyzer: 
  
    •	Responsible for calculating frequency. Process the collection of wavepoint data (returned from IWaveformReader) and return the calculated the frequency - consumed by IWaveformProcessor.

  IResultWriter:

  •	Responsible for writing output result data - consumed by IWaveformProcessor.
  
 

**Assumptions**

  •	The application can be developed as Windows Console application.
  
  •	As the requirement is not clear about CSV file location from where the application should read. Console application prompts for input and output folders - So, it is expected to select the folder where the generated waveform CSV files are copied.
  
  •	Assuming the folder contains only CSV files – no other file types are expected.
  
  •	Each CSV file has headers with columns “Seconds” and “Volts” 
  
  •	Program.cs code (user interaction) is not unit tested as it is assumed that the UI part of this requirement is not critical.
  
  •	Frequency calculation logic – As the requirement not specifically give clarity on how to calculate frequency, the system uses simple Peak-to-Peak logic. However, the feature is extensible if need different implementation. 
  

**Potential Improvements Areas**

  •	Current unit tests coverage may not be adequate due to time constraints (scope for more unit/integration tests)
  
  •	File name validations – improvement scope for more validation to file (invalid/special chars etc)
  
  •	Scope for improvement in code for hard coded values and make it cleaner.
  
  •	Scope for improvements in WaveformProcessor/ CsvResultWriter to return the results in a better way
  

**Unit Tests (Initial assessment)**

  Waveform Processor Tests
  
    •	Test for null dependencies
    
    •	Test for null/empty/whitespace inputs
    
    •	Test for Folder missing
    
    •	Test for valid scenario – multiple files with valid data and writing with success
    
    •	Test for skipping invalid files
    
    •	Test for csv reader failure
    
    •	Test for csv write failure 
    
  Waveform File Reader Tests
  
    •	Test for null/empty folder
    
    •	Test for no file found
    
    •	Test with missing volts data for some items
    
    •	Test for file without header
    
    •	Test for different separators (tab/semicolumn)
    
    •	Test for invalid/blank lines in the file
    
    •	Test with extra columns (other than Seconds and Volts)
    
  Frequecny Calculator Test (PeakToPeak)
  
    •	Test for insufficient points
    
    •	Test with all zero voltage data
    
    •	Test for condition when no strong peaks
    
    •	Test for valid condition – with regular peaks
    
    •	Test with a mix of strong and week peaks
    
  Result CSV writer Tests
  
    •	Test for empty output path
    
    •	Test for condition with no results 
    
    •	Test for valid condition – write CSV file with output
    
    •	Test with missing output directory
    


