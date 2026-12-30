// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.FontResolvers;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>FileFontResolver</c>.</summary>
public sealed class FileFontResolverPropertyTests
{
    /// <summary>Checks the file's typeface is given for the name and style it was registered with, and nothing for another, and the text names it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateTypefaceAndToString_AnswerOnlyForItsFont()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.String[Gen.Char['a', 'z'], 1, Six], Gen.Bool, Gen.Bool, static (name, bold, italic) => new FaceCase(name, bold, italic)), static input =>
        {
            using var source = SKTypeface.Default.OpenStream();
            var bytes = new byte[source.Length];
            _ = source.Read(bytes, bytes.Length);
            var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            File.WriteAllBytes(path, bytes);
            var weight = input.Bold ? FontWeight.Bold : FontWeight.Normal;
            var slant = input.Italic ? FontSlant.Italic : FontSlant.Upright;
            var resolver = new FileFontResolver(input.Name, path, weight, slant, FontSpacing.Normal);
            using var found = resolver.CreateTypeface(input.Name, input.Bold, input.Italic);
            using var other = resolver.CreateTypeface(input.Name, !input.Bold, input.Italic);
            using var unknown = resolver.CreateTypeface($"{input.Name}x", weight, slant, FontSpacing.Normal);
            var text = resolver.ToString();
            File.Delete(path);
            return found is not null && other is null && unknown is null && text.Contains($"'{input.Name}'", StringComparison.Ordinal);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A name and style to register a font with.</summary>
    /// <param name="Name">The name.</param>
    /// <param name="Bold">Whether bold.</param>
    /// <param name="Italic">Whether italic.</param>
    private readonly record struct FaceCase(string Name, bool Bold, bool Italic);
}
