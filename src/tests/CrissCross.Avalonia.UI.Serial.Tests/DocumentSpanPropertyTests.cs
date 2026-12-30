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

/// <summary>Tests for <c>DocumentSpan</c>.</summary>
public sealed class DocumentSpanPropertyTests
{
    /// <summary>Checks a span keeps where it starts and how long it is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StartAndLength_AreKept() =>
    await Assert.That(static () => Gen.Select(Gen.Int, Gen.Int, Drawn.Of).Sample(static (start, length) =>
    {
        DocumentSpan span = new(start, length);
        return span.Start == start && span.Length == length;
    })).ThrowsNothing();
}
