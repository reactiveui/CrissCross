// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="HtmlAttributeNames"/>.</summary>
public sealed class HtmlAttributeNamesTests
{
    /// <summary>More attributes than are compared one by one.</summary>
    private const int Many = 20;

    /// <summary>Checks a repeated name is refused, for a few attributes and for many.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Add_RefusesARepeatedName()
    {
        var names = default(HtmlAttributeNames);
        var attributes = new List<HtmlAttribute>();
        await Assert.That(names.Add(null, "a0")).IsTrue();
        for (var index = 0; index < Many; index++)
        {
            await Assert.That(names.Add(attributes, $"a{index}")).IsTrue();
            attributes.Add(new(HtmlName.Get($"a{index}"), string.Empty));
            await Assert.That(names.Add(attributes, "a0")).IsFalse();
        }
    }
}
