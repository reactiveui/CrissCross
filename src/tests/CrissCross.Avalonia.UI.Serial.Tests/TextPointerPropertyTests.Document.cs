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

/// <summary>Tests for <c>TextPointer</c>.</summary>
public sealed class TextPointerPropertyTests
{
    /// <summary>The furthest a pointer is moved.</summary>
    private const int Furthest = 20;

    /// <summary>Checks a moved pointer stays in the same document and inside its text.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task Document_IsKeptWhenAPointerMoves() =>
        await Assert.That(static () => Gen.Int[-Furthest, Furthest].Sample(static offset =>
        {
            FlowDocument document = new();
            document.SetText("some words");
            var moved = document.ContentStart.GetPositionAtOffset(offset);
            return ReferenceEquals(moved.Document, document) && moved.Offset >= 0 && moved.Offset <= document.Length;
        })).ThrowsNothing();
}
