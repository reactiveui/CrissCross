// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Appearance;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.BBCode;
using CrissCross.Reactive.Avalonia.UI.Storage;
using BarControl = CrissCross.Reactive.Avalonia.UI.Controls.AppBar;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.BBCode;
using CrissCross.Avalonia.UI.Storage;
using BarControl = CrissCross.Avalonia.UI.Controls.AppBar;
#endif
using static CrissCross.Avalonia.UI.Tests.AbsentPartPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>FluentWindow</c>.</summary>
public sealed partial class FluentWindowPropertyTests
{
    /// <summary>Checks the title bar height hint follows whether content runs into the title bar.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task FluentWindow_HintsTheTitleBarHeightItNeeds()
    {
        var window = new FluentWindow();

        Gen.Bool.Sample(
            extends =>
            {
                window.ExtendsContentIntoTitleBar = !extends;
                window.ExtendsContentIntoTitleBar = extends;
                return window.ExtendClientAreaToDecorationsHint == extends
                    && Math.Abs(window.ExtendClientAreaTitleBarHeightHint - (extends ? -1 : 0)) < double.Epsilon;
            },
            iter: AbsentPartPropertyFixtures.Samples,
            threads: 1);

        await Assert.That(window.IsVisible).IsFalse();
    }
}
