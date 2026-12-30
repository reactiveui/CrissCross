// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Controls.BBCode;
using CrissCross.Reactive.WPF.UI.Extensions;
using CrissCross.Reactive.WPF.UI.Storage;
using Size = System.Windows.Size;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Controls.BBCode;
using CrissCross.WPF.UI.Extensions;
using CrissCross.WPF.UI.Storage;
using Size = System.Windows.Size;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the rules of <c>BbStack</c>.</summary>
public sealed class BbStackPropertyTests
{
    /// <summary>A recursion that stops when told to never overflows.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HasRoom_BoundsARecursion() =>
        await Assert.That(static () => Gen.Int[0, 50].Sample(static depth => Descend(depth) >= depth, iter: 10)).ThrowsNothing();

    /// <summary>Goes down until the depth is reached or the stack is short.</summary>
    /// <param name="remaining">The levels still to go.</param>
    /// <returns>The levels gone down.</returns>
    private static int Descend(int remaining) =>
        remaining > 0 && BbStack.HasRoom() ? Descend(remaining - 1) + 1 : 0;
}
