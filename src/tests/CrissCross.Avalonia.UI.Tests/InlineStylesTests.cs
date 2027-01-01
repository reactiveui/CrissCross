// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="InlineStyles"/>.</summary>
public sealed class InlineStylesTests
{
    /// <summary>Checks the last declaration is used, in small letters except for the names of fonts.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LastDeclaration_IsUsed()
    {
        var element = HtmlDocumentParser.Parse("<p style='color:red;Color: BLUE;font-family:Segoe UI'>").Body!.FirstElementChild!;
        var styles = InlineStyles.Of(element);

        await Assert.That(styles.IsEmpty).IsFalse();
        await Assert.That(styles.GetValueOrDefault("color")).IsEqualTo("blue");
        await Assert.That(styles.GetValueOrDefault(InlineStyles.FontFamily)).IsEqualTo("Segoe UI");
    }

    /// <summary>Checks an element with no style, or an empty one, has no values.</summary>
    /// <param name="html">The element.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<p>")]
    [Arguments("<p style=''>")]
    public async Task ElementWithoutStyle_HasNoValues(string html)
    {
        var styles = InlineStyles.Of(HtmlDocumentParser.Parse(html).Body!.FirstElementChild!);

        await Assert.That(styles.IsEmpty).IsTrue();
        await Assert.That(styles.TryGetValue("color", out var value)).IsFalse();
        await Assert.That(value).IsNull();
    }
}
