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

/// <summary>Property tests for <see cref="HtmlToken"/>.</summary>
public sealed class HtmlTokenPropertyTests
{
    /// <summary>Checks the value found is that of the first attribute with the name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetAttribute_FindsTheFirst() =>
        await Assert.That(static () => Gen.OneOf("a", "b", "c").Array[0, 8].Sample(static names =>
        {
            var token = new HtmlToken();
            for (var index = 0; index < names.Length; index++)
            {
                token.AddAttribute(new(HtmlName.Get(names[index]), $"{index}"));
            }

            var first = Array.IndexOf(names, "b");
            return token.GetAttribute("b") == (first < 0 ? null : $"{first}");
        })).ThrowsNothing();
}
