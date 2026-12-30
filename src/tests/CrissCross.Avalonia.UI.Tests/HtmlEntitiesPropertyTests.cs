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

/// <summary>Property tests for <see cref="HtmlEntities"/>.</summary>
public sealed class HtmlEntitiesPropertyTests
{
    /// <summary>Checks any numeric reference is read as one character.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ResolveNumber_AlwaysGivesACharacter() =>
        await Assert.That(static () => Gen.Long[0, 0x200000].Sample(static number => System.Text.Rune.IsValid(HtmlEntities.ResolveNumber(number))))
            .ThrowsNothing();

    /// <summary>Checks a name the standard does not have is not found, and one it has is read in a document.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetString_AgreesWithTheParser() =>
        await Assert.That(static () => Gen.String[Gen.Char.AlphaNumeric, 1, 8].Sample(static name =>
        {
            var text = HtmlDocumentParser.Parse($"<body>&{name};").Body!.TextContent;
            return HtmlEntities.GetString($"{name};") is { } expected ? text == expected : text.EndsWith(';');
        })).ThrowsNothing();
}
