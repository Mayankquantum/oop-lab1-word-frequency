using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace WordFrequencyCounter
{
    /// <summary>
    /// CLI entry point for Version 2.
    ///
    /// Usage:
    ///   WordFrequencyCounter &lt;directory&gt; [--n N] [--m M] [--top N]
    /// Defaults: N=5, M=2, Top=30.
    ///
    /// Example: a word longer than 5 letters will have its last 2 characters
    /// trimmed off before being counted ("running" -> "runni", "happily" -> "happi").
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
            int n = 5;
            int m = 2;
            int topN = 30;

            // Tiny optional flag parser
            for (int i = 1; i < args.Length - 1; i++)
            {
                switch (args[i])
                {
                    case "--n":
                        if (int.TryParse(args[i + 1], out int parsedN) && parsedN > 0) n = parsedN;
                        break;
                    case "--m":
                        if (int.TryParse(args[i + 1], out int parsedM) && parsedM >= 0) m = parsedM;
                        break;
                    case "--top":
                        if (int.TryParse(args[i + 1], out int parsedTop) && parsedTop > 0) topN = parsedTop;
                        break;
                }
            }

            try
            {
                Run(directory, n, m, topN);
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

        private static void Run(string directory, int n, int m, int topN)
        {
            var stopwatch = Stopwatch.StartNew();

            var reader    = new FileReader(directory);
            var processor = new TrimmingTextProcessor(n, m);
            var counter   = new WordCounter();

            string[] files = reader.GetTextFiles();
            if (files.Length == 0)
            {
                Console.WriteLine($"No .txt files found in '{directory}'.");
                return;
            }

            Console.WriteLine($"Word Frequency Counter — Version 2");
            Console.WriteLine($"Trimming rule: if word length > {processor.N}, remove last {processor.M} char(s).");
            Console.WriteLine();
            Console.WriteLine($"Found {files.Length} .txt file(s) in '{directory}':");
            foreach (var f in files)
            {
                var info = new FileInfo(f);
                Console.WriteLine($"  - {info.Name} ({info.Length / 1024.0:F1} KB)");
            }
            Console.WriteLine();

            foreach (var path in files)
            {
                string content = reader.ReadFile(path);
                var words = processor.ExtractWords(content);
                counter.AddRange(words);
            }

            stopwatch.Stop();

            Console.WriteLine("==================== RESULTS ====================");
            Console.WriteLine($"Total word occurrences : {counter.TotalWordCount:N0}");
            Console.WriteLine($"Distinct words (after trimming): {counter.DistinctWordCount:N0}");
            Console.WriteLine($"Processing time        : {stopwatch.ElapsedMilliseconds} ms");
            Console.WriteLine();

            Console.WriteLine($"Top {topN} most frequent (trimmed) words:");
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
            Console.WriteLine("Word Frequency Counter — Version 2 (with stem-trimming)");
            Console.WriteLine();
            Console.WriteLine("Usage:");
            Console.WriteLine("  WordFrequencyCounter <directory> [--n N] [--m M] [--top T]");
            Console.WriteLine();
            Console.WriteLine("Arguments:");
            Console.WriteLine("  <directory>   Folder containing .txt files to analyse.");
            Console.WriteLine("  --n N         Words longer than N characters will be trimmed (default 5).");
            Console.WriteLine("  --m M         Number of trailing characters to remove (default 2).");
            Console.WriteLine("  --top T       How many of the most frequent words to print (default 30).");
        }
    }
}
