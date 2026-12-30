// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="HtmlAttribute"/>.</summary>
public sealed class HtmlAttributeTests
{
    /// <summary>Checks a value is read and set, and a copy is apart.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Value_IsReadAndSet()
    {
        var first = new HtmlAttribute(HtmlName.Get("id"), "a");

        var copy = first.Copy();
        first.Value = "c";
        first.NameValue = HtmlName.Get("lang");

        await Assert.That(first.Name).IsEqualTo("lang");
        await Assert.That(first.Value).IsEqualTo("c");
        await Assert.That(copy.Name).IsEqualTo("id");
        await Assert.That(copy.Value).IsEqualTo("a");
    }
}
