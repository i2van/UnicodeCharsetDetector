using System;
using System.IO;

// ReSharper disable MemberCanBePrivate.Global

namespace UnicodeCharsetDetector;

/// <summary>
/// Represents a UTF-16 charset detector.
/// </summary>
public class Utf16CharsetDetector : CharsetDetector
{
    private double _expectedNullPercent = 70;
    private double _unexpectedNullPercent = 10;

    /// <summary>
    /// Gets or sets the percentage of expected null bytes in the stream used for UTF-16 charset detection.
    /// </summary>
    /// <returns>The percentage of expected null bytes.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The value is not in the range 0-100.</exception>
    public double ExpectedNullPercent
    {
        get => _expectedNullPercent;
        set => _expectedNullPercent = ValidatePercent(value);
    }

    /// <summary>
    /// Gets or sets the percentage of unexpected null bytes in the stream used for UTF-16 charset detection.
    /// </summary>
    /// <returns>The percentage of unexpected null bytes.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The value is not in the range 0-100.</exception>
    public double UnexpectedNullPercent
    {
        get => _unexpectedNullPercent;
        set => _unexpectedNullPercent = ValidatePercent(value);
    }

    /// <inheritdoc />
    public override Charset Check(Stream stream)
    {
        if (stream is null)
            throw new ArgumentNullException(nameof(stream));

        long leControlChars = 0;
        long beControlChars = 0;
        long numOddNulls = 0;
        long numEvenNulls = 0;
        long numPairs = 0;

        var buffer = new byte[2];
        int size;
        while ((size = ReadAtMost(stream, buffer)) > 0)
        {
            if (size < buffer.Length)
            {
                // An odd number of bytes cannot be UTF-16.
                return Charset.None;
            }

            var ch1 = buffer[0];
            var ch2 = buffer[1];

            ++numPairs;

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

        if (numPairs == 0)
        {
            return Charset.None;
        }

        var evenNullThreshold = (double)numEvenNulls / numPairs;
        var oddNullThreshold = (double)numOddNulls / numPairs;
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

    private static double ValidatePercent(double value) =>
        value is >= 0 and <= 100
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), value, "The percentage must be in the range 0-100.");
}
