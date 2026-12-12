using System;
using System.IO;

namespace UnicodeCharsetDetector;

/// <summary>
/// Provides a base class for a charset detector.
/// </summary>
public abstract class CharsetDetector
{
    /// <summary>
    /// Checks the charset of the stream.
    /// </summary>
    /// <remarks>
    /// The check starts at the current stream position and may stop before the end of the stream once the result is determined.
    /// Unless stated otherwise by the derived class, the stream position is not restored.
    /// </remarks>
    /// <param name="stream">The stream whose charset is to be checked.</param>
    /// <returns>The charset of the stream.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="stream"/> is <see langword="null" />.</exception>
    /// <exception cref="IOException">An I/O error occurred.</exception>
    /// <exception cref="NotSupportedException">The stream does not support reading.</exception>
    /// <exception cref="ObjectDisposedException">Methods were called after the stream was closed.</exception>
    public abstract Charset Check(Stream stream);

    private protected static int ReadAtMost(Stream stream, byte[] buffer)
    {
        // Stream.Read may return fewer bytes than requested before the end of the stream.
        var total = 0;
        int read;
        while (total < buffer.Length && (read = stream.Read(buffer, total, buffer.Length - total)) > 0)
        {
            total += read;
        }
        return total;
    }
}
