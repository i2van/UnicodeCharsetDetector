using System;
using System.IO;

using NUnit.Framework;

namespace UnicodeCharsetDetector.Tests;

[TestFixture]
public class UnicodeCharsetDetectorTests
{
    [Test]
    public void CheckBom_Detection_Success()
    {
        Assert.Throws<ArgumentNullException>(() => UnicodeCharsetDetector.CheckBom(null!, 0));
        Assert.Throws<ArgumentException>(() => UnicodeCharsetDetector.CheckBom([], 1));

        // UTF-7
        Assert.That(UnicodeCharsetDetector.CheckBom([ 0x2B, 0x2F, 0x76, 0x38 ], 4), Is.EqualTo(Charset.Utf7Bom));
        Assert.That(UnicodeCharsetDetector.CheckBom([ 0x2B, 0x2F, 0x76, 0x39 ], 4), Is.EqualTo(Charset.Utf7Bom));
        Assert.That(UnicodeCharsetDetector.CheckBom([ 0x2B, 0x2F, 0x76, 0x2B ], 4), Is.EqualTo(Charset.Utf7Bom));
        Assert.That(UnicodeCharsetDetector.CheckBom([ 0x2B, 0x2F, 0x76, 0x2F ], 4), Is.EqualTo(Charset.Utf7Bom));

        // UTF-7 BAD
        Assert.That(UnicodeCharsetDetector.CheckBom([ 0x2B, 0x2F, 0x76, 0x2F ], 3), Is.Not.EqualTo(Charset.Utf7Bom));
        Assert.That(UnicodeCharsetDetector.CheckBom([ 0x2B, 0x2F, 0x76, 0 ], 4), Is.Not.EqualTo(Charset.Utf7Bom));

        // UTF-8
        Assert.That(UnicodeCharsetDetector.CheckBom([ 0xEF, 0xBB, 0xBF ], 3), Is.EqualTo(Charset.Utf8Bom));
        Assert.That(UnicodeCharsetDetector.CheckBom([ 0xEF, 0xBB, 0xBF, 0 ], 4), Is.EqualTo(Charset.Utf8Bom));
        Assert.That(UnicodeCharsetDetector.CheckBom([ 0xEF, 0xBB, 0xBF, 1 ], 4), Is.EqualTo(Charset.Utf8Bom));

        // UTF-16 LE
        Assert.That(UnicodeCharsetDetector.CheckBom([ 0xFF, 0xFE ], 2), Is.EqualTo(Charset.Utf16LeBom));
        Assert.That(UnicodeCharsetDetector.CheckBom([ 0xFF, 0xFE, 0 ], 3), Is.EqualTo(Charset.Utf16LeBom));
        Assert.That(UnicodeCharsetDetector.CheckBom([ 0xFF, 0xFE, 1 ], 3), Is.EqualTo(Charset.Utf16LeBom));
        Assert.That(UnicodeCharsetDetector.CheckBom([ 0xFF, 0xFE, 1, 0 ], 4), Is.EqualTo(Charset.Utf16LeBom));
        Assert.That(UnicodeCharsetDetector.CheckBom([ 0xFF, 0xFE, 0, 1 ], 4), Is.EqualTo(Charset.Utf16LeBom));

        // UTF-16 BE
        Assert.That(UnicodeCharsetDetector.CheckBom([ 0xFE, 0xFF ], 2), Is.EqualTo(Charset.Utf16BeBom));
        Assert.That(UnicodeCharsetDetector.CheckBom([ 0xFE, 0xFF, 0 ], 3), Is.EqualTo(Charset.Utf16BeBom));
        Assert.That(UnicodeCharsetDetector.CheckBom([ 0xFE, 0xFF, 1 ], 3), Is.EqualTo(Charset.Utf16BeBom));
        Assert.That(UnicodeCharsetDetector.CheckBom([ 0xFE, 0xFF, 1, 0 ], 4), Is.EqualTo(Charset.Utf16BeBom));
        Assert.That(UnicodeCharsetDetector.CheckBom([ 0xFE, 0xFF, 0, 1 ], 4), Is.EqualTo(Charset.Utf16BeBom));

        // UTF-32 LE/BE
        Assert.That(UnicodeCharsetDetector.CheckBom([ 0xFF, 0xFE, 0, 0 ], 4), Is.EqualTo(Charset.Utf32LeBom));
        Assert.That(UnicodeCharsetDetector.CheckBom([ 0, 0, 0xFE, 0xFF ], 4), Is.EqualTo(Charset.Utf32BeBom));
    }

    [Test]
    public void Check_ForDataFiles_Success()
    {
        var dataFolder = Path.Combine(TestContext.CurrentContext.TestDirectory, "Data");
        var testFiles = Directory.EnumerateFiles(dataFolder, "*.txt");
        var detector = new UnicodeCharsetDetector();
        foreach (var path in testFiles)
        {
            var fileName = Path.GetFileName(path);

            using var stream = File.OpenRead(path);

            var charset = detector.Check(stream);

            Console.WriteLine("File: {0}, Charset: {1}", fileName, charset);

            var expected = (Charset)Enum.Parse(typeof(Charset), fileName.Substring(0, fileName.IndexOf('_')), true);
            Assert.That(charset, Is.EqualTo(expected), fileName);
        }
    }

    [TestCase(new byte[] { 0x41, 0x42 }, Charset.Ascii)]
    [TestCase(new byte[] { 0xC2, 0xA9 }, Charset.Utf8)]
    [TestCase(new byte[] { 0xE0, 0xA0, 0x80 }, Charset.Utf8)]
    [TestCase(new byte[] { 0xE2, 0x82, 0xAC }, Charset.Utf8)]
    [TestCase(new byte[] { 0xED, 0x9F, 0xBF }, Charset.Utf8)]
    [TestCase(new byte[] { 0xF0, 0x9F, 0x98, 0x80 }, Charset.Utf8)]
    [TestCase(new byte[] { 0xF1, 0x80, 0x80, 0x80 }, Charset.Utf8)]
    [TestCase(new byte[] { 0xF4, 0x8F, 0xBF, 0xBF }, Charset.Utf8)]
    // Invalid continuation bytes
    [TestCase(new byte[] { 0xC2, 0x7F }, Charset.None)]
    [TestCase(new byte[] { 0xC2, 0xC0 }, Charset.None)]
    [TestCase(new byte[] { 0xE2, 0x82, 0xC0 }, Charset.None)]
    [TestCase(new byte[] { 0xF0, 0x90, 0x80, 0x7F }, Charset.None)]
    // Invalid lead bytes
    [TestCase(new byte[] { 0x80, 0x80, 0x80 }, Charset.None)]
    [TestCase(new byte[] { 0xC0, 0x80 }, Charset.None)]
    [TestCase(new byte[] { 0xC1, 0xBF }, Charset.None)]
    [TestCase(new byte[] { 0xF5, 0x80, 0x80, 0x80 }, Charset.None)]
    // Overlong encodings
    [TestCase(new byte[] { 0xE0, 0x80, 0x80 }, Charset.None)]
    [TestCase(new byte[] { 0xF0, 0x80, 0x80, 0x80 }, Charset.None)]
    // Surrogates
    [TestCase(new byte[] { 0xED, 0xA0, 0x80 }, Charset.None)]
    // Above U+10FFFF
    [TestCase(new byte[] { 0xF4, 0x90, 0x80, 0x80 }, Charset.None)]
    // Truncated at the end of the stream
    [TestCase(new byte[] { 0xC2 }, Charset.None)]
    [TestCase(new byte[] { 0xE2, 0x82 }, Charset.None)]
    [TestCase(new byte[] { 0x41, 0xF0, 0x9F, 0x98 }, Charset.None)]
    public void Utf8Check_Sequences_Detected(byte[] bytes, Charset expected)
    {
        using var stream = new MemoryStream(bytes);

        Assert.That(new Utf8CharsetDetector().Check(stream), Is.EqualTo(expected));
    }

    [Test]
    public void Check_InvalidUtf8_IsAnsi()
    {
        using var stream = new MemoryStream([ 0x80, 0x80, 0x80 ]);

        Assert.That(new UnicodeCharsetDetector().Check(stream), Is.EqualTo(Charset.Ansi));
    }

    [Test]
    public void Check_ShortReads_DetectsFullBom()
    {
        using var stream = new OneByteReadStream([ 0xFF, 0xFE, 0, 0, 0x41, 0, 0, 0 ]);

        Assert.That(new UnicodeCharsetDetector().Check(stream), Is.EqualTo(Charset.Utf32LeBom));
        Assert.That(stream.Position, Is.Zero);
    }

    [Test]
    public void Check_Throws_RestoresPosition()
    {
        using var stream = new ThrowingStream([ 0x01, 0x41, 0x42, 0x43, 0x44, 0x45 ], throwOnSeekAfterFailure: false);
        stream.Position = 1;

        Assert.Throws<IOException>(() => new UnicodeCharsetDetector().Check(stream));
        Assert.That(stream.Position, Is.EqualTo(1));
    }

    [Test]
    public void Check_ThrowsAndRestoreFails_PreservesOriginalException()
    {
        using var stream = new ThrowingStream([ 0x01, 0x41, 0x42, 0x43, 0x44, 0x45 ], throwOnSeekAfterFailure: true);
        stream.Position = 1;

        Assert.Throws<IOException>(() => new UnicodeCharsetDetector().Check(stream));
    }

    [Test]
    public void Check_NullStream_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new UnicodeCharsetDetector().Check(null!));
        Assert.Throws<ArgumentNullException>(() => new Utf8CharsetDetector().Check(null!));
        Assert.Throws<ArgumentNullException>(() => new Utf16CharsetDetector().Check(null!));
    }

    [Test]
    public void Utf16Check_NonZeroPosition_UsesBytesRead()
    {
        using var stream = new MemoryStream([ 1, 2, 3, 4, 0x41, 0, 0x42, 0 ]);
        stream.Position = 4;

        Assert.That(new Utf16CharsetDetector().Check(stream), Is.EqualTo(Charset.Utf16Le));
    }

    [Test]
    public void Utf16Check_ShortReads_Detected()
    {
        using var stream = new OneByteReadStream([ 0x41, 0, 0x42, 0 ]);

        Assert.That(new Utf16CharsetDetector().Check(stream), Is.EqualTo(Charset.Utf16Le));
    }

    [TestCase(new byte[0])]
    [TestCase(new byte[] { 0x41, 0, 0x42, 0, 0x43 })]
    public void Utf16Check_EmptyOrOddLength_IsNone(byte[] bytes)
    {
        using var stream = new MemoryStream(bytes);

        Assert.That(new Utf16CharsetDetector().Check(stream), Is.EqualTo(Charset.None));
    }

    [TestCase(-1)]
    [TestCase(100.1)]
    [TestCase(double.NaN)]
    public void Utf16NullPercent_OutOfRange_Throws(double percent)
    {
        var detector = new Utf16CharsetDetector();

        Assert.Throws<ArgumentOutOfRangeException>(() => detector.ExpectedNullPercent = percent);
        Assert.Throws<ArgumentOutOfRangeException>(() => detector.UnexpectedNullPercent = percent);
    }

    [Test]
    public void BomLength_Utf7_IsSignatureLength()
    {
        Assert.That(Charset.Utf7Bom.BomLength(), Is.EqualTo(4));
    }

    private sealed class OneByteReadStream(byte[] bytes) : MemoryStream(bytes)
    {
        public override int Read(byte[] buffer, int offset, int count) =>
            base.Read(buffer, offset, Math.Min(count, 1));
    }

    private sealed class ThrowingStream(byte[] bytes, bool throwOnSeekAfterFailure) : MemoryStream(bytes)
    {
        private bool _failed;

        // Consumes the byte at position 1, then throws.
        public override int ReadByte()
        {
            if (Position <= 1)
            {
                return base.ReadByte();
            }

            _failed = true;
            throw new IOException();
        }

        public override long Seek(long offset, SeekOrigin loc) =>
            _failed && throwOnSeekAfterFailure
                ? throw new InvalidOperationException()
                : base.Seek(offset, loc);
    }
}
