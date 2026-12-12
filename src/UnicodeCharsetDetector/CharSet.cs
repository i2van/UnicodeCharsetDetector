using System;

namespace UnicodeCharsetDetector;

/// <summary>
/// Specifies the charset detected.
/// </summary>
[Flags]
public enum Charset
{
    /// <summary>
    /// The charset is unknown or binary.
    /// </summary>
    None = 0,

    /// <summary>
    /// The charset is ASCII, with character codes in the range 0-127.
    /// </summary>
    Ascii = 1,

    /// <summary>
    /// The charset is ANSI, with character codes in the range 0-255.
    /// </summary>
    /// <remarks>
    /// The value includes the <see cref="Ascii"/> bit, so use equality instead of <see cref="Enum.HasFlag"/> to check for it.
    /// </remarks>
    Ansi = 3,

    /// <summary>
    /// The charset is UTF-7.
    /// </summary>
    Utf7 = 1 << 2,

    /// <summary>
    /// The charset is UTF-7 with a BOM.
    /// </summary>
    Utf7Bom = Utf7 | Bom,

    /// <summary>
    /// The charset is UTF-8.
    /// </summary>
    Utf8 = 1 << 3,

    /// <summary>
    /// The charset is UTF-8 with a BOM.
    /// </summary>
    Utf8Bom = Utf8 | Bom,

    /// <summary>
    /// The charset is UTF-16 LE.
    /// </summary>
    Utf16Le = 1 << 4,

    /// <summary>
    /// The charset is UTF-16 LE with a BOM.
    /// </summary>
    Utf16LeBom = Utf16Le | Bom,

    /// <summary>
    /// The charset is UTF-16 BE.
    /// </summary>
    Utf16Be = 1 << 5,

    /// <summary>
    /// The charset is UTF-16 BE with a BOM.
    /// </summary>
    Utf16BeBom = Utf16Be | Bom,

    /// <summary>
    /// The charset is UTF-32 LE.
    /// </summary>
    Utf32Le = 1 << 6,

    /// <summary>
    /// The charset is UTF-32 LE with a BOM.
    /// </summary>
    Utf32LeBom = Utf32Le | Bom,

    /// <summary>
    /// The charset is UTF-32 BE.
    /// </summary>
    Utf32Be = 1 << 7,

    /// <summary>
    /// The charset is UTF-32 BE with a BOM.
    /// </summary>
    Utf32BeBom = Utf32Be | Bom,

    /// <summary>
    /// The BOM flag is present.
    /// </summary>
    Bom = 1 << 16
}
