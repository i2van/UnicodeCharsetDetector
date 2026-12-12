using System;
using System.Text;

// ReSharper disable UnusedMember.Global
// ReSharper disable UnusedType.Global

namespace UnicodeCharsetDetector;

/// <summary>
/// Provides a set of <see langword="static" /> (<see langword="Shared" /> in Visual Basic) extension methods for charsets.
/// </summary>
public static class CharsetExtensions
{
    /// <summary>
    /// Converts a charset to an encoding.
    /// </summary>
    /// <remarks>
    /// <see cref="Charset.None"/>, <see cref="Charset.Ascii"/>, <see cref="Charset.Ansi"/> and <see cref="Charset.Bom"/> are converted to <see cref="Encoding.ASCII"/>.
    /// The <paramref name="addByteOrderMask"/> and <paramref name="throwOnInvalidBytes"/> parameters apply to UTF-8, UTF-16 and UTF-32 encodings only.
    /// </remarks>
    /// <param name="charset">The charset to convert.</param>
    /// <param name="addByteOrderMask"><see langword="true" /> to specify that the <see cref="M:System.Text.Encoding.GetPreamble" /> method returns a Unicode byte order mark; otherwise, <see langword="false" />.</param>
    /// <param name="throwOnInvalidBytes"> <see langword="true" /> to specify that an exception should be thrown when an invalid encoding is detected; otherwise, <see langword="false" />.</param>
    /// <returns>The <see cref="Encoding"/> that corresponds to the specified <paramref name="charset"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The <paramref name="charset"/> is out of range.</exception>
    public static Encoding ToEncoding(this Charset charset, bool addByteOrderMask = true, bool throwOnInvalidBytes = true) =>
        charset switch
        {
            Charset.None or Charset.Ascii or Charset.Ansi or Charset.Bom => Encoding.ASCII,
#pragma warning disable SYSLIB0001
            Charset.Utf7 or Charset.Utf7Bom => Encoding.UTF7,
#pragma warning restore SYSLIB0001
            Charset.Utf8 or Charset.Utf8Bom => new UTF8Encoding(addByteOrderMask, throwOnInvalidBytes),
            Charset.Utf16Le or Charset.Utf16LeBom => new UnicodeEncoding(false, addByteOrderMask, throwOnInvalidBytes),
            Charset.Utf16Be or Charset.Utf16BeBom => new UnicodeEncoding(true, addByteOrderMask, throwOnInvalidBytes),
            Charset.Utf32Le or Charset.Utf32LeBom => new UTF32Encoding(false, addByteOrderMask, throwOnInvalidBytes),
            Charset.Utf32Be or Charset.Utf32BeBom => new UTF32Encoding(true, addByteOrderMask, throwOnInvalidBytes),
            _ => throw new ArgumentOutOfRangeException(nameof(charset), charset, $"Unknown charset: {charset}.")
        };

    /// <summary>
    /// Returns the length of the charset BOM.
    /// </summary>
    /// <remarks>
    /// The UTF-7 BOM is not byte-aligned: its last byte also carries bits of the next character, so it cannot be skipped
    /// by bytes without decoding. The returned length for UTF-7 is the length of its signature.
    /// </remarks>
    /// <param name="charset">The charset whose BOM length is to be returned.</param>
    /// <returns>The length of the <paramref name="charset"/> BOM.</returns>
    public static int BomLength(this Charset charset) =>
        charset switch
        {
            Charset.Utf32BeBom or Charset.Utf32LeBom or Charset.Utf7Bom => 4,
            Charset.Utf16BeBom or Charset.Utf16LeBom => 2,
            Charset.Utf8Bom => 3,
            _ => 0
        };
}
