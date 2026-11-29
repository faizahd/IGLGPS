using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public static class TextChunker
    {
        public static List<string> Split(
            string text,
            int maxCharacters = 3000,
            int overlap = 300)
        {
            if (string.IsNullOrWhiteSpace(text))
                return new List<string>();

            if (maxCharacters <= 0)
                throw new ArgumentOutOfRangeException(nameof(maxCharacters));

            if (overlap < 0 || overlap >= maxCharacters)
                throw new ArgumentOutOfRangeException(nameof(overlap));

            // Normalize whitespace
            text = string.Join(
                " ",
                text.Split(
                    (char[]?)null,
                    StringSplitOptions.RemoveEmptyEntries));

            var chunks = new List<string>();

            int start = 0;

            while (start < text.Length)
            {
                int end = Math.Min(start + maxCharacters, text.Length);

                if (end < text.Length)
                {
                    // Prefer paragraph or sentence boundaries
                    int boundary = text.LastIndexOfAny(
                        new[] { '.', '?', '!', '\n' },
                        end - 1,
                        end - start);

                    // Fall back to word boundary
                    if (boundary <= start)
                    {
                        boundary = text.LastIndexOf(
                            ' ',
                            end - 1,
                            end - start);
                    }

                    if (boundary > start)
                        end = boundary + 1;
                }

                string chunk = text[start..end].Trim();

                if (!string.IsNullOrWhiteSpace(chunk))
                    chunks.Add(chunk);

                if (end >= text.Length)
                    break;

                int nextStart = end - overlap;

                // Move to the next word boundary
                while (nextStart < text.Length &&
                       !char.IsWhiteSpace(text[nextStart]))
                {
                    nextStart++;
                }

                start = Math.Max(nextStart, start + 1);
            }

            return chunks;
        }
    }
}