using System;
using System.IO;

// ReSharper disable MemberCanBePrivate.Global
// ReSharper disable AutoPropertyCanBeMadeGetOnly.Global

namespace UnicodeCharsetDetector;

/// <summary>
/// Represents a UTF-8 charset detector.
/// </summary>
public class Utf8CharsetDetector : CharsetDetector
{
    /// <summary>
    /// Indicates whether the stream is considered binary if a null byte is present.
    /// </summary>
    /// <returns><see langword="true" /> if a null byte causes the stream to be considered binary; otherwise, <see langword="false" />.</returns>
    public bool NullSuggestsBinary { get; set; } = true;

    /// <inheritdoc />
    public override Charset Check(Stream stream)
    {
        if (stream is null)
            throw new ArgumentNullException(nameof(stream));

        // Well-formed UTF-8 byte sequences (Unicode Standard, Table 3-7)
        // Code points          1st byte  2nd byte  3rd byte  4th byte
        // U+0000..U+007F       00..7F
        // U+0080..U+07FF       C2..DF    80..BF
        // U+0800..U+0FFF       E0        A0..BF    80..BF
        // U+1000..U+CFFF       E1..EC    80..BF    80..BF
        // U+D000..U+D7FF       ED        80..9F    80..BF
        // U+E000..U+FFFF       EE..EF    80..BF    80..BF
        // U+10000..U+3FFFF     F0        90..BF    80..BF    80..BF
        // U+40000..U+FFFFF     F1..F3    80..BF    80..BF    80..BF
        // U+100000..U+10FFFF   F4        80..8F    80..BF    80..BF
        var onlySawAsciiRange = true;

        int ch;
        while ((ch = stream.ReadByte()) >= 0)
        {
            if (ch == 0 && NullSuggestsBinary)
            {
                return Charset.None;
            }

            if (ch <= 0x7F)
            {
                continue;
            }

            int moreChars;
            var min = 0x80;
            var max = 0xBF;
            switch (ch)
            {
                case >= 0xC2 and <= 0xDF:
                    moreChars = 1;
                    break;
                case 0xE0:
                    moreChars = 2;
                    min = 0xA0;
                    break;
                case 0xED:
                    moreChars = 2;
                    max = 0x9F;
                    break;
                case >= 0xE1 and <= 0xEF:
                    moreChars = 2;
                    break;
                case 0xF0:
                    moreChars = 3;
                    min = 0x90;
                    break;
                case 0xF4:
                    moreChars = 3;
                    max = 0x8F;
                    break;
                case >= 0xF1 and <= 0xF3:
                    moreChars = 3;
                    break;
                default:
                    return Charset.None;
            }

            onlySawAsciiRange = false;

            // Only the first continuation byte has a restricted range; EOF (-1) is always out of range.
            for (; moreChars > 0; --moreChars, min = 0x80, max = 0xBF)
            {
                ch = stream.ReadByte();
                if (ch < min || ch > max)
                {
                    return Charset.None;
                }
            }
        }

        return onlySawAsciiRange
            ? Charset.Ascii
            : Charset.Utf8;
    }
}
