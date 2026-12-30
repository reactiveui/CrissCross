// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Interactivity;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using NavigationViewItem = CrissCross.Reactive.Avalonia.UI.Controls.NavigationViewItem;
#else
using CrissCross.Avalonia.UI.Controls;
using NavigationViewItem = CrissCross.Avalonia.UI.Controls.NavigationViewItem;
#endif
using static CrissCross.Avalonia.UI.Tests.NavigationViewMembersPropertyFixtures;
using Border = Avalonia.Controls.Border;
using Button = Avalonia.Controls.Button;
using ItemsControl = Avalonia.Controls.ItemsControl;
using StackPanel = Avalonia.Controls.StackPanel;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>NavigationView</c>.</summary>
public sealed partial class NavigationViewPropertyTests
{
    /// <summary>Checks the template buttons are found by their names and drive the pane and history.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task TemplateParts_DriveThePaneAndHistory()
    {
        Gen.Select(Gen.Int[0, Most], Gen.Int[0, Most], Gen.Bool.Array[0, Most], Drawn.Of).Sample(Drives, iter: Samples, threads: 1);

        await Assert.That(Drives(1, 1, [true])).IsTrue();
    }

    /// <summary>Checks each way of showing the back button is held as set.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task BackButtonVisibility_IsHeld()
    {
        Gen.Enum<NavigationViewBackButtonVisible>().Array[1, Most].Sample(
            static values =>
            {
                var view = new NavigationView();
                var isNew = view.IsBackButtonVisible == NavigationViewBackButtonVisible.Auto;
                foreach (var value in values)
                {
                    view.IsBackButtonVisible = value;
                    if (view.GetValue(NavigationView.IsBackButtonVisibleProperty) != value)
                    {
                        return false;
                    }
                }

                return isNew;
            },
            threads: 1);

        await Assert.That(Enum.GetValues<NavigationViewBackButtonVisible>()).Contains(NavigationViewBackButtonVisible.Collapsed);
    }
}
