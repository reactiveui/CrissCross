// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>FontStyler</c>, which sets the font every later label starts with.</summary>
[TestExecutor<FontSettingsExecutor>]
public sealed class FontStylerTests
{
    /// <summary>Checks a font set on a plot reaches its title and later labels, and a label can still choose another.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Set_GivesEveryLabelTheFont_AndALabelCanStillChooseAnother()
    {
        try
        {
            using var plot = new Plot();

            var typeface = plot.Font.Set(Fonts.Serif, FontWeight.Normal, FontSlant.Upright);
            LabelStyle later = new();
            var given = later.Font;
            later.FontName = Fonts.Monospace;

            await Assert.That(typeface).IsNotNull();
            await Assert.That(plot.Axes.Title.Label.Font).IsSameReferenceAs(typeface);
            await Assert.That(given).IsSameReferenceAs(typeface);
            await Assert.That(later.Font).IsNull();
        }
        finally
        {
            Fonts.Reset();
        }
    }
}
