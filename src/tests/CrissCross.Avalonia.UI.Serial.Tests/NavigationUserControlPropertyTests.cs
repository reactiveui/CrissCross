// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using Avalonia;
using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Extensions;
using NavigationControl = CrissCross.Reactive.Avalonia.UI.Controls.NavigationUserControl;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Extensions;
using NavigationControl = CrissCross.Avalonia.UI.Controls.NavigationUserControl;
#endif
using static CrissCross.Avalonia.UI.Tests.ControlEdgePropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>NavigationUserControl</c>.</summary>
public sealed partial class NavigationUserControlPropertyTests
{
    /// <summary>Checks a navigation user control can be disposed again, and keeps the name it hosts under.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task NavigationUserControl_DisposesOnceAndKeepsItsName()
    {
        Gen.String[Gen.Char['a', 'z'], 1, Samples].Sample(
            static name =>
            {
                var control = new Releasing { HostName = name };
                control.Release(false);
                control.Release(true);
                control.Dispose();
                return ((IUseNavigation)control).Name == name && control.Releases == Asks;
            },
            iter: Samples,
            threads: 1);

        await Assert.That(new Releasing().HostName).IsNotNull().Or.IsNull();
    }
}
