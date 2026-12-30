// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Converters;
using NavigationViewBackButtonVisible = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewBackButtonVisible;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Converters;
using NavigationViewBackButtonVisible = CrissCross.WinUI.UI.Controls.NavigationViewBackButtonVisible;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <see cref="BackButtonVisibilityToVisibilityConverter"/>.</summary>
public sealed partial class BackButtonVisibilityToVisibilityConverterPropertyTests
{
    /// <summary>Only a back button that is not collapsed is visible.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_HidesOnlyACollapsedButton() =>
        await Assert.That((PropertyCheck.Holds(
                Gen.Enum<NavigationViewBackButtonVisible>(),
                static value => (Visibility)new BackButtonVisibilityToVisibilityConverter().Convert(value, typeof(Visibility), null!, string.Empty)
                    == (value == NavigationViewBackButtonVisible.Collapsed ? Visibility.Collapsed : Visibility.Visible)) > 0)).IsTrue();
}
