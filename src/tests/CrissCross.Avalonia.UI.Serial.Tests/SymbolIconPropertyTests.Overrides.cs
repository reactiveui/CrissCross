// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using Library = CrissCross.Reactive.Avalonia.UI.Controls;
#else
using Library = CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>SymbolIcon</c>.</summary>
public sealed partial class SymbolIconPropertyTests
{
    /// <summary>Checks the control never asks for more than the room offered.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task MeasureOverride_StaysInsideTheRoom() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.SymbolIcon();
                var room = new global::Avalonia.Size(pick * Registration.Greatest, pick);
                control.Measure(room);
                var wanted = control.DesiredSize;
                return wanted.Width >= 0 && wanted.Width <= room.Width && wanted.Height >= 0 && wanted.Height <= room.Height;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
