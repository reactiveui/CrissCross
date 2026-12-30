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

/// <summary>Property tests for <see cref="HtmlQuirks"/>.</summary>
public sealed class HtmlQuirksPropertyTests
{
    /// <summary>Checks any identifiers are read without failing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsQuirks_AcceptsAnyText() =>
        await Assert.That(static () => Gen.Select(Gen.OneOf(string.Empty, "PUBLIC", "SYSTEM", "PUBLIC '"), Gen.String["'\" a-/"], Drawn.Of).Sample(static (start, rest) =>
        {
            var identifiers = start + rest;
            return HtmlQuirks.IsQuirks(identifiers) == HtmlQuirks.IsQuirks(identifiers);
        })).ThrowsNothing();
}
