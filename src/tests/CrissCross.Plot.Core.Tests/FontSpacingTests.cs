// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.FontResolvers;
using static CrissCross.Plot.Core.Tests.DataHelperCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>FontSpacing</c>.</summary>
public sealed class FontSpacingTests
{
    /// <summary>Checks a font file answers only to its own name and style.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FontFile_AnswersToItsName()
    {
        var path = Path.Combine(Path.GetTempPath(), $"crisscross-{Guid.NewGuid():N}.ttf");
        await File.WriteAllBytesAsync(path, []);
        try
        {
            var resolver = Legacy(path, true);
            var upright = Legacy(path, false);

            await Assert.That(resolver.CreateTypeface("other", true, true)).IsNull();
            await Assert.That(resolver.CreateTypeface("name", false, true)).IsNull();
            await Assert.That(resolver.CreateTypeface("name", true, true, FontSpacing.Condensed)).IsNull();
            await Assert.That(upright.CreateTypeface("name", true, false)).IsNull();
            await Assert.That(upright.CreateTypeface("name", FontWeight.Normal, FontSlant.Italic, FontSpacing.Normal)).IsNull();
            await Assert.That(resolver.ToString()).Contains("name");
            await Assert.That(() => new FileFontResolver("name", $"{path}.missing", FontWeight.Normal, FontSlant.Upright, FontSpacing.Normal))
                .Throws<FileNotFoundException>();
        }
        finally
        {
            File.Delete(path);
        }
    }
}
