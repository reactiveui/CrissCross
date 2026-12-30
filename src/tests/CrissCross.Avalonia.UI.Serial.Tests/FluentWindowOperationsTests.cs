// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Window = Avalonia.Controls.Window;
#else
using CrissCross.Avalonia.UI.Controls;
using Window = Avalonia.Controls.Window;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="FluentWindowOperations"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
[System.Diagnostics.DebuggerDisplay("{ToString()}")]
public sealed class FluentWindowOperationsTests
{
    /// <summary>The backdrop asks for Mica and then acrylic.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Backdrop_PrefersMica() =>
        await Assert.That(FluentWindowOperations.Backdrop().SequenceEqual([WindowTransparencyLevel.Mica, WindowTransparencyLevel.AcrylicBlur])).IsTrue();

    /// <summary>Extending the client area asks the platform for its own title bar height.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyExtendedClientArea_SetsBothHints()
    {
        var window = new Window();

        FluentWindowOperations.ApplyExtendedClientArea(window, true);

        await Assert.That(window.ExtendClientAreaToDecorationsHint).IsTrue();
        await Assert.That(window.ExtendClientAreaTitleBarHeightHint).IsEqualTo(-1D);
    }
}
