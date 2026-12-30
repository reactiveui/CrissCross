// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Foundation;
using Windows.UI;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Controls;
using ReactiveTreeView = CrissCross.Reactive.WinUI.UI.Controls.ReactiveTreeView;
using ReactiveTreeViewModel = CrissCross.Reactive.WinUI.UI.Controls.ReactiveTreeViewModel;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using ReactiveTreeView = CrissCross.WinUI.UI.Controls.ReactiveTreeView;
using ReactiveTreeViewModel = CrissCross.WinUI.UI.Controls.ReactiveTreeViewModel;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="ReactiveTreeView"/>.</summary>
public sealed partial class ReactiveTreeViewPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new ReactiveTreeView(),
                SettingCheck.Of<ReactiveTreeView, ReactiveTreeViewModel?>(
                    nameof(ReactiveTreeView.ViewModel),
                    Gen.Const(static () => new ReactiveTreeViewModel()).Null(),
                    static (owner, value) => owner.ViewModel = value,
                    static owner => owner.ViewModel),
                SettingCheck.Of<ReactiveTreeView, ReactiveTreeViewModel?>(
                    nameof(ReactiveTreeView.ViewModel),
                    Gen.Const(static () => new ReactiveTreeViewModel()).Null(),
                    static (owner, value) => owner.SetValue(ReactiveTreeView.ViewModelProperty, value),
                    static owner => owner.ViewModel)) > 0)).IsTrue();
}
