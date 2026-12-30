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

/// <summary>Tests for <c>RichTextTable</c>.</summary>
public sealed partial class RichTextTablePropertyTests
{
    /// <summary>Checks a table keeps the width it is given, and has none otherwise.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Width_IsKept() =>
    await Assert.That(static () => Gen.Double[0, 1000].Sample(static width =>
        Equals(new RichTextTable { Width = width }.Width, width) && new RichTextTable().Width is null)).ThrowsNothing();
}
