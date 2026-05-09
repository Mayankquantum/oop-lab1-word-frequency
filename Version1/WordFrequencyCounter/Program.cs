using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace WordFrequencyCounter
{
    /// <summary>
    /// CLI entry point. Wires the three responsibility classes together:
    /// FileReader -> TextProcessor -> WordCounter.
    ///
    /// Usage:
    ///   WordFrequencyCounter &lt;directory&gt; [--top N]
    /// Default: prints the top 30 words.
    /// </summary>
    public class Program
    {
        public static int Main(string[] args)
        {
            if (args.Length == 0 || args[0] == "-h" || args[0] == "--help")
            {
                PrintUsage();
                return 0;
            }

            string directory = args[0];
            int topN = 30;

            // Tiny optional flag parser: --top <number>
            for (int i = 1; i < args.Length - 1; i++)
            {
                if (args[i] == "--top" && int.TryParse(args[i + 1], out int parsed) && parsed > 0)
                    topN = parsed;
            }

            try
            {
                Run(directory, topN);
                return 0;
            }
            catch (DirectoryNotFoundException ex)
            {
                Console.Error.WriteLine($"[ERROR] {ex.Message}");
                return 1;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[ERROR] Unexpected failure: {ex.Message}");
                return 2;
            }
        }

        private static void Run(string directory, int topN)
        {
            var stopwatch = Stopwatch.StartNew();

            var reader    = new FileReader(directory);
            var processor = new TextProcessor();
            var counter   = new WordCounter();

            string[] files = reader.GetTextFiles();
            if (files.Length == 0)
            {
                Console.WriteLine($"No .txt files found in '{directory}'.");
                return;
            }

            Console.WriteLine($"Found {files.Length} .txt file(s) in '{directory}':");
            foreach (var f in files)
            {
                var info = new FileInfo(f);
                Console.WriteLine($"  - {info.Name} ({info.Length / 1024.0:F1} KB)");
            }
            Console.WriteLine();

            // Stream each file through the pipeline.
            foreach (var path in files)
            {
                string content = reader.ReadFile(path);
                var words = processor.ExtractWords(content);
                counter.AddRange(words);
            }

            stopwatch.Stop();

            // Output summary and the top-N table.
            Console.WriteLine("==================== RESULTS ====================");
            Console.WriteLine($"Total word occurrences : {counter.TotalWordCount:N0}");
            Console.WriteLine($"Distinct words         : {counter.DistinctWordCount:N0}");
            Console.WriteLine($"Processing time        : {stopwatch.ElapsedMilliseconds} ms");
            Console.WriteLine();

            Console.WriteLine($"Top {topN} most frequent words:");
            Console.WriteLine($"{"Rank",-6}{"Word",-25}{"Count",10}");
            Console.WriteLine(new string('-', 41));

            int rank = 1;
            foreach (var kvp in counter.GetSortedResults().Take(topN))
            {
                Console.WriteLine($"{rank,-6}{kvp.Key,-25}{kvp.Value,10:N0}");
                rank++;
            }
        }

        private static void PrintUsage()
        {
            Console.WriteLine("Word Frequency Counter — Version 1");
            Console.WriteLine();
            Console.WriteLine("Usage:");
            Console.WriteLine("  WordFrequencyCounter <directory> [--top N]");
            Console.WriteLine();
            Console.WriteLine("Arguments:");
            Console.WriteLine("  <directory>   Folder containing .txt files to analyse.");
            Console.WriteLine("  --top N       How many of the most frequent words to print (default 30).");
        }
    }
}
