using System;
using System.Collections.Generic;
using System.IO;

namespace WordFrequencyCounter
{
    /// <summary>
    /// Responsible for locating .txt files in a given directory and
    /// reading their contents from disk.
    /// Single Responsibility: file system access only.
    /// </summary>
    public class FileReader
    {
        private readonly string _directoryPath;

        public FileReader(string directoryPath)
        {
            if (string.IsNullOrWhiteSpace(directoryPath))
                throw new ArgumentException("Directory path cannot be empty.", nameof(directoryPath));

            _directoryPath = directoryPath;
        }

        /// <summary>
        /// Returns the full paths of all .txt files in the configured directory.
        /// Throws DirectoryNotFoundException if the directory does not exist.
        /// </summary>
        public string[] GetTextFiles()
        {
            if (!Directory.Exists(_directoryPath))
            {
                throw new DirectoryNotFoundException(
                    $"Directory not found: {_directoryPath}");
            }

            return Directory.GetFiles(_directoryPath, "*.txt", SearchOption.TopDirectoryOnly);
        }

        /// <summary>
        /// Reads the entire contents of a single file.
        /// I/O errors are caught and reported; an empty string is returned on failure
        /// so a single bad file does not abort processing of the whole batch.
        /// </summary>
        public string ReadFile(string filePath)
        {
            try
            {
                return File.ReadAllText(filePath);
            }
            catch (IOException ex)
            {
                Console.Error.WriteLine($"[WARN] Could not read '{filePath}': {ex.Message}");
                return string.Empty;
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.Error.WriteLine($"[WARN] Access denied for '{filePath}': {ex.Message}");
                return string.Empty;
            }
        }

        /// <summary>
        /// Reads every .txt file in the directory and returns a dictionary
        /// keyed by file name with the full text as the value.
        /// </summary>
        public Dictionary<string, string> ReadAllFiles()
        {
            var contents = new Dictionary<string, string>();
            foreach (string path in GetTextFiles())
            {
                string fileName = Path.GetFileName(path);
                contents[fileName] = ReadFile(path);
            }
            return contents;
        }
    }
}
