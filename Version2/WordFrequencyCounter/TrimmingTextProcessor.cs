using System.Collections.Generic;

namespace WordFrequencyCounter
{
    /// <summary>
    /// Version-2 extension of <see cref="TextProcessor"/>.
    ///
    /// After tokenisation, if a word's length is greater than <c>N</c>, the
    /// trailing <c>M</c> characters are removed before the word is yielded.
    /// This approximates stemming, allowing words like "running" / "runs" /
    /// "runner" to be counted under the same root.
    ///
    /// Demonstrates OOP inheritance and the open/closed principle: V1 logic
    /// is reused unchanged, behaviour is extended through overriding.
    /// </summary>
    public class TrimmingTextProcessor : TextProcessor
    {
        private readonly int _n;
        private readonly int _m;

        public TrimmingTextProcessor(int n, int m)
        {
            // Defensive: keep params sane. N must be at least 1, M cannot
            // exceed N (otherwise we could trim a word into nothing).
            _n = n < 1 ? 1 : n;
            _m = m < 0 ? 0 : (m > _n ? _n : m);
        }

        public int N => _n;
        public int M => _m;

        public override IEnumerable<string> ExtractWords(string text)
        {
            foreach (var word in base.ExtractWords(text))
            {
                if (word.Length > _n)
                    yield return word.Substring(0, word.Length - _m);
                else
                    yield return word;
            }
        }
    }
}
