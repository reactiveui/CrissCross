// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>UiAssembly</c>.</summary>
public sealed class UiAssemblyPropertyTests
{
    /// <summary>Checks the assembly named is the one which holds the controls.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Assembly_HoldsTheControls() =>
    await Assert.That(static () => Gen.Bool.Sample(static first =>
        UiAssembly.Assembly == (first ? typeof(Card) : typeof(NavigationService)).Assembly)).ThrowsNothing();
}
