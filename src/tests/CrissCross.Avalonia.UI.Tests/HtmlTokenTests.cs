// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="HtmlToken"/>.</summary>
public sealed class HtmlTokenTests
{
    /// <summary>Checks an attribute of a tag is found by its name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetAttribute_FindsTheValue()
    {
        const string color = "color";
        var token = new HtmlToken { Name = HtmlName.Get("font") };

        await Assert.That(token.GetAttribute(color)).IsNull();
        token.AddAttribute(new(HtmlName.Get("color"), "red"));

        await Assert.That(token.Tag).IsEqualTo(HtmlTag.Font);
        await Assert.That(token.GetAttribute(color)).IsEqualTo("red");
        await Assert.That(token.GetAttribute("face")).IsNull();
    }

    /// <summary>Checks an element takes its own copy of the attributes, and the next tag starts with none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TakeAttributes_GivesACopyAndTheNextTagStartsWithNone()
    {
        var token = new HtmlToken();

        var none = token.TakeAttributes();
        token.ClearAttributes();
        token.AddAttribute(new(HtmlName.Get("id"), "a"));
        var first = token.TakeAttributes();
        token.ClearAttributes();
        var cleared = token.Attributes;
        token.AddAttribute(new(HtmlName.Get("lang"), "b"));
        var second = token.TakeAttributes();

        await Assert.That(none).IsNull();
        await Assert.That(cleared).IsNull();
        await Assert.That(first!.Length).IsEqualTo(1);
        await Assert.That(first[0].Name).IsEqualTo("id");
        await Assert.That(second!.Length).IsEqualTo(1);
        await Assert.That(second[0].Name).IsEqualTo("lang");
    }
}
