using System.IO;

// ReSharper disable MemberCanBePrivate.Global
// ReSharper disable AutoPropertyCanBeMadeGetOnly.Global

namespace UnicodeCharsetDetector;

/// <summary>
/// Represents a UTF-16 charset detector.
/// </summary>
public class Utf16CharsetDetector : CharsetDetector
{
    /// <summary>
    /// Gets or sets the percentage of expected null bytes in the stream used for UTF-16 charset detection.
    /// </summary>
    /// <returns>The percentage of expected null bytes.</returns>
    public double ExpectedNullPercent { get; set; } = 70;

    /// <summary>
    /// Gets or sets the percentage of unexpected null bytes in the stream used for UTF-16 charset detection.
    /// </summary>
    /// <returns>The percentage of unexpected null bytes.</returns>
    public double UnexpectedNullPercent { get; set; } = 10;

    /// <inheritdoc />
    public override Charset Check(Stream stream)
    {
        var leControlChars = 0;
        var beControlChars = 0;
        var numOddNulls = 0;
        var numEvenNulls = 0;

        var buffer = new byte[2];
        var size = stream.Length;

        while (stream.Read(buffer, 0, 2) == 2)
        {
            var ch1 = buffer[0];
            var ch2 = buffer[1];

            if (ch1 == 0) numEvenNulls++;
            if (ch2 == 0) numOddNulls++;

            if (ch1 == 0)
            {
                if (ch2 is 0x0a or 0x0d)
                {
                    ++beControlChars;
                }
            }
            else if (ch2 == 0 && ch1 is 0x0a or 0x0d)
            {
                ++leControlChars;
            }
        }

        // Checks if a buffer contains text that looks like UTF-16 by scanning for newline chars that
        // would be present even in non-English text.

        if (leControlChars > 0 && beControlChars == 0)
        {
            return Charset.Utf16Le;
        }

        if (beControlChars > 0 && leControlChars == 0)
        {
            return Charset.Utf16Be;
        }

        // Checks if a buffer contains text that looks like UTF-16 based on the distribution of null bytes,
        // which can help identify UTF-16 in ASCII-like text or scripts.

        var evenNullThreshold = numEvenNulls * 2d / size;
        var oddNullThreshold = numOddNulls * 2d / size;
        var expectedNullThreshold = ExpectedNullPercent / 100d;
        var unexpectedNullThreshold = UnexpectedNullPercent / 100d;

        // Lots of odd nulls, a low number of even nulls
        if (evenNullThreshold < unexpectedNullThreshold && oddNullThreshold > expectedNullThreshold)
        {
            return Charset.Utf16Le;
        }

        // Lots of even nulls, a low number of odd nulls
        if (oddNullThreshold < unexpectedNullThreshold && evenNullThreshold > expectedNullThreshold)
        {
            return Charset.Utf16Be;
        }

        // Don't know
        return Charset.None;
    }
}
