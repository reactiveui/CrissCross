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

/// <summary>Tests for <c>AppBar</c>.</summary>
public sealed partial class AppBarPropertyTests
{
    /// <summary>Checks an application bar owns itself and its children, and nothing else, and listens to one window at a time.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task AppBar_OwnsItselfAndItsChildrenOnly()
    {
        Gen.Bool.Sample(
            static isMoved =>
            {
                var bar = new BarControl();
                var other = new BarControl();
                var panel = new global::Avalonia.Controls.StackPanel { Children = { bar, other } };
                using var host = new ControlHost(panel);
                var closedByOther = !StaysOpenWhenPressed(bar, other);
                var keptByItself = StaysOpenWhenPressed(bar, bar);

                // The bar then moves to a second window, or out of every window.
                _ = panel.Children.Remove(bar);
                var second = new global::Avalonia.Controls.Window { Content = isMoved ? bar : null };
                second.Show();
                Dispatcher.UIThread.RunJobs();
                var deafToTheFirst = StaysOpenWhenPressed(bar, host.Window);
                var hearsTheSecond = !StaysOpenWhenPressed(bar, second);
                second.Close();

                return Every.One(
                    closedByOther && keptByItself,
                    deafToTheFirst,
                    hearsTheSecond == isMoved,
                    BarControl.Owns(bar, bar) && !BarControl.Owns(bar, other) && !BarControl.Owns(bar, null));
            },
            iter: AbsentPartPropertyFixtures.Samples,
            threads: 1);

        await Assert.That(new BarControl().IsOpen).IsFalse();
    }
}
