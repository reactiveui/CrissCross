// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using NavigationUserControl = CrissCross.Reactive.Avalonia.UI.Controls.NavigationUserControl;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.ControlRegistrationPropertyFixtures;
using Size = Avalonia.Size;
using TextBox = Avalonia.Controls.TextBox;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>ApplicationThemeManager</c>.</summary>
public sealed partial class ApplicationThemeManagerPropertyTests
{
    /// <summary>Checks each property has its name and owner, and a new control has its default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Properties_AreRegisteredWithTheirDefaults()
    {
        await Assert.That(Failures()).IsEmpty();

        Gen.Int[0, Properties().Length - 1].Sample(
            static index =>
            {
                var row = Properties()[index];
                return row.Property.Name == row.Name && row.Property.OwnerType == row.Owner && Equals(row.Read(), row.Default);
            },
            iter: Samples,
            threads: 1);
    }

    /// <summary>Checks each routed event bubbles, and its handlers hear it when it is raised on its control.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RoutedEvents_ReachTheirHandlers()
    {
        Gen.Int[0, Events().Length - 1].Sample(
            static index =>
            {
                var row = Events()[index];
                var control = row.Create();
                var heard = 0;
                row.Subscribe(control, () => heard++);
                control.RaiseEvent(new(row.Routed));
                return row.Routed.Name == row.Name && row.Routed.OwnerType == row.Owner && row.Routed.RoutingStrategies == RoutingStrategies.Bubble && heard == 1;
            },
            iter: Samples,
            threads: 1);

        await Assert.That(Events().Length).IsGreaterThan(0);
    }
}
