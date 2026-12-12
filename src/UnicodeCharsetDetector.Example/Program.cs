using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

using UnicodeCharsetDetector;

class Program
{
    private static readonly UnicodeCharsetDetector.UnicodeCharsetDetector UnicodeCharsetDetector = new();

    static int Main(string[] args)
    {
        if (!args.Any())
        {
            Console.WriteLine($"Usage: {Path.GetFileNameWithoutExtension(Assembly.GetEntryAssembly()!.Location)} file [files]{Environment.NewLine}{Environment.NewLine}Detect the file encoding.");
            return 1;
        }

        foreach (var fileName in args)
        {
            var encoding = DetectEncoding(fileName);

            Console.WriteLine($"{fileName}{Environment.NewLine}{encoding?.WebName ?? "Could not detect the encoding."}");
        }

        return 0;

        static Encoding? DetectEncoding(string fileName)
        {
            try
            {
                using var stream = File.OpenRead(fileName);
                var charset = UnicodeCharsetDetector.Check(stream);
                return charset == Charset.None ? null : charset.ToEncoding();
            }
            catch
            {
                return null;
            }
        }
    }
}
