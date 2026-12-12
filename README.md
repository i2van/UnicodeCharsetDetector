# UnicodeCharsetDetector

[![Latest build](https://github.com/i2van/UnicodeCharsetDetector/workflows/build/badge.svg)](https://github.com/i2van/UnicodeCharsetDetector/actions)
[![NuGet](https://img.shields.io/nuget/v/UnicodeCharsetDetector.Standard)](https://www.nuget.org/packages/UnicodeCharsetDetector.Standard)
[![Downloads](https://img.shields.io/nuget/dt/UnicodeCharsetDetector.Standard)](https://www.nuget.org/packages/UnicodeCharsetDetector.Standard)
[![License](https://img.shields.io/badge/license-MIT-yellow)](https://opensource.org/licenses/MIT)

## Table of Contents

* [Description](#description)
* [Website](#website)
* [Download](#download)
* [Example](#example)
* [License](#license)

## Description

Detects the Unicode charset of text files with or without a [BOM](https://en.wikipedia.org/wiki/Byte_order_mark). Encodings supported:

* `UTF-7` (BOM only)
* `UTF-8`
* `UTF-16`
* `UTF-32` (BOM only)

Files without a BOM are checked for valid `UTF-8` and then for `UTF-16` using a heuristic. Other files are reported as `ANSI`, or as `None` if they contain null bytes (binary).

## Website

* [This project](https://github.com/i2van/UnicodeCharsetDetector)
* [Original project](https://github.com/posledam/UnicodeCharsetDetector)

## Download

[![NuGet](https://img.shields.io/nuget/v/UnicodeCharsetDetector.Standard)](https://www.nuget.org/packages/UnicodeCharsetDetector.Standard)

## Example

The example application can be found [here](https://github.com/i2van/UnicodeCharsetDetector/tree/master/src/UnicodeCharsetDetector.Example).

```csharp
using UnicodeCharsetDetector;

// Get the file encoding.

var unicodeCharsetDetector = new UnicodeCharsetDetector.UnicodeCharsetDetector();

using var stream = File.OpenRead(fileName);

var charset = unicodeCharsetDetector.Check(stream);
if (charset != Charset.None)
{
    var encoding = charset.ToEncoding();
}
```

## License

* [LICENSE](https://github.com/i2van/UnicodeCharsetDetector/blob/master/LICENSE) ([MIT](https://opensource.org/licenses/MIT))
