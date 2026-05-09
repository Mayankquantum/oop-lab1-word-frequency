using System;
using System.Collections.Generic;

namespace WordFrequencyCounter
{
    /// <summary>
    /// Responsible for turning raw text into a stream of normalized words.
    /// Single Responsibility: text-to-tokens conversion (splitting, lowercasing,
    /// stripping punctuation).
    /// </summary>
    public class TextProcessor
    {
        /// <summary>
        /// Splits text into words using whitespace and punctuation as separators,
        /// converts each token to lowercase, and discards empty entries.
        /// </summary>
        public virtual IEnumerable<string> ExtractWords(string text)
        {
            if (string.IsNullOrEmpty(text))
                yield break;

            // Build tokens character-by-character. A token is any run of letters
            // or digits; everything else (whitespace, punctuation) is a separator.
            // This naturally handles "don't", "isn't", contractions, hyphens, etc.
            var current = new System.Text.StringBuilder();

            foreach (char c in text)
            {
                if (char.IsLetterOrDigit(c))
                {
                    current.Append(char.ToLowerInvariant(c));
                }
                else
                {
                    if (current.Length > 0)
                    {
                        yield return current.ToString();
                        current.Clear();
                    }
                }
            }

            // Flush the final token if the text didn't end with a separator.
            if (current.Length > 0)
                yield return current.ToString();
        }
    }
}
