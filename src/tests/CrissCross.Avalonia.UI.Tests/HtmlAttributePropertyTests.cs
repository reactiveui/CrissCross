// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Property tests for <see cref="HtmlAttribute"/>.</summary>
public sealed class HtmlAttributePropertyTests
{
    /// <summary>Checks a copy holds any value, and changing the copy leaves the first one alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Copy_HoldsTheValueApart() =>
        await Assert.That(static () => HtmlMarkupGenerators.AnyText.Sample(static text =>
        {
            var attribute = new HtmlAttribute(HtmlName.Get("title"), text);
            var copy = attribute.Copy();
            var copied = copy.Value;
            copy.Value = $"{text}x";
            return copied == text && attribute.Value == text && copy.Name == attribute.Name;
        })).ThrowsNothing();
}
