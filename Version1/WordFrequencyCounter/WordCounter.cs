using System.Collections.Generic;
using System.Linq;

namespace WordFrequencyCounter
{
    /// <summary>
    /// Responsible for tallying word frequencies into a Dictionary&lt;string,int&gt;.
    /// Single Responsibility: counting only.
    /// </summary>
    public class WordCounter
    {
        private readonly Dictionary<string, int> _counts = new();

        /// <summary>Number of distinct words counted so far.</summary>
        public int DistinctWordCount => _counts.Count;

        /// <summary>Total number of word occurrences counted so far.</summary>
        public int TotalWordCount => _counts.Values.Sum();

        /// <summary>
        /// Adds one occurrence of <paramref name="word"/> to the running total.
        /// </summary>
        public void Add(string word)
        {
            if (string.IsNullOrEmpty(word)) return;

            if (_counts.ContainsKey(word))
                _counts[word]++;
            else
                _counts[word] = 1;
        }

        /// <summary>
        /// Adds every word from the supplied sequence.
        /// </summary>
        public void AddRange(IEnumerable<string> words)
        {
            foreach (var w in words)
                Add(w);
        }

        /// <summary>
        /// Returns the frequency table sorted by descending count, then by word
        /// alphabetically as a tiebreaker.
        /// </summary>
        public IEnumerable<KeyValuePair<string, int>> GetSortedResults()
        {
            return _counts
                .OrderByDescending(kvp => kvp.Value)
                .ThenBy(kvp => kvp.Key);
        }

        /// <summary>Direct access to the underlying dictionary, for testing.</summary>
        public IReadOnlyDictionary<string, int> GetCounts() => _counts;
    }
}
