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

/// <summary>Property tests for <see cref="HtmlName"/>.</summary>
public sealed class HtmlNamePropertyTests
{
    /// <summary>Checks any name keeps its text, and its small letters when they are asked for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Get_KeepsTheName() =>
        await Assert.That(static () => Gen.String.Sample(static text =>
        {
            var characters = text.ToCharArray();
            HtmlAscii.ToLower(characters);
            return HtmlName.Get(text).Text == text && HtmlName.GetLower(text).Text == new string(characters);
        })).ThrowsNothing();
}
